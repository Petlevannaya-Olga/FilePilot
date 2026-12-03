using FilePilot.CommandLine.Definitions;

namespace FilePilot.CommandLine.Registration;

public sealed class CommandRegistry
{
    private readonly List<CommandDefinition> _definitions = new();

    public IReadOnlyCollection<CommandDefinition> Definitions => _definitions.AsReadOnly();

    public void Register(CommandDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition);

        foreach (var existing in _definitions)
        {
            if (string.Equals(existing.Name, definition.Name, StringComparison.Ordinal) ||
                IsPrefix(existing.Name, definition.Name) ||
                IsPrefix(definition.Name, existing.Name))
            {
                throw new ArgumentException(
                    $"Дублирующееся или неоднозначное имя '{definition.Name}'.", nameof(definition));
            }
        }

        _definitions.Add(definition);
    }

    private static bool IsPrefix(string prefix, string name)
    {
        return name.Length > prefix.Length &&
               name.StartsWith(prefix, StringComparison.Ordinal) &&
               name[prefix.Length] == ' ';
    }
}
