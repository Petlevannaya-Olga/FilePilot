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
        catch (FilePilotException ex) when (
            ex is InvalidVirtualPathException or InvalidFileNameException)
        {
            throw new InvalidArgumentException($"Некорректный аргумент '{Name}': {ex.Message}", ex);
        }
        catch (FormatException ex)
        {
            throw new InvalidArgumentException($"Некорректное значение '{input}' аргумента '{Name}'.", ex);
        }
        catch (OverflowException ex)
        {
            throw new InvalidArgumentException($"Значение '{input}' аргумента '{Name}' вне диапазона.", ex);
        }
    }
}
