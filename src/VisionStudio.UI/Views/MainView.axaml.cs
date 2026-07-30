using Avalonia.Controls;
using VisionStudio.UI.ViewModels;

namespace VisionStudio.UI.Views;

public partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();

        DataContext = new MainViewViewModel();
    }

    private void Binding(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
    }
}