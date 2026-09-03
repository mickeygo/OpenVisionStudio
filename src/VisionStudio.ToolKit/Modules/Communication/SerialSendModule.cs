using System.IO.Ports;
using VisionStudio.Core.Workflow.Abstractions;
using VisionStudio.Core.Workflow.Definitions;
using VisionStudio.Core.Workflow.Definitions.Nodes;
using VisionStudio.ToolKit.Definitions;

namespace VisionStudio.ToolKit.Modules.Communication;

/// <summary>
/// 串口发送字符串。
/// </summary>
public sealed class SerialSendModule : ModuleBase<SerialSendModule>
{
    public const string Id = "communication.serialSend";

    protected override NodeDefinition BuildDefinition() => new(
        Id: Id,
        Name: "串口发送",
        DisplayName: "串口发送",
        Category: ModuleCategories.Communication,
        Icon: new NodeIcon("Serial"),
        Inputs:
        [
            new PortDefinition("message", "消息", PortDataTypes.String, PortDirection.Input)
            {
                IsOptional = true,
                Description = "可省略，省略时使用参数中的文本。"
            }
        ],
        Outputs:
        [
            new PortDefinition("success", "成功", PortDataTypes.Boolean, PortDirection.Output)
        ],
        Parameters:
        [
            new ParameterDefinition("port", "串口", ParameterType.String)
            {
                DefaultValue = "COM1",
                Description = "例如 COM3 或 /dev/ttyUSB0。"
            },
            new ParameterDefinition("baudRate", "波特率", ParameterType.Integer) { DefaultValue = 9600 },
            new ParameterDefinition("text", "文本", ParameterType.String)
            {
                DefaultValue = "OK",
                Description = "输入端口未连接时使用此文本。"
            },
            new ParameterDefinition("newLine", "换行", ParameterType.Boolean) { DefaultValue = true }
        ]);

    public override ModuleResult Execute(ModuleContext context)
    {
        var portName = context.GetParameter<string>("port", "COM1");
        var baud = context.GetParameter<int>("baudRate", 9600);
        var text = context.GetInput("message") as string
                   ?? context.GetParameter<string>("text", "OK");
        var newLine = context.GetParameter<bool>("newLine", true);

        try
        {
            using var port = new SerialPort(portName, baud);
            port.Open();
            port.Write(newLine ? text + Environment.NewLine : text);
            context.SetOutput("success", true);
            return new ModuleResult(true);
        }
        catch (Exception ex)
        {
            context.SetOutput("success", false);
            return new ModuleResult(false, $"串口发送失败：{ex.Message}");
        }
    }
}