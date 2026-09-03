using VisionStudio.Core.Workflow.Abstractions;
using VisionStudio.Core.Workflow.Definitions;
using VisionStudio.Core.Workflow.Definitions.Nodes;
using VisionStudio.ToolKit.Definitions;

namespace VisionStudio.ToolKit.Modules.Logic;

/// <summary>
/// 设置全局变量。把上游输出或常量写到流程级变量中。
/// </summary>
public sealed class SetVariableModule : ModuleBase<SetVariableModule>
{
    public const string Id = "logic.setVariable";

    protected override NodeDefinition BuildDefinition() => new(
        Id: Id,
        Name: "设置变量",
        DisplayName: "设置变量",
        Category: ModuleCategories.Logic,
        Icon: new NodeIcon("Variable"),
        Inputs:
        [
            new PortDefinition("value", "值", PortDataTypes.Object, PortDirection.Input)
            {
                IsOptional = true
            }
        ],
        Outputs:
        [
            new PortDefinition("done", "完成", PortDataTypes.Flow, PortDirection.Output)
        ],
        Parameters:
        [
            new ParameterDefinition("variableName", "变量名", ParameterType.String)
            {
                DefaultValue = "result",
                Description = "要写入的全局变量名。"
            },
            new ParameterDefinition("defaultValue", "默认值", ParameterType.String)
            {
                DefaultValue = string.Empty,
                Description = "输入端口未连接时使用。"
            }
        ]);

    public override ModuleResult Execute(ModuleContext context)
    {
        // 真正写入变量由 WorkflowRunner 完成；此处只声明输出。
        var value = context.GetInput("value") ?? context.GetParameter<string>("defaultValue", string.Empty);
        context.SetOutput("value", value);
        context.SetOutput("done", true);
        return new ModuleResult(true);
    }
}