using System.Collections.Frozen;
using FilePilot.CommandLine.Arguments;
using FilePilot.CommandLine.Exceptions;
using FilePilot.CommandLine.Tokenization;

namespace FilePilot.CommandLine.Parsing.Arguments;

internal sealed class ArgumentParser
{
    private readonly string _commandName;
    private readonly int _namePartCount;
    private readonly int[] _positionals;
    private readonly FrozenDictionary<string, int> _flags;
    private readonly string?[] _requiredMessages;

    private ArgumentParser(
        string commandName,
        int namePartCount,
        int[] positionals,
        FrozenDictionary<string, int> flags,
        string?[] requiredMessages)
    {
        _commandName = commandName;
        _namePartCount = namePartCount;
        _positionals = positionals;
        _flags = flags;
        _requiredMessages = requiredMessages;
    }

    internal static ArgumentParser Prepare(
        string commandName,
        int namePartCount,
        Argument[] arguments)
    {
        var layout = new Layout(arguments.Length);
        var names = new HashSet<string>(StringComparer.Ordinal);

        for (var index = 0; index < arguments.Length; index++)
        {
            var argument = arguments[index];

            if (!names.Add(argument.Name))
            {
                throw new ArgumentException($"Аргумент '{argument.Name}' уже добавлен.", nameof(arguments));
            }

            argument.Configure(layout, index);
        }

        return layout.Build(commandName, namePartCount);
    }

    internal string?[] Parse(IReadOnlyList<Token> tokens)
    {
        ArgumentNullException.ThrowIfNull(tokens);

        if (_namePartCount > tokens.Count)
        {
            throw new ArgumentException("Количество токенов меньше количества частей имени команды.", nameof(tokens));
        }

        var values = _requiredMessages.Length == 0
            ? Array.Empty<string?>()
            : new string?[_requiredMessages.Length];

        var positionalIndex = 0;

        for (var i = _namePartCount; i < tokens.Count; i++)
        {
            var token = tokens[i];

            if (LooksLikeFlag(token))
            {
                i = ReadFlag(tokens, values, i);
                continue;
            }

            ReadPositional(token, values, positionalIndex++);
        }

        ValidateRequired(values, positionalIndex);
        return values;
    }

    private void ReadPositional(Token token, string?[] values, int positionalIndex)
    {
        if (positionalIndex == _positionals.Length)
            throw new UnexpectedArgumentException($"Лишний аргумент '{token.Value}'.");

        values[_positionals[positionalIndex]] = token.Value;
    }

    // Возвращает индекс последнего обработанного токена (значения флага).
    private int ReadFlag(IReadOnlyList<Token> tokens, string?[] values, int index)
    {
        var token = tokens[index];

        if (!_flags.TryGetValue(token.Value, out var slot))
        {
            throw new UnknownFlagException(
                $"Неизвестный флаг '{token.Value}' команды '{_commandName}'.");
        }

        if (values[slot] is not null)
            throw new DuplicateFlagException($"Флаг '{token.Value}' указан повторно.");

        var valueIndex = index + 1;

        if (valueIndex == tokens.Count || LooksLikeFlag(tokens[valueIndex]))
            throw new MissingArgumentException($"Не указано значение флага '{token.Value}'.");

        values[slot] = tokens[valueIndex].Value;
        return valueIndex;
    }

    private void ValidateRequired(string?[] values, int positionalIndex)
    {
        // Сначала позиционные аргументы, затем флаги.
        if (positionalIndex < _positionals.Length)
            throw new MissingArgumentException(_requiredMessages[_positionals[positionalIndex]]!);

        for (var i = 0; i < _requiredMessages.Length; i++)
        {
            if (values[i] is null && _requiredMessages[i] is { } message)
                throw new MissingArgumentException(message);
        }
    }

    private static bool LooksLikeFlag(Token token)
    {
        var value = token.Value;

        return !token.IsQuoted && value.Length >= 2 && value[0] == '-' &&
               (char.IsAsciiLetter(value[1]) || value[1] == '-');
    }

    internal sealed class Layout
    {
        private readonly List<int> _positionals = [];
        private readonly Dictionary<string, int> _flags = new(StringComparer.Ordinal);
        private readonly string?[] _requiredMessages;

        internal Layout(int argumentCount)
        {
            _requiredMessages = new string?[argumentCount];
        }

        internal void AddPositional(int index, string name)
        {
            _positionals.Add(index);
            _requiredMessages[index] = $"Не указан обязательный аргумент '{name}'.";
        }

        internal void AddFlag(int index, string flagName, bool isRequired)
        {
            if (!_flags.TryAdd(flagName, index))
            {
                throw new ArgumentException($"Флаг '{flagName}' уже добавлен.", nameof(flagName));
            }

            if (isRequired)
                _requiredMessages[index] = $"Не указан обязательный флаг '{flagName}'.";
        }

        internal ArgumentParser Build(string commandName, int namePartCount)
        {
            return new ArgumentParser(
                commandName,
                namePartCount,
                _positionals.ToArray(),
                _flags.ToFrozenDictionary(StringComparer.Ordinal),
                (string?[])_requiredMessages.Clone());
        }
    }
}