using FilePilot.CommandLine.Exceptions;
using FilePilot.CommandLine.Parsing;
using FilePilot.CommandLine.Parsing.Arguments;
using FilePilot.Core.Exceptions;

namespace FilePilot.CommandLine.Definitions.Arguments;

public abstract class Argument<T> : IArgument
{
    private readonly Func<string, T> _converter;

    public string Name { get; }

    private protected Argument(
        string name,
        Func<string, T> converter)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(converter);

        Name = name;
        _converter = converter;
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
