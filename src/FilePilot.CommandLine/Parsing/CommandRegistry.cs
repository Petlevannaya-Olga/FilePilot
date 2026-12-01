using FilePilot.CommandLine.Definitions;
using FilePilot.CommandLine.Exceptions;
using FilePilot.CommandLine.Tokenization;

namespace FilePilot.CommandLine.Parsing;

public sealed class CommandRegistry
{
    private readonly Dictionary<string, CommandDefinition> _definitions = new(StringComparer.Ordinal);
    private readonly HashSet<string> _prefixes = new(StringComparer.Ordinal);
    public void Register(CommandDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition);
        if (_definitions.ContainsKey(definition.Name) || _prefixes.Contains(definition.Name))
            throw new ArgumentException($"Дублирующееся или неоднозначное имя '{definition.Name}'.", nameof(definition));
        string prefix = "";
        for (int i = 0; i < definition.NameParts.Count - 1; i++)
        {
            prefix = i == 0 ? definition.NameParts[i] : prefix + " " + definition.NameParts[i];
            if (_definitions.ContainsKey(prefix)) throw new ArgumentException($"Имя '{prefix}' является командой и префиксом.", nameof(definition));
        }
        _definitions.Add(definition.Name, definition);
        prefix = "";
        for (int i = 0; i < definition.NameParts.Count - 1; i++)
        {
            prefix = i == 0 ? definition.NameParts[i] : prefix + " " + definition.NameParts[i];
            _prefixes.Add(prefix);
        }
    }
    internal (CommandDefinition Definition, int Consumed) Resolve(IReadOnlyList<Token> tokens)
    {
        ArgumentNullException.ThrowIfNull(tokens);
        if (tokens.Count == 0)
            throw new UnknownCommandException("Не указано имя команды.");
        if (tokens[0].IsQuoted)
            throw new UnknownCommandException("Имя команды не должно быть заключено в кавычки.");

        string name = "";
        for (int i = 0; i < tokens.Count; i++)
        {
            if (tokens[i].IsQuoted)
                throw new UnknownCommandException($"Часть имени команды в позиции {tokens[i].Position} не должна быть заключена в кавычки.");

            name = i == 0 ? tokens[i].Value : name + " " + tokens[i].Value;
            if (_definitions.TryGetValue(name, out var definition)) return (definition, i + 1);
            if (!_prefixes.Contains(name)) break;
        }
        throw new UnknownCommandException($"Неизвестная или неполная команда: '{name}'.");
    }
}
