using FilePilot.Core.Abstractions;
using FilePilot.Core.Exceptions;

namespace FilePilot.Core.Connections;

/// <summary>
/// Владеет активной файловой системой. Вызовы выполняются последовательно.
/// </summary>
public sealed class FileSystemSession : IDisposable
{
    private FileSystemConnection? _activeConnection;
    private bool _disposed;

    public bool IsConnected => _activeConnection is not null;

    public FileSystemConnection GetRequiredConnection()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        return _activeConnection ?? throw new NotConnectedException(
            "Файловая система не подключена.");
    }

    public void Connect(
        IFileSystemFactory factory,
        string address,
        string mode)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        ValidateConnectionArguments(factory, address, mode);

        // Ошибка создания не меняет прежнее подключение.
        var next = CreateConnection(factory, address, mode);
        var previous = _activeConnection;
        _activeConnection = next;

        DisposeConnection(previous,
            "Новое подключение установлено, но не удалось освободить прежнюю файловую систему.");
    }

    public void Disconnect()
    {
        var old = GetRequiredConnection();
        _activeConnection = null;

        DisposeConnection(old,
            "Подключение отключено, но не удалось освободить файловую систему.");
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        var old = _activeConnection;
        _activeConnection = null;
        old?.DisposeResource();
    }

    private static void ValidateConnectionArguments(
        IFileSystemFactory factory,
        string address,
        string mode)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentException.ThrowIfNullOrWhiteSpace(mode);

        if (string.IsNullOrWhiteSpace(address))
        {
            throw new InvalidConnectionAddressException(
                "Адрес подключения не должен быть пустым.");
        }
    }

    private static FileSystemConnection CreateConnection(
        IFileSystemFactory factory, string address, string mode)
    {
        var resource = factory.Create(address)
            ?? throw new InvalidOperationException("Фабрика вернула null.");

        return new FileSystemConnection(resource, address, mode);
    }

    private static void DisposeConnection(FileSystemConnection? connection, string errorMessage)
    {
        try
        {
            connection?.DisposeResource();
        }
        catch (FileSystemException ex)
        {
            throw new FileSystemOperationException(errorMessage, ex);
        }
    }
}
