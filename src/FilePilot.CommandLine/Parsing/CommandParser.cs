using FilePilot.CommandLine.Tokenization;
using FilePilot.Core.Commands;

namespace FilePilot.CommandLine.Parsing;

public sealed class CommandParser
{
    private readonly CommandResolver _resolver;
    private readonly Pipeline<string, IFileSystemCommand> _pipeline;

    public CommandParser(CommandResolver resolver)
    {
        ArgumentNullException.ThrowIfNull(resolver);
        _resolver = resolver;

        _pipeline = new Pipeline<string, IReadOnlyList<Token>>(
                Tokenizer.Tokenize)
            .Then(ResolveCommand)
            .Then(ParseArguments)
            .Then(CreateCommand);
    }

    public IFileSystemCommand Parse(string input)
    {
        return _pipeline.Execute(input);
    }

    private ResolvedCommand ResolveCommand(IReadOnlyList<Token> tokens)
    {
        var registration = _resolver.Resolve(tokens);
        return new ResolvedCommand(registration, tokens);
    }

    private static ParsedCommand ParseArguments(ResolvedCommand command)
    {
        var arguments = ArgumentParser.Parse(command.Registration.Definition, command.Tokens);
        return new ParsedCommand(command.Registration, arguments);
    }

    private static IFileSystemCommand CreateCommand(ParsedCommand command)
    {
        return command.Registration.Create(command.Arguments);
    }
}
