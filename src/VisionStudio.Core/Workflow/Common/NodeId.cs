namespace VisionStudio.Core.Workflow.Common;

public readonly record struct NodeId(Guid Value)
{
    public static NodeId New()
        => new(Guid.NewGuid());

    public override string ToString()
        => Value.ToString();
}