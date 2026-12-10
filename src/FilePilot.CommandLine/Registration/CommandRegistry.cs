namespace FilePilot.CommandLine.Registration;

public sealed class CommandRegistry
{
    private readonly List<CommandRegistration> _registrations = [];

    public IReadOnlyCollection<CommandRegistration> Registrations => _registrations.AsReadOnly();

    public CommandRegistry Register(CommandRegistration registration)
    {
        ArgumentNullException.ThrowIfNull(registration);

        var name = registration.Name;

        foreach (var existing in _registrations)
        {
            var existingName = existing.Name;

            // Гарантирует, что имя одной зарегистрированной команды не является начальной частью имени другой.
            if (string.Equals(existingName, name, StringComparison.Ordinal) ||
                IsCommandPrefix(existingName, name) ||
                IsCommandPrefix(name, existingName))
            {
                throw new ArgumentException($"Дублирующееся или неоднозначное имя '{name}'.", nameof(registration));
            }
        }

        _registrations.Add(registration);

        return this;
    }

    // Проверить, не является ли одна команда началом другой, с учётом пробела между словами.
    private static bool IsCommandPrefix(string prefix, string name)
    {
        return name.Length > prefix.Length &&
               name.StartsWith(prefix, StringComparison.Ordinal) &&
               name[prefix.Length] == ' ';
    }
}
