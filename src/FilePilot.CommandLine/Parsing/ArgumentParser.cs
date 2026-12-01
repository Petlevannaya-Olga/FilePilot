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

        var parsed = new ParsedArguments(
            definition.Positionals.Count + definition.Flags.Count);
        var positional = 0;

        for (var i = start; i < tokens.Count; i++)
        {
            Token token = tokens[i];

            if (LooksLikeFlag(token))
            {
                ParseFlag(definition, tokens, parsed, ref i);
                continue;
            }

            if (positional == definition.Positionals.Count)
            {
                throw new UnexpectedArgumentException($"Лишний аргумент '{token.Value}'.");
            }

            IArgumentDefinition argument = definition.Positionals[positional++];
            parsed.Add(argument, argument.Convert(token.Value));
        }

        // Позиционные аргументы обязательны и заполняются строго по порядку.
        if (positional < definition.Positionals.Count)
        {
            throw MissingArgument(definition.Positionals[positional]);
        }

        foreach (IArgumentDefinition flag in definition.Flags.Values)
        {
            if (parsed.Contains(flag))
                continue;

            if (flag.IsRequired)
                throw MissingArgument(flag);

            parsed.Add(flag, flag.DefaultValue);
        }

        return parsed;
    }

    private static void ParseFlag(
        CommandDefinition definition,
        IReadOnlyList<Token> tokens,
        ParsedArguments parsed,
        ref int index)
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

        parsed.Add(flag, flag.Convert(tokens[++index].Value));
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
