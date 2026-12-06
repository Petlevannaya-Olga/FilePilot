using FilePilot.CommandLine.Parsing;
using FilePilot.CommandLine.Registration;
using FilePilot.Core.Connections;
using FilePilot.Infrastructure.FileSystems.Local;
using Spectre.Console;

namespace FilePilot.ConsoleApp;

public static class CompositionRoot
{
    public static ConsoleApplication Create(
        TextReader input,
        IAnsiConsole output,
        IAnsiConsole error,
        bool showInteractiveUi)
    {
        var fileSystems = new FileSystemFactoryRegistry()
            .Register("local", LocalFileSystemBuilder
                .Default()
                .Build());

        var commands = new CommandRegistry();
        StandardCommandRegistrations.Register(commands, fileSystems);

        var resolver = new CommandResolver(commands);
        var parser = CommandParser.Create(resolver);
        return new ConsoleApplication(parser, input, output, error, showInteractiveUi);
    }
}
