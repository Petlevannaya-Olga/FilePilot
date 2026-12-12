using FilePilot.CommandLine.Arguments;

namespace FilePilot.UnitTests.CommandLine;

public sealed class CommandArgumentsTests
{
    // Проверяем получение типизированного значения аргумента.
    [Fact]
    public void Get_WithRegisteredArgument_ReturnsValue()
    {
        // Arrange
        var argument = new PositionalArgument<int>("Count", int.Parse);
        var arguments = new CommandArguments(new Dictionary<IArgument, IArgumentValue>
        {
            [argument] = new ArgumentValue<int>(42)
        });

        // Act
        var result = arguments.Get(argument);

        // Assert
        Assert.Equal(42, result);
    }

    // Аргумент другой регистрации не становится известным только из-за совпадения имени.
    [Fact]
    public void Get_WithUnregisteredArgument_ThrowsInvalidOperationException()
    {
        // Arrange
        var registered = new PositionalArgument<int>("Count", int.Parse);
        var unknown = new PositionalArgument<int>("Count", int.Parse);
        var arguments = new CommandArguments(new Dictionary<IArgument, IArgumentValue>
        {
            [registered] = new ArgumentValue<int>(42)
        });

        // Act
        var exception = Assert.Throws<InvalidOperationException>(() => arguments.Get(unknown));

        // Assert
        Assert.Contains("Count", exception.Message, StringComparison.Ordinal);
        Assert.Contains("не принадлежит", exception.Message, StringComparison.Ordinal);
    }

    // Имитируем внутреннюю ошибку: значение сохранено с неверным типом.
    [Fact]
    public void Get_WithIncorrectValueType_ThrowsInvalidOperationException()
    {
        // Arrange
        var argument = new PositionalArgument<int>("Count", int.Parse);
        var arguments = new CommandArguments(new Dictionary<IArgument, IArgumentValue>
        {
            [argument] = new ArgumentValue<string>("42")
        });

        // Act
        var exception = Assert.Throws<InvalidOperationException>(() => arguments.Get(argument));

        // Assert
        Assert.Contains("Count", exception.Message, StringComparison.Ordinal);
        Assert.Contains("некорректный тип", exception.Message, StringComparison.Ordinal);
    }

    // Проверяем защиту от null при получении значения.
    [Fact]
    public void Get_WithNullArgument_ThrowsArgumentNullException()
    {
        // Arrange
        var arguments = new CommandArguments(new Dictionary<IArgument, IArgumentValue>());

        // Act & Assert
        Assert.Throws<ArgumentNullException>("argument", () => arguments.Get<int>(null!));
    }

    // Проверяем защиту от null при создании контейнера аргументов.
    [Fact]
    public void Constructor_WithNullValues_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>("values", () => new CommandArguments(null!));
    }
}
