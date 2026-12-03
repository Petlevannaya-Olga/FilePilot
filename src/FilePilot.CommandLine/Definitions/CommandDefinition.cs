using FilePilot.CommandLine.Definitions.Arguments;
using System.Collections.ObjectModel;

namespace FilePilot.CommandLine.Definitions;

public sealed class CommandDefinition
{
    public string Name { get; }
    public IReadOnlyList<string> NameParts { get; }
    public IReadOnlyList<IArgumentDefinition> Positionals { get; }
    public IReadOnlyDictionary<string, IArgumentDefinition> Flags { get; }

    internal CommandDefinition(
        string[] nameParts,
        IEnumerable<IArgumentDefinition> positionals,
        IEnumerable<IArgumentDefinition> flags)
    {
        NameParts = Array.AsReadOnly(nameParts);
        Name = string.Join(' ', NameParts);
        Positionals = Array.AsReadOnly(positionals.ToArray());
        Flags = new ReadOnlyDictionary<string, IArgumentDefinition>(flags.ToDictionary(x => x.FlagName!, StringComparer.Ordinal));
    }
}
