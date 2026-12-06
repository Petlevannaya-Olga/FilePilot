using FilePilot.Core.Abstractions;
using FilePilot.Core.Paths;

namespace FilePilot.Core.Connections;

/// <summary>Контекст подключения. Файловой системой владеет сессия.</summary>
public sealed class FileSystemConnection
{
    public IFileSystem FileSystem { get; }

    public string Address { get; }

    public string Mode { get; }

    public AbsoluteVirtualPath CurrentPath { get; private set; } = AbsoluteVirtualPath.Root;

    internal FileSystemConnection(
        IFileSystem fileSystem,
        string address,
        string mode)
    {
        FileSystem = fileSystem;
        Address = address;
        Mode = mode;
    }

    public AbsoluteVirtualPath Resolve(VirtualPath path)
    {
        return ResolveAndValidateDirectories(path).Target;
    }

    public void Navigate(VirtualPath path)
    {
        var resolution = ResolveAndValidateDirectories(path);
        var required = resolution.RequiredDirectories;

        if (required.Count == 0 || required[^1] != resolution.Target)
        {
            FileSystem.EnsureDirectoryExists(resolution.Target);
        }

        CurrentPath = resolution.Target;
    }

    private PathResolution ResolveAndValidateDirectories(VirtualPath path)
    {
        var resolution = VirtualPathResolver.Resolve(path, CurrentPath);

        foreach (var directory in resolution.RequiredDirectories)
        {
            FileSystem.EnsureDirectoryExists(directory);
        }

        return resolution;
    }
}
