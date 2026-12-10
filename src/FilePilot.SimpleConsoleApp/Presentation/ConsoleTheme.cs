namespace FilePilot.SimpleConsoleApp.Presentation;

public sealed record ConsoleTheme
{
    public ConsoleColor Title { get; init; } = ConsoleColor.Cyan;

    public ConsoleColor Disconnected { get; init; } = ConsoleColor.Yellow;

    public ConsoleColor Connected { get; init; } = ConsoleColor.Green;

    public ConsoleColor Error { get; init; } = ConsoleColor.Red;

    public ConsoleColor Information { get; init; } = ConsoleColor.Gray;

    public static ConsoleTheme Default { get; } = new();
}
