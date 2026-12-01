using FilePilot.Core.Abstractions;
using FilePilot.Core.Exceptions;

namespace FilePilot.Core.Connections;

/// <summary>
/// Владеет активной файловой системой. Вызовы выполняются последовательно.
/// </summary>
public sealed class FileSystemSession : IDisposable
{
    private FileSystemConnection? _connection;
    private bool _disposed;

    public bool IsConnected => _connection is not null;

    public FileSystemConnection GetRequiredConnection()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        return _connection ?? throw new NotConnectedException(
            "Файловая система не подключена.");
    }

    public void Connect(
        IFileSystemFactory factory,
        string address,
        string mode)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(address);
        ArgumentException.ThrowIfNullOrWhiteSpace(mode);

        if (string.IsNullOrWhiteSpace(address))
        {
            throw new InvalidConnectionAddressException(
                "Адрес подключения не должен быть пустым.");
        }

        // Ошибка создания не меняет прежнее подключение.
        IFileSystem fileSystem = factory.Create(address)
            ?? throw new InvalidOperationException("Фабрика вернула null.");

        var next = new FileSystemConnection(fileSystem, address, mode);
        FileSystemConnection? old = _connection;
        _connection = next;

        try
        {
            old?.FileSystem.Dispose();
        }
        catch (FileSystemException ex)
        {
            throw new FileSystemOperationException(
                "Новое подключение установлено, но не удалось освободить прежнюю файловую систему.", ex);
        }
    }

    public void Disconnect()
    {
        FileSystemConnection old = GetRequiredConnection();
        _connection = null;

        try
        {
            old.FileSystem.Dispose();
        }
        catch (FileSystemException ex)
        {
            throw new FileSystemOperationException(
                "Подключение отключено, но не удалось освободить файловую систему.", ex);
        }
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        FileSystemConnection? old = _connection;
        _connection = null;
        old?.FileSystem.Dispose();
    }
}
