using CommunityToolkit.Mvvm.ComponentModel;
using VisionStudio.Core.Workflow.Collections;
using VisionStudio.Core.Workflow.Definitions;

namespace VisionStudio.UI.ViewModels.Workflow;

/// <summary>
/// 节点单个参数的 ViewModel。包装 ParameterDefinition + 当前值，
/// 按 ParameterType 决定编辑器（文本框 / 数值框 / 勾选框 / 文件选择）。
/// </summary>
public sealed partial class ParameterViewModel : ObservableObject
{
    private readonly ParameterCollection<object?> _parameters;

    public ParameterDefinition Definition { get; }

    /// <summary>
    /// 当前参数值。读写都同步到底层 ParameterCollection。
    /// 为了支持不同类型（int / double / string / bool），统一存为 object?，
    /// 并通过 TryParse / FormatValue 做字符串与值之间的转换。
    /// </summary>
    [ObservableProperty]
    public partial object? Value { get; set; }

    /// <summary>
    /// 用于文本框双向绑定的字符串表示。读时把 Value 格式化成字符串，
    /// 写时尝试按 ParameterType 解析回 Value。
    /// </summary>
    [ObservableProperty]
    public partial string TextValue { get; set; } = string.Empty;

    /// <summary>
    /// 强类型 decimal? 数值，专给 NumericUpDown.Value 绑定用。
    /// 避开 object? 反射绑定路径上的类型转换不确定性（之前默认 50/150 会被显示成 1）。
    /// </summary>
    [ObservableProperty]
    public partial decimal? NumericValue { get; set; }

    // 按 ParameterType 拆分的 IsXxx 标记，XAML 直接绑这些 bool，避免 ObjectConverters.Equal 的不确定性。
    public bool IsBoolean => Definition.ParameterType == ParameterType.Boolean;
    public bool IsInteger => Definition.ParameterType == ParameterType.Integer;
    public bool IsDouble => Definition.ParameterType == ParameterType.Double;
    public bool IsString => Definition.ParameterType == ParameterType.String;
    public bool IsFile => Definition.ParameterType == ParameterType.File;
    public bool IsFolder => Definition.ParameterType == ParameterType.Folder;
    public bool IsColor => Definition.ParameterType == ParameterType.Color;
    public bool IsEnum => Definition.ParameterType == ParameterType.Enum;

    public ParameterViewModel(ParameterDefinition definition, ParameterCollection<object?> parameters)
    {
        Definition = definition;
        _parameters = parameters;

        if (parameters.TryGet(definition.Id, out var v))
        {
            Value = v;
        }
        else
        {
            Value = definition.DefaultValue;
        }
        TextValue = FormatValue(Value);
        NumericValue = ToDecimal(Value);
    }

    /// <summary>
    /// 把 object? 转成 decimal?，供 NumericUpDown 显示。
    /// 仅对真正的数值类型（int / long / float / double / decimal）做转换；
    /// bool / string 等返回 null（避免对 "COM1" 这种字符串调用 ToDecimal 抛 FormatException）。
    /// </summary>
    private static decimal? ToDecimal(object? value)
    {
        return value switch
        {
            null => null,
            decimal dec => dec,
            double d => (decimal)d,
            float f => (decimal)f,
            int i => (decimal)i,
            long l => (decimal)l,
            short s => (decimal)s,
            byte b => (decimal)b,
            _ => null
        };
    }

    partial void OnValueChanged(object? value)
    {
        // NumericUpDown 写回时是 decimal?，按 ParameterType 强制转回 int / double，
        // 否则 Module.Execute 里 context.GetParameter<int>("kernel") 会抛 InvalidCastException。
        var coerced = CoerceValue(value);
        _parameters.Set(Definition.Id, coerced);
        var newText = FormatValue(coerced);
        if (newText != TextValue)
        {
            TextValue = newText;
        }
        var newNumeric = ToDecimal(coerced);
        if (newNumeric != NumericValue)
        {
            NumericValue = newNumeric;
        }
    }

    partial void OnNumericValueChanged(decimal? value)
    {
        if (value is null) return;
        // NumericUpDown 写回 decimal，按 ParameterType 强制转 int / double 后写回 Value
        var coerced = CoerceValue(value);
        if (!Equals(coerced, Value))
        {
            Value = coerced;
        }
    }

    /// <summary>
    /// 把外部传入的值按 ParameterType 强制转成正确的 .NET 类型。
    /// 主要处理 NumericUpDown.Value (decimal?) → int / double 的转换。
    /// </summary>
    private object? CoerceValue(object? value)
    {
        if (value is null) return null;

        // 已经是正确类型，原样返回
        return Definition.ParameterType switch
        {
            ParameterType.Integer when value is int => value,
            ParameterType.Integer when value is decimal dec => (int)dec,
            ParameterType.Integer when value is double dbl => (int)dbl,
            ParameterType.Integer when value is float f => (int)f,
            ParameterType.Double when value is double => value,
            ParameterType.Double when value is decimal dec => (double)dec,
            ParameterType.Double when value is int i => (double)i,
            ParameterType.Double when value is float f => (double)f,
            ParameterType.Boolean when value is bool => value,
            _ => value
        };
    }

    partial void OnTextValueChanged(string value)
    {
        if (TryParse(value, out var parsed))
        {
            Value = parsed;
        }
    }

    private string FormatValue(object? value)
    {
        if (value is null) return string.Empty;
        return value switch
        {
            double d => d.ToString(System.Globalization.CultureInfo.InvariantCulture),
            float f => f.ToString(System.Globalization.CultureInfo.InvariantCulture),
            IFormattable fm => fm.ToString(null, System.Globalization.CultureInfo.InvariantCulture),
            _ => value.ToString() ?? string.Empty
        };
    }

    /// <summary>
    /// 把用户输入的字符串按 ParameterType 解析成对应类型的值。
    /// </summary>
    private bool TryParse(string text, out object? result)
    {
        result = null;
        switch (Definition.ParameterType)
        {
            case ParameterType.Integer:
                if (int.TryParse(text, out var i)) { result = i; return true; }
                return false;
            case ParameterType.Double:
                if (double.TryParse(text, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var d)) { result = d; return true; }
                return false;
            case ParameterType.Boolean:
                if (bool.TryParse(text, out var b)) { result = b; return true; }
                return false;
            case ParameterType.String:
            case ParameterType.File:
            case ParameterType.Folder:
            case ParameterType.Color:
                result = text;
                return true;
            default:
                result = text;
                return true;
        }
    }
}