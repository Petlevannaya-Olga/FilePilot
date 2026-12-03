using System.Collections.ObjectModel;
using FilePilot.CommandLine.Definitions;
using FilePilot.CommandLine.Parsing;
using FilePilot.Core.Commands;

namespace FilePilot.CommandLine.Registration;

public sealed class CommandRegistry
{
    private readonly Dictionary<CommandDefinition, Func<ParsedArguments, IFileSystemCommand>> _factories = new();

    public IReadOnlyCollection<CommandDefinition> Definitions => _factories.Keys;

    public IReadOnlyDictionary<CommandDefinition, Func<ParsedArguments, IFileSystemCommand>> Factories =>
        new ReadOnlyDictionary<CommandDefinition, Func<ParsedArguments, IFileSystemCommand>>(_factories);

    public void Register(
        CommandDefinition definition,
        Func<ParsedArguments, IFileSystemCommand> factory)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(factory);

        foreach (var existing in _factories.Keys)
        {
            if (string.Equals(existing.Name, definition.Name, StringComparison.Ordinal) ||
                IsPrefix(existing.Name, definition.Name) ||
                IsPrefix(definition.Name, existing.Name))
            {
                throw new ArgumentException(
                    $"Дублирующееся или неоднозначное имя '{definition.Name}'.", nameof(definition));
            }
        }

        _factories.Add(definition, factory);
    }

    private static bool IsPrefix(string prefix, string name)
    {
        return name.Length > prefix.Length &&
               name.StartsWith(prefix, StringComparison.Ordinal) &&
               name[prefix.Length] == ' ';
    }
}
