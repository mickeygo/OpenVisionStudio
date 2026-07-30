namespace VisionStudio.Core.Workflow.Definitions;

public sealed class ParameterDefinition
{
    public ParameterDefinition(
        string id,
        string displayName,
        ParameterType parameterType)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        ArgumentException.ThrowIfNullOrWhiteSpace(displayName);

        Id = id;
        DisplayName = displayName;
        ParameterType = parameterType;
    }

    public string Id { get; }

    public string DisplayName { get; }

    public ParameterType ParameterType { get; }

    public object? DefaultValue { get; init; }

    public string? Description { get; init; }
}

public enum ParameterType
{
    Integer,

    Double,

    Boolean,

    String,

    Enum,

    File,

    Folder,

    Color
}