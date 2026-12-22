namespace M918DAB_Formatter.ViewModels;

/// <summary>A row of the folder tree. Its children are only created once the row is on screen.</summary>
public sealed class FolderNode(string name, string fullPath, NodeKind kind, Func<IReadOnlyList<FolderNode>> createChildren) : ObservableObject
{
    private readonly Lazy<IReadOnlyList<FolderNode>> _children = new(createChildren);

    public string Name { get; } = name;

    public string FullPath { get; } = fullPath;

    public NodeKind Kind { get; } = kind;

    public bool IsOutOfOrder { get; init; }

    /// <summary>Whether a folder somewhere below this one is out of order.</summary>
    public bool HasUnorderedInside { get; init; }

    public bool IsExpanded { get; set => Set(ref field, value); }

    public IReadOnlyList<FolderNode> Children => _children.Value;

    public IEnumerable<string> ExpandedFolders() => IsExpanded ? Children.SelectMany(child => child.ExpandedFolders()).Prepend(FullPath) : [];

    public override string ToString() => Name;
}
