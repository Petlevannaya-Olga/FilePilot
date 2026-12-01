using FilePilot.Core.Paths;

namespace FilePilot.Core.FileSystems;

public sealed record FileSystemEntry
{
    public AbsoluteVirtualPath? Path { get; }

    public FileSystemEntryKind Kind { get; }

    public string? UnsupportedName { get; }

    public FileSystemEntry(AbsoluteVirtualPath path, FileSystemEntryKind kind)
    {
        ArgumentNullException.ThrowIfNull(path);

        if (kind is not (
            FileSystemEntryKind.File or
            FileSystemEntryKind.Directory or
            FileSystemEntryKind.Link))
        {
            throw new ArgumentException(
                "Недопустимый тип элемента. Для неподдерживаемого объекта используйте Unsupported().",
                nameof(kind));
        }

        Path = path;
        Kind = kind;
    }

    private FileSystemEntry(string name)
    {
        UnsupportedName = name;
        Kind = FileSystemEntryKind.Unsupported;
    }

    public static FileSystemEntry Unsupported(string name)
    {
        ArgumentException.ThrowIfNullOrEmpty(name);

        return new FileSystemEntry(name);
    }
}
