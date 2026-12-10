using FilePilot.CommandLine.Arguments;
using FilePilot.Core.Commands;

namespace FilePilot.CommandLine.Registration;

internal sealed class CommandDefinition
{
    private readonly string[] _nameParts;
    private readonly IArgument[] _arguments;

    internal CommandDefinition(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        _nameParts = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        ValidateNameParts(_nameParts);
        _arguments = [];
    }

    private CommandDefinition(string[] nameParts, IArgument[] arguments)
    {
        _nameParts = nameParts;
        _arguments = arguments;
    }

    internal CommandDefinition Append(IArgument argument)
    {
        ValidateArgument(argument);

        return new CommandDefinition(_nameParts, [.. _arguments, argument]);
    }

    internal CommandRegistration CreateRegistration(Func<CommandArguments, IFileSystemCommand> factory)
    {
        return new CommandRegistration(_nameParts, _arguments, factory);
    }

    private static void ValidateNameParts(string[] nameParts)
    {
        foreach (var part in nameParts)
        {
            if (!char.IsAsciiLetter(part[0]))
            {
                throw new ArgumentException(
                    $"Часть имени команды '{part}' " +
                    "должна начинаться с латинской буквы.",
                    nameof(nameParts));
            }

            foreach (var character in part)
            {
                if (char.IsAsciiLetterOrDigit(character) || character == '-')
                    continue;

                throw new ArgumentException(
                    $"Недопустимый символ '{character}' в имени команды '{part}'.",
                    nameof(nameParts));
            }
        }
    }

    // Проверяет, что аргумент с таким именем ещё не добавлен. Если аргумент является флагом,
    // дополнительно проверяется уникальность имени флага.
    private void ValidateArgument(IArgument argument)
    {
        foreach (var existing in _arguments)
        {
            if (string.Equals(existing.Name, argument.Name, StringComparison.Ordinal))
            {
                throw new ArgumentException(
                    $"Аргумент '{argument.Name}' уже добавлен.",
                    nameof(argument));
            }
        }

        if (argument is not IFlagArgument flag)
            return;

        foreach (var existing in _arguments)
        {
            if (existing is IFlagArgument existingFlag && string.Equals(existingFlag.FlagName, flag.FlagName, StringComparison.Ordinal))
            {
                throw new ArgumentException($"Флаг '{flag.FlagName}' уже добавлен.", nameof(argument));
            }
        }
    }
}
