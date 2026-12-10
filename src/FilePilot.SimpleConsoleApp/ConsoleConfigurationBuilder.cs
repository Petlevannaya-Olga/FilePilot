using FilePilot.SimpleConsoleApp.Presentation;

namespace FilePilot.SimpleConsoleApp;

public sealed class ConsoleConfigurationBuilder
{
    private ConsoleConfigurationBuilder()
    {
    }

    internal TextReader Input { get; private set; } = Console.In;

    internal TextWriter Output { get; private set; } = Console.Out;

    internal TextWriter Error { get; private set; } = Console.Error;

    internal ConsoleApplicationOptions Options { get; private set; }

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
        Output = output;
        Error = error;
        return this;
    }

    public ConsoleConfigurationBuilder DetectInteractiveMode()
    {
        var isInteractive = ReferenceEquals(Input, Console.In) &&
                            ReferenceEquals(Output, Console.Out) &&
                            !Console.IsInputRedirected &&
                            !Console.IsOutputRedirected;

        return ShowInteractiveUi(isInteractive);
    }

    public ConsoleConfigurationBuilder DetectColorSupport() => this
        .UseOutputColors(ReferenceEquals(Output, Console.Out) && !Console.IsOutputRedirected)
        .UseErrorColors(ReferenceEquals(Error, Console.Error) && !Console.IsErrorRedirected);

    public ConsoleConfigurationBuilder ShowInteractiveUi(bool enabled = true)
    {
        Options = Options with { ShowInteractiveUi = enabled };
        return this;
    }

    public ConsoleConfigurationBuilder UseOutputColors(bool enabled = true)
    {
        Options = Options with { UseOutputColors = enabled };
        return this;
    }

    public ConsoleConfigurationBuilder UseErrorColors(bool enabled = true)
    {
        Options = Options with { UseErrorColors = enabled };
        return this;
    }

    public ConsoleConfigurationBuilder UseOptions(ConsoleApplicationOptions options)
    {
        Options = options;
        return this;
    }

    public ConsoleConfigurationBuilder UseTheme(ConsoleTheme theme)
    {
        ArgumentNullException.ThrowIfNull(theme);
        Theme = theme;
        return this;
    }
}
