using FilePilot.Core.Abstractions;
using FilePilot.Core.Paths;

namespace FilePilot.Core.Connections;

/// <summary>Контекст подключения. Инкапсулирует ресурс, жизненным циклом которого управляет сессия.</summary>
public sealed class FileSystemConnection
{
    private readonly IFileSystemResource _resource;

    public IFileSystem FileSystem => _resource;

    public string Address { get; }

    public string Mode { get; }

    public AbsoluteVirtualPath CurrentPath { get; private set; } = AbsoluteVirtualPath.Root;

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

    public AbsoluteVirtualPath Resolve(VirtualPath path)
    {
        var resolution = VirtualPathResolver.Resolve(path, CurrentPath);

        EnsureRequiredDirectoriesExist(resolution);

        return resolution.Target;
    }

    public void Navigate(VirtualPath path)
    {
        var resolution = VirtualPathResolver.Resolve(path, CurrentPath);

        EnsureRequiredDirectoriesExist(resolution);
        EnsureTargetDirectoryExists(resolution);

        CurrentPath = resolution.Target;
    }

    private void EnsureRequiredDirectoriesExist(PathResolution resolution)
    {
        foreach (var directory in resolution.RequiredDirectories)
        {
            FileSystem.EnsureDirectoryExists(directory);
        }
    }

    private void EnsureTargetDirectoryExists(PathResolution resolution)
    {
        var required = resolution.RequiredDirectories;

        if (required.Count == 0 || required[^1] != resolution.Target)
        {
            FileSystem.EnsureDirectoryExists(resolution.Target);
        }
    }
}
