namespace VisionStudio.Core.Workflow.Common;

/// <summary>
/// Workflow Id
/// </summary>
public readonly record struct WorkflowId(Guid Value)
{
    public static WorkflowId New() => new(Guid.NewGuid());

    public override string ToString()
        => Value.ToString();
}