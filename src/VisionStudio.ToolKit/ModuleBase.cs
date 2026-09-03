using VisionStudio.Core.Workflow.Abstractions;
using VisionStudio.Core.Workflow.Definitions;
using VisionStudio.Core.Workflow.Definitions.Nodes;

namespace VisionStudio.ToolKit;

/// <summary>
/// 模块便捷基类，避免每个实现重复定义 <see cref="Definition"/>。
/// </summary>
/// <typeparam name="TSelf">CRTP 子类类型，便于链式注册。</typeparam>
public abstract class ModuleBase<TSelf> : IModule where TSelf : ModuleBase<TSelf>
{
    private NodeDefinition? _definition;

    public NodeDefinition Definition => _definition ??= BuildDefinition();

    protected abstract NodeDefinition BuildDefinition();

    public abstract ModuleResult Execute(ModuleContext context);

    /// <summary>
    /// 注册到全局表并返回自身，便于在静态字段里使用：
    /// <c>public static readonly ImageSourceModule Instance = new(); ModuleRegistry.Register(Instance);</c>
    /// </summary>
    public TSelf RegisterSelf()
    {
        ModuleRegistry.Register(this);
        return (TSelf)this;
    }
}