using VisionStudio.Core.Workflow.Abstractions;
using VisionStudio.Core.Workflow.Definitions;
using VisionStudio.Core.Workflow.Definitions.Nodes;
using VisionStudio.ToolKit.Definitions;

namespace VisionStudio.ToolKit.Modules.Logic;

/// <summary>
/// 条件分支：根据布尔值选择输出。
/// </summary>
public sealed class IfModule : ModuleBase<IfModule>
{
    public const string Id = "logic.if";

    protected override NodeDefinition BuildDefinition() => new(
        Id: Id,
        Name: "条件分支",
        DisplayName: "如果",
        Category: ModuleCategories.Logic,
        Icon: new NodeIcon("Branch"),
        Inputs:
        [
            new PortDefinition("condition", "条件", PortDataTypes.Boolean, PortDirection.Input)
        ],
        Outputs:
        [
            new PortDefinition("then", "成立", PortDataTypes.Flow, PortDirection.Output)
            {
                Description = "当条件为 true 时激活。"
            },
            new PortDefinition("else", "不成立", PortDataTypes.Flow, PortDirection.Output)
            {
                Description = "当条件为 false 时激活。"
            }
        ],
        Parameters:
        [
            new ParameterDefinition("invert", "取反", ParameterType.Boolean) { DefaultValue = false }
        ]);

    public override ModuleResult Execute(ModuleContext context)
    {
        var cond = context.GetInput("condition") as bool? ?? false;
        var invert = context.GetParameter<bool>("invert", false);
        var result = invert ? !cond : cond;
        context.SetOutput("then", result);
        context.SetOutput("else", !result);
        return new ModuleResult(true);
    }
}