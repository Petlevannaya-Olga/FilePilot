using FilePilot.CommandLine.Registration;
using FilePilot.CommandLine.Tokenization;

namespace FilePilot.CommandLine.Parsing;

internal readonly struct ResolvedCommand(
    CommandRegistration registration,
    IReadOnlyList<Token> tokens)
{
    public CommandRegistration Registration { get; } = registration;

    public IReadOnlyList<Token> Tokens { get; } = tokens;
}
