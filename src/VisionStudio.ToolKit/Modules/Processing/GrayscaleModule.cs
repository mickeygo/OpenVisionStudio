using VisionStudio.Core.Workflow.Abstractions;
using VisionStudio.Core.Workflow.Definitions;
using VisionStudio.Core.Workflow.Definitions.Nodes;
using VisionStudio.ToolKit.Definitions;

namespace VisionStudio.ToolKit.Modules.Processing;

/// <summary>
/// 灰度化：BGR → Gray。
/// </summary>
public sealed class GrayscaleModule : ModuleBase<GrayscaleModule>
{
    public const string Id = "processing.grayscale";

    protected override NodeDefinition BuildDefinition() => new(
        Id: Id,
        Name: "灰度化",
        DisplayName: "灰度化",
        Category: ModuleCategories.Processing,
        Icon: new NodeIcon("Color"),
        Inputs:
        [
            new PortDefinition("image", "图像", PortDataTypes.Image, PortDirection.Input)
        ],
        Outputs:
        [
            new PortDefinition("image", "图像", PortDataTypes.Image, PortDirection.Output)
        ],
        Parameters: []);

    public override ModuleResult Execute(ModuleContext context)
    {
        var src = context.GetInput("image") as OpenCvSharp.Mat;
        if (src is null || src.Empty())
        {
            return new ModuleResult(false, "输入图像为空。");
        }

        var dst = new OpenCvSharp.Mat();
        OpenCvSharp.Cv2.CvtColor(src, dst, OpenCvSharp.ColorConversionCodes.BGR2GRAY);
        context.SetOutput("image", dst);
        return new ModuleResult(true);
    }
}