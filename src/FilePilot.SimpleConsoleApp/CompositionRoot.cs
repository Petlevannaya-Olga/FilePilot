using FilePilot.CommandLine.Registration;
using FilePilot.Infrastructure.FileSystems.Local;
using FilePilot.SimpleConsoleApp.Presentation;

namespace FilePilot.SimpleConsoleApp;

public static class CompositionRoot
{
    public static ConsoleApplication Create() => ConfigureApplication()
        .ConfigureConsole(console => console
            .UseSystemStreams()
            .DetectInteractiveMode()
            .DetectColorSupport()
            .UseTheme(ConsoleTheme.Default))
        .Build();

    public static ConsoleApplication Create(
        TextReader input,
        TextWriter output,
        TextWriter error,
        ConsoleApplicationOptions options) => ConfigureApplication()
        .ConfigureConsole(console => console
            .UseStreams(input, output, error)
            .UseOptions(options))
        .Build();

    private static ConsoleApplicationBuilder ConfigureApplication() => ConsoleApplicationBuilder
        .Default()
        .ConfigureFileSystems(fileSystems => fileSystems
            .Register("local", LocalFileSystemBuilder
                .Default()
                .Build()))
        .ConfigureCommands((commands, fileSystems) => commands
            .RegisterStandard(fileSystems));
}
