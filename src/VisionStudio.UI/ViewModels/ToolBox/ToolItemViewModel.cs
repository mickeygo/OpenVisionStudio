using CommunityToolkit.Mvvm.ComponentModel;
using VisionStudio.Core.Workflow.Abstractions;

namespace VisionStudio.UI.ViewModels.ToolBox;

/// <summary>
/// 工具箱中的一项可拖拽节点。
/// </summary>
public sealed partial class ToolItemViewModel : ViewModelBase
{
    [ObservableProperty]
    public partial string Name { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Description { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string IconKey { get; set; } = string.Empty;

    /// <summary>
    /// 模块定义 Id。可作为 drag payload。
    /// </summary>
    public string DefinitionId { get; }

    public ToolItemViewModel(IModule module)
    {
        ArgumentNullException.ThrowIfNull(module);
        DefinitionId = module.Definition.Id;
        Name = module.Definition.DisplayName;
        Description = module.Definition.Description ?? string.Empty;
        IconKey = module.Definition.Icon.ResourceKey;
    }
}