using FilePilot.CommandLine.Parsing;

namespace FilePilot.CommandLine.Definitions.Arguments;

public interface IFlagArgumentDefinition : IArgumentDefinition
{
    string FlagName { get; }

    bool IsRequired { get; }

    IArgumentValue? DefaultValue { get; }
}
