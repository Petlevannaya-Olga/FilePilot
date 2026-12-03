using FilePilot.CommandLine.Definitions.Arguments;
using FilePilot.CommandLine.Parsing;
using FilePilot.Core.Commands;

namespace FilePilot.CommandLine.Definitions;

public sealed class CommandDefinitionBuilder
{
    private readonly string[] _nameParts;
    private readonly List<IArgumentDefinition> _arguments = new();

    private Func<ParsedArguments, IFileSystemCommand>? _factory;

    public CommandDefinitionBuilder(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        _nameParts = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        ValidateNameParts(_nameParts);
    }

    public CommandDefinitionBuilder Add(IArgumentDefinition argument)
    {
        ArgumentNullException.ThrowIfNull(argument);

        ValidateArgument(argument);

        _arguments.Add(argument);

        return this;
    }

    public CommandDefinitionBuilder CreateWith(Func<ParsedArguments, IFileSystemCommand> factory)
    {
        ArgumentNullException.ThrowIfNull(factory);

        _factory = factory;

        return this;
    }

    public CommandDefinition Build()
    {
        if (_factory is null)
        {
            throw new InvalidOperationException("Не указана фабрика команды.");
        }

        var positionalArguments = _arguments
            .Where(argument => argument.FlagName is null);

        var flagArguments = _arguments
            .Where(argument => argument.FlagName is not null);

        return new CommandDefinition(
            _nameParts,
            positionalArguments,
            flagArguments,
            _factory);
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

    private void ValidateArgument(IArgumentDefinition argument)
    {
        foreach (var existing in _arguments)
        {
            if (string.Equals(
                    existing.Name,
                    argument.Name,
                    StringComparison.Ordinal))
            {
                throw new ArgumentException(
                    $"Аргумент '{argument.Name}' уже добавлен.",
                    nameof(argument));
            }

            if (argument.FlagName is not null &&
                string.Equals(
                    existing.FlagName,
                    argument.FlagName,
                    StringComparison.Ordinal))
            {
                throw new ArgumentException(
                    $"Флаг '{argument.FlagName}' уже добавлен.",
                    nameof(argument));
            }
        }
    }
}