using FilePilot.CommandLine.Tokenization;
using FilePilot.Core.Commands;

namespace FilePilot.CommandLine.Parsing;

public sealed class CommandParser
{
    private readonly CommandResolver _resolver;

    public CommandParser(CommandResolver resolver)
    {
        ArgumentNullException.ThrowIfNull(resolver);
        _resolver = resolver;
    }

    public IFileSystemCommand Parse(string input)
    {
        var tokens = Tokenizer.Tokenize(input);
        var definition = _resolver.Resolve(tokens);
        var arguments = ArgumentParser.Parse(definition, tokens, definition.NameParts.Count);
        return definition.Create(arguments);
    }
}
