using FilePilot.CommandLine.Exceptions;
using FilePilot.CommandLine.Parsing;
using FilePilot.Core.Exceptions;

namespace FilePilot.CommandLine.Definitions.Arguments;

public abstract class ArgumentDefinition<T> : IArgumentDefinition
{
    private readonly Func<string, T> _converter;

    public string Name { get; }
    public abstract string? FlagName { get; }
    public bool IsRequired { get; }
    public IArgumentValue? DefaultValue { get; }

    private protected ArgumentDefinition(
        string name, Func<string, T> converter,
        bool isRequired, T defaultValue)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(converter);

        Name = name;
        _converter = converter;
        IsRequired = isRequired;
        DefaultValue = isRequired ? null : new ArgumentValue<T>(defaultValue);
    }

    public IArgumentValue Convert(string input)
    {
        try
        {
            return new ArgumentValue<T>(_converter(input));
        }
        catch (Exception ex) when (ex is InvalidVirtualPathException
                                   or InvalidFileNameException
                                   or FormatException
                                   or OverflowException)
        {
            throw new InvalidArgumentException($"Некорректный аргумент '{Name}': {ex.Message}", ex);
        }
    }
}