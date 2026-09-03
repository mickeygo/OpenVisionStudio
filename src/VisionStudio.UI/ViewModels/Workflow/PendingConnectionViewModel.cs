using Avalonia;
using CommunityToolkit.Mvvm.ComponentModel;
using VisionStudio.UI.ViewModels.Workflow;

namespace VisionStudio.UI.ViewModels.Workflow;

/// <summary>
/// 拖拽连线中的中间态 VM。Nodify 通过 OneWayToSource 绑定把 Source/Target/TargetAnchor 写回这里，
/// 我们据此在 CompletedCommand 中拿到完整的 Source/Target 端口对。
/// </summary>
public sealed partial class PendingConnectionViewModel : ObservableObject
{
    [ObservableProperty]
    public partial PortViewModel? Source { get; set; }

    [ObservableProperty]
    public partial PortViewModel? Target { get; set; }

    [ObservableProperty]
    public partial Point TargetAnchor { get; set; }

    [ObservableProperty]
    public partial Point SourceAnchor { get; set; }

    [ObservableProperty]
    public partial bool IsVisible { get; set; }
}