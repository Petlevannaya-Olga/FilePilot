using FilePilot.Core.Abstractions;
using FilePilot.Core.Exceptions;

namespace FilePilot.Infrastructure.FileSystems.Local;

public sealed class LocalFileSystemFactory : IFileSystemFactory
{
    public IFileSystemResource Create(string address)
    {
        ArgumentNullException.ThrowIfNull(address);
        ValidateAddress(address);

        try
        {
            var root = NormalizeAddress(address);

            var guard = new LocalPathGuard(root);
            guard.ValidateConnectionRoot();

            return new LocalFileSystem(guard);
        }
        catch (UnauthorizedAccessException ex)
        {
            throw new AccessDeniedException($"Нет доступа к '{address}'.", ex);
        }
        catch (DirectoryNotFoundException ex)
        {
            throw new DirectoryEntryNotFoundException($"Каталог '{address}' не найден.", ex);
        }
        catch (FileNotFoundException ex)
        {
            throw new DirectoryEntryNotFoundException($"Каталог '{address}' не найден.", ex);
        }
        catch (IOException ex)
        {
            throw new FileSystemOperationException($"Не удалось подключиться к '{address}'.", ex);
        }
    }

    private static string NormalizeAddress(string address)
    {
        try
        {
            return Path.TrimEndingDirectorySeparator(Path.GetFullPath(address));
        }
        catch (ArgumentException ex)
        {
            throw new InvalidConnectionAddressException($"Некорректный адрес '{address}'.", ex);
        }
        catch (NotSupportedException ex)
        {
            throw new InvalidConnectionAddressException($"Адрес '{address}' не поддерживается.", ex);
        }
    }

    private static void ValidateAddress(string address)
    {
        if (string.IsNullOrWhiteSpace(address) ||
            address.Contains('\\', StringComparison.Ordinal) ||
            address.Contains('\0', StringComparison.Ordinal) ||
            address.StartsWith("//?/", StringComparison.Ordinal) ||
            address.StartsWith("//./", StringComparison.Ordinal) ||
            !Path.IsPathFullyQualified(address))
        {
            throw new InvalidConnectionAddressException(
                "Требуется абсолютный физический путь с разделителем '/'.");
        }
    }
}
