using System.ComponentModel;
using PropertyModels.Collections;
using VisionStudio.Core.Workflow.Definitions;
using VisionStudio.Core.Workflow.Models;

namespace VisionStudio.UI.ViewModels.Workflow;

/// <summary>
/// 单个节点参数对应的 PropertyDescriptor。
/// GetValue/SetValue 直接读写 <see cref="NodeModel.Parameters"/>，
/// 按 ParameterType 决定 PropertyType（int / double / bool / string / SelectableList&lt;string&gt;）。
/// PropertyGrid 拿到这个描述符后会自动按属性类型选择对应编辑器（数值框 / 勾选框 / 文本框 / 下拉框）。
/// </summary>
public sealed class NodePropertyDescriptor : PropertyDescriptor
{
    private readonly ParameterDefinition _def;
    private readonly NodeModel _node;

    /// <summary>
    /// PropertyGrid 写回 ParameterCollection 后触发的回调（用于刷新预览图等）。
    /// </summary>
    public Action? OnValueCommitted { get; init; }

    public NodePropertyDescriptor(ParameterDefinition def, NodeModel node, Attribute[] attrs)
        : base(def.Id, attrs)
    {
        _def = def;
        _node = node;
    }

    public override Type PropertyType => MapType(_def);
    public override Type ComponentType => typeof(NodeModel);
    public override bool IsReadOnly => false;
    public override bool CanResetValue(object? component) => false;
    public override bool ShouldSerializeValue(object? component) => false;

    public override object? GetValue(object? component)
    {
        // 取当前值
        var current = _node.Parameters.TryGet(_def.Id, out var v) ? v : _def.DefaultValue;

        // Enum + EnumValues：用 SelectableList<string> 包装，自动触发 PropertyGrid 的下拉编辑器
        if (_def.ParameterType == ParameterType.Enum && _def.EnumValues is { Count: > 0 } options)
        {
            var list = new SelectableList<string>(options);
            if (current is not null)
            {
                list.SelectedValue = current.ToString() ?? string.Empty;
            }
            return list;
        }

        return current;
    }

    public override void SetValue(object? component, object? value)
    {
        // Enum 下拉写回的是 SelectableList<string>，需要取 SelectedValue
        object? toStore = value;
        if (value is SelectableList<string> sl)
        {
            toStore = sl.SelectedValue?.ToString();
        }

        var coerced = Coerce(toStore);
        _node.Parameters.Set(_def.Id, coerced);
        // 通知 PropertyGrid 重绘该属性
        OnValueChanged(component, EventArgs.Empty);
        // 通知外部（用于刷新属性面板预览图）
        OnValueCommitted?.Invoke();
    }

    public override void ResetValue(object? component) { }

    /// <summary>
    /// 把外部传入的值按 ParameterType 转成 .NET 类型。
    /// </summary>
    private object? Coerce(object? value)
    {
        if (value is null) return null;
        switch (_def.ParameterType)
        {
            case ParameterType.Integer when value is string s:
                return int.TryParse(s, out var i) ? i : value;
            case ParameterType.Double when value is string s:
                return double.TryParse(s, System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out var d) ? d : value;
            case ParameterType.Boolean when value is string s:
                return bool.TryParse(s, out var b) ? b : value;
            default:
                return value;
        }
    }

    /// <summary>
    /// 把 ParameterType 映射到 .NET PropertyType，影响 PropertyGrid 选用哪种 CellEdit。
    /// Enum + EnumValues 走 SelectableList&lt;string&gt; → 触发下拉编辑器；
    /// File/Folder/Color/Enum(无值) 统一用 string（TextBox）。
    /// </summary>
    private static Type MapType(ParameterDefinition def) => def.ParameterType switch
    {
        ParameterType.Integer => typeof(int),
        ParameterType.Double => typeof(double),
        ParameterType.Boolean => typeof(bool),
        ParameterType.String => typeof(string),
        ParameterType.Enum when def.EnumValues is { Count: > 0 } => typeof(SelectableList<string>),
        _ => typeof(string)
    };
}