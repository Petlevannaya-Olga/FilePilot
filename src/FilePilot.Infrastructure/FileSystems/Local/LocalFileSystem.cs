using FilePilot.Core.Abstractions;

namespace FilePilot.Infrastructure.FileSystems.Local;

public sealed class LocalFileSystem : IFileSystemResource
{
    public string Root { get; }

    internal LocalFileSystem(string root)
    {
        Root = root;
    }

    public void Dispose()
    {
    }
}