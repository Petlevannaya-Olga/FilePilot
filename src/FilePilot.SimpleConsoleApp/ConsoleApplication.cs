using FilePilot.CommandLine.Parsing;
using FilePilot.Core.Connections;
using FilePilot.Core.Exceptions;
using FilePilot.SimpleConsoleApp.Presentation;

namespace FilePilot.SimpleConsoleApp;

public sealed class ConsoleApplication
{
    private readonly CommandParser _parser;
    private readonly TextReader _input;
    private readonly ColoredConsoleWriter _output;
    private readonly ColoredConsoleWriter _error;
    private readonly bool _showInteractiveUi;

    public ConsoleApplication(
        CommandParser parser,
        TextReader input,
        TextWriter output,
        TextWriter error,
        bool showInteractiveUi,
        bool useOutputColors = false,
        bool useErrorColors = false)
        : this(parser, input, output, error, new ConsoleApplicationOptions
        {
            ShowInteractiveUi = showInteractiveUi,
            UseOutputColors = useOutputColors,
            UseErrorColors = useErrorColors,
        })
    {
    }

    public ConsoleApplication(
        CommandParser parser,
        TextReader input,
        TextWriter output,
        TextWriter error,
        ConsoleApplicationOptions options)
    {
        ArgumentNullException.ThrowIfNull(parser);
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(output);
        ArgumentNullException.ThrowIfNull(error);

        _parser = parser;
        _input = input;
        _output = new ColoredConsoleWriter(output, options.UseOutputColors);
        _error = new ColoredConsoleWriter(error, options.UseErrorColors);
        _showInteractiveUi = options.ShowInteractiveUi;
    }

    public void Run()
    {
        using var session = new FileSystemSession();

        if (_showInteractiveUi)
            WriteWelcome();

        while (true)
        {
            if (_showInteractiveUi)
                WritePrompt(session);

            var line = _input.ReadLine();
            if (line is null)
                break;
            if (string.IsNullOrWhiteSpace(line))
                continue;

            ExecuteCommand(line, session);
        }
    }

    private void WriteWelcome()
    {
        _output
            .WriteLine("========================================", ConsoleTheme.Title)
            .WriteLine(" FILE PILOT | File System Manager", ConsoleTheme.Title)
            .WriteLine("========================================", ConsoleTheme.Title)
            .WriteLine("Введите команду для начала работы.", ConsoleTheme.Information)
            .WriteLine(string.Empty, ConsoleTheme.Information);
    }

    private void WritePrompt(FileSystemSession session)
    {
        if (!session.IsConnected)
        {
            _output.Write("disconnected> ", ConsoleTheme.Disconnected);
        }
        else
        {
            var path = session.GetRequiredConnection().CurrentPath.Value;
            _output.Write($"{DisplayTextEscaper.Escape(path)}> ", ConsoleTheme.Connected);
        }
    }

    private void ExecuteCommand(string line, FileSystemSession session)
    {
        try
        {
            var command = _parser.Parse(line);
            command.Execute(session);
        }
        catch (FilePilotException ex)
        {
            _error.WriteLine($"Ошибка: {DisplayTextEscaper.Escape(ex.Message)}", ConsoleTheme.Error);
        }
    }
}
