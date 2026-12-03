using FilePilot.CommandLine.Definitions.Arguments;

namespace FilePilot.CommandLine.Parsing;

public sealed class ParsedArguments
{
    private readonly Dictionary<IArgumentDefinition, IArgumentValue> _values = new();

    internal ParsedArguments() { }

    internal bool Contains(IArgumentDefinition argument) => _values.ContainsKey(argument);
    internal void Add(IArgumentDefinition argument, IArgumentValue value) => _values.Add(argument, value);

    public T Get<T>(ArgumentDefinition<T> argument)
    {
        ArgumentNullException.ThrowIfNull(argument);

        if (!_values.TryGetValue(argument, out var value))
            throw new InvalidOperationException($"Аргумент '{argument.Name}' не принадлежит разобранной команде.");

        return ((ArgumentValue<T>)value).Value;
    }
}