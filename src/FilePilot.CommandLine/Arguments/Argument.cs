using FilePilot.CommandLine.Exceptions;
using FilePilot.CommandLine.Parsing.Arguments;
using FilePilot.Core.Exceptions;

namespace FilePilot.CommandLine.Arguments;

public abstract class Argument
{
    public string Name { get; }

    private protected Argument(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name;
    }

    internal abstract void Configure(ArgumentParser.Layout layout, int index);

    public static PositionalArgument<string> Required(string name) =>
        Required(name, static value => value);

    public static PositionalArgument<T> Required<T>(string name, Func<string, T> converter) =>
        new(name, converter);

    public static FlagArgument<string> RequiredFlag(string flag, string name) =>
        RequiredFlag(flag, name, static value => value);

    public static FlagArgument<T> RequiredFlag<T>(string flag, string name, Func<string, T> converter) =>
        new(name, flag, converter);

    public static FlagArgument<string> OptionalFlag(string flag, string name, string defaultValue) =>
        OptionalFlag(flag, name, defaultValue, static value => value);

    public static FlagArgument<T> OptionalFlag<T>(
        string flag, string name, T defaultValue, Func<string, T> converter) =>
        new(name, flag, defaultValue, converter);
}

public abstract class Argument<T> : Argument
{
    private readonly Func<string?, T> _reader;

    private protected Argument(string name, Func<string?, T> reader)
        : base(name)
    {
        _reader = reader;
    }

    internal T Read(string? value)
    {
        try
        {
            return _reader(value);
        }
        catch (Exception ex) when (ex is InvalidVirtualPathException
                                   or InvalidFileNameException
                                   or FormatException
                                   or OverflowException)
        {
            throw new InvalidArgumentException($"Некорректный аргумент '{Name}': {ex.Message}", ex);
        }
    }

    private protected static Func<string?, T> RequiredReader(Func<string, T> converter)
    {
        ArgumentNullException.ThrowIfNull(converter);
        return value => converter(value ?? throw new InvalidOperationException(
            "Обязательный аргумент не был извлечён."));
    }

    private protected static Func<string?, T> OptionalReader(T defaultValue, Func<string, T> converter)
    {
        ArgumentNullException.ThrowIfNull(converter);
        return value => value is null ? defaultValue : converter(value);
    }
}
