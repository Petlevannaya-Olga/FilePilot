using FilePilot.Core.Exceptions;

namespace FilePilot.Infrastructure.FileSystems.Local;

internal static class LocalPathSegmentValidator
{
    private static readonly char[] _invalidNameChars = Path.GetInvalidFileNameChars();

    private static readonly HashSet<string> _reservedWindowsNames = new(StringComparer.OrdinalIgnoreCase)
    {
        "CON", "PRN", "AUX", "NUL", "CONIN$", "CONOUT$"
    };

    public static void Validate(string segment)
    {
        if (segment.IndexOfAny(_invalidNameChars) >= 0)
        {
            throw new InvalidFileSystemPathException(
                $"Недопустимое имя для локальной ФС: '{segment}'.");
        }

        if (OperatingSystem.IsWindows())
        {
            ValidateWindowsName(segment);
        }
    }

    private static void ValidateWindowsName(string segment)
    {
        if (segment is [.., '.' or ' '])
        {
            throw new InvalidFileSystemPathException(
                $"Недопустимое имя Windows: '{segment}'.");
        }

        if (IsReservedWindowsName(segment))
        {
            throw new InvalidFileSystemPathException(
                $"Зарезервированное имя Windows: '{segment}'.");
        }
    }

    private static bool IsReservedWindowsName(string segment)
    {
        var dot = segment.IndexOf('.');
        var device = (dot < 0 ? segment : segment[..dot]).TrimEnd(' ');

        return _reservedWindowsNames.Contains(device) || IsWindowsPortName(device);
    }

    private static bool IsWindowsPortName(string device) =>
        device.Length == 4 &&
        (device.StartsWith("COM", StringComparison.OrdinalIgnoreCase) ||
         device.StartsWith("LPT", StringComparison.OrdinalIgnoreCase)) &&
        "123456789¹²³".Contains(device[3]);
}
