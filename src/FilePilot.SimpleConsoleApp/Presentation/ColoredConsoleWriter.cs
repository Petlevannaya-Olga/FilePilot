namespace FilePilot.SimpleConsoleApp.Presentation;

/// <summary>Цветной вывод в терминал и обычный текст при перенаправлении.</summary>
internal sealed class ColoredConsoleWriter
{
    private readonly TextWriter _writer;
    private readonly bool _useColors;

    public ColoredConsoleWriter(TextWriter writer, bool useColors)
    {
        ArgumentNullException.ThrowIfNull(writer);
        _writer = writer;
        _useColors = useColors;
    }

    public ColoredConsoleWriter Write(string text, ConsoleColor color)
    {
        WriteCore(text, color, newLine: false);
        return this;
    }

    public ColoredConsoleWriter WriteLine(string text, ConsoleColor color)
    {
        WriteCore(text, color, newLine: true);
        return this;
    }

    private void WriteCore(string text, ConsoleColor color, bool newLine)
    {
        if (!_useColors)
        {
            WriteText(text, newLine);
            return;
        }

        var previousColor = Console.ForegroundColor;
        try
        {
            Console.ForegroundColor = color;
            WriteText(text, newLine);
            _writer.Flush();
        }
        finally
        {
            // В некоторых терминалах исходный цвет неизвестен (например, -1).
            if (Enum.IsDefined(previousColor))
                Console.ForegroundColor = previousColor;
            else
                Console.ResetColor();
        }
    }

    private void WriteText(string text, bool newLine)
    {
        if (newLine)
            _writer.WriteLine(text);
        else
            _writer.Write(text);
    }
}
