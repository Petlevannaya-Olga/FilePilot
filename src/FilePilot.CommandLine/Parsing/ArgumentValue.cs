namespace FilePilot.CommandLine.Parsing;

internal sealed class ArgumentValue<T>(T value) : IArgumentValue
{
    public T Value { get; } = value;
}
