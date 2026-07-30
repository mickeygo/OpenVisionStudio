namespace VisionStudio.Core.Workflow.Abstractions;

/// <summary>
/// 唯一标识对象
/// </summary>
public interface IIdentifiable<out TId>
{
    TId Id { get; }
}