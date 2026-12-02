using FilePilot.CommandLine.Exceptions;
using FilePilot.Core.Exceptions;

namespace FilePilot.CommandLine.Definitions.Arguments;

public abstract class ArgumentDefinition<T> : IArgumentDefinition
{
    private readonly Func<string, T> _converter;
    private readonly ArgumentValue<T> _defaultValue;

    public string Name { get; }
    public abstract string? FlagName { get; }
    public bool IsRequired { get; }
    IArgumentValue IArgumentDefinition.DefaultValue => _defaultValue;

    private protected ArgumentDefinition(
        string name, Func<string, T> converter,
        bool isRequired, T defaultValue)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(converter);
        Name = name;
        _converter = converter;
        IsRequired = isRequired;
        _defaultValue = new ArgumentValue<T>(defaultValue);
    }

    IArgumentValue IArgumentDefinition.Convert(string input)
    {
        try
        {
            return new ArgumentValue<T>(_converter(input));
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
