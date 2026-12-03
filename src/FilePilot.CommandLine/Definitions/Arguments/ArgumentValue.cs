using FilePilot.CommandLine.Parsing;

namespace FilePilot.CommandLine.Definitions.Arguments;

internal sealed class ArgumentValue<T>(T value) : IArgumentValue
{
    public T Value { get; } = value;
}
