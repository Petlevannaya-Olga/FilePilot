using FilePilot.Core.Paths;

namespace FilePilot.Core.FileSystems;

public sealed record FileSystemEntry
{
    public AbsoluteVirtualPath? Path { get; }

    public FileSystemEntryKind Kind { get; }

    public string? UnsupportedName { get; }

    private FileSystemEntry(AbsoluteVirtualPath path, FileSystemEntryKind kind)
    {
        ArgumentNullException.ThrowIfNull(path);

        Path = path;
        Kind = kind;
    }

    private FileSystemEntry(string name)
    {
        UnsupportedName = name;
        Kind = FileSystemEntryKind.Unsupported;
    }

    public static FileSystemEntry File(AbsoluteVirtualPath path)
        => new(path, FileSystemEntryKind.File);

    public static FileSystemEntry Directory(AbsoluteVirtualPath path)
        => new(path, FileSystemEntryKind.Directory);

    public static FileSystemEntry Link(AbsoluteVirtualPath path)
        => new(path, FileSystemEntryKind.Link);

    public static FileSystemEntry Unsupported(string name)
    {
        ArgumentException.ThrowIfNullOrEmpty(name);

        return new FileSystemEntry(name);
    }
}
