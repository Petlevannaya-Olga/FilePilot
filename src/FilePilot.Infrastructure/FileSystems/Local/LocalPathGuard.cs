using FilePilot.Core.Exceptions;

namespace FilePilot.Infrastructure.FileSystems.Local;

internal sealed class LocalPathGuard
{
    private static readonly char[] InvalidNameChars = Path.GetInvalidFileNameChars();

    private static readonly HashSet<string> ReservedWindowsNames = new(StringComparer.OrdinalIgnoreCase)
    {
        "CON", "PRN", "AUX", "NUL", "CONIN$", "CONOUT$"
    };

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
        // Root уже нормализован фабрикой из абсолютного пути.
        var volume = Path.GetPathRoot(Root)!;

        var current = volume;
        CheckDirectory(current);

        var segments = Root[volume.Length..].Split(
            Path.DirectorySeparatorChar, StringSplitOptions.RemoveEmptyEntries);

        foreach (var segment in segments)
        {
            ValidateSegment(segment);
            current = Path.Combine(current, segment);
            CheckDirectory(current);
        }
    }

    public static void ValidateSegment(string segment)
    {
        if (segment.IndexOfAny(InvalidNameChars) >= 0)
        {
            throw new InvalidFileSystemPathException(
                $"Недопустимое имя для локальной ФС: '{segment}'.");
        }

        if (!OperatingSystem.IsWindows())
        {
            return;
        }

        if (segment.EndsWith('.') || segment.EndsWith(' '))
        {
            throw new InvalidFileSystemPathException(
                $"Недопустимое имя Windows: '{segment}'.");
        }

        var dot = segment.IndexOf('.');
        var device = (dot < 0 ? segment : segment[..dot]).TrimEnd(' ');

        if (ReservedWindowsNames.Contains(device) ||
            (device.Length == 4 &&
             (device.StartsWith("COM", StringComparison.OrdinalIgnoreCase) ||
              device.StartsWith("LPT", StringComparison.OrdinalIgnoreCase)) &&
             "123456789¹²³".Contains(device[3])))
        {
            throw new InvalidFileSystemPathException($"Зарезервированное имя Windows: '{segment}'.");
        }
    }

    private static FileAttributes ReadDirectoryAttributes(string path)
    {
        try
        {
            return File.GetAttributes(path);
        }
        catch (FileNotFoundException ex)
        {
            throw new DirectoryEntryNotFoundException($"Каталог '{path}' не найден.", ex);
        }
        catch (DirectoryNotFoundException ex)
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
        if ((attributes & FileAttributes.ReparsePoint) != 0)
        {
            throw new LinkNotAllowedException($"Переход через ссылку или точку перенаправления запрещён: '{path}'.");
        }
    }

    private static void CheckDirectory(string path)
    {
        var attributes = ReadDirectoryAttributes(path);

        RejectLink(path, attributes);

        if ((attributes & FileAttributes.Directory) == 0)
        {
            throw new InvalidEntryTypeException($"'{path}' не является каталогом.");
        }
    }
}
