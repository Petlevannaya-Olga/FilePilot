using FilePilot.CommandLine.Parsing;

namespace FilePilot.CommandLine.Definitions.Arguments;

public interface IArgumentDefinition
{
    string Name { get; }

    string? FlagName { get; }

    bool IsRequired { get; }

    IArgumentValue? DefaultValue { get; }

    IArgumentValue Convert(string input);
}
