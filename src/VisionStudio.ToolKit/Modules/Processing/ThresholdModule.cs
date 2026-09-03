using VisionStudio.Core.Workflow.Abstractions;
using VisionStudio.Core.Workflow.Definitions;
using VisionStudio.Core.Workflow.Definitions.Nodes;
using VisionStudio.ToolKit.Definitions;

namespace VisionStudio.ToolKit.Modules.Processing;

/// <summary>
/// 阈值二值化。
/// </summary>
public sealed class ThresholdModule : ModuleBase<ThresholdModule>
{
    public const string Id = "processing.threshold";

    protected override NodeDefinition BuildDefinition() => new(
        Id: Id,
        Name: "阈值二值化",
        DisplayName: "阈值二值化",
        Category: ModuleCategories.Processing,
        Icon: new NodeIcon("Threshold"),
        Inputs:
        [
            new PortDefinition("image", "图像", PortDataTypes.Image, PortDirection.Input)
        ],
        Outputs:
        [
            new PortDefinition("image", "图像", PortDataTypes.Image, PortDirection.Output)
        ],
        Parameters:
        [
            new ParameterDefinition("threshold", "阈值", ParameterType.Integer)
            {
                DefaultValue = 128
            },
            new ParameterDefinition("maxValue", "最大值", ParameterType.Integer)
            {
                DefaultValue = 255
            },
            new ParameterDefinition("type", "类型", ParameterType.Enum)
            {
                DefaultValue = "Binary",
                EnumValues = ["Binary", "BinaryInv", "Otsu"]
            }
        ]);

    public override ModuleResult Execute(ModuleContext context)
    {
        var src = context.GetInput("image") as OpenCvSharp.Mat;
        if (src is null || src.Empty())
        {
            return new ModuleResult(false, "输入图像为空。");
        }

        var th = context.GetParameter<int>("threshold", 128);
        var max = context.GetParameter<int>("maxValue", 255);
        var typeName = context.GetParameter<string>("type", "Binary");

        var type = typeName switch
        {
            "BinaryInv" => OpenCvSharp.ThresholdTypes.Binary | OpenCvSharp.ThresholdTypes.Otsu,
            "Otsu" => OpenCvSharp.ThresholdTypes.Binary | OpenCvSharp.ThresholdTypes.Otsu,
            _ => OpenCvSharp.ThresholdTypes.Binary
        };

        var dst = new OpenCvSharp.Mat();
        OpenCvSharp.Cv2.Threshold(src, dst, th, max, type);
        context.SetOutput("image", dst);
        return new ModuleResult(true);
    }
}