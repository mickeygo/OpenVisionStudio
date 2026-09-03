using VisionStudio.Core.Workflow.Abstractions;
using VisionStudio.Core.Workflow.Definitions;
using VisionStudio.Core.Workflow.Definitions.Nodes;
using VisionStudio.ToolKit.Definitions;

namespace VisionStudio.ToolKit.Modules.Measurement;

/// <summary>
/// 两点距离测量。
/// </summary>
public sealed class DistanceModule : ModuleBase<DistanceModule>
{
    public const string Id = "measurement.distance";

    protected override NodeDefinition BuildDefinition() => new(
        Id: Id,
        Name: "两点距离",
        DisplayName: "两点距离",
        Category: ModuleCategories.Measurement,
        Icon: new NodeIcon("Ruler"),
        Inputs:
        [
            new PortDefinition("image", "图像", PortDataTypes.Image, PortDirection.Input)
        ],
        Outputs:
        [
            new PortDefinition("distance", "距离(px)", PortDataTypes.Number, PortDirection.Output)
        ],
        Parameters:
        [
            new ParameterDefinition("x1", "起点 X", ParameterType.Integer) { DefaultValue = 0 },
            new ParameterDefinition("y1", "起点 Y", ParameterType.Integer) { DefaultValue = 0 },
            new ParameterDefinition("x2", "终点 X", ParameterType.Integer) { DefaultValue = 100 },
            new ParameterDefinition("y2", "终点 Y", ParameterType.Integer) { DefaultValue = 100 },
            new ParameterDefinition("scale", "像素当量 mm/px", ParameterType.Double) { DefaultValue = 0.1 }
        ]);

    public override ModuleResult Execute(ModuleContext context)
    {
        var x1 = context.GetParameter<int>("x1", 0);
        var y1 = context.GetParameter<int>("y1", 0);
        var x2 = context.GetParameter<int>("x2", 100);
        var y2 = context.GetParameter<int>("y2", 100);
        var scale = context.GetParameter<double>("scale", 0.1);

        var dx = x2 - x1;
        var dy = y2 - y1;
        var pixel = Math.Sqrt(dx * dx + dy * dy);
        var physicalMm = pixel * scale;

        context.SetOutput("distance", physicalMm);

        // 可视化：直接在原图上画线
        if (context.GetInput("image") is OpenCvSharp.Mat mat && !mat.Empty())
        {
            OpenCvSharp.Cv2.Line(mat, new OpenCvSharp.Point(x1, y1), new OpenCvSharp.Point(x2, y2),
                OpenCvSharp.Scalar.LimeGreen, 2);
            OpenCvSharp.Cv2.PutText(mat, $"{physicalMm:F2} mm",
                new OpenCvSharp.Point((x1 + x2) / 2, (y1 + y2) / 2),
                OpenCvSharp.HersheyFonts.HersheySimplex, 0.6, OpenCvSharp.Scalar.Yellow, 2);
        }

        return new ModuleResult(true);
    }
}