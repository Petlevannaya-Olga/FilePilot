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
        return Create(input, output, error, new ConsoleApplicationOptions
        {
            ShowInteractiveUi = showInteractiveUi,
            UseOutputColors = useOutputColors,
            UseErrorColors = useErrorColors,
        });
    }

    public static ConsoleApplication Create(
        TextReader input,
        TextWriter output,
        TextWriter error,
        ConsoleApplicationOptions options)
    {
        var fileSystems = new FileSystemFactoryRegistry()
            .Register("local", LocalFileSystemBuilder
                .Default()
                .Build());

        var commands = new CommandRegistry()
            .RegisterStandard(fileSystems);

        var parser = CommandParser.From(commands);

        return new ConsoleApplication(
            parser, input, output, error, options);
    }
}
