namespace VisionStudio.Core.Workflow.Collections;

public sealed class VariableCollection<T>
{
    private readonly Dictionary<string, T> _items = [];

    public void Add(string name, T variable)
    {
        _items.Add(name, variable);
    }

    public bool TryGet(string name, out T? value)
    {
        return _items.TryGetValue(name, out value);
    }

    public IReadOnlyDictionary<string, T> Items => _items;

    public void Clear()
    {
        _items.Clear();
    }
}
