using CommunityToolkit.Mvvm.ComponentModel;
using VisionStudio.Core.Workflow.Collections;
using VisionStudio.Core.Workflow.Common;
using VisionStudio.Core.Workflow.Definitions;
using VisionStudio.Core.Workflow.Definitions.Nodes;

namespace VisionStudio.Core.Workflow.Models;

/// <summary>
/// 画布上的一个节点实例。包含位置、参数、用户备注等运行时信息。
/// </summary>
public sealed partial class NodeModel : ObservableObject
{
    public NodeId Id { get; } = NodeId.New();

    /// <summary>
    /// 引用的节点定义 Id。
    /// </summary>
    public string DefinitionId { get; }

    /// <summary>
    /// 用户自定义节点名称（默认取自 Definition）。
    /// </summary>
    [ObservableProperty]
    public partial string Name { get; set; }

    /// <summary>
    /// 用户备注。
    /// </summary>
    [ObservableProperty]
    public partial string? Note { get; set; }

    /// <summary>
    /// 画布位置（graph space 坐标）。
    /// </summary>
    [ObservableProperty]
    public partial NodePoint Location { get; set; }

    /// <summary>
    /// 参数运行时值集合。
    /// </summary>
    public ParameterCollection<object?> Parameters { get; } = new();

    /// <summary>
    /// 节点定义（构造时注入，运行期不变）。
    /// </summary>
    public NodeDefinition Definition { get; }

    public NodeModel(NodeDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition);
        Definition = definition;
        DefinitionId = definition.Id;
        Name = definition.Name;

        // 用默认值填充参数表
        foreach (var p in definition.Parameters)
        {
            if (p.DefaultValue is not null)
            {
                Parameters.Set(p.Id, p.DefaultValue);
            }
        }
    }
}