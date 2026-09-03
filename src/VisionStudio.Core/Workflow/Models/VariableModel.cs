using CommunityToolkit.Mvvm.ComponentModel;
using VisionStudio.Core.Workflow.Common;

namespace VisionStudio.Core.Workflow.Models;

/// <summary>
/// 全局变量：流程级共享的命名数据。
/// </summary>
public sealed partial class VariableModel : ObservableObject
{
    public VariableId Id { get; } = VariableId.New();

    [ObservableProperty]
    public partial string Name { get; set; }

    [ObservableProperty]
    public partial string DataTypeId { get; set; }

    [ObservableProperty]
    public partial object? Value { get; set; }

    public VariableModel(string name, string dataTypeId, object? initialValue = null)
    {
        Name = name;
        DataTypeId = dataTypeId;
        Value = initialValue;
    }
}