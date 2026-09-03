using Avalonia;
using Serilog;
using VisionStudio.Infrastructure;
using VisionStudio.UI;

namespace VisionStudio.Desktop;

internal sealed class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        // 尽早初始化日志，便于捕获后续阶段异常。
        LoggingBootstrap.Initialize();
        Log.Information("OpenVisionStudio 启动");

        try
        {
            BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "OpenVisionStudio 启动失败");
            throw;
        }
        finally
        {
            Log.CloseAndFlush();
        }
    }

    // Avalonia configuration, don't remove; also used by visual designer.
    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
#if DEBUG
            .WithDeveloperTools()
#endif
            .WithInterFont()
            .LogToTrace();
}