using Avalonia;
using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
// 仅用到 Mat 引用，别名避免与 Avalonia.Point 冲突
using OpenCvSharp;
using Mat = OpenCvSharp.Mat;
using Point = Avalonia.Point;
using VisionStudio.Core.Workflow.Common;
using VisionStudio.Core.Workflow.Definitions;
using VisionStudio.Core.Workflow.Definitions.Nodes;
using VisionStudio.Core.Workflow.Models;
using VisionStudio.Infrastructure;
using VisionStudio.Scripting;
using VisionStudio.ToolKit;

namespace VisionStudio.UI.ViewModels.Workflow;

/// <summary>
/// 工作流画布的 ViewModel。维护节点集合、连线集合、选中项。
/// </summary>
public sealed partial class WorkflowViewModel : ViewModelBase
{
    public WorkflowModel Model { get; }

    public ObservableCollection<NodeViewModel> Nodes { get; } = new();
    public ObservableCollection<ConnectionViewModel> Connections { get; } = new();

    /// <summary>
    /// 当前正在拖动的中间连线状态。XAML 中双向绑定，把 Nodify 写回的 Source/Target/TargetAnchor 同步到此对象。
    /// </summary>
    [ObservableProperty]
    public partial PendingConnectionViewModel PendingConnection { get; set; } = new();

    [ObservableProperty]
    public partial NodeViewModel? SelectedNode { get; set; }

    partial void OnSelectedNodeChanged(NodeViewModel? value)
    {
        // 切换节点时先解绑旧节点的参数变化事件
        if (SelectedNode is not null)
        {
            SelectedNode.ParameterChanged -= RefreshSelectedNodeImages;
        }
        if (value is not null)
        {
            value.ParameterChanged += RefreshSelectedNodeImages;
        }
        LoggingBootstrap.Create<WorkflowViewModel>()
            .LogInformation("SelectedNode 变更 -> {Id}", value?.Model.Definition.Id ?? "null");
        RefreshSelectedNodeImages();
    }

    /// <summary>
    /// 桥接到 NodifyEditor.SelectedItems 的双向绑定列表。
    /// 列表里始终保持 0 或 1 个节点；第一个节点即 SelectedNode。
    /// </summary>
    public ObservableCollection<NodeViewModel> SelectedNodes { get; } = new();

    [ObservableProperty]
    public partial bool IsRunning { get; set; }

    [ObservableProperty]
    public partial string LastRunSummary { get; set; } = "尚未运行";

    /// <summary>当前选中节点的"输入图像"预览（来自最近一次运行）。</summary>
    [ObservableProperty]
    public partial Bitmap? SelectedNodeSourceImage { get; set; }

    /// <summary>当前选中节点的"输出图像"预览（来自最近一次运行）。</summary>
    [ObservableProperty]
    public partial Bitmap? SelectedNodeResultImage { get; set; }

    /// <summary>最近一次运行的报告，含每个节点的输入/输出快照。</summary>
    public WorkflowRunner.RunReport? LastRunReport { get; private set; }

    private readonly ILogger<WorkflowViewModel> _logger;
    private readonly WorkflowRunner _runner;

    public WorkflowViewModel(WorkflowModel model, ILogger<WorkflowViewModel> logger, WorkflowRunner runner)
    {
        Model = model;
        _logger = logger;
        _runner = runner;

        foreach (var n in model.Nodes.Items)
        {
            Nodes.Add(new NodeViewModel(n));
        }
        foreach (var c in model.Connections.Items)
        {
            TryAddConnection(c);
        }
    }

    /// <summary>
    /// 添加一个节点到画布。
    /// </summary>
    public NodeViewModel AddNode(NodeDefinition definition, Point location)
    {
        ArgumentNullException.ThrowIfNull(definition);
        var model = new NodeModel(definition)
        {
            Location = new NodePoint(location.X, location.Y)
        };
        Model.Nodes.Add(model);

        try
        {
            var vm = new NodeViewModel(model);
            vm.ZIndex = Nodes.Count; // 临时值，RefreshAllZIndices 立刻覆盖
            Nodes.Add(vm);
            RefreshAllZIndices(); // 后添加的节点 Z 序更高，端口不会被前一个 ItemContainer 遮挡
            return vm;
        }
        catch
        {
            // ViewModel 构造失败（例如参数类型转换）时回滚 Model，避免脏状态。
            Model.Nodes.Remove(model);
            throw;
        }
    }

    /// <summary>
    /// 重新分配所有节点的 Z 序 = 在 Nodes 集合里的索引。
    /// 索引越大 Z 序越高（Canvas 默认按添加顺序绘制，后加的在上）。
    /// </summary>
    private void RefreshAllZIndices()
    {
        for (int i = 0; i < Nodes.Count; i++)
        {
            Nodes[i].ZIndex = i;
        }
    }

    /// <summary>
    /// 添加连线。两个端口必须分别属于不同节点，且方向必须为 Output -> Input。
    /// </summary>
    public bool AddConnection(PortViewModel source, PortViewModel target)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(target);

        // 校验：Source 必须输出，Target 必须输入
        if (source.IsInput || !target.IsInput)
        {
            _logger.LogWarning("连线方向错误：Source 必须输出、Target 必须输入。");
            return false;
        }

        var srcNode = Nodes.FirstOrDefault(n => n.Outputs.Contains(source));
        var tgtNode = Nodes.FirstOrDefault(n => n.Inputs.Contains(target));
        _logger.LogInformation(
            "AddConnection: source={Src}(isInput={SrcIsInput}, portId={SrcId}), target={Tgt}(isInput={TgtIsInput}, portId={TgtId}), srcNode={SrcNode}, tgtNode={TgtNode}",
            source.Name, source.IsInput, source.Id,
            target.Name, target.IsInput, target.Id,
            srcNode?.Model.Definition.Id ?? "null",
            tgtNode?.Model.Definition.Id ?? "null");
        if (srcNode is null || tgtNode is null)
        {
            _logger.LogWarning("连线：找不到源 / 目标节点。");
            return false;
        }

        // 同节点内禁止连线
        if (ReferenceEquals(srcNode, tgtNode))
        {
            return false;
        }

        // 重复连线检查：用实例引用比较，不能用 Id（多个端口的 Id 可能同名，如所有图像端口都叫 "image"）
        if (Connections.Any(c => ReferenceEquals(c.Source, source) && ReferenceEquals(c.Target, target)))
        {
            return false;
        }

        var connModel = new ConnectionModel(srcNode.Model.Id, source.Id, tgtNode.Model.Id, target.Id);
        Model.Connections.Add(connModel);

        var vm = new ConnectionViewModel(connModel, source, target);
        Connections.Add(vm);
        _logger.LogInformation(
            "已连线 {SrcPort}({SX},{SY}) -> {TgtPort}({TX},{TY})",
            source.Name, source.Anchor.X, source.Anchor.Y,
            target.Name, target.Anchor.X, target.Anchor.Y);
        return true;
    }

    /// <summary>
    /// Nodify 拖出连线端口时调用：参数是 PendingConnection.Source（起始端口的 DataContext）。
    /// 把 Source 暂存到 PendingConnectionViewModel，等 CompleteConnection 时取用。
    /// </summary>
    [RelayCommand]
    private void StartConnection(object? source)
    {
        var port = source as PortViewModel;
        PendingConnection.Source = port;
        _logger.LogInformation(
            "StartConnection 触发: source={Source}, isInput={IsInput}",
            port?.Name ?? "null",
            port?.IsInput);
    }

    /// <summary>
    /// Nodify 完成连线时调用：Nodify 实际传入 ValueTuple&lt;object, object&gt;
    /// （XML 注释写的是 Tuple&lt;object, object&gt;，文档与运行时不一致）。
    /// Item1 是 PendingConnection.Source，Item2 是 PendingConnection.Target。
    /// 用 object 类型 + 反射取值，避免命令类型校验抛异常。
    /// </summary>
    [RelayCommand]
    private void CompleteConnection(object? args)
    {
        if (args is null)
        {
            _logger.LogWarning("CompleteConnection 触发但 args=null");
            return;
        }
        var argsType = args.GetType().FullName;
        var (source, target) = ExtractEndpoints(args);
        _logger.LogInformation(
            "CompleteConnection 触发: argsType={ArgsType}, source={Source}, target={Target}",
            argsType,
            source?.Name ?? "null",
            target?.Name ?? "null");
        if (source is null || target is null || ReferenceEquals(source, target))
        {
            return;
        }
        AddConnection(source, target);
        // 清理 PendingConnection 状态
        PendingConnection.Source = null;
        PendingConnection.Target = null;
    }

    /// <summary>
    /// 从 Nodify 传入的命令参数中提取 Source/Target 端口。
    /// 支持 ValueTuple&lt;object, object&gt; 和 Tuple&lt;object, object&gt; 两种形式。
    /// </summary>
    private static (PortViewModel? source, PortViewModel? target) ExtractEndpoints(object args)
    {
        var type = args.GetType();

        // ValueTuple<object, object>：字段 Item1 / Item2
        var item1 = type.GetField("Item1")?.GetValue(args) as PortViewModel;
        var item2 = type.GetField("Item2")?.GetValue(args) as PortViewModel;
        if (item1 is not null || item2 is not null)
        {
            return (item1, item2);
        }

        // Tuple<object, object>：属性 Item1 / Item2
        if (args is Tuple<object, object> tuple)
        {
            return (tuple.Item1 as PortViewModel, tuple.Item2 as PortViewModel);
        }

        return (null, null);
    }

    /// <summary>
    /// 新建空工作流：清空所有节点、连线与变量。
    /// </summary>
    public void NewWorkflow()
    {
        SelectedNode = null;
        Connections.Clear();
        Nodes.Clear();
        Model.Connections.Clear();
        Model.Nodes.Clear();
        Model.Variables.Clear();
        LastRunSummary = "尚未运行";
        _logger.LogInformation("已新建空白工作流");
    }

    /// <summary>
    /// 删除选中节点及其相关连线。
    /// </summary>
    public void RemoveSelected()
    {
        if (SelectedNode is null) return;

        var nodeId = SelectedNode.Model.Id;
        Model.Nodes.Remove(SelectedNode.Model);
        Nodes.Remove(SelectedNode);

        // 移除相关连线
        var toRemove = Connections.Where(c =>
            c.Model.SourceNodeId.Equals(nodeId) || c.Model.TargetNodeId.Equals(nodeId)).ToList();
        foreach (var c in toRemove)
        {
            Model.Connections.Remove(c.Model);
            Connections.Remove(c);
        }

        SelectedNode = null;
    }

    /// <summary>
    /// 异步运行工作流。
    /// </summary>
    public async Task RunAsync(CancellationToken ct = default)
    {
        if (IsRunning)
        {
            return;
        }
        IsRunning = true;
        LastRunSummary = "运行中…";
        try
        {
            var report = await _runner.RunAsync(Model, ct);
            LastRunReport = report;
            LastRunSummary = report.FailedCount == 0
                ? $"✓ 成功：{report.ExecutedCount} 个节点，耗时 {report.Elapsed.TotalMilliseconds:F0} ms"
                : $"✗ 失败 {report.FailedCount}/{report.ExecutedCount}，耗时 {report.Elapsed.TotalMilliseconds:F0} ms";
            _logger.LogInformation(LastRunSummary);
            // 报告变化后刷新当前节点的预览图像
            RefreshSelectedNodeImages();
        }
        catch (Exception ex)
        {
            LastRunSummary = $"✗ {ex.Message}";
            _logger.LogError(ex, "运行失败");
        }
        finally
        {
            IsRunning = false;
        }
    }

    private void TryAddConnection(ConnectionModel c)
    {
        var src = Nodes.FirstOrDefault(n => n.Model.Id.Equals(c.SourceNodeId));
        var tgt = Nodes.FirstOrDefault(n => n.Model.Id.Equals(c.TargetNodeId));
        if (src is null || tgt is null) return;

        var srcPort = src.Outputs.FirstOrDefault(p => p.Id == c.SourcePortId);
        var tgtPort = tgt.Inputs.FirstOrDefault(p => p.Id == c.TargetPortId);
        if (srcPort is null || tgtPort is null) return;

        Connections.Add(new ConnectionViewModel(c, srcPort, tgtPort));
    }

    /// <summary>
    /// 根据当前选中节点更新 SelectedNodeSourceImage / SelectedNodeResultImage。
    /// <para>
    /// 优先级：
    /// 1. 最近一次运行快照里的 Input/Output Mat
    /// 2. 否则，对 "acquisition.loadImage" 节点，从其 "path" 参数即时加载图片作为 ResultImage（无需 F5）
    /// </para>
    /// </summary>
    private void RefreshSelectedNodeImages()
    {
        if (SelectedNode is null)
        {
            SelectedNodeSourceImage = null;
            SelectedNodeResultImage = null;
            return;
        }

        var nodeId = SelectedNode.Model.Id;
        var def = SelectedNode.Model.Definition;

        // 1) 优先从最近一次运行快照里取 Mat
        Mat? inMat = null, outMat = null;
        if (LastRunReport is not null
            && LastRunReport.NodeSnapshots.TryGetValue(nodeId, out var snapshot))
        {
            var firstImgInput = def.Inputs.FirstOrDefault(p => p.DataType.Id == "image");
            var firstImgOutput = def.Outputs.FirstOrDefault(p => p.DataType.Id == "image");
            if (firstImgInput is not null && snapshot.Inputs.TryGetValue(firstImgInput.Id, out var iv))
            {
                inMat = iv as Mat;
            }
            if (firstImgOutput is not null && snapshot.Outputs.TryGetValue(firstImgOutput.Id, out var ov))
            {
                outMat = ov as Mat;
            }
            // 诊断日志：列出 snapshot 里所有 Output key + 类型
            LoggingBootstrap.Create<WorkflowViewModel>()
                .LogInformation("snapshot[{Id}] has {N} outputs: {Keys}",
                    def.Id, snapshot.Outputs.Count,
                    string.Join(",", snapshot.Outputs.Select(kv => $"{kv.Key}={kv.Value?.GetType().Name ?? "null"}")));
        }

        // 2) Fallback：LoadImageModule 节点，选中文件后即时预览（无需运行）
        if (outMat is null && def.Id == "acquisition.loadImage")
        {
            if (SelectedNode.Model.Parameters.TryGet("path", out var pathObj)
                && pathObj is string path && !string.IsNullOrWhiteSpace(path) && File.Exists(path))
            {
                try
                {
                    outMat = Cv2.ImRead(path, ImreadModes.Color);
                }
                catch (Exception ex)
                {
                    LoggingBootstrap.Create<WorkflowViewModel>().LogWarning(ex, "LoadImage 即时预览失败：{Path}", path);
                }
            }
        }

        SelectedNodeSourceImage = MatToBitmap(inMat);
        SelectedNodeResultImage = MatToBitmap(outMat);

        LoggingBootstrap.Create<WorkflowViewModel>()
            .LogInformation("刷新图像 for {Id}: inMat={InType}, outMat={OutType}, srcImage={Src}, resImage={Res}",
                def.Id,
                inMat?.GetType().FullName ?? "null",
                outMat?.GetType().FullName ?? "null",
                SelectedNodeSourceImage?.GetType().Name ?? "null",
                SelectedNodeResultImage?.GetType().Name ?? "null");
    }

    /// <summary>
    /// 把 OpenCvSharp.Mat 编码为 PNG，再加载成 Avalonia.Media.Imaging.Bitmap。
    /// 用 PNG 编码避开跨平台 GDI+ / Bitmap 转换问题。
    /// </summary>
    private static Bitmap? MatToBitmap(Mat? mat)
    {
        if (mat is null || mat.Empty()) return null;
        try
        {
            Cv2.ImEncode(".png", mat, out var bytes);
            return new Bitmap(new MemoryStream(bytes));
        }
        catch
        {
            return null;
        }
    }
}