using FilePilot.CommandLine.Conversion;
using FilePilot.CommandLine.Definitions;
using FilePilot.CommandLine.Definitions.Arguments;
using FilePilot.Core.Commands.Connection;
using FilePilot.Core.Connections;

namespace FilePilot.CommandLine.Registration;

public static class StandardCommandDefinitions
{
    public static void Register(
        CommandRegistry registry,
        FileSystemFactoryRegistry fileSystems)
    {
        ArgumentNullException.ThrowIfNull(registry);
        ArgumentNullException.ThrowIfNull(fileSystems);

        var address = Argument.Required("Address", ArgumentConverters.ToText);
        var mode = Flag.Optional("-m", ArgumentConverters.ToText, "local", "Mode");

        var definition = new CommandDefinitionBuilder("connect")
            .Add(address)
            .Add(mode)
            .Build();

        registry.Register(definition,
            args => new ConnectFileSystemCommand(args.Get(address), args.Get(mode), fileSystems));
    }
}
