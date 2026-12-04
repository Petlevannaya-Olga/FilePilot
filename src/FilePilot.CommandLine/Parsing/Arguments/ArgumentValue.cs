namespace FilePilot.CommandLine.Parsing.Arguments;

internal sealed class ArgumentValue<T>(T value) : IArgumentValue
{
    public T Value { get; } = value;
}
