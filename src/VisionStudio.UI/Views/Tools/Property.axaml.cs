using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using VisionStudio.UI.ViewModels.Workflow;

namespace VisionStudio.UI.Views;

public partial class Property : UserControl
{
    public Property()
    {
        InitializeComponent();
    }

    private async void OnPickFileClicked(object? sender, RoutedEventArgs e)
    {
        if (sender is not Button btn || btn.Tag is not ParameterViewModel vm) return;
        if (TopLevel.GetTopLevel(this)?.StorageProvider is not IStorageProvider provider) return;

        var files = await provider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = $"选择 {vm.Definition.DisplayName}",
            AllowMultiple = false,
        });

        if (files.Count > 0)
        {
            // 存的是本地路径，运行时也用本地路径读取
            var localPath = files[0].TryGetLocalPath();
            if (!string.IsNullOrEmpty(localPath))
            {
                vm.TextValue = localPath;
            }
        }
    }

    private async void OnPickFolderClicked(object? sender, RoutedEventArgs e)
    {
        if (sender is not Button btn || btn.Tag is not ParameterViewModel vm) return;
        if (TopLevel.GetTopLevel(this)?.StorageProvider is not IStorageProvider provider) return;

        var folders = await provider.OpenFolderPickerAsync(new FolderPickerOpenOptions
        {
            Title = $"选择 {vm.Definition.DisplayName}",
            AllowMultiple = false,
        });

        if (folders.Count > 0)
        {
            var localPath = folders[0].TryGetLocalPath();
            if (!string.IsNullOrEmpty(localPath))
            {
                vm.TextValue = localPath;
            }
        }
    }
}