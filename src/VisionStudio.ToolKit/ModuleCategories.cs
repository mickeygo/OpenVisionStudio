using VisionStudio.Core.Workflow.Definitions;

namespace VisionStudio.ToolKit;

/// <summary>
/// 工具类别常量（对应 VisionMaster 中的 7 大类）。
/// </summary>
public static class ModuleCategories
{
    public const string AcquisitionId = "cat.acquisition";
    public const string AcquisitionName = "采集";

    public const string ProcessingId = "cat.processing";
    public const string ProcessingName = "图像处理";

    public const string LocationId = "cat.location";
    public const string LocationName = "位置";

    public const string IdentificationId = "cat.identification";
    public const string IdentificationName = "识别";

    public const string MeasurementId = "cat.measurement";
    public const string MeasurementName = "测量";

    public const string CommunicationId = "cat.communication";
    public const string CommunicationName = "通信";

    public const string LogicId = "cat.logic";
    public const string LogicName = "逻辑";

    public static readonly CategoryDefinition Acquisition =
        new(AcquisitionId, AcquisitionName, "图像采集与输入。");

    public static readonly CategoryDefinition Processing =
        new(ProcessingId, ProcessingName, "图像预处理与增强。");

    public static readonly CategoryDefinition Location =
        new(LocationId, LocationName, "位置查找与定位。");

    public static readonly CategoryDefinition Identification =
        new(IdentificationId, IdentificationName, "条码、二维码、OCR 等识别。");

    public static readonly CategoryDefinition Measurement =
        new(MeasurementId, MeasurementName, "几何与距离测量。");

    public static readonly CategoryDefinition Communication =
        new(CommunicationId, CommunicationName, "串口、PLC、IO 通信。");

    public static readonly CategoryDefinition Logic =
        new(LogicId, LogicName, "流程控制：分支、循环、变量。");
}