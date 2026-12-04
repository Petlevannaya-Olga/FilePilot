using FilePilot.CommandLine.Definitions.Arguments;

namespace FilePilot.CommandLine.Parsing.Arguments;

public sealed class ParsedArguments
{
    private readonly Dictionary<IArgument, IArgumentValue> _values;

    internal ParsedArguments(Dictionary<IArgument, IArgumentValue> values)
    {
        ArgumentNullException.ThrowIfNull(values);

        _values = values;
    }

    public T Get<T>(Argument<T> argument)
    {
        ArgumentNullException.ThrowIfNull(argument);

        if (!_values.TryGetValue(argument, out var value))
        {
            throw new InvalidOperationException($"Аргумент '{argument.Name}' не принадлежит разобранной команде.");
        }

        if (value is not ArgumentValue<T> typedValue)
        {
            throw new InvalidOperationException($"Значение аргумента '{argument.Name}' имеет некорректный тип.");
        }

        return typedValue.Value;
    }
}
