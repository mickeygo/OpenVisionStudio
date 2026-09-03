using VisionStudio.Core.Workflow.Abstractions;
using VisionStudio.Core.Workflow.Definitions;
using VisionStudio.Core.Workflow.Definitions.Nodes;
using VisionStudio.ToolKit.Definitions;

namespace VisionStudio.ToolKit.Modules.Location;

/// <summary>
/// 圆查找（HoughCircles）。
/// </summary>
public sealed class FindCircleModule : ModuleBase<FindCircleModule>
{
    public const string Id = "location.findCircle";

    protected override NodeDefinition BuildDefinition() => new(
        Id: Id,
        Name: "查找圆",
        DisplayName: "查找圆",
        Category: ModuleCategories.Location,
        Icon: new NodeIcon("Circle"),
        Inputs:
        [
            new PortDefinition("image", "图像", PortDataTypes.Image, PortDirection.Input)
        ],
        Outputs:
        [
            new PortDefinition("count", "数量", PortDataTypes.Integer, PortDirection.Output),
            new PortDefinition("result", "结果", PortDataTypes.Object, PortDirection.Output)
            {
                Description = "返回 OpenCvSharp.CircleSegment[]。"
            }
        ],
        Parameters:
        [
            new ParameterDefinition("minRadius", "最小半径", ParameterType.Integer) { DefaultValue = 10 },
            new ParameterDefinition("maxRadius", "最大半径", ParameterType.Integer) { DefaultValue = 200 },
            new ParameterDefinition("threshold", "累加器阈值", ParameterType.Double) { DefaultValue = 100.0 }
        ]);

    public override ModuleResult Execute(ModuleContext context)
    {
        var src = context.GetInput("image") as OpenCvSharp.Mat;
        if (src is null || src.Empty())
        {
            return new ModuleResult(false, "输入图像为空。");
        }

        var minR = context.GetParameter<int>("minRadius", 10);
        var maxR = context.GetParameter<int>("maxRadius", 200);
        var acc = context.GetParameter<double>("threshold", 100.0);

        OpenCvSharp.Mat gray = src.Channels() == 1 ? src.Clone() : new();
        if (src.Channels() != 1)
        {
            OpenCvSharp.Cv2.CvtColor(src, gray, OpenCvSharp.ColorConversionCodes.BGR2GRAY);
        }
        OpenCvSharp.Cv2.GaussianBlur(gray, gray, new OpenCvSharp.Size(5, 5), 1.5);

        var circles = OpenCvSharp.Cv2.HoughCircles(gray, OpenCvSharp.HoughModes.Gradient,
            dp: 1, minDist: minR * 2,
            param1: 100, param2: acc,
            minRadius: minR, maxRadius: maxR);

        context.SetOutput("count", circles.Length);
        context.SetOutput("result", circles);
        return new ModuleResult(true);
    }
}