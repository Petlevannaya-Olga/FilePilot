using FilePilot.CommandLine.Definitions.Arguments;
using FilePilot.CommandLine.Parsing;
using FilePilot.Core.Commands;

namespace FilePilot.CommandLine.Definitions;

public sealed class CommandDefinitionBuilder
{
    private readonly string[] _nameParts;
    private readonly List<IArgumentDefinition> _arguments = new();
    private Func<ParsedArguments, ICommand>? _factory;

    public CommandDefinitionBuilder(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        _nameParts = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        foreach (var part in _nameParts)
        {
            if (!char.IsAsciiLetter(part[0]) ||
                part.Any(c => !char.IsAsciiLetterOrDigit(c) && c != '-'))
            {
                throw new ArgumentException("Некорректное имя команды.", nameof(name));
            }
        }
    }

    public CommandDefinitionBuilder Add<T>(ArgumentDefinition<T> argument)
    {
        ArgumentNullException.ThrowIfNull(argument);

        if (_arguments.Exists(a =>
                string.Equals(a.Name, argument.Name, StringComparison.Ordinal) ||
                (a.FlagName is not null &&
                 string.Equals(a.FlagName, argument.FlagName, StringComparison.Ordinal))))
        {
            throw new ArgumentException(
                $"Повторное описание аргумента '{argument.Name}'.",
                nameof(argument));
        }

        _arguments.Add(argument);

        return this;
    }

    public CommandDefinitionBuilder CreateWith(Func<ParsedArguments, ICommand> factory)
    {
        ArgumentNullException.ThrowIfNull(factory);
        _factory = factory;
        return this;
    }

    public CommandDefinition Build() => new(
        _nameParts,
        _arguments.Where(a => a.FlagName is null),
        _arguments.Where(a => a.FlagName is not null),
        _factory ?? throw new InvalidOperationException("Не указана фабрика команды."));
}