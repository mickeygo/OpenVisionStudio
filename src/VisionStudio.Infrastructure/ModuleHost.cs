using Microsoft.Extensions.Logging;
using VisionStudio.ToolKit;

namespace VisionStudio.Infrastructure;

/// <summary>
/// 应用启动时调用，确保所有内置模块已注册到 <see cref="ModuleRegistry"/>。
/// </summary>
public static class ModuleHost
{
    private static int _initialized;

    public static void EnsureBuiltInRegistered()
    {
        if (Interlocked.Exchange(ref _initialized, 1) == 1)
        {
            return;
        }
        ModuleRegistry.RegisterBuiltIn();
        LoggingBootstrap.Create<ModuleBootstrap>()
            .LogInformation("模块注册完成，共 {Count} 个", ModuleRegistry.Modules.Count);
    }
}

/// <summary>
/// 用于日志分类的标记类型。
/// </summary>
internal sealed class ModuleBootstrap
{
}