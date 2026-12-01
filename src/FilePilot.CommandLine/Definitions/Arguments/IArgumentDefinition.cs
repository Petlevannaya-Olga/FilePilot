namespace FilePilot.CommandLine.Definitions.Arguments;

public interface IArgumentDefinition
{
    string Name { get; }
    string? FlagName { get; }
    bool IsRequired { get; }
    object? DefaultValue { get; }
    object? Convert(string input);
}
