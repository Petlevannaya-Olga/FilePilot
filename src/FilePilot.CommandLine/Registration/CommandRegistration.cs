using System.Collections.ObjectModel;
using FilePilot.CommandLine.Arguments;
using FilePilot.Core.Commands;

namespace FilePilot.CommandLine.Registration;

public sealed class CommandRegistration
{
    private readonly Func<CommandArguments, IFileSystemCommand> _createCommand;

    public string Name { get; }
    public IReadOnlyList<string> NameParts { get; }
    public IReadOnlyList<IArgument> Positionals { get; }
    public IReadOnlyDictionary<string, IFlagArgument> Flags { get; }

    internal CommandRegistration(
        string[] nameParts,
        IReadOnlyList<IArgument> arguments,
        Func<CommandArguments, IFileSystemCommand> createCommand)
    {
        ArgumentNullException.ThrowIfNull(createCommand);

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
        _createCommand = createCommand;
    }

    internal IFileSystemCommand Create(CommandArguments arguments)
    {
        ArgumentNullException.ThrowIfNull(arguments);

        return _createCommand(arguments) ?? throw new InvalidOperationException($"Фабрика '{Name}' вернула null.");
    }
}