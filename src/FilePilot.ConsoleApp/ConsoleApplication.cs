using FilePilot.CommandLine.Parsing;
using FilePilot.ConsoleApp.Presentation;
using FilePilot.Core.Commands;
using FilePilot.Core.Connections;
using FilePilot.Core.Exceptions;
using FilePilot.Core.Output;
using Spectre.Console;

namespace FilePilot.ConsoleApp;

public sealed class ConsoleApplication
{
    private readonly CommandParser _parser;
    private readonly TextReader _input;
    private readonly IAnsiConsole _output;
    private readonly IAnsiConsole _error;
    private readonly bool _showInteractiveUi;

    public ConsoleApplication(
        CommandParser parser,
        TextReader input,
        IAnsiConsole output,
        IAnsiConsole error,
        bool showInteractiveUi)
    {
        ArgumentNullException.ThrowIfNull(parser);
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(output);
        ArgumentNullException.ThrowIfNull(error);

        _parser = parser;
        _input = input;
        _output = output;
        _error = error;
        _showInteractiveUi = showInteractiveUi;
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

            string? line = _input.ReadLine();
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
            new Text("FILE PILOT", ConsoleTheme.Title),
            new Text("File System Manager", ConsoleTheme.Information),
            new Text("Введите команду для начала работы.")))
            .RoundedBorder()
            .BorderColor(Color.CornflowerBlue);

        _output.Write(panel);
        _output.WriteLine();
    }

    private void WritePrompt(FileSystemSession session)
    {
        if (!session.IsConnected)
        {
            _output.Write(new Text("disconnected> ", ConsoleTheme.Disconnected));
            return;
        }

        var path = session.GetRequiredConnection().CurrentPath.Value;
        _output.Write(new Text(
            $"{DisplayTextEscaper.Escape(path)}> ", ConsoleTheme.Connected));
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
        _error.Write(new Text(
            $"Ошибка: {DisplayTextEscaper.Escape(message)}", ConsoleTheme.Error));
        _error.WriteLine();
    }
}
