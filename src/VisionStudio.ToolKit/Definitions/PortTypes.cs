using VisionStudio.Core.Workflow.Types;

namespace VisionStudio.ToolKit.Definitions;

/// <summary>
/// 工具包内置数据类型。
/// </summary>
public static class PortDataTypes
{
    /// <summary>图像类型（OpenCV Mat）。</summary>
    public static readonly DataType Image = new("image", "图像", typeof(object));

    /// <summary>控制流（流程触发）。</summary>
    public static readonly DataType Flow = new("flow", "控制流", typeof(bool));

    /// <summary>字符串。</summary>
    public static readonly DataType String = new("string", "字符串", typeof(string));

    /// <summary>整数。</summary>
    public static readonly DataType Integer = new("int", "整数", typeof(int));

    /// <summary>浮点。</summary>
    public static readonly DataType Number = new("number", "数值", typeof(double));

    /// <summary>布尔。</summary>
    public static readonly DataType Boolean = new("bool", "布尔", typeof(bool));

    /// <summary>通用对象。</summary>
    public static readonly DataType Object = new("object", "对象", typeof(object));

    /// <summary>点。</summary>
    public static readonly DataType Point = new("point", "点", typeof(object));

    /// <summary>矩形。</summary>
    public static readonly DataType Rectangle = new("rect", "矩形", typeof(object));
}