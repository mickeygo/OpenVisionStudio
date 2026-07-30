namespace VisionStudio.Core.Workflow.Collections;

public sealed class ParameterCollection<T>
{
    private readonly Dictionary<string, T> _items = [];

    public void Set(string key, T value)
    {
        _items[key] = value;
    }

    public bool TryGet(string key, out T? value)
    {
        return _items.TryGetValue(key, out value);
    }

    public IReadOnlyDictionary<string, T> Items => _items;
}
