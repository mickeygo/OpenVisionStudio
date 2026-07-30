namespace VisionStudio.Core.Workflow.Types;

/// <summary>
/// Workflow 数据类型定义。
/// </summary>
public sealed class DataType
{
    public DataType(string id, string displayName, Type? clrType = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        ArgumentException.ThrowIfNullOrWhiteSpace(displayName);

        Id = id;
        DisplayName = displayName;
        ClrType = clrType;
    }

    /// <summary>
    /// 唯一ID。
    /// </summary>
    public string Id { get; }

    /// <summary>
    /// 显示名称。
    /// </summary>
    public string DisplayName { get; }

    /// <summary>
    /// CLR类型。
    /// Workflow层允许为空。
    /// </summary>
    public Type? ClrType { get; }

    public override string ToString() => DisplayName;

    public override bool Equals(object? obj)
    {
        return obj is DataType other &&
               StringComparer.OrdinalIgnoreCase.Equals(Id, other.Id);
    }

    public override int GetHashCode()
    {
        return StringComparer.OrdinalIgnoreCase.GetHashCode(Id);
    }
}
