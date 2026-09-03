using CommunityToolkit.Mvvm.ComponentModel;
using VisionStudio.Core.Workflow.Collections;
using VisionStudio.Core.Workflow.Common;

namespace VisionStudio.Core.Workflow.Models;

/// <summary>
/// 工作流。一个工作流包含若干节点、连线、变量与元数据。
/// </summary>
public sealed partial class WorkflowModel : ObservableObject
{
    public WorkflowId Id { get; } = WorkflowId.New();

    [ObservableProperty]
    public partial string Name { get; set; } = "未命名流程";

    [ObservableProperty]
    public partial string? Description { get; set; }

    public NodeCollection<NodeModel> Nodes { get; } = new();

    public ConnectionCollection<ConnectionModel> Connections { get; } = new();

    public VariableCollection<object?> Variables { get; } = new();
}