using System.Collections.Frozen;
using FilePilot.CommandLine.Tokenization;

namespace FilePilot.CommandLine.Parsing.Arguments;

internal sealed class ArgumentLayout
{
    private readonly List<int> _positionals = [];
    private readonly Dictionary<string, int> _flags = new(StringComparer.Ordinal);
    private readonly string?[] _requiredMessages;

    public ArgumentLayout(int argumentCount)
    {
        _requiredMessages = new string?[argumentCount];
    }

    public void AddPositional(int index, string name)
    {
        _positionals.Add(index);
        _requiredMessages[index] = $"Не указан обязательный аргумент '{name}'.";
    }

    public void AddFlag(int index, string flagName, bool isRequired)
    {
        if (!_flags.TryAdd(flagName, index))
        {
            throw new ArgumentException($"Флаг '{flagName}' уже добавлен.", nameof(flagName));
        }

        if (isRequired)
            _requiredMessages[index] = $"Не указан обязательный флаг '{flagName}'.";
    }

    public Func<IReadOnlyList<Token>, string?[]> Build(string commandName, int namePartCount)
    {
        var positionals = _positionals.ToArray();
        var flags = _flags.ToFrozenDictionary(StringComparer.Ordinal);
        var requiredMessages = (string?[])_requiredMessages.Clone();

        return tokens => ArgumentParser.Parse(
            commandName, namePartCount, positionals, flags, requiredMessages, tokens);
    }
}
