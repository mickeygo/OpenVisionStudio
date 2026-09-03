using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Interactivity;
using Microsoft.Extensions.Logging;
using VisionStudio.Infrastructure;
using VisionStudio.UI.ViewModels;

namespace VisionStudio.UI.Views;

public partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();

        // DataContext 变化时为子视图直接分配正确的 DataContext
        DataContextChanged += (_, _) =>
        {
            if (DataContext is MainViewViewModel vm)
            {
                LoggingBootstrap.Create<MainView>()
                    .LogInformation("MainView DataContext 已设置，分发子视图 DataContext");
                // 直接设置到具名子视图（不经过 Border 中间层）
                ToolBoxView.DataContext = vm.ToolBox;
                WorkflowView.DataContext = vm.Workflow;
                PropertyView.DataContext = vm.Workflow;
            }
        };

        AttachedToVisualTree += (_, _) =>
        {
            var logger = LoggingBootstrap.Create<MainView>();
            logger.LogInformation(
                "MainView 附加到视觉树: DataContext={Type}, Bounds={Bounds}",
                DataContext?.GetType().Name ?? "null",
                Bounds);
        };
    }

    /// <summary>
    /// 运行按钮点击事件。
    /// </summary>
    private async void OnRunClicked(object? sender, RoutedEventArgs e)
    {
        if (DataContext is MainViewViewModel vm)
        {
            await vm.RunAsync();
        }
    }

    /// <summary>
    /// 新建按钮：清空当前画布。
    /// </summary>
    private void OnNewClicked(object? sender, RoutedEventArgs e)
    {
        if (DataContext is MainViewViewModel vm)
        {
            vm.NewWorkflow();
        }
    }

    /// <summary>
    /// 删除选中节点。
    /// </summary>
    private void OnDeleteClicked(object? sender, RoutedEventArgs e)
    {
        if (DataContext is MainViewViewModel vm)
        {
            vm.Workflow.RemoveSelected();
        }
    }

    /// <summary>
    /// 退出应用。
    /// </summary>
    private void OnExitClicked(object? sender, RoutedEventArgs e)
    {
        if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.Shutdown();
        }
    }

    /// <summary>
    /// 暂未实现的菜单项：仅记录日志，不做任何操作。
    /// </summary>
    private void OnPlaceholderClicked(object? sender, RoutedEventArgs e)
    {
        if (sender is Control c)
        {
            LoggingBootstrap.Create<MainView>()
                .LogInformation("点击了占位菜单/按钮: {Type}", c.GetType().Name);
        }
    }
}