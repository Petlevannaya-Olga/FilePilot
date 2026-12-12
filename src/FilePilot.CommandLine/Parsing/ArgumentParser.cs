using FilePilot.CommandLine.Arguments;
using FilePilot.CommandLine.Exceptions;
using FilePilot.CommandLine.Registration;
using FilePilot.CommandLine.Tokenization;

namespace FilePilot.CommandLine.Parsing;

internal sealed class ArgumentParser
{
    private readonly CommandRegistration _registration;
    private readonly IReadOnlyList<Token> _tokens;
    private readonly Dictionary<IArgument, IArgumentValue> _values;

    private int _positionalIndex;

    private ArgumentParser(CommandRegistration registration, IReadOnlyList<Token> tokens)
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

    // Выполняет последовательный разбор токенов команды.
    private ArgumentParser ReadTokens()
    {
        // Пропускаем токены, составляющие имя команды.
        // Например, для команды "tree list" начинаем с индекса 2.
        var i = _registration.NameParts.Count;

        // Продолжаем разбор, пока остались необработанные токены.
        while (i < _tokens.Count)
        {
            // Получаем текущий токен по его индексу.
            var token = _tokens[i];

            // Проверяем, имеет ли текущий токен формат флага.
            if (LooksLikeFlag(token))
            {
                // Обрабатываем флаг и его значение.
                ParseFlag(i);

                // Пропускаем два обработанных токена: название флага и его значение.
                i += 2;
            }
            else
            {
                // Обрабатываем текущий токен как позиционный аргумент команды.
                ParsePositional(token);

                // Переходим к следующему токену, поскольку позиционный аргумент занимает один токен.
                i++;
            }
        }

        // Возвращаем текущий экземпляр парсера, чтобы обеспечить возможность цепочки вызовов (Fluent API).
        return this;
    }

    // Обрабатывает очередной позиционный аргумент команды.
    private void ParsePositional(Token token)
    {
        // Проверяем, остались ли в регистрации команды необработанные позиционные аргументы.
        if (_positionalIndex == _registration.Positionals.Count)
        {
            // Если все предусмотренные позиционные аргументы уже обработаны, текущий токен является лишним.
            throw new UnexpectedArgumentException(
                $"Лишний аргумент '{token.Value}'.");
        }

        // Получаем описание очередного позиционного аргумента из регистрации команды.
        var argument = _registration.Positionals[_positionalIndex];

        // Преобразуем строковое значение токена в требуемый тип с помощью конвертера, заданного при регистрации аргумента.
        // Сохраняем в словаре
        _values.Add(argument, argument.Convert(token.Value));

        // Увеличиваем индекс, чтобы при следующем вызове метода обработать следующий позиционный аргумент.
        _positionalIndex++;
    }

    // Обрабатывает флаг команды и его значение.
    private void ParseFlag(int index)
    {
        // Получаем токен, содержащий название флага.
        var token = _tokens[index];

        // Ищем описание флага в словаре зарегистрированных флагов.
        // Если флаг найден, его описание записывается в переменную flag.
        if (!_registration.Flags.TryGetValue(token.Value, out var flag))
        {
            // Если флаг не зарегистрирован для данной команды, выбрасываем исключение.
            throw new UnknownFlagException(
                $"Неизвестный флаг '{token.Value}' команды '{_registration.Name}'.");
        }

        // Проверяем, было ли значение этого флага уже сохранено в словаре обработанных аргументов.
        if (_values.ContainsKey(flag))
        {
            // Запрещаем повторное указание одного и того же флага.
            throw new DuplicateFlagException($"Флаг '{token.Value}' указан повторно.");
        }

        // Проверяем наличие значения флага.
        // Значение отсутствует в двух случаях:
        // 1. Флаг является последним токеном команды.
        // 2. Следующий токен распознаётся как другой флаг.
        if (index == _tokens.Count - 1 || LooksLikeFlag(_tokens[index + 1]))
        {
            throw new MissingArgumentException(
                $"Не указано значение флага '{token.Value}'.");
        }

        // Получаем строковое значение флага из следующего токена.
        var value = _tokens[index + 1].Value;

        // Преобразуем строковое значение в требуемый тип с помощью конвертера, заданного при регистрации флага.
        // Сохраняем результат в словаре 
        _values.Add(flag, flag.Convert(value));
    }

    // Проверяет наличие всех обязательных позиционных аргументов.
    private ArgumentParser ValidatePositionals()
    {
        // Позиционные аргументы обязательны и заполняются строго по порядку.

        // Сравниваем количество обработанных позиционных аргументов с количеством аргументов, предусмотренных регистрацией команды.
        if (_positionalIndex < _registration.Positionals.Count)
        {
            // Получаем описание первого отсутствующего позиционного аргумента.
            var argument = _registration.Positionals[_positionalIndex];

            // Выбрасываем исключение с указанием имени отсутствующего обязательного аргумента.
            throw new MissingArgumentException(
                $"Не указан обязательный аргумент '{argument.Name}'.");
        }

        // Если все позиционные аргументы переданы, возвращаем текущий экземпляр парсера для продолжения цепочки вызовов (Fluent API).
        return this;
    }

    // Проверяет наличие обязательных флагов и заполняет отсутствующие необязательные флаги значениями по умолчанию.
    private ArgumentParser CompleteFlags()
    {
        // Перебираем описания всех флагов, предусмотренных регистрацией команды.
        foreach (var flag in _registration.Flags.Values)
        {
            // Проверяем, ввел ли пользователь значение флага.
            if (_values.ContainsKey(flag))
            {
                // Если значение уже существует, переходим к следующему флагу.
                continue;
            }

            // Получаем значение флага по умолчанию.
            // Если оно отсутствует (null), считаем флаг обязательным и выбрасываем исключение.
            var defaultValue = flag.DefaultValue ??
                               throw new MissingArgumentException($"Не указан обязательный флаг '{flag.FlagName}'.");

            // Сохраняем значение по умолчанию в словаре аргументов.
            _values.Add(flag, defaultValue);
        }

        // Возвращаем текущий экземпляр парсера для продолжения цепочки вызовов (Fluent API).
        return this;
    }

    private CommandArguments Build()
    {
        return new CommandArguments(_values);
    }

    // Определяет, имеет ли токен синтаксический формат флага.
    private static bool LooksLikeFlag(Token token)
    {
        // Получаем строковое значение токена.
        var value = token.Value;

        // Токен не является флагом, если:
        // 1. Он был заключён в кавычки.
        // 2. Его длина меньше двух символов.
        // 3. Его первый символ не является дефисом.
        if (token.IsQuoted || value.Length < 2 || value[0] != '-')
            return false;

        // Считаем токен похожим на флаг, если после первого дефиса находится латинская буква (A–Z, a–z) или ещё один дефис (флаг может иметь два дефиса --).
        return char.IsAsciiLetter(value[1]) || value[1] == '-';
    }
}