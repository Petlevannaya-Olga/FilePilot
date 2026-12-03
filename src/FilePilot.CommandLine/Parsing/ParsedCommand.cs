using FilePilot.CommandLine.Registration;

namespace FilePilot.CommandLine.Parsing;

internal readonly struct ParsedCommand(
    CommandRegistration registration,
    ParsedArguments arguments)
{
    public CommandRegistration Registration { get; } = registration;

    public ParsedArguments Arguments { get; } = arguments;
}
