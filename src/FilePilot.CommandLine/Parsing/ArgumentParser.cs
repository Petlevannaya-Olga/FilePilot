using FilePilot.CommandLine.Definitions;
using FilePilot.CommandLine.Definitions.Arguments;
using FilePilot.CommandLine.Exceptions;
using FilePilot.CommandLine.Tokenization;

namespace FilePilot.CommandLine.Parsing;

public static class ArgumentParser
{
    public static ParsedArguments Parse(
        CommandDefinition definition,
        IReadOnlyList<Token> tokens,
        int start)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(tokens);

        if (start < 0 || start > tokens.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(start));
        }

        var parsed = new ParsedArguments();
        var positional = 0;

        for (var i = start; i < tokens.Count; i++)
        {
            var token = tokens[i];

            if (LooksLikeFlag(token))
            {
                ParseFlag(definition, tokens, parsed, i);
                i++;
                continue;
            }

            if (positional == definition.Positionals.Count)
            {
                throw new UnexpectedArgumentException($"Лишний аргумент '{token.Value}'.");
            }

            var argument = definition.Positionals[positional];
            parsed.Add(argument, argument.Convert(token.Value));
            positional++;
        }

        // Позиционные аргументы обязательны и заполняются строго по порядку.
        if (positional < definition.Positionals.Count)
        {
            throw MissingArgument(definition.Positionals[positional]);
        }

        foreach (var flag in definition.Flags.Values)
        {
            if (parsed.Contains(flag))
                continue;

            if (flag.IsRequired)
                throw MissingArgument(flag);

            var defaultValue = flag.DefaultValue
                ?? throw new InvalidOperationException(
                    $"Не задано значение по умолчанию для необязательного аргумента '{flag.Name}'.");

            parsed.Add(flag, defaultValue);
        }

        return parsed;
    }

    private static void ParseFlag(
        CommandDefinition definition,
        IReadOnlyList<Token> tokens,
        ParsedArguments parsed,
        int index)
    {
        var token = tokens[index];

        if (!definition.Flags.TryGetValue(token.Value, out var flag))
        {
            throw new UnknownFlagException(
                $"Неизвестный флаг '{token.Value}' команды '{definition.Name}'.");
        }

        if (parsed.Contains(flag))
        {
            throw new DuplicateFlagException($"Флаг '{token.Value}' указан повторно.");
        }

        if (index + 1 == tokens.Count || LooksLikeFlag(tokens[index + 1]))
        {
            throw new MissingArgumentException($"Не указано значение флага '{token.Value}'.");
        }

        var value = tokens[index + 1].Value;
        parsed.Add(flag, flag.Convert(value));
    }

    private static MissingArgumentException MissingArgument(IArgumentDefinition argument)
    {
        return new MissingArgumentException(
            $"Не указан обязательный аргумент '{argument.FlagName ?? argument.Name}'.");
    }

    private static bool LooksLikeFlag(Token token)
    {
        var value = token.Value;

        return !token.IsQuoted && value.Length >= 2 && value[0] == '-' &&
               (char.IsAsciiLetter(value[1]) || value[1] == '-');
    }
}
