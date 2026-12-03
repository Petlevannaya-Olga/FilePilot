using FilePilot.CommandLine.Definitions;
using FilePilot.CommandLine.Definitions.Arguments;
using FilePilot.CommandLine.Parsing;
using FilePilot.Core.Commands;

namespace FilePilot.CommandLine.Registration;

public sealed class CommandRegistrationBuilder
{
    private readonly string[] _nameParts;
    private readonly List<IArgumentDefinition> _positionals = [];
    private readonly List<IFlagArgumentDefinition> _flags = [];

    public CommandRegistrationBuilder(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        _nameParts = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        ValidateNameParts(_nameParts);
    }

    public CommandRegistrationBuilder Add<T>(PositionalArgument<T> argument)
    {
        ArgumentNullException.ThrowIfNull(argument);
        ValidateArgumentName(argument);

        _positionals.Add(argument);

        return this;
    }

    public CommandRegistrationBuilder Add<T>(FlagArgument<T> argument)
    {
        ArgumentNullException.ThrowIfNull(argument);
        ValidateArgumentName(argument);

        foreach (var existing in _flags)
        {
            if (string.Equals(existing.FlagName, argument.FlagName, StringComparison.Ordinal))
            {
                throw new ArgumentException(
                    $"Флаг '{argument.FlagName}' уже добавлен.",
                    nameof(argument));
            }
        }

        _flags.Add(argument);

        return this;
    }

    public CommandRegistrationBuilder Required<T>(
        string name,
        Func<string, T> converter,
        out PositionalArgument<T> argument)
    {
        argument = Argument.Required(name, converter);
        return Add(argument);
    }

    public CommandRegistrationBuilder RequiredFlag<T>(
        string flag,
        Func<string, T> converter,
        out FlagArgument<T> argument,
        string? name = null)
    {
        argument = Flag.Required(flag, converter, name);
        return Add(argument);
    }

    public CommandRegistrationBuilder OptionalFlag<T>(
        string flag,
        Func<string, T> converter,
        T defaultValue,
        out FlagArgument<T> argument,
        string? name = null)
    {
        argument = Flag.Optional(flag, converter, defaultValue, name);
        return Add(argument);
    }

    public CommandRegistration Build(
        Func<ParsedArguments, IFileSystemCommand> factory)
    {
        ArgumentNullException.ThrowIfNull(factory);

        var definition = new CommandDefinition(
            _nameParts,
            _positionals,
            _flags);

        return new CommandRegistration(definition, factory);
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
        var positionalExists = _positionals.Exists(existing =>
            string.Equals(existing.Name, argument.Name, StringComparison.Ordinal));

        var flagExists = _flags.Exists(existing =>
            string.Equals(existing.Name, argument.Name, StringComparison.Ordinal));

        if (positionalExists || flagExists)
        {
            throw new ArgumentException(
                $"Аргумент '{argument.Name}' уже добавлен.",
                nameof(argument));
        }
    }
}
