using FilePilot.CommandLine.Definitions;
using FilePilot.CommandLine.Definitions.Arguments;
using FilePilot.CommandLine.Exceptions;
using FilePilot.CommandLine.Tokenization;

namespace FilePilot.CommandLine.Parsing;

public sealed class ArgumentParser
{
    private readonly CommandDefinition _definition;
    private readonly IReadOnlyList<Token> _tokens;
    private readonly Dictionary<IArgumentDefinition, IArgumentValue> _values;

    private int _positionalIndex;

    private ArgumentParser(
        CommandDefinition definition,
        IReadOnlyList<Token> tokens)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(tokens);

        if (definition.NameParts.Count > tokens.Count)
        {
            throw new ArgumentException(
                "Количество токенов меньше количества частей имени команды.",
                nameof(tokens));
        }

        _definition = definition;
        _tokens = tokens;
        _values = new Dictionary<IArgumentDefinition, IArgumentValue>();
    }

    public static ParsedArguments Parse(
        CommandDefinition definition,
        IReadOnlyList<Token> tokens)
    {
        return new ArgumentParser(definition, tokens)
            .ReadTokens()
            .ValidatePositionals()
            .CompleteFlags()
            .Build();
    }

    private ArgumentParser ReadTokens()
    {
        for (var i = _definition.NameParts.Count; i < _tokens.Count; i++)
        {
            var token = _tokens[i];

            if (LooksLikeFlag(token))
            {
                ParseFlag(i);
                i++;
                continue;
            }

            ParsePositional(token);
        }

        return this;
    }

    private void ParsePositional(Token token)
    {
        if (_positionalIndex == _definition.Positionals.Count)
        {
            throw new UnexpectedArgumentException(
                $"Лишний аргумент '{token.Value}'.");
        }

        var argument = _definition.Positionals[_positionalIndex];
        _values.Add(argument, argument.Convert(token.Value));
        _positionalIndex++;
    }

    private void ParseFlag(int index)
    {
        var token = _tokens[index];

        if (!_definition.Flags.TryGetValue(token.Value, out var flag))
        {
            throw new UnknownFlagException(
                $"Неизвестный флаг '{token.Value}' команды '{_definition.Name}'.");
        }

        if (_values.ContainsKey(flag))
        {
            throw new DuplicateFlagException(
                $"Флаг '{token.Value}' указан повторно.");
        }

        if (index + 1 == _tokens.Count || LooksLikeFlag(_tokens[index + 1]))
        {
            throw new MissingArgumentException(
                $"Не указано значение флага '{token.Value}'.");
        }

        var value = _tokens[index + 1].Value;
        _values.Add(flag, flag.Convert(value));
    }

    private ArgumentParser ValidatePositionals()
    {
        // Позиционные аргументы обязательны и заполняются строго по порядку.
        if (_positionalIndex < _definition.Positionals.Count)
        {
            var argument = _definition.Positionals[_positionalIndex];

            throw new MissingArgumentException(
                $"Не указан обязательный аргумент '{argument.Name}'.");
        }

        return this;
    }

    private ArgumentParser CompleteFlags()
    {
        foreach (var flag in _definition.Flags.Values)
        {
            if (_values.ContainsKey(flag))
                continue;

            if (flag.IsRequired)
            {
                throw new MissingArgumentException(
                    $"Не указан обязательный флаг '{flag.FlagName}'.");
            }

            var defaultValue = flag.DefaultValue
                ?? throw new InvalidOperationException(
                    $"Не задано значение по умолчанию для необязательного аргумента '{flag.Name}'.");

            _values.Add(flag, defaultValue);
        }

        return this;
    }

    private ParsedArguments Build()
    {
        // Передаём словарь результату. После Build парсер больше не используется.
        return new ParsedArguments(_values);
    }

    private static bool LooksLikeFlag(Token token)
    {
        var value = token.Value;

        return !token.IsQuoted && value.Length >= 2 && value[0] == '-' &&
               (char.IsAsciiLetter(value[1]) || value[1] == '-');
    }
}
