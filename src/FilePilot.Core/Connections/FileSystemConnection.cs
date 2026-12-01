using FilePilot.Core.Abstractions;
using FilePilot.Core.Paths;

namespace FilePilot.Core.Connections;

/// <summary>Контекст подключения. Файловой системой владеет сессия.</summary>
public sealed class FileSystemConnection
{
    public IFileSystem FileSystem { get; }

    public string Address { get; }

    public string Mode { get; }

    public AbsoluteVirtualPath CurrentPath { get; private set; }
        = AbsoluteVirtualPath.Root;

    internal FileSystemConnection(
        IFileSystem fileSystem,
        string address,
        string mode)
    {
        ArgumentNullException.ThrowIfNull(fileSystem);
        ArgumentException.ThrowIfNullOrWhiteSpace(address);
        ArgumentException.ThrowIfNullOrWhiteSpace(mode);

        FileSystem = fileSystem;
        Address = address;
        Mode = mode;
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
        PathResolution resolution =
            VirtualPathResolver.Resolve(path, CurrentPath);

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
