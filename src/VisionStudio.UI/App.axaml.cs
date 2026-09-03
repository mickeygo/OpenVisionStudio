using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using VisionStudio.Infrastructure;
using VisionStudio.Scripting;
using VisionStudio.UI.ViewModels;
using VisionStudio.UI.ViewModels.ToolBox;
using VisionStudio.UI.Views;

namespace VisionStudio.UI;

public partial class App : Application
{
    public static IServiceProvider Services { get; private set; } = null!;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);

        // 1) 确保内置模块已注册
        ModuleHost.EnsureBuiltInRegistered();

        // 2) 构建 DI 容器
        var services = new ServiceCollection();
        services.AddSingleton(LoggingBootstrap.Initialize());
        services.AddLogging();
        services.AddSingleton<WorkflowRunner>();
        services.AddSingleton<ToolBoxViewModel>();   // 单例：工具箱全局唯一
        services.AddTransient<MainViewViewModel>();   // 每个窗口一个
        Services = services.BuildServiceProvider();

        // 3) 安装全局未捕获异常处理：避免 Win32 COMException 等杀死整个进程。
        Dispatcher.UIThread.UnhandledException += (_, e) =>
        {
            LoggingBootstrap.Create<App>()
                .LogError(e.Exception, "UI 线程未捕获异常（已吞掉，避免进程崩溃）");
            e.Handled = true;
        };
        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
        {
            if (e.ExceptionObject is Exception ex)
            {
                LoggingBootstrap.Create<App>()
                    .LogCritical(ex, "AppDomain 未捕获异常（进程即将退出）");
            }
        };
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            // 直接用 MainViewViewModel 作为窗口 DataContext，避免 XAML 绑定求值时机问题
            var mainView = Services.GetRequiredService<MainViewViewModel>();
            desktop.MainWindow = new MainWindow
            {
                DataContext = mainView
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}