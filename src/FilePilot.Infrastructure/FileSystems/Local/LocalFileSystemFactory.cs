using FilePilot.Core.Abstractions;
using FilePilot.Core.Exceptions;
using FilePilot.Core.Policies.Connections;

namespace FilePilot.Infrastructure.FileSystems.Local;

public sealed class LocalFileSystemFactory : IFileSystemFactory
{
    private readonly IConnectionAddressPolicy[] _addressPolicies;

    public LocalFileSystemFactory()
        : this([])
    {
    }

    public LocalFileSystemFactory(IEnumerable<IConnectionAddressPolicy> addressPolicies)
    {
        ArgumentNullException.ThrowIfNull(addressPolicies);

        _addressPolicies = addressPolicies.ToArray();

        foreach (var policy in _addressPolicies)
        {
            if (policy is null)
            {
                throw new ArgumentException(
                    "Коллекция политик не должна содержать null.",
                    nameof(addressPolicies));
            }
        }
    }

    public IFileSystemResource Create(string address)
    {
        ValidateAddress(address);
        ApplyAddressPolicies(address);

        return OpenConnection(address);
    }

    private static LocalFileSystem OpenConnection(string address)
    {
        try
        {
            var root = NormalizeAddress(address);

            if (!Directory.Exists(root))
            {
                throw new InvalidConnectionAddressException($"Каталог '{root}' не существует или недоступен.");
            }

            return new LocalFileSystem(root);
        }
        catch (UnauthorizedAccessException ex)
        {
            throw new AccessDeniedException($"Нет доступа к '{address}'.", ex);
        }
        catch (IOException ex)
        {
            throw new FileSystemOperationException($"Не удалось подключиться к '{address}'.", ex);
        }
    }

    private void ApplyAddressPolicies(string address)
    {
        foreach (var policy in _addressPolicies)
        {
            policy.Validate(address);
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
        if (string.IsNullOrWhiteSpace(address))
        {
            throw new InvalidConnectionAddressException("Адрес подключения не должен быть пустым.");
        }

        if (address.Contains('\\', StringComparison.Ordinal))
        {
            throw new InvalidConnectionAddressException("Используйте разделитель '/' в адресе подключения.");
        }

        if (address.StartsWith("//?/", StringComparison.Ordinal) ||
            address.StartsWith("//./", StringComparison.Ordinal))
        {
            throw new InvalidConnectionAddressException("Специальные пути устройств не поддерживаются.");
        }

        // Проверяет, что путь полностью определенный
        // Полный и не зависит от текущей папки, абсолютный путь
        if (!Path.IsPathFullyQualified(address))
        {
            throw new InvalidConnectionAddressException("Требуется абсолютный физический путь.");
        }
    }
}
