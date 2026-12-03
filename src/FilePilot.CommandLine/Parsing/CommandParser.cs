using FilePilot.CommandLine.Tokenization;
using FilePilot.Core.Commands;

namespace FilePilot.CommandLine.Parsing;

public sealed class CommandParser
{
    private readonly CommandRegistry _registry;

    public CommandParser(CommandRegistry registry)
    {
        ArgumentNullException.ThrowIfNull(registry);
        _registry = registry;
    }

    public ICommand Parse(string input)
    {
        var tokens = Tokenizer.Tokenize(input);
        var (definition, consumed) = _registry.Resolve(tokens);
        var arguments = ArgumentParser.Parse(definition, tokens, consumed);
        return definition.Create(arguments);
    }
}
