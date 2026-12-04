using FilePilot.CommandLine.Definitions.Arguments;
using System.Collections.ObjectModel;

namespace FilePilot.CommandLine.Definitions;

public sealed class CommandDefinition
{
    public string Name { get; }
    public IReadOnlyList<string> NameParts { get; }
    public IReadOnlyList<IArgument> Positionals { get; }
    public IReadOnlyDictionary<string, IFlagArgument> Flags { get; }

    internal CommandDefinition(
        string[] nameParts,
        IEnumerable<IArgument> positionals,
        IEnumerable<IFlagArgument> flags)
    {
        NameParts = Array.AsReadOnly(nameParts);
        Name = string.Join(' ', NameParts);
        Positionals = Array.AsReadOnly(positionals.ToArray());
        Flags = new ReadOnlyDictionary<string, IFlagArgument>(flags.ToDictionary(flag => flag.FlagName, StringComparer.Ordinal));
    }
}
