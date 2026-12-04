using FilePilot.CommandLine.Definitions;
using FilePilot.CommandLine.Definitions.Arguments;
using FilePilot.CommandLine.Parsing;
using FilePilot.Core.Commands;

namespace FilePilot.CommandLine.Registration;

public static class CommandRegistrationBuilder
{
    public static CommandRegistrationBuilder<Func<ParsedArguments, IFileSystemCommand>> For(
        string name,
        Func<IFileSystemCommand> creator)
    {
        ArgumentNullException.ThrowIfNull(creator);

        return new(name, _ => creator());
    }

    public static CommandRegistrationBuilder<
        ArgumentBinder<T, Func<ParsedArguments, IFileSystemCommand>>> For<T>(
        string name,
        Func<T, IFileSystemCommand> creator)
    {
        ArgumentNullException.ThrowIfNull(creator);

        return new(name, read => args => creator(read(args)));
    }

    public static CommandRegistrationBuilder<
        ArgumentBinder<T1, ArgumentBinder<T2, Func<ParsedArguments, IFileSystemCommand>>>> For<T1, T2>(
        string name,
        Func<T1, T2, IFileSystemCommand> creator)
    {
        ArgumentNullException.ThrowIfNull(creator);

        return new(name, readFirst => readSecond => args =>
            creator(readFirst(args), readSecond(args)));
    }

    public static CommandRegistrationBuilder<
        ArgumentBinder<T1, ArgumentBinder<T2, ArgumentBinder<T3,
            Func<ParsedArguments, IFileSystemCommand>>>>> For<T1, T2, T3>(
        string name,
        Func<T1, T2, T3, IFileSystemCommand> creator)
    {
        ArgumentNullException.ThrowIfNull(creator);

        return new(name, readFirst => readSecond => readThird => args =>
            creator(readFirst(args), readSecond(args), readThird(args)));
    }
}

public sealed class CommandRegistrationBuilder<TPending>
{
    private readonly string[] _nameParts;
    private readonly IArgumentDefinition[] _positionals;
    private readonly IFlagArgumentDefinition[] _flags;

    internal TPending Pending { get; }

    internal CommandRegistrationBuilder(string name, TPending pending)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        _nameParts = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        ValidateNameParts(_nameParts);

        _positionals = [];
        _flags = [];
        Pending = pending;
    }

    private CommandRegistrationBuilder(
        string[] nameParts,
        IArgumentDefinition[] positionals,
        IFlagArgumentDefinition[] flags,
        TPending pending)
    {
        _nameParts = nameParts;
        _positionals = positionals;
        _flags = flags;
        Pending = pending;
    }

    internal CommandRegistrationBuilder<TNext> Append<TNext>(
        IArgumentDefinition argument,
        TNext next)
    {
        ValidateArgumentName(argument);

        if (argument is IFlagArgumentDefinition flag)
        {
            ValidateFlagName(flag);

            return new CommandRegistrationBuilder<TNext>(
                _nameParts,
                _positionals,
                [.. _flags, flag],
                next);
        }

        return new CommandRegistrationBuilder<TNext>(
            _nameParts,
            [.. _positionals, argument],
            _flags,
            next);
    }

    internal CommandDefinition CreateDefinition()
    {
        return new CommandDefinition(_nameParts, _positionals, _flags);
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
                if (char.IsAsciiLetterOrDigit(character) ||
                    character == '-')
                {
                    continue;
                }

                throw new ArgumentException(
                    $"Недопустимый символ '{character}' " +
                    $"в имени команды '{part}'.",
                    nameof(nameParts));
            }
        }
    }

    private void ValidateArgumentName(IArgumentDefinition argument)
    {
        foreach (var existing in _positionals)
        {
            if (string.Equals(existing.Name, argument.Name, StringComparison.Ordinal))
            {
                throw new ArgumentException(
                    $"Аргумент '{argument.Name}' уже добавлен.",
                    nameof(argument));
            }
        }

        foreach (var existing in _flags)
        {
            if (string.Equals(existing.Name, argument.Name, StringComparison.Ordinal))
            {
                throw new ArgumentException(
                    $"Аргумент '{argument.Name}' уже добавлен.",
                    nameof(argument));
            }
        }
    }

    private void ValidateFlagName(IFlagArgumentDefinition flag)
    {
        foreach (var existing in _flags)
        {
            if (string.Equals(existing.FlagName, flag.FlagName, StringComparison.Ordinal))
            {
                throw new ArgumentException(
                    $"Флаг '{flag.FlagName}' уже добавлен.",
                    nameof(flag));
            }
        }
    }
}
