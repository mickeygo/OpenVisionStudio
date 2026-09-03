using System.Collections.Specialized;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Microsoft.Extensions.Logging;
using Nodify.Avalonia;
using Nodify.Avalonia.Connections;
using VisionStudio.Infrastructure;
using VisionStudio.ToolKit;
using VisionStudio.UI.ViewModels.Workflow;

namespace VisionStudio.UI.Views;

public partial class Workflow : UserControl
{
    private static readonly DataFormat<string> DefinitionIdFormat =
        DataFormat.CreateInProcessFormat<string>("DefinitionId");

    private readonly HashSet<ItemContainer> _hookedContainers = new();

    public Workflow()
    {
        InitializeComponent();

        AddHandler(DragDrop.DragEnterEvent, OnDragEnter);
        AddHandler(DragDrop.DragOverEvent, OnDragOver);
        AddHandler(DragDrop.DragLeaveEvent, OnDragLeave);
        AddHandler(DragDrop.DropEvent, OnDrop);

        // 视觉树附加后，订阅每个 ItemContainer 的 LocationProperty，让 Connector 跟随节点位置。
        AttachedToVisualTree += (_, _) =>
            Dispatcher.UIThread.Post(TryHookContainers, DispatcherPriority.Background);

        DataContextChanged += (_, _) =>
            Dispatcher.UIThread.Post(TryHookContainers, DispatcherPriority.Background);

        // 诊断：监听全局 PointerPressed，看 3 个节点时端口是否触发 Connector
        AddHandler(InputElement.PointerPressedEvent, (EventHandler<PointerPressedEventArgs>)OnGlobalPointerPressed);
    }

    private void OnGlobalPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        // 找到命中的 Connector 控件
        var source = e.Source as Control;
        var conn = source?.FindAncestorOfType<Nodify.Avalonia.Connections.Connector>();
        if (conn is not null)
        {
            LoggingBootstrap.Create<Workflow>()
                .LogInformation("Connector 被点击: type={Type}, anchor={Anchor}",
                    conn.GetType().Name, conn.Anchor);
        }
        else
        {
            // 不是 Connector，看命中的 ItemContainer 标题，方便诊断
            var ic = source?.FindAncestorOfType<Nodify.Avalonia.ItemContainer>();
            if (ic is not null)
            {
                LoggingBootstrap.Create<Workflow>()
                    .LogInformation("非 Connector 点击: type={Type}, dc={Dc}",
                        ic.GetType().Name, ic.DataContext?.GetType().Name ?? "null");
            }
        }
    }

    private void TryHookContainers()
    {
        if (DataContext is not WorkflowViewModel vm) return;

        vm.Nodes.CollectionChanged -= OnNodesCollectionChanged;
        vm.Nodes.CollectionChanged += OnNodesCollectionChanged;

        HookAllContainers();
    }

    private void OnNodesCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        => Dispatcher.UIThread.Post(HookAllContainers, DispatcherPriority.Background);

    private void HookAllContainers()
    {
        if (DataContext is not WorkflowViewModel vm) return;

        // 通过视觉树找到所有已生成的 ItemContainer（不依赖 ItemContainerGenerator API）。
        foreach (var container in Editor.GetVisualDescendants().OfType<ItemContainer>())
        {
            if (!_hookedContainers.Add(container)) continue;

            // 节点移动时，强制让所有 Connector 重新计算 Anchor 并写回 PortViewModel.Anchor，
            // 否则连线不会跟随节点。
            // 必须同时订阅 PreviewLocation（拖动过程中的预览位置）和 Location（拖动结束后的最终位置），
            // 否则连线在拖动过程中会分离。
            // 用带 Point 参数的 UpdateAnchor 重载，直接传入当前最新位置，避免 UpdateAnchor()
            // 内部读取 Container.Location 时拿到旧值。
            container.GetObservable(ItemContainer.LocationProperty)
                .Subscribe(new LocationObserver(container));
            container.GetObservable(ItemContainer.PreviewLocationProperty)
                .Subscribe(new LocationObserver(container));

            // 监听 IsSelected：Nodify 选中节点时不更新 WorkflowViewModel.SelectedNode，
            // 这里直接同步，让属性面板自动切换。
            container.GetObservable(ItemContainer.IsSelectedProperty)
                .Subscribe(new SelectionObserver(container));
        }
    }

    private static readonly System.Reflection.MethodInfo? ConnectorUpdateAnchorWithPoint =
        typeof(Nodify.Avalonia.Connections.Connector)
            .GetMethod("UpdateAnchor", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance, null, new[] { typeof(Point) }, null);

    private static void UpdateConnectorsIn(ItemContainer container, Point location)
    {
        foreach (var child in container.GetVisualDescendants())
        {
            if (child is Connector c)
            {
                // 用反射调用带 Point 参数的重载（编译时找不到但运行时存在）。
                // 拖动过程中 Container.Location 还没更新，必须传最新值。
                if (ConnectorUpdateAnchorWithPoint is not null)
                {
                    ConnectorUpdateAnchorWithPoint.Invoke(c, new object[] { location });
                }
                else
                {
                    // 退化方案：直接把预览位置写回 Location，再调用无参 UpdateAnchor。
                    // 这会干扰 Nodify 内部状态，但能保证连线跟随。
                    c.SetValue(ItemContainer.LocationProperty, location);
                    c.UpdateAnchor();
                }
            }
        }
    }

    /// <summary>
    /// 包装 IObserver&lt;Point&gt;：节点 ItemContainer.Location / PreviewLocation 变化时，
    /// 把最新坐标传给内部所有 Connector，让连线实时跟随节点。
    /// </summary>
    private sealed class LocationObserver : IObserver<Point>
    {
        private readonly ItemContainer _container;
        public LocationObserver(ItemContainer container) => _container = container;
        public void OnCompleted() { }
        public void OnError(Exception error) { }
        public void OnNext(Point value) => UpdateConnectorsIn(_container, value);
    }

    private static string? TryGetDefinitionId(DragEventArgs e)
    {
        // e.DataTransfer 是 IDataTransfer，但需要 IAsyncDataTransfer 扩展方法
        if (e.DataTransfer is not IAsyncDataTransfer asyncTransfer)
        {
            return null;
        }
        if (!asyncTransfer.Contains(DefinitionIdFormat))
        {
            return null;
        }
        try
        {
            return asyncTransfer.TryGetValueAsync(DefinitionIdFormat)
                .GetAwaiter().GetResult() as string;
        }
        catch
        {
            return null;
        }
    }

    private void OnDragEnter(object? sender, DragEventArgs e)
    {
        var id = TryGetDefinitionId(e);
        e.DragEffects = id is not null ? DragDropEffects.Copy : DragDropEffects.None;
        DropIndicator.IsVisible = e.DragEffects == DragDropEffects.Copy;
    }

    private void OnDragOver(object? sender, DragEventArgs e)
    {
        var id = TryGetDefinitionId(e);
        e.DragEffects = id is not null ? DragDropEffects.Copy : DragDropEffects.None;
    }

    private void OnDragLeave(object? sender, DragEventArgs e)
    {
        DropIndicator.IsVisible = false;
    }

    private void OnDrop(object? sender, DragEventArgs e)
    {
        DropIndicator.IsVisible = false;

        var defId = TryGetDefinitionId(e);
        if (defId is null) return;
        if (DataContext is not WorkflowViewModel vm) return;

        var module = ModuleRegistry.Get(defId);
        if (module is null)
        {
            LoggingBootstrap.Create<Workflow>().LogWarning("拖放：未注册的模块 {Id}", defId);
            return;
        }

        // 用 Nodify 官方 API 把 DragEventArgs 位置转换为 graph space 坐标（自动处理缩放 / 平移）。
        var graphPoint = Editor.GetLocationInsideEditor(e);

        // 节点的 Location 即 ItemContainer 的左上角，直接放在鼠标落点处。
        var location = new Point(
            Math.Max(0, graphPoint.X),
            Math.Max(0, graphPoint.Y));

        LoggingBootstrap.Create<Workflow>()
            .LogInformation("拖放节点 {Id} -> graph=({GX},{GY})",
                defId, graphPoint.X, graphPoint.Y);

        vm.AddNode(module.Definition, location);
        vm.SelectedNode = vm.Nodes.LastOrDefault();
    }

    /// <summary>
    /// 把屏幕坐标（相对 NodifyEditor）转换为 graph space 坐标，
    /// 即节点的 Location 应当使用的坐标系。
    /// </summary>
    private static Point ScreenToGraph(Control editor, Point screenPoint)
    {
        var transform = editor is Nodify.Avalonia.NodifyEditor ne ? ne.ViewportTransform : null;
        if (transform is null || !transform.Value.HasInverse)
        {
            return screenPoint;
        }

        var matrix = transform.Value;
        matrix.Invert();
        return matrix.Transform(screenPoint);
    }

    /// <summary>
    /// 同步 ItemContainer 的选中状态到 WorkflowViewModel.SelectedNode。
    /// </summary>
    private void OnItemContainerSelectionChanged(ItemContainer container, bool isSelected)
    {
        if (!isSelected) return;
        if (container.DataContext is not NodeViewModel vm) return;
        if (DataContext is not WorkflowViewModel wvm) return;
        if (!ReferenceEquals(wvm.SelectedNode, vm))
        {
            wvm.SelectedNode = vm;
        }
    }

    /// <summary>
    /// IObserver&lt;bool&gt; 包装，把 IsSelectedProperty 变化转发给 OnItemContainerSelectionChanged。
    /// </summary>
    private sealed class SelectionObserver : IObserver<bool>
    {
        private readonly ItemContainer _container;
        public SelectionObserver(ItemContainer container) => _container = container;
        public void OnCompleted() { }
        public void OnError(Exception error) { }
        public void OnNext(bool value) =>
            _container.FindAncestorOfType<Workflow>()?.OnItemContainerSelectionChanged(_container, value);
    }
}