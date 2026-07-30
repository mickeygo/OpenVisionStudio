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
);