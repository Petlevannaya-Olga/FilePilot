using Spectre.Console;

namespace FilePilot.ConsoleApp.Presentation;

public sealed record ConsoleTheme
{
    public Style Title { get; init; } = new(Color.CornflowerBlue, decoration: Decoration.Bold);

    public Style Disconnected { get; init; } = new(Color.Yellow);
    public Style Connected { get; init; } = new(Color.Green);
    public Style Error { get; init; } = new(Color.Red);
    public Style Information { get; init; } = new(Color.Grey);

    public Style Directory { get; init; } = new(Color.CornflowerBlue);
    public Style Link { get; init; } = new(Color.MediumPurple);
    public Color Border { get; init; } = Color.CornflowerBlue;

    public static ConsoleTheme Default { get; } = new();
}
