using FilePilot.CommandLine.Arguments;
using FilePilot.CommandLine.Parsing.Arguments;
using FilePilot.CommandLine.Tokenization;
using FilePilot.Core.Commands;

namespace FilePilot.CommandLine.Registration;

public sealed class CommandRegistration
{
    private readonly string[] _nameParts;
    private readonly Func<IReadOnlyList<Token>, IFileSystemCommand> _creator;

    public string Name { get; }
    internal string FirstNamePart => _nameParts[0];
    internal int NamePartCount => _nameParts.Length;

    private CommandRegistration(
        string name, string[] nameParts, Func<IReadOnlyList<Token>, IFileSystemCommand> creator)
    {
        Name = name;
        _nameParts = nameParts;
        _creator = creator;
    }

    public static CommandRegistrationBuilder For(string name) => new(name);

    internal static CommandRegistration Prepare(
        string name, Argument[] arguments, Func<string?[], IFileSystemCommand> creator)
    {
        var nameParts = ParseName(name);
        var normalizedName = string.Join(' ', nameParts);
        var parser = ArgumentParser.Prepare(normalizedName, nameParts.Length, arguments);

        return new CommandRegistration(normalizedName, nameParts, tokens => creator(parser.Parse(tokens)));
    }

    internal int CountMatchingNameParts(IReadOnlyList<Token> tokens)
    {
        var matched = 0;

        while (matched < _nameParts.Length && matched < tokens.Count &&
               !tokens[matched].IsQuoted &&
               string.Equals(_nameParts[matched], tokens[matched].Value, StringComparison.Ordinal))
        {
            matched++;
        }

        return matched;
    }

    internal bool ConflictsWith(CommandRegistration other)
    {
        return string.Equals(Name, other.Name, StringComparison.Ordinal) ||
               IsPrefix(Name, other.Name) || IsPrefix(other.Name, Name);
    }

    private static bool IsPrefix(string prefix, string name)
    {
        return name.Length > prefix.Length &&
               name.StartsWith(prefix, StringComparison.Ordinal) &&
               name[prefix.Length] == ' ';
    }

    internal IFileSystemCommand Create(IReadOnlyList<Token> tokens)
    {
        return _creator(tokens) ?? throw new InvalidOperationException($"Фабрика '{Name}' вернула null.");
    }

    private static string[] ParseName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        var parts = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        foreach (var part in parts)
        {
            if (!char.IsAsciiLetter(part[0]))
            {
                throw new ArgumentException(
                    $"Часть имени команды '{part}' должна начинаться с латинской буквы.", nameof(name));
            }

            foreach (var character in part)
            {
                if (!char.IsAsciiLetterOrDigit(character) && character != '-')
                {
                    throw new ArgumentException(
                        $"Недопустимый символ '{character}' в имени команды '{part}'.", nameof(name));
                }
            }
        }

        return parts;
    }
}
