using VisionStudio.Core.Workflow.Abstractions;
using VisionStudio.Core.Workflow.Definitions;
using VisionStudio.Core.Workflow.Definitions.Nodes;
using VisionStudio.ToolKit.Definitions;

namespace VisionStudio.ToolKit.Modules.Acquisition;

/// <summary>
/// 图像源：从内置测试图或相机生成一张初始图像。
/// 真实生产环境会接入 <c>VisionStudio.Camera</c>。此处用 OpenCV 内置图像作为演示。
/// </summary>
public sealed class ImageSourceModule : ModuleBase<ImageSourceModule>
{
    public const string Id = "acquisition.imageSource";

    protected override NodeDefinition BuildDefinition()
    {
        return new NodeDefinition(
            Id: Id,
            Name: "图像源",
            DisplayName: "图像源",
            Category: ModuleCategories.Acquisition,
            Icon: new NodeIcon("Camera"),
            Inputs: [],
            Outputs:
            [
                new PortDefinition("image", "图像", PortDataTypes.Image, PortDirection.Output)
                {
                    Description = "生成的初始图像。"
                }
            ],
            Parameters:
            [
                new ParameterDefinition("source", "来源", ParameterType.Enum)
                {
                    DefaultValue = "BuiltIn",
                    EnumValues = ["BuiltIn", "Camera"],
                    Description = "BuiltIn=内置图；Camera=相机（未实现）。"
                },
                new ParameterDefinition("width", "宽度", ParameterType.Integer)
                {
                    DefaultValue = 640
                },
                new ParameterDefinition("height", "高度", ParameterType.Integer)
                {
                    DefaultValue = 480
                }
            ]);
    }

    public override ModuleResult Execute(ModuleContext context)
    {
        var source = context.GetParameter<string>("source", "BuiltIn");
        var w = context.GetParameter<int>("width", 640);
        var h = context.GetParameter<int>("height", 480);

        object image = source switch
        {
            "BuiltIn" => CreateBuiltInImage(w, h),
            _ => CreateBuiltInImage(w, h)
        };

        context.SetOutput("image", image);
        return new ModuleResult(true);
    }

    private static object CreateBuiltInImage(int w, int h)
    {
        // 用 OpenCvSharp 创建一张带几何图案的测试图。
        var mat = new OpenCvSharp.Mat(h, w, OpenCvSharp.MatType.CV_8UC3, OpenCvSharp.Scalar.Black);
        OpenCvSharp.Cv2.Rectangle(mat, new OpenCvSharp.Rect(50, 50, w - 100, h - 100), OpenCvSharp.Scalar.Azure, 4);
        OpenCvSharp.Cv2.PutText(mat, "OpenVisionStudio", new OpenCvSharp.Point(80, h / 2),
            OpenCvSharp.HersheyFonts.HersheySimplex, 1.0, OpenCvSharp.Scalar.White, 2);
        return mat;
    }
}