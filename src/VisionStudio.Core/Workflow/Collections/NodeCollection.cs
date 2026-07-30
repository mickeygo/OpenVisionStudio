namespace VisionStudio.Core.Workflow.Collections;

public sealed class NodeCollection<T>
{
    private readonly List<T> _items = [];

    public int Count => _items.Count;

    public IReadOnlyList<T> Items => _items;

    public void Add(T item)
    {
        ArgumentNullException.ThrowIfNull(item);

        _items.Add(item);
    }

    public bool Remove(T item)
    {
        return _items.Remove(item);
    }

    public void Clear()
    {
        _items.Clear();
    }

    public IEnumerator<T> GetEnumerator()
    {
        return _items.GetEnumerator();
    }
}
