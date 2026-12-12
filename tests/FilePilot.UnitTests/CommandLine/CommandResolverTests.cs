using FilePilot.CommandLine.Exceptions;
using FilePilot.CommandLine.Parsing;
using FilePilot.CommandLine.Registration;
using FilePilot.CommandLine.Tokenization;
using FilePilot.Core.Commands;
using Moq;

namespace FilePilot.UnitTests.CommandLine;

public sealed class CommandResolverTests
{
    // Проверяем выбор команды по всем частям составного имени.
    [Theory]
    [InlineData("tree list / -m local", "tree list")]
    [InlineData("tree goto /", "tree goto")]
    public void Resolve_WithCompoundCommandName_ReturnsMatchingRegistration(
        string input, string expectedName)
    {
        // Arrange
        var list = CreateRegistration("tree list");
        var goTo = CreateRegistration("tree goto");
        var registry = new CommandRegistry().Register(list).Register(goTo);
        var resolver = new CommandResolver(registry);
        var tokens = Tokenizer.Tokenize(input);

        // Act
        var registration = resolver.Resolve(tokens);

        // Assert
        Assert.Same(expectedName == "tree list" ? list : goTo, registration);
    }

    // Неполное имя, неизвестная часть имени и кавычки не образуют команду.
    [Theory]
    [InlineData("tree")]
    [InlineData("tree unknown")]
    [InlineData("tree \"list\"")]
    public void Resolve_WithInvalidCompoundCommandName_ThrowsUnknownCommandException(string input)
    {
        // Arrange
        var registry = new CommandRegistry().Register(CreateRegistration("tree list"));
        var resolver = new CommandResolver(registry);
        var tokens = Tokenizer.Tokenize(input);

        // Act & Assert
        Assert.Throws<UnknownCommandException>(() => resolver.Resolve(tokens));
    }

    // Resolver фиксирует состав реестра в момент создания.
    [Fact]
    public void Resolve_WithRegistrationAddedAfterConstruction_ThrowsUnknownCommandException()
    {
        // Arrange
        var registry = new CommandRegistry();
        var resolver = new CommandResolver(registry);
        registry.Register(CreateRegistration("connect"));
        var tokens = Tokenizer.Tokenize("connect /tmp");

        // Act & Assert
        Assert.Throws<UnknownCommandException>(() => resolver.Resolve(tokens));

        // Новый resolver уже видит добавленную регистрацию.
        Assert.Equal("connect", new CommandResolver(registry).Resolve(tokens).Name);
    }

    // Реестр — обязательная зависимость resolver.
    [Fact]
    public void Constructor_WithNullRegistry_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => new CommandResolver(null!));
    }

    // Для разрешения имени достаточно описания команды.
    // Создавать или выполнять реальную команду не нужно.
    private static CommandRegistration CreateRegistration(string name)
    {
        return CommandRegistrationBuilder
            .For(name)
            .Required("Address")
            .OptionalFlag("-m", "local")
            .Build((_, _) => Mock.Of<IFileSystemCommand>());
    }
}
