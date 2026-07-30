namespace VisionStudio.Core.Workflow.Common;

public readonly record struct PortId(Guid Value)
{
    public static PortId New()
        => new(Guid.NewGuid());

    public override string ToString()
        => Value.ToString();
}