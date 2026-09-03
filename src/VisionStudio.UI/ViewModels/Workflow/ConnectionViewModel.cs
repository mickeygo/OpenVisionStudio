using Avalonia;
using CommunityToolkit.Mvvm.ComponentModel;
using VisionStudio.Core.Workflow.Models;

namespace VisionStudio.UI.ViewModels.Workflow;

/// <summary>
/// 连线 ViewModel：Nodify 中两个端口之间的 Connection。
/// <para>
/// <see cref="Source"/> / <see cref="Target"/> 必须为 <see cref="PortViewModel"/>，
/// 因为 XAML 中通过 <c>Source="{Binding Source.Anchor}"</c> 读取端口位置。
/// </para>
/// </summary>
public sealed partial class ConnectionViewModel : ViewModelBase
{
    public ConnectionModel Model { get; }

    public PortViewModel Source { get; }

    public PortViewModel Target { get; }

    public ConnectionViewModel(ConnectionModel model, PortViewModel source, PortViewModel target)
    {
        Model = model;
        Source = source;
        Target = target;
    }
}