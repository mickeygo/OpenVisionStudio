using VisionStudio.Core.Workflow.Abstractions;
using VisionStudio.Core.Workflow.Definitions;
using VisionStudio.Core.Workflow.Definitions.Nodes;
using VisionStudio.ToolKit.Definitions;

namespace VisionStudio.ToolKit.Modules.Acquisition;

/// <summary>
/// 加载本地图像文件。
/// </summary>
public sealed class LoadImageModule : ModuleBase<LoadImageModule>
{
    public const string Id = "acquisition.loadImage";

    protected override NodeDefinition BuildDefinition()
    {
        return new NodeDefinition(
            Id: Id,
            Name: "加载图像",
            DisplayName: "加载图像",
            Category: ModuleCategories.Acquisition,
            Icon: new NodeIcon("FolderOpen"),
            Inputs: [],
            Outputs:
            [
                new PortDefinition("image", "图像", PortDataTypes.Image, PortDirection.Output)
            ],
            Parameters:
            [
                new ParameterDefinition("path", "图像路径", ParameterType.File)
                {
                    DefaultValue = string.Empty,
                    Description = "支持 png / jpg / bmp 等 OpenCV 可读格式。"
                }
            ]);
    }

    public override ModuleResult Execute(ModuleContext context)
    {
        var path = context.GetParameter<string>("path", string.Empty);
        if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
        {
            return new ModuleResult(false, $"图像文件不存在：{path}");
        }

        var mat = OpenCvSharp.Cv2.ImRead(path, OpenCvSharp.ImreadModes.Color);
        if (mat.Empty())
        {
            return new ModuleResult(false, "图像读取失败。");
        }

        context.SetOutput("image", mat);
        return new ModuleResult(true);
    }
}