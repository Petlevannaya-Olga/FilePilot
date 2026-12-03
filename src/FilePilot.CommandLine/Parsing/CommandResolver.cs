using FilePilot.CommandLine.Definitions;
using FilePilot.CommandLine.Exceptions;
using FilePilot.CommandLine.Tokenization;

namespace FilePilot.CommandLine.Parsing;

public sealed class CommandResolver
{
    private readonly CommandDefinition[] _definitions;

    public CommandResolver(IReadOnlyCollection<CommandDefinition> definitions)
    {
        ArgumentNullException.ThrowIfNull(definitions);
        _definitions = definitions.ToArray();
    }

    internal CommandResolution Resolve(IReadOnlyList<Token> tokens)
    {
        if (tokens.Count == 0)
            throw new UnknownCommandException("Не указано имя команды.");

        var longestPrefix = 0;

        foreach (var definition in _definitions)
        {
            var nameParts = definition.NameParts;
            var matched = 0;

            while (matched < nameParts.Count && matched < tokens.Count &&
                   !tokens[matched].IsQuoted &&
                   string.Equals(nameParts[matched], tokens[matched].Value, StringComparison.Ordinal))
            {
                matched++;
            }

            if (matched == nameParts.Count)
                return new CommandResolution(definition, matched);

            longestPrefix = Math.Max(longestPrefix, matched);
        }

        // В сообщении об ошибке сохраняем только распознанный префикс
        // и первый токен, на котором распознавание остановилось.
        if (longestPrefix < tokens.Count && tokens[longestPrefix].IsQuoted)
        {
            throw new UnknownCommandException(
                $"Часть имени команды в позиции {tokens[longestPrefix].Position} не должна быть заключена в кавычки.");
        }

        var name = string.Join(' ', tokens.Take(Math.Min(longestPrefix + 1, tokens.Count))
            .Select(token => token.Value));
        throw new UnknownCommandException($"Неизвестная или неполная команда: '{name}'.");
    }
}
