namespace FilePilot.Core.Abstractions;

public interface IFileSystemFactory
{
    IFileSystem Create(string address);
}
