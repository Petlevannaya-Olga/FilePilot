using FilePilot.Core.Exceptions;

namespace FilePilot.Infrastructure.FileSystems.Local;

internal sealed class LocalPathGuard
{
    private static readonly char[] InvalidNameChars =
        Path.GetInvalidFileNameChars();

    private readonly string[] _rootPrefixes;

    public string Root { get; }

    public LocalPathGuard(string root)
    {
        Root = root;

        var volume = Path.GetPathRoot(root) ?? throw new InvalidConnectionAddressException("Не определён корень диска.");

        var prefixes = new List<string> { volume };
        var current = volume;

        foreach (var segment in root[volume.Length..].Split(Path.DirectorySeparatorChar, StringSplitOptions.RemoveEmptyEntries))
        {
            ValidateSegment(segment);
            current = Path.Combine(current, segment);
            prefixes.Add(current);
        }

        _rootPrefixes = prefixes.ToArray();
    }

    public void ValidateConnectionRoot()
    {
        foreach (var prefix in _rootPrefixes)
        {
            CheckDirectory(prefix);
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

        if (segment.EndsWith('.') || segment.EndsWith(' ') ||
            segment.Contains(':'))
        {
            throw new InvalidFileSystemPathException(
                $"Недопустимое имя Windows: '{segment}'.");
        }

        var dot = segment.IndexOf('.');
        var device = (dot < 0
            ? segment.AsSpan()
            : segment.AsSpan(0, dot)).TrimEnd(' ');

        if (device.Equals("CON", StringComparison.OrdinalIgnoreCase) ||
            device.Equals("PRN", StringComparison.OrdinalIgnoreCase) ||
            device.Equals("AUX", StringComparison.OrdinalIgnoreCase) ||
            device.Equals("NUL", StringComparison.OrdinalIgnoreCase) ||
            device.Equals("CONIN$", StringComparison.OrdinalIgnoreCase) ||
            device.Equals("CONOUT$", StringComparison.OrdinalIgnoreCase) ||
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
