using System.Collections.ObjectModel;
using FilePilot.CommandLine.Definitions.Arguments;
using FilePilot.CommandLine.Parsing.Arguments;
using FilePilot.Core.Commands;

namespace FilePilot.CommandLine.Registration;

public sealed class CommandRegistration
{
    private readonly Func<CommandArguments, IFileSystemCommand> _factory;

    public string Name { get; }
    public IReadOnlyList<string> NameParts { get; }
    public IReadOnlyList<IArgument> Positionals { get; }
    public IReadOnlyDictionary<string, IFlagArgument> Flags { get; }

    internal CommandRegistration(
        string[] nameParts,
        IReadOnlyList<IArgument> arguments,
        Func<CommandArguments, IFileSystemCommand> factory)
    {
        ArgumentNullException.ThrowIfNull(factory);

        NameParts = Array.AsReadOnly(nameParts);
        Name = string.Join(' ', NameParts);

        var positionals = new List<IArgument>();
        var flags = new Dictionary<string, IFlagArgument>(StringComparer.Ordinal);

        foreach (var argument in arguments)
        {
            if (argument is IFlagArgument flag)
                flags.Add(flag.FlagName, flag);
            else
                positionals.Add(argument);
        }

        Positionals = positionals.AsReadOnly();
        Flags = new ReadOnlyDictionary<string, IFlagArgument>(flags);
        _factory = factory;
    }

    internal IFileSystemCommand Create(CommandArguments arguments)
    {
        ArgumentNullException.ThrowIfNull(arguments);

        return _factory(arguments) ?? throw new InvalidOperationException($"Фабрика '{Name}' вернула null.");
    }
}
