using VisionStudio.Core.Workflow.Types;

namespace VisionStudio.Core.Workflow.Definitions;

public sealed class PortDefinition
{
    public PortDefinition(
        string id,
        string name,
        DataType dataType,
        PortDirection direction)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        ArgumentNullException.ThrowIfNull(dataType);

        Id = id;
        Name = name;
        DataType = dataType;
        Direction = direction;
    }

    public string Id { get; }

    public string Name { get; }

    public DataType DataType { get; }

    public PortDirection Direction { get; }

    public bool IsOptional { get; init; }

    public PortMultiplicity Multiplicity { get; init; } = PortMultiplicity.Single;

    public string? Description { get; init; }
}

public enum PortDirection
{
    Input,

    Output
}

public enum PortMultiplicity
{
    Single,

    Multiple
}