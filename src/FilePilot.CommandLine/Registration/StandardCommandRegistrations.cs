using FilePilot.Core.Commands.Connection;
using FilePilot.Core.Connections;

namespace FilePilot.CommandLine.Registration;

public static class StandardCommandRegistrations
{
    // Отделили реестр от конфигурации стандартного набора команд
    public static CommandRegistry RegisterStandard(
        this CommandRegistry registry,
        FileSystemFactoryRegistry fileSystems)
    {
        ArgumentNullException.ThrowIfNull(registry);
        ArgumentNullException.ThrowIfNull(fileSystems);

        return registry
            .Register(CreateConnect(fileSystems))
            .Register(CreateDisconnect());
    }

    private static CommandRegistration CreateConnect(FileSystemFactoryRegistry fileSystems)
    {
        return CommandRegistrationBuilder
            .For("connect")
            .Required("Address")
            .OptionalFlag("-m", "local", name: "Mode")
            .Build((address, mode) => new ConnectFileSystemCommand(address, mode, fileSystems));
    }

    private static CommandRegistration CreateDisconnect()
    {
        return CommandRegistrationBuilder
            .For("disconnect")
            .Build(() => new DisconnectFileSystemCommand());
    }
}
