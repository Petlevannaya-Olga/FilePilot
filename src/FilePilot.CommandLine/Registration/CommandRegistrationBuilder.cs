using FilePilot.CommandLine.Definitions.Arguments;
using FilePilot.CommandLine.Parsing.Arguments;
using FilePilot.Core.Commands;

namespace FilePilot.CommandLine.Registration;

public static class CommandRegistrationBuilder
{
    public static CommandRegistrationBuilder<Func<CommandArguments, IFileSystemCommand>> For(string name)
    {
        return new(name, static factory => factory);
    }
}

public sealed class CommandRegistrationBuilder<TPending>
{
    private readonly string[] _nameParts;
    private readonly IArgument[] _arguments;
    private readonly Func<TPending, Func<CommandArguments, IFileSystemCommand>> _bind;

    internal CommandRegistrationBuilder(
        string name,
        Func<TPending, Func<CommandArguments, IFileSystemCommand>> bind)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        _nameParts = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        ValidateNameParts(_nameParts);
        _arguments = [];
        _bind = bind;
    }

    private CommandRegistrationBuilder(
        string[] nameParts,
        IArgument[] arguments,
        Func<TPending, Func<CommandArguments, IFileSystemCommand>> bind)
    {
        _nameParts = nameParts;
        _arguments = arguments;
        _bind = bind;
    }

    internal CommandRegistrationBuilder<ArgumentBinder<T, TPending>> Append<T>(Argument<T> argument)
    {
        ValidateArgument(argument);

        Func<CommandArguments, T> read = args => args.Get(argument);
        var bind = _bind;

        return new CommandRegistrationBuilder<ArgumentBinder<T, TPending>>(
            _nameParts,
            [.. _arguments, argument],
            pending => bind(pending(read)));
    }

    internal CommandRegistration CreateRegistration(TPending pending)
    {
        return new CommandRegistration(_nameParts, _arguments, _bind(pending));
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

#pragma warning disable CA1859
    private void ValidateArgument(IArgument argument)
#pragma warning restore CA1859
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
            if (existing is IFlagArgument existingFlag &&
                string.Equals(existingFlag.FlagName, flag.FlagName, StringComparison.Ordinal))
            {
                throw new ArgumentException(
                    $"Флаг '{flag.FlagName}' уже добавлен.",
                    nameof(argument));
            }
        }
    }
}
