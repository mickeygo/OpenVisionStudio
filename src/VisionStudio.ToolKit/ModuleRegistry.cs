using System.Diagnostics;
using VisionStudio.Core.Workflow.Abstractions;
using VisionStudio.Core.Workflow.Definitions;

namespace VisionStudio.ToolKit;

/// <summary>
/// 全局模块注册表。ToolKit 启动时调用 <see cref="Register(IModule)"/> 把所有模块加入字典。
/// </summary>
public static class ModuleRegistry
{
    private static readonly Dictionary<string, IModule> _modules = new(StringComparer.OrdinalIgnoreCase);
    private static readonly Dictionary<string, CategoryDefinition> _categories = new(StringComparer.OrdinalIgnoreCase);
    private static readonly object _gate = new();

    /// <summary>
    /// 注册一个模块。
    /// </summary>
    public static void Register(IModule module)
    {
        ArgumentNullException.ThrowIfNull(module);
        lock (_gate)
        {
            _modules[module.Definition.Id] = module;
            _categories[module.Definition.Category.Id] = module.Definition.Category;
        }
        Debug.WriteLine($"[ModuleRegistry] Registered: {module.Definition.Id}");
    }

    /// <summary>
    /// 通过定义 Id 获取模块。
    /// </summary>
    public static IModule? Get(string definitionId)
    {
        lock (_gate)
        {
            return _modules.TryGetValue(definitionId, out var m) ? m : null;
        }
    }

    /// <summary>
    /// 所有已注册的模块（按类别顺序）。
    /// </summary>
    public static IReadOnlyList<IModule> Modules
    {
        get
        {
            lock (_gate)
            {
                return _modules.Values
                    .OrderBy(m => m.Definition.Category.Name, StringComparer.CurrentCulture)
                    .ThenBy(m => m.Definition.Name, StringComparer.CurrentCulture)
                    .ToList();
            }
        }
    }

    /// <summary>
    /// 所有已注册的类别。
    /// </summary>
    public static IReadOnlyList<CategoryDefinition> Categories
    {
        get
        {
            lock (_gate)
            {
                return _categories.Values
                    .OrderBy(c => c.Name, StringComparer.CurrentCulture)
                    .ToList();
            }
        }
    }

    /// <summary>
    /// 清除所有注册（用于测试）。
    /// </summary>
    public static void Clear()
    {
        lock (_gate)
        {
            _modules.Clear();
            _categories.Clear();
        }
    }

    /// <summary>
    /// 注册所有内置模块。应在应用启动时调用一次。
    /// </summary>
    public static void RegisterBuiltIn()
    {
        // 采集
        Register(new Modules.Acquisition.ImageSourceModule());
        Register(new Modules.Acquisition.LoadImageModule());

        // 图像处理
        Register(new Modules.Processing.GrayscaleModule());
        Register(new Modules.Processing.GaussianBlurModule());
        Register(new Modules.Processing.ThresholdModule());
        Register(new Modules.Processing.EdgeDetectionModule());

        // 位置
        Register(new Modules.Location.FindLineModule());
        Register(new Modules.Location.FindCircleModule());

        // 识别
        Register(new Modules.Identification.BarcodeReaderModule());

        // 测量
        Register(new Modules.Measurement.DistanceModule());

        // 通信
        Register(new Modules.Communication.SerialSendModule());

        // 逻辑
        Register(new Modules.Logic.IfModule());
        Register(new Modules.Logic.SetVariableModule());
    }
}