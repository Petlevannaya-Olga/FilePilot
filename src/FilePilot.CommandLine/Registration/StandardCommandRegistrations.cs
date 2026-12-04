using FilePilot.Core.Commands.Connection;
using FilePilot.Core.Connections;
using static FilePilot.CommandLine.Arguments.Argument;

namespace FilePilot.CommandLine.Registration;

public static class StandardCommandRegistrations
{
    public static CommandRegistration[] Create(FileSystemFactoryRegistry fileSystems)
    {
        ArgumentNullException.ThrowIfNull(fileSystems);
        return [CreateConnect(fileSystems)];
    }

    private static CommandRegistration CreateConnect(FileSystemFactoryRegistry fileSystems)
    {
        return CommandRegistration
            .For("connect")
            .WithArguments(
                Required("Address"),
                OptionalFlag("-m", "Mode", "local"))
            .Build((address, mode) => new ConnectFileSystemCommand(address, mode, fileSystems));
    }
}
