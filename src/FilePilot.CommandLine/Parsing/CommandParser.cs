using FilePilot.CommandLine.Pipelines;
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

    public static CommandParser Create(CommandResolver resolver)
    {
        ArgumentNullException.ThrowIfNull(resolver);

        var pipeline = Pipeline<string>
            .From(Tokenizer.Tokenize)
            .Then(tokens => resolver.Resolve(tokens).Create(tokens));

        return new CommandParser(pipeline);
    }

    public IFileSystemCommand Parse(string input)
    {
        return _pipeline.Execute(input);
    }
}
