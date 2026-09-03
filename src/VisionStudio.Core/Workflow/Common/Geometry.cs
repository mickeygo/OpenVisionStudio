namespace VisionStudio.Core.Workflow.Common;

/// <summary>
/// 画布二维坐标点。Core 层抽象，不依赖 UI 框架。
/// UI 层 NodeViewModel 上额外暴露 Avalonia.Point 类型的 Location 供 Nodify 绑定。
/// </summary>
public readonly record struct NodePoint(double X, double Y);