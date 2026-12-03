using FilePilot.CommandLine.Definitions;
using FilePilot.CommandLine.Parsing;
using FilePilot.Core.Commands;

namespace FilePilot.CommandLine.Registration;

public sealed class FileSystemCommandFactory
{
    private readonly Dictionary<CommandDefinition, Func<ParsedArguments, IFileSystemCommand>> _factories;

    public FileSystemCommandFactory(
        IReadOnlyDictionary<CommandDefinition, Func<ParsedArguments, IFileSystemCommand>> factories)
    {
        ArgumentNullException.ThrowIfNull(factories);

        _factories = new Dictionary<CommandDefinition, Func<ParsedArguments, IFileSystemCommand>>(factories);
    }

    internal IFileSystemCommand Create(CommandDefinition definition, ParsedArguments arguments)
    {
        if (!_factories.TryGetValue(definition, out var factory))
        {
            throw new InvalidOperationException($"Команда '{definition.Name}' не зарегистрирована.");
        }

        return factory(arguments) ?? throw new InvalidOperationException($"Фабрика '{definition.Name}' вернула null.");
    }
}
