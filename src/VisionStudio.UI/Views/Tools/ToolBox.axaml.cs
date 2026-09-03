using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Microsoft.Extensions.Logging;
using VisionStudio.Infrastructure;
using VisionStudio.UI.ViewModels.ToolBox;

namespace VisionStudio.UI.Views;

public partial class ToolBox : UserControl
{
    private ToolBoxViewModel? _vm;
    private bool _subscribed;

    // 拖拽用的数据格式：跨进程字符串格式
    private static readonly DataFormat<string> DefinitionIdFormat =
        DataFormat.CreateInProcessFormat<string>("DefinitionId");

    public ToolBox()
    {
        InitializeComponent();

        DataContextChanged += (_, _) =>
        {
            _vm = DataContext as ToolBoxViewModel;
            LoggingBootstrap.Create<ToolBox>()
                .LogInformation("ToolBox DataContext 变更: {Type}",
                    _vm?.GetType().Name ?? "null");

            if (_vm is not null && !_subscribed)
            {
                _vm.Categories.CollectionChanged += (_, _) => Rebuild();
                _vm.PropertyChanged += (_, e) =>
                {
                    if (e.PropertyName == nameof(ToolBoxViewModel.HasResults) ||
                        e.PropertyName == nameof(ToolBoxViewModel.SearchText))
                    {
                        Rebuild();
                    }
                };
                _subscribed = true;
            }

            Rebuild();
        };

        AttachedToVisualTree += (_, _) =>
        {
            LoggingBootstrap.Create<ToolBox>()
                .LogInformation("ToolBox 附加完成: Bounds={Bounds}", Bounds);
            if (_vm is not null) Rebuild();
        };
    }

    private void Rebuild()
    {
        if (_vm is null)
        {
            StatusText.Text = "无数据";
            return;
        }

        int catCount = _vm.Categories.Count;
        int itemCount = _vm.Categories.Sum(c => c.Items.Count);

        StatusText.Text = $"类别: {catCount}，节点: {itemCount}";
        ListPanel.Children.Clear();
        FooterText.Text = "双击或拖拽工具到画布";

        foreach (var cat in _vm.Categories)
        {
            var header = new TextBlock
            {
                Text = "▸ " + cat.Name,
                FontWeight = FontWeight.Bold,
                FontSize = 13,
                Foreground = new SolidColorBrush(Color.FromRgb(0, 90, 158)),
                Margin = new Thickness(4, 10, 4, 4),
            };
            ListPanel.Children.Add(header);

            foreach (var item in cat.Items)
            {
                var card = BuildToolCard(item);
                ListPanel.Children.Add(card);
            }
        }
    }

    private Border BuildToolCard(ToolItemViewModel item)
    {
        var card = new Border
        {
            Padding = new Thickness(8, 6),
            Margin = new Thickness(4, 1),
            Background = new SolidColorBrush(Color.FromRgb(0xF8, 0xF8, 0xF8)),
            BorderBrush = new SolidColorBrush(Color.FromRgb(0xCC, 0xCC, 0xCC)),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(3),
            Cursor = new Cursor(StandardCursorType.Hand),
            Tag = item.DefinitionId,
        };
        var stack = new StackPanel { Spacing = 2 };
        stack.Children.Add(new TextBlock
        {
            Text = item.Name,
            FontWeight = FontWeight.SemiBold,
            FontSize = 12,
            Foreground = new SolidColorBrush(Color.FromRgb(0x1A, 0x1A, 0x1A)),
        });
        stack.Children.Add(new TextBlock
        {
            Text = item.DefinitionId,
            FontSize = 10,
            Foreground = new SolidColorBrush(Color.FromRgb(0x88, 0x88, 0x88)),
        });
        card.Child = stack;

        // 双击添加节点到画布
        card.DoubleTapped += (_, _) =>
        {
            LoggingBootstrap.Create<ToolBox>()
                .LogInformation("工具卡片被双击: {Id}", item.DefinitionId);
            _vm?.RaiseToolActivated(item.DefinitionId);
        };

        // 鼠标按下：启动 DoDragDropAsync。系统会处理后续拖动 / 释放。
        card.PointerPressed += (_, e) =>
        {
            if (!e.GetCurrentPoint(card).Properties.IsLeftButtonPressed)
            {
                return;
            }

            LoggingBootstrap.Create<ToolBox>()
                .LogInformation("开始拖拽工具: {Id}", item.DefinitionId);

            // Avalonia 12.1.1 API：DataFormat + DataTransferItem + DoDragDropAsync
            var transfer = new DataTransfer();
            transfer.Add(DataTransferItem.Create(DefinitionIdFormat, item.DefinitionId));

            // DoDragDropAsync 会接管 PointerPressedEventArgs 并自动跟踪后续 PointerMoved/Released
            // 捕获 COMException：Win32 OLE DoDragDrop 在已经处于拖拽模式时会返回 E_FAIL，
            // 抛出会导致整个进程退出。
            try
            {
                DragDrop.DoDragDropAsync(e, transfer, DragDropEffects.Copy);
            }
            catch (System.Runtime.InteropServices.COMException comEx)
            {
                LoggingBootstrap.Create<ToolBox>()
                    .LogWarning(comEx, "Win32 DoDragDrop 失败（可能在拖拽尚未结束时再次触发）：{Id}", item.DefinitionId);
            }
            catch (Exception ex)
            {
                LoggingBootstrap.Create<ToolBox>()
                    .LogError(ex, "DoDragDropAsync 异常：{Id}", item.DefinitionId);
            }
        };

        return card;
    }
}