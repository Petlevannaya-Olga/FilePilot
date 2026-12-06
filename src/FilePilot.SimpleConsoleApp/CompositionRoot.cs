using FilePilot.CommandLine.Parsing;
using FilePilot.CommandLine.Registration;
using FilePilot.Core.Connections;
using FilePilot.Infrastructure.FileSystems.Local;

namespace FilePilot.SimpleConsoleApp;

public static class CompositionRoot
{
    public static ConsoleApplication Create(
        TextReader input,
        TextWriter output,
        TextWriter error,
        bool showInteractiveUi,
        bool useOutputColors = false,
        bool useErrorColors = false)
    {
        var fileSystems = new FileSystemFactoryRegistry();
        fileSystems.Register("local", new LocalFileSystemFactory());

        var commands = new CommandRegistry();
        StandardCommandRegistrations.Register(commands, fileSystems);

        var resolver = new CommandResolver(commands);
        var parser = CommandParser.Create(resolver);
        return new ConsoleApplication(
            parser, input, output, error, showInteractiveUi,
            useOutputColors, useErrorColors);
    }
}
