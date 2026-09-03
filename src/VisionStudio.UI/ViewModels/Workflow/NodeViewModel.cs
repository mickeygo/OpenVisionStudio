using Avalonia;
using CommunityToolkit.Mvvm.ComponentModel;
using VisionStudio.Core.Workflow.Common;
using VisionStudio.Core.Workflow.Models;
using VisionStudio.UI.ViewModels.Workflow;

namespace VisionStudio.UI.ViewModels.Workflow;

/// <summary>
/// 画布上的节点 ViewModel。绑定 Nodify 节点模板，包含位置、输入/输出端口集合。
/// 注意：<see cref="Location"/> 类型必须是 <see cref="Avalonia.Point"/>，
/// Nodify 通过反射约定查找此类型属性并同步到 ItemContainer.Location。
/// Model 端用框架无关的 <see cref="NodePoint"/>，UI 端额外暴露 <see cref="Avalonia.Point"/> 并双向同步。
/// </summary>
public sealed partial class NodeViewModel : ViewModelBase
{
    public NodeModel Model { get; }

    /// <summary>
    /// 给 bodong.Avalonia.PropertyGrid 使用的 ICustomTypeDescriptor 适配器。
    /// 切换选中节点时新建实例，不同 DataContext 触发 PropertyGrid 重新读取。
    /// </summary>
    public NodePropertiesAdapter PropertiesAdapter { get; }

    /// <summary>PropertyGrid 编辑任一参数后触发，用于刷新预览图等。</summary>
    public event Action? ParameterChanged;

    [ObservableProperty]
    public partial string Title { get; set; }

    [ObservableProperty]
    public partial string IconKey { get; set; }

    /// <summary>
    /// 节点位置（graph space，Avalonia.Point）。
    /// 读写都同步到 <see cref="NodeModel.Location"/>（NodePoint）。
    /// </summary>
    [ObservableProperty]
    public partial Point Location { get; set; }

    [ObservableProperty]
    public partial bool IsSelected { get; set; }

    /// <summary>
    /// ItemContainer 的 Z 序，由 WorkflowViewModel 在 Nodes 集合变化时刷新。
    /// 后添加的节点 Z 序更高，避免端口被前一个 ItemContainer 遮挡。
    /// </summary>
    [ObservableProperty]
    public partial int ZIndex { get; set; }

    public ObservableCollection<PortViewModel> Inputs { get; } = new();
    public ObservableCollection<PortViewModel> Outputs { get; } = new();

    /// <summary>
    /// 节点可编辑参数列表（按 Definition.Parameters 生成）。
    /// </summary>
    public ObservableCollection<ParameterViewModel> Parameters { get; } = new();

    public NodeViewModel(NodeModel model)
    {
        Model = model;
        PropertiesAdapter = new NodePropertiesAdapter(model)
        {
            OnAnyParameterChanged = () => ParameterChanged?.Invoke()
        };
        Title = model.Name;
        IconKey = model.Definition.Icon.ResourceKey;
        Location = ToPoint(model.Location);

        foreach (var p in model.Definition.Inputs)
        {
            Inputs.Add(new PortViewModel(p));
        }
        foreach (var p in model.Definition.Outputs)
        {
            Outputs.Add(new PortViewModel(p));
        }
        foreach (var p in model.Definition.Parameters)
        {
            Parameters.Add(new ParameterViewModel(p, model.Parameters));
        }

        // 名称 / 位置同步
        model.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(NodeModel.Name))
            {
                Title = model.Name;
            }
            else if (e.PropertyName == nameof(NodeModel.Location))
            {
                var p = ToPoint(model.Location);
                if (p != Location)
                {
                    Location = p;
                }
            }
        };
    }

    partial void OnLocationChanged(Point value)
    {
        var nodePoint = new NodePoint(value.X, value.Y);
        if (Model.Location != nodePoint)
        {
            Model.Location = nodePoint;
        }
    }

    private static Point ToPoint(NodePoint p) => new(p.X, p.Y);
}