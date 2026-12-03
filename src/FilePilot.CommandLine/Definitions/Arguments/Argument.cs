namespace FilePilot.CommandLine.Definitions.Arguments;

public static class Argument
{
    public static PositionalArgument<T> Required<T>(string name, Func<string, T> converter) =>
        new(name, converter);
}