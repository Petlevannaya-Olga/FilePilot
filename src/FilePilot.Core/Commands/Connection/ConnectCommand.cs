using FilePilot.Core.Connections;
using FilePilot.Core.Exceptions;

namespace FilePilot.Core.Commands.Connection;

public sealed class ConnectCommand : ICommand
{
    private readonly FileSystemFactoryRegistry _factories;

    public string Address { get; }

    public string Mode { get; }

    public ConnectCommand(
        string address,
        string mode,
        FileSystemFactoryRegistry factories)
    {
        ArgumentNullException.ThrowIfNull(factories);

        if (string.IsNullOrWhiteSpace(address))
        {
            throw new InvalidConnectionAddressException("Адрес подключения не указан.");
        }

        if (string.IsNullOrWhiteSpace(mode))
        {
            throw new UnsupportedFileSystemException("Режим файловой системы не указан.");
        }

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
