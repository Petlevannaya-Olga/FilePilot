using FilePilot.CommandLine.Registration;
using FilePilot.Core.Commands;
using Moq;

namespace FilePilot.UnitTests.CommandLine;

public sealed class CommandRegistryTests
{
    // Проверяем, что новый реестр не содержит регистраций.
    [Fact]
    public void Constructor_WithoutRegistrations_IsEmpty()
    {
        // Arrange & Act
        var registry = new CommandRegistry();

        // Assert
        Assert.Empty(registry.Registrations);
    }

    // Проверяем, что реестр хранит именно переданный объект,
    // а не создаёт его копию.
    [Fact]
    public void Register_WithValidRegistration_StoresSameInstance()
    {
        // Arrange
        var registry = new CommandRegistry();
        var registration = CreateRegistration("connect");

        // Act
        registry.Register(registration);

        // Assert
        var actual = Assert.Single(registry.Registrations);

        Assert.Same(registration, actual);
    }

    // Проверяем, что сохраняется порядок регистрации команд.
    [Fact]
    public void Register_WithMultipleCommands_PreservesOrder()
    {
        // Arrange
        var registry = new CommandRegistry();

        var first = CreateRegistration("connect");
        var second = CreateRegistration("disconnect");

        // Act
        registry.Register(first);
        registry.Register(second);

        // Assert
        Assert.Collection(
            registry.Registrations,
            registration => Assert.Same(first, registration),
            registration => Assert.Same(second, registration));
    }

    // Проверяем, что Register возвращает текущий экземпляр реестра.
    // Это необходимо для реализации Fluent Interface.
    [Fact]
    public void Register_WithValidRegistration_ReturnsSameRegistry()
    {
        // Arrange
        var registry = new CommandRegistry();
        var registration = CreateRegistration("connect");

        // Act
        var result = registry.Register(registration);

        // Assert
        Assert.Same(registry, result);
    }

    // Проверяем возможность последовательной регистрации
    // команд с помощью цепочки вызовов.
    [Fact]
    public void Register_WithFluentChain_AddsAllRegistrations()
    {
        // Arrange
        var registry = new CommandRegistry();

        // Act
        var result = registry
            .Register(CreateRegistration("connect"))
            .Register(CreateRegistration("disconnect"))
            .Register(CreateRegistration("tree list"));

        // Assert
        Assert.Same(registry, result);
        Assert.Equal(3, registry.Registrations.Count);
    }

    // Проверяем запрет одинаковых составных имён.
    // Лишние пробелы удаляются при формировании регистрации.
    [Fact]
    public void Register_WithNormalizedDuplicateName_ThrowsArgumentException()
    {
        // Arrange
        var registry = new CommandRegistry();

        registry.Register(CreateRegistration("tree list"));

        var duplicate = CreateRegistration("tree   list");

        // Act & Assert
        Assert.Throws<ArgumentException>(
            () => registry.Register(duplicate));
    }

    // Проверяем запрет неоднозначных имён команд.
    // Имя одной команды не должно быть начальной частью
    // имени другой команды по границе полного слова.
    //
    // Проверяем оба порядка регистрации.
    [Theory]
    [InlineData("tree", "tree list")]
    [InlineData("tree list", "tree")]
    [InlineData("file", "file copy")]
    [InlineData("file copy", "file")]
    [InlineData("file copy", "file copy recursive")]
    [InlineData("file copy recursive", "file copy")]
    public void Register_WithAmbiguousNames_ThrowsArgumentException(
        string firstName,
        string secondName)
    {
        // Arrange
        var registry = new CommandRegistry();

        registry.Register(CreateRegistration(firstName));

        var registration = CreateRegistration(secondName);

        // Act & Assert
        Assert.Throws<ArgumentException>(
            () => registry.Register(registration));

        // Неудачная регистрация не должна изменять реестр.
        Assert.Single(registry.Registrations);
    }

    // Проверяем регистрацию похожих, но однозначных имён.
    // Совпадение отдельных символов или первых слов
    // ещё не означает конфликт между командами.
    [Theory]
    [InlineData("tree", "treehouse")]
    [InlineData("treehouse", "tree")]
    [InlineData("tree list", "tree goto")]
    [InlineData("file copy", "file move")]
    [InlineData("connect", "disconnect")]
    [InlineData("file", "filename")]
    public void Register_WithNonConflictingNames_AddsBothCommands(
        string firstName,
        string secondName)
    {
        // Arrange
        var registry = new CommandRegistry();

        var first = CreateRegistration(firstName);
        var second = CreateRegistration(secondName);

        // Act
        registry.Register(first);
        registry.Register(second);

        // Assert
        Assert.Equal(2, registry.Registrations.Count);

        Assert.Contains(first, registry.Registrations);
        Assert.Contains(second, registry.Registrations);
    }

    // Проверяем, что имена команд чувствительны к регистру.
    // В реестре используется StringComparison.Ordinal.
    [Fact]
    public void Register_WithDifferentNameCase_AddsBothCommands()
    {
        // Arrange
        var registry = new CommandRegistry();

        // Act
        registry.Register(CreateRegistration("connect"));
        registry.Register(CreateRegistration("Connect"));

        // Assert
        Assert.Equal(2, registry.Registrations.Count);
    }

    // Проверяем передачу null вместо регистрации.
    [Fact]
    public void Register_WithNullRegistration_ThrowsArgumentNullException()
    {
        // Arrange
        var registry = new CommandRegistry();

        // Act & Assert
        Assert.Throws<ArgumentNullException>(
            () => registry.Register(null!));

        Assert.Empty(registry.Registrations);
    }

    // Проверяем, что неудачная регистрация не изменяет
    // ранее зарегистрированные команды.
    [Fact]
    public void Register_WithDuplicateName_PreservesExistingRegistrations()
    {
        // Arrange
        var registry = new CommandRegistry();

        var first = CreateRegistration("connect");
        var second = CreateRegistration("disconnect");

        registry.Register(first);
        registry.Register(second);

        // Act
        Assert.Throws<ArgumentException>(
            () => registry.Register(CreateRegistration("connect")));

        // Assert
        Assert.Collection(
            registry.Registrations,
            registration => Assert.Same(first, registration),
            registration => Assert.Same(second, registration));
    }

    // Проверяем, что после неудачной регистрации
    // реестр продолжает корректно работать.
    [Fact]
    public void Register_WithPreviousFailedRegistration_AllowsNewRegistration()
    {
        // Arrange
        var registry = new CommandRegistry();

        registry.Register(CreateRegistration("connect"));

        Assert.Throws<ArgumentException>(
            () => registry.Register(CreateRegistration("connect")));

        var registration = CreateRegistration("disconnect");

        // Act
        registry.Register(registration);

        // Assert
        Assert.Equal(2, registry.Registrations.Count);
        Assert.Contains(registration, registry.Registrations);
    }

    // Реестр работает только с описанием команды. Для фабричного делегата
    // достаточно мока интерфейса IFileSystemCommand.
    private static CommandRegistration CreateRegistration(string name)
    {
        return CommandRegistrationBuilder
            .For(name)
            .Required("Address")
            .OptionalFlag("-m", "local", name: "Mode")
            .Build((_, _) => Mock.Of<IFileSystemCommand>());
    }
}
