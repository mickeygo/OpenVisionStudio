using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.Logging;
using VisionStudio.Core.Workflow.Definitions.Nodes;
using VisionStudio.ToolKit;

namespace VisionStudio.UI.ViewModels.ToolBox;

/// <summary>
/// 工具箱 ViewModel。初始化阶段从 <see cref="ModuleRegistry"/> 收集并构建分类列表。
/// 支持根据 <see cref="SearchText"/> 过滤显示的工具项。
/// </summary>
public sealed partial class ToolBoxViewModel : ViewModelBase
{
    private readonly ILogger<ToolBoxViewModel> _logger;

    public ObservableCollection<ToolCategoryViewModel> Categories { get; } = new();

    /// <summary>
    /// 搜索关键词。变化时自动重新过滤。
    /// </summary>
    [ObservableProperty]
    public partial string SearchText { get; set; } = string.Empty;

    /// <summary>
    /// 搜索框为空时，是否显示所有项。
    /// </summary>
    [ObservableProperty]
    public partial bool HasResults { get; set; } = true;

    /// <summary>
    /// 用户在工具箱中双击或拖放某个工具时触发，
    /// 携带该项对应的模块定义 Id。订阅方（通常是 MainViewViewModel）负责把节点放到画布。
    /// </summary>
    public event EventHandler<string>? ToolActivated;

    public ToolBoxViewModel(ILogger<ToolBoxViewModel> logger)
    {
        _logger = logger;
        Reload();
    }

    /// <summary>
    /// 搜索文本变更回调（由源生成器生成入口）。
    /// </summary>
    partial void OnSearchTextChanged(string value)
    {
        Reload();
    }

    /// <summary>
    /// 重新加载并过滤工具箱。
    /// </summary>
    public void Reload()
    {
        Categories.Clear();

        var modules = ModuleRegistry.Modules;
        _logger.LogInformation("ToolBox 加载：ModuleRegistry.Modules.Count = {Count}", modules.Count);

        var keyword = SearchText?.Trim() ?? string.Empty;

        var grouped = modules
            .GroupBy(m => m.Definition.Category)
            .OrderBy(g => g.Key.Name, StringComparer.CurrentCulture);

        int totalShown = 0;
        foreach (var group in grouped)
        {
            // 在类别内按关键字过滤
            var filtered = string.IsNullOrEmpty(keyword)
                ? group.ToList()
                : group.Where(m => MatchesKeyword(m.Definition, keyword)).ToList();

            // 搜索时跳过空类别；无搜索时也显示空类别（保留结构）
            if (filtered.Count == 0 && !string.IsNullOrEmpty(keyword))
            {
                continue;
            }

            var category = new ToolCategoryViewModel(group.Key.Name);
            foreach (var module in filtered)
            {
                category.Items.Add(new ToolItemViewModel(module));
                totalShown++;
            }
            Categories.Add(category);
        }

        HasResults = totalShown > 0 || string.IsNullOrEmpty(keyword);
        _logger.LogInformation(
            "ToolBox 加载完成：Categories.Count={Count}, 显示项={Total}, 关键字='{Keyword}'",
            Categories.Count, totalShown, keyword);
    }

    /// <summary>
    /// 触发工具被激活事件（双击 / 拖放完成）。
    /// </summary>
    public void RaiseToolActivated(string definitionId)
    {
        _logger.LogInformation("工具已激活: {Id}", definitionId);
        ToolActivated?.Invoke(this, definitionId);
    }

    /// <summary>
    /// 判断模块定义是否匹配关键字（不区分大小写，匹配名称/描述/Id）。
    /// </summary>
    private static bool MatchesKeyword(NodeDefinition def, string keyword)
    {
        return def.DisplayName.Contains(keyword, StringComparison.OrdinalIgnoreCase)
            || def.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase)
            || def.Id.Contains(keyword, StringComparison.OrdinalIgnoreCase)
            || (def.Description?.Contains(keyword, StringComparison.OrdinalIgnoreCase) ?? false);
    }
}