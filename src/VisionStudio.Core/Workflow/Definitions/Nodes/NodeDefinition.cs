namespace VisionStudio.Core.Workflow.Definitions.Nodes;

public sealed record NodeDefinition
(
    string Id,

    string Name,

    string DisplayName,

    CategoryDefinition Category,

    NodeIcon Icon,

    IReadOnlyList<PortDefinition> Inputs,

    IReadOnlyList<PortDefinition> Outputs,

    IReadOnlyList<ParameterDefinition> Parameters
)
{
    /// <summary>
    /// 节点说明。供工具箱悬浮提示使用。
    /// </summary>
    public string? Description { get; init; }
}