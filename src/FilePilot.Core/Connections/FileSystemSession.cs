using FilePilot.Core.Abstractions;
using FilePilot.Core.Exceptions;

namespace FilePilot.Core.Connections;

/// <summary>
/// Владеет активной файловой системой. Вызовы выполняются последовательно.
/// </summary>
public sealed class FileSystemSession : IDisposable
{
    private (FileSystemConnection Connection, IFileSystemResource Resource)? _active;
    private bool _disposed;

    public bool IsConnected => _active is not null;

    public FileSystemConnection GetRequiredConnection()
    {
        return GetRequiredActive().Connection;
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
        var previous = _active;
        _active = next;

        DisposeResource(previous?.Resource,
            "Новое подключение установлено, но не удалось освободить прежнюю файловую систему.");
    }

    public void Disconnect()
    {
        var old = GetRequiredActive();
        _active = null;

        DisposeResource(old.Resource,
            "Подключение отключено, но не удалось освободить файловую систему.");
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        var old = _active;
        _active = null;
        old?.Resource.Dispose();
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

    private static (FileSystemConnection Connection, IFileSystemResource Resource)
        CreateConnection(IFileSystemFactory factory, string address, string mode)
    {
        var resource = factory.Create(address)
            ?? throw new InvalidOperationException("Фабрика вернула null.");

        var connection = new FileSystemConnection(resource, address, mode);
        return (connection, resource);
    }

    private static void DisposeResource(IFileSystemResource? resource, string errorMessage)
    {
        try
        {
            resource?.Dispose();
        }
        catch (FileSystemException ex)
        {
            throw new FileSystemOperationException(errorMessage, ex);
        }
    }

    private (FileSystemConnection Connection, IFileSystemResource Resource)
        GetRequiredActive()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        return _active ?? throw new NotConnectedException(
            "Файловая система не подключена.");
    }
}
