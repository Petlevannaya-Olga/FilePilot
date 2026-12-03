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
        var fileSystems = new FileSystemFactoryRegistry();
        fileSystems.Register("local", new LocalFileSystemFactory());

        var commands = new CommandRegistry();
        StandardCommandDefinitions.Register(commands, fileSystems);

        var resolver = new CommandResolver(commands.Definitions);
        var factory = new FileSystemCommandFactory(commands.Factories);
        var parser = new CommandParser(resolver, factory);
        return new ConsoleApplication(parser, input, output, error, showInteractiveUi);
    }
}
