using FilePilot.CommandLine.Conversion;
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

    private static CommandRegistration CreateConnect(
        FileSystemFactoryRegistry fileSystems)
    {
        return new CommandRegistrationBuilder("connect")
            .Required("Address", ArgumentConverters.ToText, out var address)
            .OptionalFlag("-m", ArgumentConverters.ToText, "local", out var mode, name: "Mode")
            .Build(args => new ConnectFileSystemCommand(
                args.Get(address),
                args.Get(mode),
                fileSystems));
    }
}
