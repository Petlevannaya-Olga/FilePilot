using FilePilot.CommandLine.Definitions;

namespace FilePilot.CommandLine.Parsing;

internal sealed class CommandResolution(
    CommandDefinition definition,
    int consumed)
{
    public CommandDefinition Definition { get; } = definition;

    public int Consumed { get; } = consumed;
}
