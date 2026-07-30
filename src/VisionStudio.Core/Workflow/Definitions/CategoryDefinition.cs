namespace VisionStudio.Core.Workflow.Definitions;

public sealed class CategoryDefinition
{
    public CategoryDefinition(
        string id,
        string name,
        string? description = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        Id = id;
        Name = name;
        Description = description;
    }

    public string Id { get; }

    public string Name { get; }

    public string? Description { get; }

    public override string ToString()
        => Name;
}
