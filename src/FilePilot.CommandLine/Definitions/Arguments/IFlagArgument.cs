using FilePilot.CommandLine.Parsing;
using FilePilot.CommandLine.Parsing.Arguments;

namespace FilePilot.CommandLine.Definitions.Arguments;

public interface IFlagArgument : IArgument
{
    string FlagName { get; }

    IArgumentValue? DefaultValue { get; }
}
