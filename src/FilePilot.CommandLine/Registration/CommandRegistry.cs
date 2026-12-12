namespace FilePilot.CommandLine.Registration;

// Единая точка регистрации и получения по ключу
// Проще контролировать зависимости, реестр передается явно туда, где он нужен
// Паттерн от Мартина Фаулера
// Явная передача делает зависимости видимыми и упращает тестирование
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
            // Нельзя одновременно tree и tree list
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

    // Метод IsPrefix() необходим для предотвращения регистрации команд с конфликтующими именами, например tree и tree list.
    // Это исключает неоднозначность при поиске команды и устраняет зависимость результата от порядка регистрации команд.
    // При этом проверка пробела гарантирует, что tree и treehouse не считаются конфликтующими именами.

    // Проверяет, является ли prefix начальной частью имени команды, состоящей из одной или нескольких полных частей имени.
    private static bool IsCommandPrefix(string prefix, string name)
    {
        // Проверяем, что имя команды длиннее предполагаемого префикса.
        // Одинаковые имена не считаются префиксами друг друга.
        return name.Length > prefix.Length &&

               // Проверяем, начинается ли имя команды с префикса.
               name.StartsWith(prefix, StringComparison.Ordinal) &&

               // Проверяем, что сразу после префикса находится пробел.
               // Это гарантирует совпадение целой части имени команды,
               // а не произвольного фрагмента слова.
               name[prefix.Length] == ' ';
    }
}