using FilePilot.CommandLine.Pipelines;
using FilePilot.CommandLine.Registration;
using FilePilot.CommandLine.Tokenization;
using FilePilot.Core.Commands;

namespace FilePilot.CommandLine.Parsing;

public sealed class CommandParser
{
    private readonly Pipeline<string, IFileSystemCommand> _pipeline;

    private CommandParser(Pipeline<string, IFileSystemCommand> pipeline)
    {
        _pipeline = pipeline;
    }

    public static CommandParser From(CommandRegistry registry) => Create(new CommandResolver(registry));

    public static CommandParser Create(CommandResolver resolver)
    {
        ArgumentNullException.ThrowIfNull(resolver);

        var pipeline = Pipeline<string>
            .From(Tokenizer.Tokenize) //input => Tokenizer.Tokenize(input)
            .Then(tokens => ResolveCommand(resolver, tokens))
            .Then(BuildCommand);

        return new CommandParser(pipeline);
    }

    public IFileSystemCommand Parse(string input)
    {
        return _pipeline.Execute(input);
    }

    private static ResolvedCommand ResolveCommand(
        CommandResolver resolver,
        IReadOnlyList<Token> tokens)
    {
        var registration = resolver.Resolve(tokens);
        return new ResolvedCommand(registration, tokens);
    }

    private static IFileSystemCommand BuildCommand(ResolvedCommand command)
    {
        var arguments = ArgumentParser.Parse(command.Registration, command.Tokens);
        return command.Registration.Create(arguments);
    }

    private readonly struct ResolvedCommand(
        CommandRegistration registration,
        IReadOnlyList<Token> tokens)
    {
        public CommandRegistration Registration { get; } = registration;

        public IReadOnlyList<Token> Tokens { get; } = tokens;
    }
}
