using FilePilot.CommandLine.Registration;
using FilePilot.CommandLine.Definitions.Arguments;
using FilePilot.CommandLine.Exceptions;
using FilePilot.CommandLine.Tokenization;

namespace FilePilot.CommandLine.Parsing.Arguments;

public sealed class ArgumentParser
{
    private readonly CommandRegistration _registration;
    private readonly IReadOnlyList<Token> _tokens;
    private readonly Dictionary<IArgument, IArgumentValue> _values;

    private int _positionalIndex;

    private ArgumentParser(
        CommandRegistration registration,
        IReadOnlyList<Token> tokens)
    {
        ArgumentNullException.ThrowIfNull(registration);
        ArgumentNullException.ThrowIfNull(tokens);

        if (registration.NameParts.Count > tokens.Count)
        {
            throw new ArgumentException(
                "Количество токенов меньше количества частей имени команды.",
                nameof(tokens));
        }

        _registration = registration;
        _tokens = tokens;
        _values = new Dictionary<IArgument, IArgumentValue>();
    }

    public static CommandArguments Parse(
        CommandRegistration registration,
        IReadOnlyList<Token> tokens)
    {
        return new ArgumentParser(registration, tokens)
            .ReadTokens()
            .ValidatePositionals()
            .CompleteFlags()
            .Build();
    }

    private ArgumentParser ReadTokens()
    {
        var i = _registration.NameParts.Count;

        while (i < _tokens.Count)
        {
            var token = _tokens[i];

            if (LooksLikeFlag(token))
            {
                ParseFlag(i);
                i += 2; // Флаг занимает два токена (флаг и его значение)
            }
            else
            {
                ParsePositional(token);
                i++;
            }
        }

        return this;
    }

    private void ParsePositional(Token token)
    {
        if (_positionalIndex == _registration.Positionals.Count)
        {
            throw new UnexpectedArgumentException($"Лишний аргумент '{token.Value}'.");
        }

        var argument = _registration.Positionals[_positionalIndex];
        _values.Add(argument, argument.Convert(token.Value));
        _positionalIndex++;
    }

    private void ParseFlag(int index)
    {
        var token = _tokens[index];

        if (!_registration.Flags.TryGetValue(token.Value, out var flag))
        {
            throw new UnknownFlagException($"Неизвестный флаг '{token.Value}' команды '{_registration.Name}'.");
        }

        if (_values.ContainsKey(flag))
        {
            throw new DuplicateFlagException($"Флаг '{token.Value}' указан повторно.");
        }

        if (index == _tokens.Count - 1 || LooksLikeFlag(_tokens[index + 1]))
        {
            throw new MissingArgumentException($"Не указано значение флага '{token.Value}'.");
        }

        var value = _tokens[index + 1].Value;
        _values.Add(flag, flag.Convert(value));
    }

    private ArgumentParser ValidatePositionals()
    {
        // Позиционные аргументы обязательны и заполняются строго по порядку.
        if (_positionalIndex < _registration.Positionals.Count)
        {
            var argument = _registration.Positionals[_positionalIndex];

            throw new MissingArgumentException(
                $"Не указан обязательный аргумент '{argument.Name}'.");
        }

        return this;
    }

    private ArgumentParser CompleteFlags()
    {
        foreach (var flag in _registration.Flags.Values)
        {
            if (_values.ContainsKey(flag))
                continue;

            var defaultValue = flag.DefaultValue
                ?? throw new MissingArgumentException(
                    $"Не указан обязательный флаг '{flag.FlagName}'.");

            _values.Add(flag, defaultValue);
        }

        return this;
    }

    private CommandArguments Build()
    {
        // Передаём словарь результату. После Build парсер больше не используется.
        return new CommandArguments(_values);
    }

    private static bool LooksLikeFlag(Token token)
    {
        var value = token.Value;

        if (token.IsQuoted || value.Length < 2 || value[0] != '-')
            return false;

        return char.IsAsciiLetter(value[1]) || value[1] == '-';
    }
}
