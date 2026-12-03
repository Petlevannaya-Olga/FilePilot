using FilePilot.CommandLine.Definitions.Arguments;
using System.Collections.ObjectModel;

namespace FilePilot.CommandLine.Definitions;

public sealed class CommandDefinition
{
    public string Name { get; }
    public IReadOnlyList<string> NameParts { get; }
    public IReadOnlyList<IArgumentDefinition> Positionals { get; }
    public IReadOnlyDictionary<string, IFlagArgumentDefinition> Flags { get; }

    internal CommandDefinition(
        string[] nameParts,
        IEnumerable<IArgumentDefinition> positionals,
        IEnumerable<IFlagArgumentDefinition> flags)
    {
        NameParts = Array.AsReadOnly(nameParts);
        Name = string.Join(' ', NameParts);
        Positionals = Array.AsReadOnly(positionals.ToArray());
        Flags = new ReadOnlyDictionary<string, IFlagArgumentDefinition>(
            flags.ToDictionary(flag => flag.FlagName, StringComparer.Ordinal));
    }
}
