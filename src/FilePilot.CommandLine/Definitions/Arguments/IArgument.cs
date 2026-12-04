using FilePilot.CommandLine.Parsing;
using FilePilot.CommandLine.Parsing.Arguments;

namespace FilePilot.CommandLine.Definitions.Arguments;

public interface IArgument
{
    string Name { get; }

    IArgumentValue Convert(string input);
}
