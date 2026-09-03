namespace VisionStudio.Core.Workflow.Common;

/// <summary>
/// 强类型实体 Id。<typeparamref name="TMarker"/> 用于在编译期区分不同的实体类别，
/// 避免 <see cref="Guid"/> 互相混用。
/// </summary>
public readonly record struct EntityId<TMarker>(Guid Value)
{
    /// <summary>
    /// 生成新的 Id（基于 Guid v7，时序有序）。
    /// </summary>
    public static EntityId<TMarker> New() => new(Guid.CreateVersion7());

    public override string ToString() => Value.ToString();
}

/// <summary>节点 Id 标记类型。</summary>
public readonly record struct NodeMarker;

/// <summary>端口 Id 标记类型。</summary>
public readonly record struct PortMarker;

/// <summary>连线 Id 标记类型。</summary>
public readonly record struct ConnectionMarker;

/// <summary>变量 Id 标记类型。</summary>
public readonly record struct VariableMarker;

/// <summary>工作流 Id 标记类型。</summary>
public readonly record struct WorkflowMarker;