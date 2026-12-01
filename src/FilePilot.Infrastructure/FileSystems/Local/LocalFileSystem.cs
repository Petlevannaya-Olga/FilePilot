using FilePilot.Core.Abstractions;
using FilePilot.Core.FileSystems;
using FilePilot.Core.Paths;

namespace FilePilot.Infrastructure.FileSystems.Local;

public sealed class LocalFileSystem : IFileSystemResource
{
    private readonly LocalPathGuard _guard;
    private bool _disposed;

    internal LocalFileSystem(LocalPathGuard guard)
    {
        ArgumentNullException.ThrowIfNull(guard);
        _guard = guard;
    }

    public void EnsureDirectoryExists(AbsoluteVirtualPath path)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        throw new NotImplementedException();
    }

    public IEnumerable<FileSystemEntry> EnumerateEntries(
        AbsoluteVirtualPath directory)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        throw new NotImplementedException();
    }

    public Stream OpenRead(AbsoluteVirtualPath path)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        throw new NotImplementedException();
    }

    public void CopyFile(
        AbsoluteVirtualPath source,
        AbsoluteVirtualPath destination)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        throw new NotImplementedException();
    }

    public void MoveFile(
        AbsoluteVirtualPath source,
        AbsoluteVirtualPath destination)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        throw new NotImplementedException();
    }

    public void DeleteFile(AbsoluteVirtualPath path)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        throw new NotImplementedException();
    }

    public void Dispose()
    {
        _disposed = true;
    }
}
