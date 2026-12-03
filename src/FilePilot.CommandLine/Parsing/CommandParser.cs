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
        var resolution = _resolver.Resolve(tokens);
        var arguments = ArgumentParser.Parse(resolution.Definition, tokens, resolution.TokenCount);
        return resolution.Definition.Create(arguments);
    }
}
