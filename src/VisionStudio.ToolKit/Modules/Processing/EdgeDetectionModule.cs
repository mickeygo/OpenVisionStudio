using VisionStudio.Core.Workflow.Abstractions;
using VisionStudio.Core.Workflow.Definitions;
using VisionStudio.Core.Workflow.Definitions.Nodes;
using VisionStudio.ToolKit.Definitions;

namespace VisionStudio.ToolKit.Modules.Processing;

/// <summary>
/// Canny 边缘检测。
/// </summary>
public sealed class EdgeDetectionModule : ModuleBase<EdgeDetectionModule>
{
    public const string Id = "processing.edge";

    protected override NodeDefinition BuildDefinition() => new(
        Id: Id,
        Name: "边缘检测",
        DisplayName: "Canny 边缘",
        Category: ModuleCategories.Processing,
        Icon: new NodeIcon("Edge"),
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
            new ParameterDefinition("threshold1", "低阈值", ParameterType.Double) { DefaultValue = 50.0 },
            new ParameterDefinition("threshold2", "高阈值", ParameterType.Double) { DefaultValue = 150.0 }
        ]);

    public override ModuleResult Execute(ModuleContext context)
    {
        var src = context.GetInput("image") as OpenCvSharp.Mat;
        if (src is null || src.Empty())
        {
            return new ModuleResult(false, "输入图像为空。");
        }

        var t1 = context.GetParameter<double>("threshold1", 50.0);
        var t2 = context.GetParameter<double>("threshold2", 150.0);
        var dst = new OpenCvSharp.Mat();
        OpenCvSharp.Cv2.Canny(src, dst, t1, t2);
        context.SetOutput("image", dst);
        return new ModuleResult(true);
    }
}