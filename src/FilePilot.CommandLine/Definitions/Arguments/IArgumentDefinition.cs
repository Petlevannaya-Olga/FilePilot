namespace FilePilot.CommandLine.Definitions.Arguments;

public interface IArgumentDefinition
{
    string Name { get; }
    string? FlagName { get; }
    bool IsRequired { get; }
    internal abstract IArgumentValue DefaultValue { get; }
    internal abstract IArgumentValue Convert(string input);
}
