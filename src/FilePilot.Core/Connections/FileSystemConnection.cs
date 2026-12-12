using FilePilot.Core.Abstractions;

namespace FilePilot.Core.Connections;

/// <summary>Контекст подключения. Инкапсулирует ресурс, жизненным циклом которого управляет сессия.</summary>
public sealed class FileSystemConnection
{
    private readonly IFileSystemResource _resource;

    public IFileSystem FileSystem => _resource;

    public string Address { get; }

    public string Mode { get; }

    internal FileSystemConnection(
        IFileSystemResource fileSystem,
        string address,
        string mode)
    {
        _resource = fileSystem;
        Address = address;
        Mode = mode;
    }

    internal void DisposeResource()
    {
        _resource.Dispose();
    }
}