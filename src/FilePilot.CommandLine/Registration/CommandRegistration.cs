using FilePilot.CommandLine.Definitions;
using FilePilot.CommandLine.Parsing.Arguments;
using FilePilot.Core.Commands;

namespace FilePilot.CommandLine.Registration;

public sealed class CommandRegistration
{
    private readonly Func<CommandArguments, IFileSystemCommand> _factory;

    public CommandDefinition Definition { get; }

    internal CommandRegistration(
        CommandDefinition definition,
        Func<CommandArguments, IFileSystemCommand> factory)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(factory);

        Definition = definition;
        _factory = factory;
    }

    internal IFileSystemCommand Create(CommandArguments arguments)
    {
        ArgumentNullException.ThrowIfNull(arguments);

        return _factory(arguments) ?? throw new InvalidOperationException($"Фабрика '{Definition.Name}' вернула null.");
    }
}
