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
        return ResolveCore(path, requireTargetDirectory: false);
    }

    public void Navigate(VirtualPath path)
    {
        CurrentPath = ResolveCore(path, requireTargetDirectory: true);
    }

    private AbsoluteVirtualPath ResolveCore(
        VirtualPath path,
        bool requireTargetDirectory)
    {
        var resolution = VirtualPathResolver.Resolve(path, CurrentPath);

        var required = resolution.RequiredDirectories;

        foreach (var directory in required)
        {
            FileSystem.EnsureDirectoryExists(directory);
        }

        if (requireTargetDirectory &&
            (required.Count == 0 || required[^1] != resolution.Target))
        {
            FileSystem.EnsureDirectoryExists(resolution.Target);
        }

        return resolution.Target;
    }
}
