namespace FilePilot.CommandLine.Definitions.Arguments;

public static class Flag
{
    public static FlagArgument<T> Required<T>(
        string flag,
        Func<string, T> converter,
        string? name = null) =>
        new(name ?? flag, flag, converter, required: true, defaultValue: default!);

    public static FlagArgument<T> Optional<T>(
        string flag,
        Func<string, T> converter,
        T defaultValue,
        string? name = null) =>
        new(name ?? flag, flag, converter, required: false, defaultValue);
}