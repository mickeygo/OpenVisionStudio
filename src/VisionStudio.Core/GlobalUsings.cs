global using System.Collections.ObjectModel;
global using System.Diagnostics.CodeAnalysis;

// 工作流强类型 Id 别名（基于泛型 EntityId<TMarker>）
global using NodeId = VisionStudio.Core.Workflow.Common.EntityId<VisionStudio.Core.Workflow.Common.NodeMarker>;
global using PortId = VisionStudio.Core.Workflow.Common.EntityId<VisionStudio.Core.Workflow.Common.PortMarker>;
global using ConnectionId = VisionStudio.Core.Workflow.Common.EntityId<VisionStudio.Core.Workflow.Common.ConnectionMarker>;
global using VariableId = VisionStudio.Core.Workflow.Common.EntityId<VisionStudio.Core.Workflow.Common.VariableMarker>;
global using WorkflowId = VisionStudio.Core.Workflow.Common.EntityId<VisionStudio.Core.Workflow.Common.WorkflowMarker>;