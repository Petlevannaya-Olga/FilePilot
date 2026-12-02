using FilePilot.CommandLine.Exceptions;
using FilePilot.Core.Exceptions;

namespace FilePilot.CommandLine.Definitions.Arguments;

public abstract class ArgumentDefinition<T> : IArgumentDefinition
{
    private readonly Func<string, T> _converter;
    private readonly T _defaultValue;

    public string Name { get; }
    public abstract string? FlagName { get; }
    public bool IsRequired { get; }
    object? IArgumentDefinition.DefaultValue => _defaultValue;

    private protected ArgumentDefinition(
        string name, Func<string, T> converter,
        bool isRequired, T defaultValue)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(converter);
        Name = name;
        _converter = converter;
        IsRequired = isRequired;
        _defaultValue = defaultValue;
    }

    object? IArgumentDefinition.Convert(string input)
    {
        try
        {
            return _converter(input);
        }
        catch (Exception ex) when (ex is InvalidVirtualPathException ||
                                   ex is InvalidFileNameException ||
                                   ex is FormatException ||
                                   ex is OverflowException)
        {
            throw new InvalidArgumentException($"Некорректный аргумент '{Name}': {ex.Message}", ex);
        }
    }
}
