namespace VisionStudio.Core.Workflow.Common;

public readonly record struct ConnectionId(Guid Value)
{
    public static ConnectionId New()
        => new(Guid.NewGuid());

    public override string ToString()
        => Value.ToString();
}
