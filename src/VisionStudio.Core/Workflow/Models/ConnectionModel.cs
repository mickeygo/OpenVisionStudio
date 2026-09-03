using CommunityToolkit.Mvvm.ComponentModel;
using VisionStudio.Core.Workflow.Common;

namespace VisionStudio.Core.Workflow.Models;

/// <summary>
/// 两节点端口之间的连线。
/// </summary>
public sealed partial class ConnectionModel : ObservableObject
{
    public ConnectionId Id { get; } = ConnectionId.New();

    public NodeId SourceNodeId { get; }

    public string SourcePortId { get; }

    public NodeId TargetNodeId { get; }

    public string TargetPortId { get; }

    public ConnectionModel(NodeId sourceNodeId, string sourcePortId, NodeId targetNodeId, string targetPortId)
    {
        SourceNodeId = sourceNodeId;
        SourcePortId = sourcePortId;
        TargetNodeId = targetNodeId;
        TargetPortId = targetPortId;
    }
}