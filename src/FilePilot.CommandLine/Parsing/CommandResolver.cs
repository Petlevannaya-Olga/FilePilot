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

    // Определяет, какой зарегистрированной команде соответствует последовательность входных токенов.
    internal CommandRegistration Resolve(IReadOnlyList<Token> tokens)
    {
        // Проверяем, что пользователь ввёл хотя бы один токен.
        if (tokens.Count == 0)
            throw new UnknownCommandException("Не указано имя команды.");

        // Храним максимальное количество совпавших начальных частей имени среди всех зарегистрированных команд.
        var longestMatchedPrefix = 0;

        // Перебираем все зарегистрированные команды.
        foreach (var registration in _registrations)
        {
            // Определяем количество последовательно совпавших частей
            // имени зарегистрированной команды и входных токенов.
            var matchedCount = CountMatchedParts(registration, tokens);

            // Если совпали все части имени зарегистрированной команды, возвращаем её регистрацию.
            if (matchedCount == registration.NameParts.Count)
                return registration;

            // Запоминаем максимальное количество совпавших частей.
            // Эта информация понадобится для формирования сообщения об ошибке.
            longestMatchedPrefix = Math.Max(longestMatchedPrefix, matchedCount);
        }

        // Если ни одна команда полностью не совпала, проверяем наличие токена после наиболее длинного совпавшего префикса.
        if (longestMatchedPrefix < tokens.Count)
        {
            // Получаем первый несовпавший токен после этого префикса.
            var unmatchedToken = tokens[longestMatchedPrefix];

            // Проверяем, был ли этот токен заключён в кавычки.
            if (unmatchedToken.IsQuoted)
            {
                // Части имени команды не должны заключаться в кавычки.
                throw new UnknownCommandException(
                    $"Часть имени команды в позиции {unmatchedToken.Position} " +
                    "не должна быть заключена в кавычки.");
            }
        }

        // Определяем количество токенов для сообщения об ошибке:
        // все совпавшие части имени и один несовпавший токен, если он существует.
        // Math.Min ограничивает количество имеющимися токенами.
        var count = Math.Min(longestMatchedPrefix + 1, tokens.Count);

        // Формируем строковое представление неизвестной или неполной команды.
        var name = string.Join(' ', tokens
            .Take(count) // Берём первые count токенов.
            .Select(token => token.Value)); // Извлекаем их строковые значения.

        // Сообщаем, что подходящая регистрация команды не найдена.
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