using FilePilot.ConsoleApp.Presentation;
using Spectre.Console;

namespace FilePilot.ConsoleApp;

public sealed class ConsoleConfigurationBuilder
{
    private TextWriter _output = Console.Out;
    private TextWriter _error = Console.Error;
    private IAnsiConsole? _outputConsole;
    private IAnsiConsole? _errorConsole;
    private AnsiSupport _outputAnsi = AnsiSupport.No;
    private AnsiSupport _errorAnsi = AnsiSupport.No;

    private ConsoleConfigurationBuilder()
    {
    }

    internal TextReader Input { get; private set; } = Console.In;

    internal bool IsInteractive { get; private set; }

    internal ConsoleTheme Theme { get; private set; } = ConsoleTheme.Default;

    public static ConsoleConfigurationBuilder Default() => new();

    public ConsoleConfigurationBuilder UseSystemStreams() =>
        UseStreams(Console.In, Console.Out, Console.Error);

    public ConsoleConfigurationBuilder UseStreams(TextReader input, TextWriter output, TextWriter error)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(output);
        ArgumentNullException.ThrowIfNull(error);

        Input = input;
        _output = output;
        _error = error;
        _outputConsole = null;
        _errorConsole = null;
        return this;
    }

    public ConsoleConfigurationBuilder UseConsoles(TextReader input, IAnsiConsole output, IAnsiConsole error)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(output);
        ArgumentNullException.ThrowIfNull(error);

        Input = input;
        _outputConsole = output;
        _errorConsole = error;
        return this;
    }

    public ConsoleConfigurationBuilder DetectInteractiveMode()
    {
        var isInteractive = _outputConsole is null &&
                            ReferenceEquals(Input, Console.In) &&
                            ReferenceEquals(_output, Console.Out) &&
                            !Console.IsInputRedirected &&
                            !Console.IsOutputRedirected;

        return ShowInteractiveUi(isInteractive);
    }

    public ConsoleConfigurationBuilder ShowInteractiveUi(bool enabled = true)
    {
        IsInteractive = enabled;
        return this;
    }

    public ConsoleConfigurationBuilder DetectAnsiSupport() => this
        .UseOutputAnsi(ReferenceEquals(_output, Console.Out) && !Console.IsOutputRedirected
            ? AnsiSupport.Detect
            : AnsiSupport.No)
        .UseErrorAnsi(ReferenceEquals(_error, Console.Error) && !Console.IsErrorRedirected
            ? AnsiSupport.Detect
            : AnsiSupport.No);

    public ConsoleConfigurationBuilder UseOutputAnsi(AnsiSupport support)
    {
        EnsureStreamConfiguration();
        _outputAnsi = support;
        return this;
    }

    public ConsoleConfigurationBuilder UseErrorAnsi(AnsiSupport support)
    {
        EnsureStreamConfiguration();
        _errorAnsi = support;
        return this;
    }

    public ConsoleConfigurationBuilder UseTheme(ConsoleTheme theme)
    {
        ArgumentNullException.ThrowIfNull(theme);
        Theme = theme;
        return this;
    }

    internal IAnsiConsole CreateOutput() => _outputConsole ?? CreateConsole(_output, _outputAnsi);

    internal IAnsiConsole CreateError() => _errorConsole ?? CreateConsole(_error, _errorAnsi);

    private void EnsureStreamConfiguration()
    {
        if (_outputConsole is not null || _errorConsole is not null)
            throw new InvalidOperationException("ANSI support must be configured on the supplied consoles.");
    }

    private static IAnsiConsole CreateConsole(TextWriter writer, AnsiSupport support) =>
        AnsiConsole.Create(new AnsiConsoleSettings
        {
            Out = new AnsiConsoleOutput(writer),
            Ansi = support,
        });
}
