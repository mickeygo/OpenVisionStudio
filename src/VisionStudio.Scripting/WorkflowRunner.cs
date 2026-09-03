using Microsoft.Extensions.Logging;
using VisionStudio.Core.Workflow.Abstractions;
using VisionStudio.Core.Workflow.Common;
using VisionStudio.Core.Workflow.Models;
using VisionStudio.ToolKit;

namespace VisionStudio.Scripting;

/// <summary>
/// 简易工作流执行器：按拓扑顺序遍历节点，依次调用对应模块的 <c>Execute</c>。
/// </summary>
public sealed class WorkflowRunner
{
    private readonly ILogger<WorkflowRunner> _logger;

    public WorkflowRunner(ILogger<WorkflowRunner> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// 单个节点的输入/输出快照，供属性面板预览图像等用途。
    /// </summary>
    public sealed class NodePortSnapshot
    {
        public IReadOnlyDictionary<string, object?> Inputs { get; init; }
            = new Dictionary<string, object?>();
        public IReadOnlyDictionary<string, object?> Outputs { get; init; }
            = new Dictionary<string, object?>();
    }

    /// <summary>
    /// 运行结果统计。
    /// </summary>
    public sealed class RunReport
    {
        public int ExecutedCount { get; internal set; }
        public int FailedCount { get; internal set; }
        public TimeSpan Elapsed { get; internal set; }
        public IReadOnlyList<string> Errors { get; internal set; } = [];

        /// <summary>每个节点的输入/输出快照，键是 NodeId。供属性面板预览图像用。</summary>
        public IReadOnlyDictionary<NodeId, NodePortSnapshot> NodeSnapshots { get; set; }
            = new Dictionary<NodeId, NodePortSnapshot>();
    }

    /// <summary>
    /// 同步执行工作流。
    /// </summary>
    public async Task<RunReport> RunAsync(WorkflowModel workflow, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(workflow);

        var report = new RunReport();
        var sw = System.Diagnostics.Stopwatch.StartNew();

        // 拓扑排序（Kahn）：节点 -> 依赖该节点的下游节点
        var inDegree = new Dictionary<NodeId, int>();
        var downstream = new Dictionary<NodeId, List<NodeId>>();
        foreach (var node in workflow.Nodes.Items)
        {
            if (!inDegree.ContainsKey(node.Id))
            {
                inDegree[node.Id] = 0;
                downstream[node.Id] = [];
            }
        }
        foreach (var conn in workflow.Connections.Items)
        {
            inDegree.TryGetValue(conn.TargetNodeId, out var d);
            inDegree[conn.TargetNodeId] = d + 1;
            if (!downstream.ContainsKey(conn.SourceNodeId))
            {
                downstream[conn.SourceNodeId] = [];
            }
            downstream[conn.SourceNodeId].Add(conn.TargetNodeId);
        }

        // 入度为 0 的节点作为起点
        var queue = new Queue<NodeId>(inDegree.Where(kv => kv.Value == 0).Select(kv => kv.Key));
        var nodeById = workflow.Nodes.Items.ToDictionary(n => n.Id);
        // 上游节点每个输出端口的最后一次输出（同一端口只保留最新值）
        var portValues = new Dictionary<(NodeId, string), object?>();
        // 每个节点的输入/输出快照（用于属性面板预览）
        var snapshots = new Dictionary<NodeId, NodePortSnapshot>();

        var errors = new List<string>();

        while (queue.Count > 0)
        {
            ct.ThrowIfCancellationRequested();
            var nodeId = queue.Dequeue();
            var node = nodeById[nodeId];
            var module = ModuleRegistry.Get(node.DefinitionId);
            if (module is null)
            {
                errors.Add($"未注册模块：{node.DefinitionId}");
                report.FailedCount++;
                continue;
            }

            // 收集输入：扫描所有连向本节点的连接，提取上游输出端口值
            var inputs = new Dictionary<string, object?>();
            foreach (var conn in workflow.Connections.Items)
            {
                if (conn.TargetNodeId != nodeId) continue;
                if (portValues.TryGetValue((conn.SourceNodeId, conn.SourcePortId), out var v))
                {
                    inputs[conn.TargetPortId] = v;
                }
            }

            var ctx = new ModuleContext(node.Id, inputs, node.Parameters.Items);
            try
            {
                var result = module.Execute(ctx);
                if (!result.Success)
                {
                    report.FailedCount++;
                    errors.Add($"{node.Name}: {result.ErrorMessage}");
                    _logger.LogWarning("节点 {Node} 执行失败: {Error}", node.Name, result.ErrorMessage);
                }
                else
                {
                    report.ExecutedCount++;
                }

                // 缓存输出
                foreach (var entry in ctx.Outputs)
                {
                    string portId = entry.Key;
                    object? value = entry.Value;
                    portValues[(nodeId, portId)] = value;

                    // 若下游是 SetVariable，则把值写回流程变量
                    if (module.Definition.Id == "logic.setVariable")
                    {
                        var varName = node.Parameters.TryGet("variableName", out var n) && n is not null ? n.ToString() : null;
                        if (!string.IsNullOrEmpty(varName))
                        {
                            workflow.Variables.Add(varName!, value);
                        }
                    }
                }

                // 保存节点快照（输入 + 输出），供属性面板预览
                snapshots[nodeId] = new NodePortSnapshot
                {
                    Inputs = new Dictionary<string, object?>(inputs),
                    Outputs = new Dictionary<string, object?>(ctx.Outputs)
                };
            }
            catch (Exception ex)
            {
                report.FailedCount++;
                errors.Add($"{node.Name}: {ex.Message}");
                _logger.LogError(ex, "节点 {Node} 异常", node.Name);
            }

            // 减少下游节点入度
            foreach (var nextId in downstream[nodeId])
            {
                inDegree[nextId]--;
                if (inDegree[nextId] == 0)
                {
                    queue.Enqueue(nextId);
                }
            }
        }

        sw.Stop();
        report.Elapsed = sw.Elapsed;
        report.Errors = errors;
        report.NodeSnapshots = snapshots;
        _logger.LogInformation("工作流执行完成: 执行 {Ok} 个，失败 {Fail} 个，耗时 {Ms} ms",
            report.ExecutedCount, report.FailedCount, report.Elapsed.TotalMilliseconds);
        return await Task.FromResult(report);
    }
}