using VisionStudio.Core.Workflow.Abstractions;
using VisionStudio.Core.Workflow.Definitions;
using VisionStudio.Core.Workflow.Definitions.Nodes;
using VisionStudio.ToolKit.Definitions;

namespace VisionStudio.ToolKit.Modules.Location;

/// <summary>
/// 直线查找（HoughLinesP）。
/// </summary>
public sealed class FindLineModule : ModuleBase<FindLineModule>
{
    public const string Id = "location.findLine";

    protected override NodeDefinition BuildDefinition() => new(
        Id: Id,
        Name: "查找直线",
        DisplayName: "查找直线",
        Category: ModuleCategories.Location,
        Icon: new NodeIcon("Line"),
        Inputs:
        [
            new PortDefinition("image", "图像", PortDataTypes.Image, PortDirection.Input)
        ],
        Outputs:
        [
            new PortDefinition("count", "数量", PortDataTypes.Integer, PortDirection.Output),
            new PortDefinition("result", "结果", PortDataTypes.Object, PortDirection.Output)
            {
                Description = "返回 OpenCvSharp.LineSegmentPoint[]。"
            }
        ],
        Parameters:
        [
            new ParameterDefinition("threshold", "累加阈值", ParameterType.Integer) { DefaultValue = 80 },
            new ParameterDefinition("minLength", "最小长度", ParameterType.Double) { DefaultValue = 30.0 },
            new ParameterDefinition("maxGap", "最大间距", ParameterType.Double) { DefaultValue = 10.0 }
        ]);

    public override ModuleResult Execute(ModuleContext context)
    {
        var src = context.GetInput("image") as OpenCvSharp.Mat;
        if (src is null || src.Empty())
        {
            return new ModuleResult(false, "输入图像为空。");
        }

        var threshold = context.GetParameter<int>("threshold", 80);
        var minLen = context.GetParameter<double>("minLength", 30.0);
        var maxGap = context.GetParameter<double>("maxGap", 10.0);

        // 若输入为彩色，先转灰度
        OpenCvSharp.Mat gray = src.Channels() == 1 ? src.Clone() : new();
        if (src.Channels() != 1)
        {
            OpenCvSharp.Cv2.CvtColor(src, gray, OpenCvSharp.ColorConversionCodes.BGR2GRAY);
        }

        var lines = OpenCvSharp.Cv2.HoughLinesP(gray, 1, Math.PI / 180, threshold, minLen, maxGap);
        context.SetOutput("count", lines.Length);
        context.SetOutput("result", lines);
        return new ModuleResult(true);
    }
}