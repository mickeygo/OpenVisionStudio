using System.ComponentModel;
using Avalonia;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.Logging;
using VisionStudio.Core.Workflow.Models;
using VisionStudio.Scripting;
using VisionStudio.UI.ViewModels.ToolBox;
using VisionStudio.UI.ViewModels.Workflow;

namespace VisionStudio.UI.ViewModels;

/// <summary>
/// 主视图 ViewModel：协调工具箱、流程画布、属性面板与状态栏。
/// </summary>
public sealed partial class MainViewViewModel : ViewModelBase
{
    private readonly ILogger<MainViewViewModel> _logger;

    public ToolBoxViewModel ToolBox { get; }

    public WorkflowViewModel Workflow { get; }

    [ObservableProperty]
    public partial string StatusMessage { get; set; } = "就绪";

    [ObservableProperty]
    public partial string Title { get; set; } = "计算机视觉工作台";

    /// <summary>
    /// 下一个要放置的节点位置（错开堆叠）。
    /// </summary>
    private int _placementCount;

    public MainViewViewModel(
        ILogger<MainViewViewModel> logger,
        ILogger<WorkflowViewModel> workflowLogger,
        WorkflowRunner runner,
        ToolBoxViewModel toolBox)
    {
        _logger = logger;

        ToolBox = toolBox;
        var model = new WorkflowModel();
        Workflow = new WorkflowViewModel(model, workflowLogger, runner);

        Workflow.PropertyChanged += WorkflowOnPropertyChanged;

        // 订阅工具箱的工具激活事件：双击 / 拖放完成时把节点放到画布
        ToolBox.ToolActivated += OnToolActivated;

        _logger.LogInformation("MainViewViewModel 初始化完成，工具箱类别数: {Count}", ToolBox.Categories.Count);
    }

    private void WorkflowOnPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(WorkflowViewModel.LastRunSummary))
        {
            StatusMessage = Workflow.LastRunSummary;
        }
        else if (e.PropertyName == nameof(WorkflowViewModel.IsRunning))
        {
            StatusMessage = Workflow.IsRunning ? "运行中…" : "就绪";
        }
    }

    /// <summary>
    /// 用户在工具箱中双击 / 完成拖放时调用。
    /// 在画布中央偏右、稍微错开的位置放入新节点。
    /// </summary>
    private void OnToolActivated(object? sender, string definitionId)
    {
        var module = VisionStudio.ToolKit.ModuleRegistry.Get(definitionId);
        if (module is null)
        {
            _logger.LogWarning("未注册的模块：{Id}", definitionId);
            return;
        }

        // 在画布中央区域错开布置节点，每次移动 30 像素
        int offset = _placementCount % 6;
        var location = new Point(80 + offset * 30, 80 + offset * 30);
        _placementCount++;

        Workflow.AddNode(module.Definition, location);
        StatusMessage = $"已添加节点：{module.Definition.DisplayName}";
        _logger.LogInformation("添加节点 {Id} 到 ({X}, {Y})", definitionId, location.X, location.Y);
    }

    /// <summary>
    /// 异步执行当前流程。
    /// </summary>
    public Task RunAsync() => Workflow.RunAsync();

    /// <summary>
    /// 新建空白工作流。
    /// </summary>
    public void NewWorkflow()
    {
        Workflow.NewWorkflow();
        _placementCount = 0;
        StatusMessage = "已新建空白流程";
    }
}