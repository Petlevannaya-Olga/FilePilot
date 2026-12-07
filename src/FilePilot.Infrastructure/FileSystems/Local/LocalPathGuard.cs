using FilePilot.Core.Exceptions;

namespace FilePilot.Infrastructure.FileSystems.Local;

internal sealed class LocalPathGuard
{
    public string Root { get; }

    private LocalPathGuard(string root)
    {
        Root = root;
    }

    public static LocalPathGuard CreateValidated(string root)
    {
        var guard = new LocalPathGuard(root);
        guard.ValidateConnectionRoot();

        return guard;
    }

    private void ValidateConnectionRoot()
    {
        var volume = Path.GetPathRoot(Root)!;
        var current = volume;

        RequireDirectory(current);

        var segments = Root[volume.Length..].Split(
            Path.DirectorySeparatorChar,
            StringSplitOptions.RemoveEmptyEntries);

        foreach (var segment in segments)
        {
            LocalPathSegmentValidator.Validate(segment);

            current = Path.Combine(current, segment);

            RequireDirectory(current);
        }
    }

    private static FileAttributes ReadDirectoryAttributes(string path)
    {
        try
        {
            return File.GetAttributes(path);
        }
        catch (IOException ex) when (ex is FileNotFoundException or DirectoryNotFoundException)
        {
            throw new DirectoryEntryNotFoundException($"Каталог '{path}' не найден.", ex);
        }
        catch (ArgumentException ex)
        {
            throw new InvalidFileSystemPathException($"Недопустимый физический путь '{path}'.", ex);
        }
        catch (NotSupportedException ex)
        {
            throw new InvalidFileSystemPathException($"Физический путь '{path}' не поддерживается.", ex);
        }
    }

    private static void RejectLink(string path, FileAttributes attributes)
    {
        if (attributes.HasFlag(FileAttributes.ReparsePoint))
        {
            throw new LinkNotAllowedException($"Переход через ссылку или точку перенаправления запрещён: '{path}'.");
        }
    }

    private static void RequireDirectory(string path)
    {
        var attributes = ReadDirectoryAttributes(path);

        RejectLink(path, attributes);

        if (!attributes.HasFlag(FileAttributes.Directory))
        {
            throw new InvalidEntryTypeException($"'{path}' не является каталогом.");
        }
    }
}
