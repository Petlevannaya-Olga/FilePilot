using FilePilot.CommandLine.Definitions;
using FilePilot.CommandLine.Definitions.Arguments;
using FilePilot.CommandLine.Exceptions;
using FilePilot.CommandLine.Tokenization;

namespace FilePilot.CommandLine.Parsing;

public static class ArgumentParser
{
    private static bool LooksLikeFlag(Token token)
    {
        var value = token.Value;

        return !token.IsQuoted && value.Length >= 2 && value[0] == '-' &&
            (char.IsAsciiLetter(value[1]) || value[1] == '-');
    }
    public static ParsedArguments Parse(CommandDefinition definition, IReadOnlyList<Token> tokens, int start)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(tokens);
        if (start < 0 || start > tokens.Count)
            throw new ArgumentOutOfRangeException(nameof(start));

        var parsed = new ParsedArguments();
        int positional = 0;
        for (int i = start; i < tokens.Count; i++)
        {
            Token token = tokens[i];
            IArgumentDefinition argument;
            if (LooksLikeFlag(token))
            {
                if (!definition.Flags.TryGetValue(token.Value, out var flag))
                    throw new UnknownFlagException($"Неизвестный флаг '{token.Value}' команды '{definition.Name}'.");
                argument = flag;
                if (parsed.Contains(argument)) throw new DuplicateFlagException($"Флаг '{token.Value}' указан повторно.");
                if (i + 1 == tokens.Count || LooksLikeFlag(tokens[i + 1]))
                    throw new MissingArgumentException($"Не указано значение флага '{token.Value}'.");
                token = tokens[++i];
            }
            else
            {
                if (positional == definition.Positionals.Count)
                    throw new UnexpectedArgumentException($"Лишний аргумент '{token.Value}'.");
                argument = definition.Positionals[positional++];
            }
            parsed.Add(argument, argument.Convert(token.Value));
        }
        foreach (IArgumentDefinition argument in definition.Positionals.Concat(definition.Flags.Values))
        {
            if (parsed.Contains(argument)) continue;
            if (argument.IsRequired) throw new MissingArgumentException($"Не указан обязательный аргумент '{argument.FlagName ?? argument.Name}'.");
            parsed.Add(argument, argument.DefaultValue);
        }
        return parsed;
    }
}
