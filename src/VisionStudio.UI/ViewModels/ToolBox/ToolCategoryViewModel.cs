using CommunityToolkit.Mvvm.ComponentModel;

namespace VisionStudio.UI.ViewModels.ToolBox;

/// <summary>
/// 工具箱中的类别分组。
/// </summary>
public sealed partial class ToolCategoryViewModel : ViewModelBase
{
    [ObservableProperty]
    public partial string Name { get; set; } = string.Empty;

    public ObservableCollection<ToolItemViewModel> Items { get; } = new();

    public ToolCategoryViewModel(string name)
    {
        Name = name;
    }
}