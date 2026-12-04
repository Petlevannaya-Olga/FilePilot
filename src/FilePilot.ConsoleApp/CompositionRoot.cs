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

        var resolver = CommandResolver.Create(StandardCommandRegistrations.Create(fileSystems));
        var parser = CommandParser.Create(resolver);
        return new ConsoleApplication(parser, input, output, error, showInteractiveUi);
    }
}
