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
        WriteCore(text, color, static (writer, value) => writer.Write(value));
        return this;
    }

    public ColoredConsoleWriter WriteLine(string text, ConsoleColor color)
    {
        WriteCore(text, color, static (writer, value) => writer.WriteLine(value));
        return this;
    }

    private void WriteCore(
        string text,
        ConsoleColor color,
        Action<TextWriter, string> write)
    {
        if (!_useColors)
        {
            write(_writer, text);
            return;
        }

        var previousColor = Console.ForegroundColor;
        try
        {
            Console.ForegroundColor = color;
            write(_writer, text);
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
}
