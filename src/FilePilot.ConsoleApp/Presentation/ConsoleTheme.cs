using Spectre.Console;

namespace FilePilot.ConsoleApp.Presentation;

internal static class ConsoleTheme
{
    public static Style Title { get; } =
        new(Color.CornflowerBlue, decoration: Decoration.Bold);

    public static Style Disconnected { get; } = new(Color.Yellow);
    public static Style Connected { get; } = new(Color.Green);
    public static Style Error { get; } = new(Color.Red);
    public static Style Information { get; } = new(Color.Grey);

    public static Style Directory { get; } = new(Color.CornflowerBlue);
    public static Style Link { get; } = new(Color.MediumPurple);
}
