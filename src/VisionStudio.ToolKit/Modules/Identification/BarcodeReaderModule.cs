using VisionStudio.Core.Workflow.Abstractions;
using VisionStudio.Core.Workflow.Definitions;
using VisionStudio.Core.Workflow.Definitions.Nodes;
using VisionStudio.ToolKit.Definitions;
using ZXing;

namespace VisionStudio.ToolKit.Modules.Identification;

/// <summary>
/// 条码/二维码识别（ZXing + OpenCvSharp）。
/// </summary>
public sealed class BarcodeReaderModule : ModuleBase<BarcodeReaderModule>
{
    public const string Id = "identification.barcode";

    protected override NodeDefinition BuildDefinition() => new(
        Id: Id,
        Name: "条码识别",
        DisplayName: "条码识别",
        Category: ModuleCategories.Identification,
        Icon: new NodeIcon("Barcode"),
        Inputs:
        [
            new PortDefinition("image", "图像", PortDataTypes.Image, PortDirection.Input)
        ],
        Outputs:
        [
            new PortDefinition("text", "文本", PortDataTypes.String, PortDirection.Output),
            new PortDefinition("count", "数量", PortDataTypes.Integer, PortDirection.Output)
        ],
        Parameters:
        [
            new ParameterDefinition("format", "格式", ParameterType.Enum)
            {
                DefaultValue = "ALL",
                EnumValues = ["QR_CODE", "CODE_128", "EAN_13", "ALL"],
                Description = "二维码 / 一维码格式。"
            }
        ]);

    public override ModuleResult Execute(ModuleContext context)
    {
        var src = context.GetInput("image") as OpenCvSharp.Mat;
        if (src is null || src.Empty())
        {
            return new ModuleResult(false, "输入图像为空。");
        }

        var format = context.GetParameter<string>("format", "ALL");

        // ZXing 默认期望 8-bit RGB；先确保是 BGRA/BGR 8-bit
        OpenCvSharp.Mat bgr = src.Type() == OpenCvSharp.MatType.CV_8UC3 ? src : new();
        if (src.Type() != OpenCvSharp.MatType.CV_8UC3)
        {
            OpenCvSharp.Cv2.CvtColor(src, bgr, OpenCvSharp.ColorConversionCodes.BGR2RGB);
            // 注意：上面只是举例说明，实际上应保留 BGR 顺序
            bgr = src.Clone();
        }

        int width = bgr.Cols;
        int height = bgr.Rows;
        var pixels = new byte[width * height * 3];
        System.Runtime.InteropServices.Marshal.Copy(bgr.Data, pixels, 0, pixels.Length);

        // ZXing 的 RGBLuminanceSource 接受 RGB 三通道字节数组
        var luminanceSource = new ZXing.RGBLuminanceSource(pixels, width, height, ZXing.RGBLuminanceSource.BitmapFormat.RGB24);

        var reader = new ZXing.BarcodeReaderGeneric
        {
            Options = new ZXing.Common.DecodingOptions
            {
                PossibleFormats = ParseFormats(format),
                TryInverted = true
            }
        };

        Result? result = reader.Decode(luminanceSource);
        if (result is null)
        {
            context.SetOutput("count", 0);
            context.SetOutput("text", string.Empty);
            return new ModuleResult(true);
        }

        context.SetOutput("count", 1);
        context.SetOutput("text", result.Text);
        return new ModuleResult(true);
    }

    private static BarcodeFormat[] ParseFormats(string format) => format switch
    {
        "QR_CODE" => [BarcodeFormat.QR_CODE],
        "CODE_128" => [BarcodeFormat.CODE_128],
        "EAN_13" => [BarcodeFormat.EAN_13],
        _ => [BarcodeFormat.QR_CODE, BarcodeFormat.CODE_128, BarcodeFormat.EAN_13, BarcodeFormat.CODE_39]
    };
}