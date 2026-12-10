using FilePilot.CommandLine.Parsing;
using FilePilot.CommandLine.Registration;
using FilePilot.Core.Connections;

namespace FilePilot.ConsoleApp;

public sealed class ConsoleApplicationBuilder
{
    private readonly List<Action<FileSystemFactoryRegistry>> _fileSystemConfigurations = [];
    private readonly List<Action<CommandRegistry, FileSystemFactoryRegistry>> _commandConfigurations = [];
    private readonly List<Action<ConsoleConfigurationBuilder>> _consoleConfigurations = [];

    private ConsoleApplicationBuilder()
    {
    }

    public static ConsoleApplicationBuilder Default() => new();

    public ConsoleApplicationBuilder ConfigureFileSystems(Action<FileSystemFactoryRegistry> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);
        _fileSystemConfigurations.Add(configure);
        return this;
    }

    public ConsoleApplicationBuilder ConfigureCommands(
        Action<CommandRegistry, FileSystemFactoryRegistry> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);
        _commandConfigurations.Add(configure);
        return this;
    }

    public ConsoleApplicationBuilder ConfigureConsole(Action<ConsoleConfigurationBuilder> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);
        _consoleConfigurations.Add(configure);
        return this;
    }

    public ConsoleApplication Build()
    {
        // Сначала создаём файловые системы, затем зависимые от них команды.
        // Каждый вызов Build создаёт собственные реестры и настройки.
        var fileSystems = new FileSystemFactoryRegistry();
        foreach (var configure in _fileSystemConfigurations)
            configure(fileSystems);

        var commands = new CommandRegistry();
        foreach (var configure in _commandConfigurations)
            configure(commands, fileSystems);

        var console = ConsoleConfigurationBuilder.Default();
        foreach (var configure in _consoleConfigurations)
            configure(console);

        return new ConsoleApplication(
            CommandParser.From(commands),
            console.Input,
            console.CreateOutput(),
            console.CreateError(),
            console.IsInteractive,
            console.Theme);
    }
}
