using FilePilot.CommandLine.Definitions.Arguments;
using FilePilot.CommandLine.Parsing;
using FilePilot.Core.Commands;
using System.Collections.ObjectModel;

namespace FilePilot.CommandLine.Definitions;

public sealed class CommandDefinition
{
    public string Name { get; }
    public IReadOnlyList<string> NameParts { get; }
    public IReadOnlyList<IArgumentDefinition> Positionals { get; }
    public IReadOnlyDictionary<string, IArgumentDefinition> Flags { get; }
    private readonly Func<ParsedArguments, ICommand> _factory;

    internal CommandDefinition(
        string[] nameParts,
        IEnumerable<IArgumentDefinition> positionals,
        IEnumerable<IArgumentDefinition> flags,
        Func<ParsedArguments, ICommand> factory)
    {
        NameParts = Array.AsReadOnly(nameParts);
        Name = string.Join(' ', NameParts);
        Positionals = Array.AsReadOnly(positionals.ToArray());
        Flags = new ReadOnlyDictionary<string, IArgumentDefinition>(flags.ToDictionary(x => x.FlagName!,
            StringComparer.Ordinal));
        _factory = factory;
    }

    internal ICommand Create(ParsedArguments arguments) =>
        _factory(arguments) ?? throw new InvalidOperationException($"Фабрика '{Name}' вернула null.");
}