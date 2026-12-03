using FilePilot.Core.Connections;

namespace FilePilot.Core.Commands;

public interface IFileSystemCommand
{
    void Execute(FileSystemSession session);
}
