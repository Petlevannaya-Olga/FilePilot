using FilePilot.Core.Connections;

namespace FilePilot.Core.Commands.Connection;

public sealed class ConnectFileSystemCommand : IFileSystemCommand
{
    private readonly FileSystemFactoryRegistry _factories;

    public string Address { get; }

    public string Mode { get; }

    public ConnectFileSystemCommand(
        string address,
        string mode,
        FileSystemFactoryRegistry factories)
    {
        ArgumentNullException.ThrowIfNull(factories);

        Address = address;
        Mode = mode;
        _factories = factories;
    }

    public void Execute(FileSystemSession session)
    {
        ArgumentNullException.ThrowIfNull(session);

        var factory = _factories.Get(Mode);
        session.Connect(factory, Address, Mode);
    }
}
