using Avalonia;
using CommunityToolkit.Mvvm.ComponentModel;
using VisionStudio.Core.Workflow.Definitions;

namespace VisionStudio.UI.ViewModels.Workflow;

/// <summary>
/// 端口 ViewModel：Nodify 节点上的输入/输出锚点。
/// <para>
/// <see cref="Anchor"/> 由 Nodify 通过 NodeInput/NodeOutput 控件的双向绑定写回，
/// 表示该端口在 graph space 中的位置。连线 <see cref="ConnectionViewModel"/>
/// 绑定 Source.Anchor / Target.Anchor 来获取端点坐标。
/// </para>
/// </summary>
public sealed partial class PortViewModel : ViewModelBase
{
    public string Id { get; }

    [ObservableProperty]
    public partial string Name { get; set; }

    [ObservableProperty]
    public partial string DataTypeId { get; set; }

    [ObservableProperty]
    public partial bool IsInput { get; set; }

    /// <summary>
    /// 端口在 graph space 中的位置，由 Nodify Connector 控件自动维护。
    /// </summary>
    [ObservableProperty]
    public partial Point Anchor { get; set; }

    public PortViewModel(PortDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition);
        Id = definition.Id;
        Name = definition.Name;
        DataTypeId = definition.DataType.Id;
        IsInput = definition.Direction == PortDirection.Input;
    }
}