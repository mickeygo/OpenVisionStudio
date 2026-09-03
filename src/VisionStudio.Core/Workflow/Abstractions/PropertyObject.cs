using CommunityToolkit.Mvvm.ComponentModel;

namespace VisionStudio.Core.Workflow.Abstractions;

/// <summary>
/// 工作流对象的属性基类。统一使用 <see cref="ObservableObject"/>
/// 以便与 <c>ViewModelBase</c> 共享属性变更通知路径。
/// </summary>
public abstract class PropertyObject : ObservableObject
{
    /// <summary>
    /// 空属性。
    /// </summary>
    public static readonly NonePropertyObject None = new();
}

public sealed class NonePropertyObject : PropertyObject;
