using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using PropertyModels.ComponentModel;
using PropertyModels.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace VisionStudio.UI.ViewModels;

public partial class MainViewViewModel : ViewModelBase
{
    [ObservableProperty]
    public partial string? Greeting { get; set; }

    public SimpleObject Target { get; } = new();

    public MainViewViewModel()
    {
        Target.PropertyChanged += Target_PropertyChanged;
    }

    private void Target_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        Greeting = $"{e.PropertyName} Changed.";
    }
}

public abstract class PropertyReactiveObject : ReactiveObject;

public sealed class SimpleObject : PropertyReactiveObject
{
    [Category("本质")]
    [DisplayName("名称")]
    public string? Name { get; set; }

    [Category("本质")]
    [DisplayName("描述")]
    [Description("描述的描述")]
    public string? Description { get; set; }

    [Category("本质")]
    [DisplayName("值")]
    [Trackable(1, 100)]
    [Range(1, 100)]
    public int Value { get; set; } = 100;

    [DisplayName("颜色可见")]
    [ConditionTarget]
    public bool IsColorVisible { get; set; } = true;

    [DisplayName("颜色")]
    [PropertyVisibilityCondition(nameof(IsColorVisible), true)]
    public Color Color { get; set; } = Colors.AliceBlue;
}