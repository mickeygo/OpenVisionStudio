namespace VisionStudio.Core.Workflow.Abstractions;

/// <summary>
/// 实体对象
/// </summary>
public interface IEntity<TId> : IIdentifiable<TId>, INamedObject
{
}