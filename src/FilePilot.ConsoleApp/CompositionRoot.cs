using FilePilot.CommandLine.Registration;
using FilePilot.ConsoleApp.Presentation;
using FilePilot.Infrastructure.FileSystems.Local;
using Spectre.Console;

namespace FilePilot.ConsoleApp;

public static class CompositionRoot
{
    public static ConsoleApplication Create() => ConfigureApplication()
        .ConfigureConsole(console => console
            .UseSystemStreams()
            .DetectInteractiveMode()
            .DetectAnsiSupport()
            .UseTheme(ConsoleTheme.Default))
        .Build();

    public static ConsoleApplication Create(
        TextReader input,
        IAnsiConsole output,
        IAnsiConsole error,
        bool showInteractiveUi) => ConfigureApplication()
        .ConfigureConsole(console => console
            .UseConsoles(input, output, error)
            .ShowInteractiveUi(showInteractiveUi))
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
