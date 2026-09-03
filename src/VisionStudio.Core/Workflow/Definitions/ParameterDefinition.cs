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

    /// <summary>
    /// 当 <see cref="ParameterType"/> 为 <see cref="ParameterType.Enum"/> 时使用的可选值列表。
    /// 由 Module 自己声明（如 ["QR_CODE", "CODE_128", "EAN_13", "ALL"]）。
    /// 属性面板会把它渲染为下拉框（PropertyGrid 的 SelectableListCellEditFactory）。
    /// </summary>
    public IReadOnlyList<string>? EnumValues { get; init; }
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