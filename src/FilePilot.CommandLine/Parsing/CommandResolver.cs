using FilePilot.CommandLine.Registration;
using FilePilot.CommandLine.Exceptions;
using FilePilot.CommandLine.Tokenization;

namespace FilePilot.CommandLine.Parsing;

public sealed class CommandResolver
{
    private readonly CommandRegistration[] _registrations;

    public CommandResolver(IReadOnlyCollection<CommandRegistration> registrations)
    {
        ArgumentNullException.ThrowIfNull(registrations);
        _registrations = registrations.ToArray();
    }

    internal CommandRegistration Resolve(IReadOnlyList<Token> tokens)
    {
        if (tokens.Count == 0)
            throw new UnknownCommandException("Не указано имя команды.");

        var longestPrefix = 0;

        foreach (var registration in _registrations)
        {
            var nameParts = registration.Definition.NameParts;
            var matched = 0;

            while (matched < nameParts.Count && matched < tokens.Count &&
                   !tokens[matched].IsQuoted &&
                   string.Equals(nameParts[matched], tokens[matched].Value, StringComparison.Ordinal))
            {
                matched++;
            }

            if (matched == nameParts.Count)
                return registration;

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
