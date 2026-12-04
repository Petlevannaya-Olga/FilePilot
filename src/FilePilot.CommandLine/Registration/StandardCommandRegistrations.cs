using FilePilot.Core.Commands.Connection;
using FilePilot.Core.Connections;

namespace FilePilot.CommandLine.Registration;

public static class StandardCommandRegistrations
{
    public static void Register(
        CommandRegistry registry,
        FileSystemFactoryRegistry fileSystems)
    {
        ArgumentNullException.ThrowIfNull(registry);
        ArgumentNullException.ThrowIfNull(fileSystems);

        registry.Register(CreateConnect(fileSystems));
    }

    private static CommandRegistration CreateConnect(FileSystemFactoryRegistry fileSystems)
    {
        return CommandRegistrationBuilder
            .For("connect", (string address, string mode) =>
                new ConnectFileSystemCommand(address, mode, fileSystems))
            .Required("Address")
            .OptionalFlag("-m", "local", name: "Mode")
            .Build();
    }
}
