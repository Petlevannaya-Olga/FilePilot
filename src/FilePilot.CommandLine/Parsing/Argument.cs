using FilePilot.CommandLine.Definitions.Arguments;

namespace FilePilot.CommandLine.Parsing;

public static class Argument
{
    public static PositionalArgument<T> Required<T>(string name, Func<string, T> converter) =>
        new(name, converter);
}