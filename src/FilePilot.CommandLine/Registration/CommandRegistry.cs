namespace FilePilot.CommandLine.Registration;

public sealed class CommandRegistry
{
    private readonly List<CommandRegistration> _registrations = [];

    public IReadOnlyCollection<CommandRegistration> Registrations =>
        _registrations.AsReadOnly();

    public void Register(CommandRegistration registration)
    {
        ArgumentNullException.ThrowIfNull(registration);

        var name = registration.Definition.Name;

        foreach (var existing in _registrations)
        {
            var existingName = existing.Definition.Name;

            if (string.Equals(existingName, name, StringComparison.Ordinal) ||
                IsPrefix(existingName, name) ||
                IsPrefix(name, existingName))
            {
                throw new ArgumentException(
                    $"Дублирующееся или неоднозначное имя '{name}'.",
                    nameof(registration));
            }
        }

        _registrations.Add(registration);
    }

    private static bool IsPrefix(string prefix, string name)
    {
        return name.Length > prefix.Length &&
               name.StartsWith(prefix, StringComparison.Ordinal) &&
               name[prefix.Length] == ' ';
    }
}
