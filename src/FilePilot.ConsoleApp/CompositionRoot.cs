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
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(output);
        ArgumentNullException.ThrowIfNull(error);

        var fileSystems = new FileSystemFactoryRegistry();
        fileSystems.Register("local", new LocalFileSystemFactory());

        var commands = new CommandRegistry();
        StandardCommandDefinitions.Register(commands, fileSystems);

        var parser = new CommandParser(commands);
        return new ConsoleApplication(parser, input, output, error, showInteractiveUi);
    }
}
