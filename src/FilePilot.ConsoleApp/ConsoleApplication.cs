using FilePilot.CommandLine.Parsing;
using FilePilot.ConsoleApp.Presentation;
using FilePilot.Core.Connections;
using FilePilot.Core.Exceptions;
using Spectre.Console;

namespace FilePilot.ConsoleApp;

public sealed class ConsoleApplication
{
    private readonly CommandParser _parser;
    private readonly TextReader _input;
    private readonly IAnsiConsole _output;
    private readonly IAnsiConsole _error;
    private readonly bool _showInteractiveUi;
    private readonly ConsoleTheme _theme;

    public ConsoleApplication(
        CommandParser parser,
        TextReader input,
        IAnsiConsole output,
        IAnsiConsole error,
        bool showInteractiveUi)
        : this(parser, input, output, error, showInteractiveUi, ConsoleTheme.Default)
    {
    }

    public ConsoleApplication(
        CommandParser parser,
        TextReader input,
        IAnsiConsole output,
        IAnsiConsole error,
        bool showInteractiveUi,
        ConsoleTheme theme)
    {
        ArgumentNullException.ThrowIfNull(parser);
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(output);
        ArgumentNullException.ThrowIfNull(error);
        ArgumentNullException.ThrowIfNull(theme);

        _parser = parser;
        _input = input;
        _output = output;
        _error = error;
        _showInteractiveUi = showInteractiveUi;
        _theme = theme;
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
        var panel = new Panel(new Rows(
            new Text("FILE PILOT", _theme.Title),
            new Text("File System Manager", _theme.Information),
            new Text("Введите команду для начала работы.")))
            .RoundedBorder()
            .BorderColor(_theme.Border);

        _output.Write(panel);
        _output.WriteLine();
    }

    private void WritePrompt(FileSystemSession session)
    {
        if (!session.IsConnected)
        {
            _output.Write(new Text("disconnected> ", _theme.Disconnected));
            return;
        }

        var path = session.GetRequiredConnection().CurrentPath.Value;
        _output.Write(new Text($"{DisplayTextEscaper.Escape(path)}> ", _theme.Connected));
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
            WriteError(ex.Message);
        }
    }

    private void WriteError(string message)
    {
        _error.Write(new Text($"Ошибка: {DisplayTextEscaper.Escape(message)}", _theme.Error));
        _error.WriteLine();
    }
}
