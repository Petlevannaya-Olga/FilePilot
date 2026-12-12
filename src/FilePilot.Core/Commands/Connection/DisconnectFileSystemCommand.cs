using FilePilot.Core.Connections;

namespace FilePilot.Core.Commands.Connection;

public sealed class DisconnectFileSystemCommand : IFileSystemCommand
{
    public void Execute(FileSystemSession session)
    {
        ArgumentNullException.ThrowIfNull(session);

        session.Disconnect();
    }
}
