using System.Collections.Frozen;
using FilePilot.CommandLine.Exceptions;
using FilePilot.CommandLine.Registration;
using FilePilot.CommandLine.Tokenization;

namespace FilePilot.CommandLine.Parsing;

public sealed class CommandResolver
{
    private readonly FrozenDictionary<string, CommandRegistration[]> _commands;

    private CommandResolver(FrozenDictionary<string, CommandRegistration[]> commands)
    {
        _commands = commands;
    }

    public static CommandResolver Create(params CommandRegistration[] registrations)
    {
        ArgumentNullException.ThrowIfNull(registrations);
        var groups = new Dictionary<string, List<CommandRegistration>>(StringComparer.Ordinal);

        foreach (var registration in registrations)
        {
            ArgumentNullException.ThrowIfNull(registration);

            if (!groups.TryGetValue(registration.FirstNamePart, out var group))
            {
                group = [];
                groups.Add(registration.FirstNamePart, group);
            }

            foreach (var existing in group)
            {
                if (string.Equals(existing.Name, registration.Name, StringComparison.Ordinal) ||
                    IsPrefix(existing.Name, registration.Name) || IsPrefix(registration.Name, existing.Name))
                {
                    throw new ArgumentException(
                        $"Дублирующееся или неоднозначное имя '{registration.Name}'.", nameof(registrations));
                }
            }

            group.Add(registration);
        }

        return new CommandResolver(groups.ToFrozenDictionary(
            pair => pair.Key, pair => pair.Value.ToArray(), StringComparer.Ordinal));
    }

    internal CommandRegistration Resolve(IReadOnlyList<Token> tokens)
    {
        if (tokens.Count == 0)
            throw new UnknownCommandException("Не указано имя команды.");

        var longestPrefix = 0;

        if (!tokens[0].IsQuoted && _commands.TryGetValue(tokens[0].Value, out var group))
        {
            foreach (var registration in group)
            {
                var matched = registration.MatchPrefix(tokens);

                if (matched == registration.NamePartCount)
                    return registration;

                longestPrefix = Math.Max(longestPrefix, matched);
            }
        }

        if (longestPrefix < tokens.Count && tokens[longestPrefix].IsQuoted)
        {
            throw new UnknownCommandException(
                $"Часть имени команды в позиции {tokens[longestPrefix].Position} не должна быть заключена в кавычки.");
        }

        var name = string.Join(' ', tokens.Take(Math.Min(longestPrefix + 1, tokens.Count))
            .Select(token => token.Value));
        throw new UnknownCommandException($"Неизвестная или неполная команда: '{name}'.");
    }

    private static bool IsPrefix(string prefix, string name)
    {
        return name.Length > prefix.Length &&
               name.StartsWith(prefix, StringComparison.Ordinal) &&
               name[prefix.Length] == ' ';
    }
}
