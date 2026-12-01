using FilePilot.Core.Connections;

namespace FilePilot.Core.Commands;

public interface ICommand
{
    void Execute(FileSystemSession session);
}
