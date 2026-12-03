using FilePilot.CommandLine.Parsing;

namespace FilePilot.CommandLine.Definitions.Arguments;

public interface IArgumentDefinition
{
    string Name { get; }

    IArgumentValue Convert(string input);
}
