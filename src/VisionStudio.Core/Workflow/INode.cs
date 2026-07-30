using System.Drawing;

namespace VisionStudio.Core.Workflow;

/// <summary>
/// 表示节点接口。
/// </summary>
public interface INode
{
    /// <summary>
    /// 唯一 Id。
    /// </summary>
    string Id { get; }

    /// <summary>
    /// 节点名称。
    /// </summary>
    string Name { get; }

    /// <summary>
    /// 节点描述。
    /// </summary>
    string? Description { get; }

    /// <summary>
    /// 节点在画布中的位置。
    /// </summary>
    Point Point { get; }

    /// <summary>
    /// 节点尺寸。
    /// </summary>
    Size Size { get; }

    /// <summary>
    /// 输入接口集合。
    /// </summary>
    IReadOnlyCollection<INodePort> Inputs { get; }

    /// <summary>
    /// 输出端口集合。
    /// </summary>
    IReadOnlyCollection<INodePort> Outputs { get; }
}
