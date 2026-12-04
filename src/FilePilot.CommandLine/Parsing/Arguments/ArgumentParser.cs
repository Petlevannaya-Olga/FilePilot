using System.Collections.Frozen;
using FilePilot.CommandLine.Arguments;
using FilePilot.CommandLine.Exceptions;
using FilePilot.CommandLine.Tokenization;

namespace FilePilot.CommandLine.Parsing.Arguments;

internal static class ArgumentParser
{
    internal static Func<IReadOnlyList<Token>, string?[]> Prepare(
        string commandName, int namePartCount, Argument[] arguments)
    {
        var layout = new ArgumentLayout(arguments.Length);
        var names = new HashSet<string>(StringComparer.Ordinal);

        for (var index = 0; index < arguments.Length; index++)
        {
            var argument = arguments[index];
            ArgumentNullException.ThrowIfNull(argument);

            if (!names.Add(argument.Name))
            {
                throw new ArgumentException(
                    $"Аргумент '{argument.Name}' уже добавлен.", nameof(arguments));
            }

            argument.Prepare(layout, index);
        }

        return layout.Build(commandName, namePartCount);
    }

    internal static string?[] Parse(
        string commandName,
        int namePartCount,
        int[] positionals,
        FrozenDictionary<string, int> flags,
        string?[] requiredMessages,
        IReadOnlyList<Token> tokens)
    {
        ArgumentNullException.ThrowIfNull(tokens);

        if (namePartCount > tokens.Count)
        {
            throw new ArgumentException(
                "Количество токенов меньше количества частей имени команды.", nameof(tokens));
        }

        var values = requiredMessages.Length == 0
            ? Array.Empty<string?>()
            : new string?[requiredMessages.Length];
        var position = 0;

        for (var i = namePartCount; i < tokens.Count; i++)
        {
            var token = tokens[i];

            if (LooksLikeFlag(token))
            {
                ReadFlag(commandName, tokens, flags, values, i);
                i++;
                continue;
            }

            if (position == positionals.Length)
                throw new UnexpectedArgumentException($"Лишний аргумент '{token.Value}'.");

            values[positionals[position++]] = token.Value;
        }

        // Сначала позиционные аргументы, затем флаги — как в прежнем парсере.
        if (position < positionals.Length)
            throw new MissingArgumentException(requiredMessages[positionals[position]]!);

        for (var i = 0; i < requiredMessages.Length; i++)
        {
            if (values[i] is null && requiredMessages[i] is { } message)
                throw new MissingArgumentException(message);
        }

        return values;
    }

    private static void ReadFlag(
        string commandName,
        IReadOnlyList<Token> tokens,
        FrozenDictionary<string, int> flags,
        string?[] values,
        int index)
    {
        var token = tokens[index];

        if (!flags.TryGetValue(token.Value, out var slot))
        {
            throw new UnknownFlagException(
                $"Неизвестный флаг '{token.Value}' команды '{commandName}'.");
        }

        if (values[slot] is not null)
            throw new DuplicateFlagException($"Флаг '{token.Value}' указан повторно.");

        if (index + 1 == tokens.Count || LooksLikeFlag(tokens[index + 1]))
            throw new MissingArgumentException($"Не указано значение флага '{token.Value}'.");

        values[slot] = tokens[index + 1].Value;
    }

    private static bool LooksLikeFlag(Token token)
    {
        var value = token.Value;

        return !token.IsQuoted && value.Length >= 2 && value[0] == '-' &&
               (char.IsAsciiLetter(value[1]) || value[1] == '-');
    }
}
