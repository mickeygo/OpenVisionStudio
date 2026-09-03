using VisionStudio.Core.Workflow.Common;
using VisionStudio.Core.Workflow.Definitions;
using VisionStudio.Core.Workflow.Definitions.Nodes;

namespace VisionStudio.Core.Workflow.Abstractions;

/// <summary>
/// 模块化执行单元。每一个可放置在画布上的节点都实现该接口。
/// <para>实现方应是无状态的：所有可配置项都通过 <c>NodeModel.Parameters</c> 传入。</para>
/// </summary>
public interface IModule
{
    /// <summary>
    /// 模块定义（静态元数据）。
    /// </summary>
    NodeDefinition Definition { get; }

    /// <summary>
    /// 执行一次。上下文提供参数读取、变量读写、输入端口读取。
    /// </summary>
    /// <param name="context">执行上下文。</param>
    /// <returns>执行结果，包含输出端口值。</returns>
    ModuleResult Execute(ModuleContext context);
}

/// <summary>
/// 模块执行上下文。封装节点运行时所需的所有数据访问入口。
/// </summary>
public sealed class ModuleContext
{
    private readonly Dictionary<string, object?> _inputs = new();
    private readonly Dictionary<string, object?> _parameters = new();
    private readonly Dictionary<string, object?> _outputs = new();

    public NodeId NodeId { get; }

    public ModuleContext(NodeId nodeId, IReadOnlyDictionary<string, object?>? inputs = null,
        IReadOnlyDictionary<string, object?>? parameters = null)
    {
        NodeId = nodeId;
        if (inputs is not null)
        {
            foreach (var kv in inputs) _inputs[kv.Key] = kv.Value;
        }
        if (parameters is not null)
        {
            foreach (var kv in parameters) _parameters[kv.Key] = kv.Value;
        }
    }

    /// <summary>
    /// 读取输入端口值。
    /// </summary>
    public T? GetInput<T>(string portId, T? defaultValue = default) where T : class
        => _inputs.TryGetValue(portId, out var v) ? v as T : defaultValue;

    /// <summary>
    /// 读取值类型输入端口值。
    /// </summary>
    public object? GetInput(string portId)
        => _inputs.TryGetValue(portId, out var v) ? v : null;

    /// <summary>
    /// 读取参数。
    /// </summary>
    public T GetParameter<T>(string parameterId, T defaultValue)
    {
        if (_parameters.TryGetValue(parameterId, out var v) && v is T typed)
        {
            return typed;
        }
        return defaultValue;
    }

    /// <summary>
    /// 写入输出端口值。
    /// </summary>
    public void SetOutput(string portId, object? value)
        => _outputs[portId] = value;

    /// <summary>
    /// 取出本次执行的所有输出。
    /// </summary>
    public IReadOnlyDictionary<string, object?> Outputs => _outputs;
}

/// <summary>
/// 模块执行结果。
/// </summary>
public readonly record struct ModuleResult(bool Success, string? ErrorMessage = null);