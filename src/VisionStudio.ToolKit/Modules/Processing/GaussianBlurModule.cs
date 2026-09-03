using VisionStudio.Core.Workflow.Abstractions;
using VisionStudio.Core.Workflow.Definitions;
using VisionStudio.Core.Workflow.Definitions.Nodes;
using VisionStudio.ToolKit.Definitions;

namespace VisionStudio.ToolKit.Modules.Processing;

/// <summary>
/// 高斯滤波。
/// </summary>
public sealed class GaussianBlurModule : ModuleBase<GaussianBlurModule>
{
    public const string Id = "processing.gaussianBlur";

    protected override NodeDefinition BuildDefinition() => new(
        Id: Id,
        Name: "高斯滤波",
        DisplayName: "高斯滤波",
        Category: ModuleCategories.Processing,
        Icon: new NodeIcon("Blur"),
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
            new ParameterDefinition("kernel", "核大小", ParameterType.Integer)
            {
                DefaultValue = 5,
                Description = "奇数，1=使用 5。"
            },
            new ParameterDefinition("sigma", "标准差", ParameterType.Double)
            {
                DefaultValue = 1.0
            }
        ]);

    public override ModuleResult Execute(ModuleContext context)
    {
        var src = context.GetInput("image") as OpenCvSharp.Mat;
        if (src is null || src.Empty())
        {
            return new ModuleResult(false, "输入图像为空。");
        }

        var k = Math.Max(1, context.GetParameter<int>("kernel", 5) | 1); // 保证奇数
        var sigma = context.GetParameter<double>("sigma", 1.0);
        var dst = new OpenCvSharp.Mat();
        OpenCvSharp.Cv2.GaussianBlur(src, dst, new OpenCvSharp.Size(k, k), sigma);
        context.SetOutput("image", dst);
        return new ModuleResult(true);
    }
}