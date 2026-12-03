using FilePilot.CommandLine.Tokenization;
using FilePilot.CommandLine.Registration;
using FilePilot.Core.Commands;

namespace FilePilot.CommandLine.Parsing;

public sealed class CommandParser
{
    private readonly CommandResolver _resolver;
    private readonly FileSystemCommandFactory _factory;

    public CommandParser(CommandResolver resolver, FileSystemCommandFactory factory)
    {
        ArgumentNullException.ThrowIfNull(resolver);
        ArgumentNullException.ThrowIfNull(factory);
        _resolver = resolver;
        _factory = factory;
    }

    public IFileSystemCommand Parse(string input)
    {
        var tokens = Tokenizer.Tokenize(input);
        var definition = _resolver.Resolve(tokens);
        var arguments = ArgumentParser.Parse(definition, tokens);
        return _factory.Create(definition, arguments);
    }
}
