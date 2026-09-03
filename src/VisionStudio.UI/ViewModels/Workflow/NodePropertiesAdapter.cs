using System.ComponentModel;
using PropertyModels.ComponentModel.DataAnnotations;
using VisionStudio.Core.Workflow.Definitions;
using VisionStudio.Core.Workflow.Models;

namespace VisionStudio.UI.ViewModels.Workflow;

/// <summary>
/// 把 NodeModel 适配成 PropertyGrid 可识别的对象。
/// 实现 ICustomTypeDescriptor：按 NodeDefinition.Parameters
/// 动态生成 NodePropertyDescriptor 列表，让 PropertyGrid 自动渲染每个参数。
/// 切换选中节点时，新建 Adapter 实例（不同 DataContext）即可触发 PropertyGrid 重新读取。
/// </summary>
public sealed class NodePropertiesAdapter : ICustomTypeDescriptor
{
    private readonly NodeModel _node;

    /// <summary>
    /// PropertyGrid 写回任一参数后触发的回调（用于刷新属性面板预览图等）。
    /// </summary>
    public Action? OnAnyParameterChanged { get; init; }

    public NodePropertiesAdapter(NodeModel node)
    {
        _node = node;
    }

    public NodeModel Node => _node;

    public AttributeCollection GetAttributes() => TypeDescriptor.GetAttributes(_node, true);
    public string GetClassName() => _node.Definition.Id;
    public string GetComponentName() => null!;
    public TypeConverter GetConverter() => TypeDescriptor.GetConverter(_node, true);
    public EventDescriptor GetDefaultEvent() => null!;
    public PropertyDescriptor GetDefaultProperty() => null!;
    public object? GetEditor(Type editorBaseType) => TypeDescriptor.GetEditor(_node, editorBaseType, true);
    public EventDescriptorCollection GetEvents(Attribute[]? attributes) => TypeDescriptor.GetEvents(_node, attributes, true);
    public EventDescriptorCollection GetEvents() => TypeDescriptor.GetEvents(_node, true);

    public PropertyDescriptorCollection GetProperties(Attribute[]? attributes)
    {
        var list = new List<PropertyDescriptor>();
        foreach (var p in _node.Definition.Parameters)
        {
            var attrs = new List<Attribute>
            {
                new CategoryAttribute("参数"),
                new DisplayNameAttribute(p.DisplayName),
                new BrowsableAttribute(true)
            };
            if (!string.IsNullOrEmpty(p.Description))
            {
                attrs.Add(new DescriptionAttribute(p.Description!));
            }

            // File / Folder 参数加 PathBrowsableAttribute，PropertyGrid 自动渲染文件选择按钮。
            if (p.ParameterType == ParameterType.File)
            {
                attrs.Add(new PathBrowsableAttribute(PathBrowsableType.File, false)
                {
                    Title = $"选择 {p.DisplayName}"
                });
            }
            else if (p.ParameterType == ParameterType.Folder)
            {
                attrs.Add(new PathBrowsableAttribute(PathBrowsableType.Directory, false)
                {
                    Title = $"选择 {p.DisplayName}"
                });
            }

            list.Add(new NodePropertyDescriptor(p, _node, attrs.ToArray())
            {
                OnValueCommitted = OnAnyParameterChanged
            });
        }
        return new PropertyDescriptorCollection(list.ToArray());
    }

    public PropertyDescriptorCollection GetProperties() => GetProperties(null);

    public object? GetPropertyOwner(PropertyDescriptor? pd) => _node;
}