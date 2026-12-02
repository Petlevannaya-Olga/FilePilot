using FilePilot.CommandLine.Definitions;
using FilePilot.CommandLine.Exceptions;
using FilePilot.CommandLine.Tokenization;

namespace FilePilot.CommandLine.Parsing;

public sealed class CommandRegistry
{
    private readonly Dictionary<string, CommandDefinition> _definitions = new(StringComparer.Ordinal);

    public void Register(CommandDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition);

        foreach (var name in _definitions.Keys)
        {
            if (string.Equals(name, definition.Name, StringComparison.Ordinal) ||
                IsPrefix(name, definition.Name) ||
                IsPrefix(definition.Name, name))
            {
                throw new ArgumentException(
                    $"Дублирующееся или неоднозначное имя '{definition.Name}'.", nameof(definition));
            }
        }

        _definitions.Add(definition.Name, definition);
    }

    internal (CommandDefinition Definition, int Consumed) Resolve(IReadOnlyList<Token> tokens)
    {
        if (tokens.Count == 0)
            throw new UnknownCommandException("Не указано имя команды.");

        var name = "";

        for (var i = 0; i < tokens.Count; i++)
        {
            if (tokens[i].IsQuoted)
            {
                throw new UnknownCommandException(
                    $"Часть имени команды в позиции {tokens[i].Position} не должна быть заключена в кавычки.");
            }

            name = i == 0 ? tokens[i].Value : name + " " + tokens[i].Value;

            if (_definitions.TryGetValue(name, out var definition))
                return (definition, i + 1);

            if (!_definitions.Keys.Any(commandName => IsPrefix(name, commandName)))
                break;
        }

        throw new UnknownCommandException($"Неизвестная или неполная команда: '{name}'.");
    }

    private static bool IsPrefix(string prefix, string name)
    {
        return name.Length > prefix.Length &&
               name.StartsWith(prefix, StringComparison.Ordinal) &&
               name[prefix.Length] == ' ';
    }
}
