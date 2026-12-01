using FilePilot.CommandLine.Definitions.Arguments;

namespace FilePilot.CommandLine.Parsing;

public sealed class ParsedArguments
{
    private readonly Dictionary<IArgumentDefinition, object?> _values;

    internal ParsedArguments(int capacity)
    {
        _values = new Dictionary<IArgumentDefinition, object?>(
            capacity, ReferenceEqualityComparer.Instance);
    }

    internal bool Contains(IArgumentDefinition argument) => _values.ContainsKey(argument);
    internal void Add(IArgumentDefinition argument, object? value) => _values.Add(argument, value);

    public T Get<T>(ArgumentDefinition<T> argument)
    {
        ArgumentNullException.ThrowIfNull(argument);

        if (!_values.TryGetValue(argument, out object? value))
            throw new InvalidOperationException($"Аргумент '{argument.Name}' не принадлежит разобранной команде.");
        return (T)value!; // The same typed definition produced the value; no caller-side casts.
    }
}
