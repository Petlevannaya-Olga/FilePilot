using FilePilot.CommandLine.Registration;
using FilePilot.CommandLine.Exceptions;
using FilePilot.CommandLine.Tokenization;

namespace FilePilot.CommandLine.Parsing;

public sealed class CommandResolver
{
    private readonly CommandRegistration[] _registrations;

    public CommandResolver(CommandRegistry registry)
    {
        ArgumentNullException.ThrowIfNull(registry);
        _registrations = registry.Registrations.ToArray();
    }

    internal CommandRegistration Resolve(IReadOnlyList<Token> tokens)
    {
        if (tokens.Count == 0)
            throw new UnknownCommandException("Не указано имя команды.");

        var longestMatchedPrefix = 0;

        foreach (var registration in _registrations)
        {
            var matchedCount = CountMatchedParts(registration, tokens);

            if (matchedCount == registration.NameParts.Count)
                return registration;

            longestMatchedPrefix = Math.Max(
                longestMatchedPrefix, matchedCount);
        }

        if (longestMatchedPrefix < tokens.Count)
        {
            var unmatchedToken = tokens[longestMatchedPrefix];

            if (unmatchedToken.IsQuoted)
            {
                throw new UnknownCommandException(
                    $"Часть имени команды в позиции {unmatchedToken.Position} " +
                    "не должна быть заключена в кавычки.");
            }
        }

        var count = Math.Min(longestMatchedPrefix + 1, tokens.Count);

        var name = string.Join(' ', tokens
            .Take(count)
            .Select(token => token.Value));

        throw new UnknownCommandException($"Неизвестная или неполная команда: '{name}'.");
    }

    private static int CountMatchedParts(
        CommandRegistration registration,
        IReadOnlyList<Token> tokens)
    {
        var nameParts = registration.NameParts;
        var count = Math.Min(nameParts.Count, tokens.Count);
        var matchedCount = 0;

        for (var i = 0; i < count; i++)
        {
            var token = tokens[i];

            if (token.IsQuoted)
                break;

            if (!string.Equals(nameParts[i], token.Value, StringComparison.Ordinal))
                break;

            matchedCount++;
        }

        return matchedCount;
    }
}