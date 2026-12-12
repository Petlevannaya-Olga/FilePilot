using FilePilot.CommandLine.Arguments;
using FilePilot.CommandLine.Exceptions;
using FilePilot.CommandLine.Parsing;
using FilePilot.CommandLine.Registration;
using FilePilot.CommandLine.Tokenization;
using FilePilot.Core.Commands;
using Moq;

namespace FilePilot.UnitTests.CommandLine;

public sealed class ArgumentParserTests
{
    // Внутренний парсер защищён от передачи неполного имени команды.
    [Theory]
    [InlineData("")]
    [InlineData("tree")]
    public void Parse_WithInsufficientNameTokens_ThrowsArgumentException(string input)
    {
        // Arrange
        var registration = CreateRegistration("tree list");
        var tokens = Tokenizer.Tokenize(input);

        // Act
        var exception = Assert.Throws<ArgumentException>("tokens", () =>
            ArgumentParser.Parse(registration, tokens));

        // Assert
        Assert.Contains("Количество токенов меньше", exception.Message, StringComparison.Ordinal);
    }

    // Флаг без значения по умолчанию является обязательным.
    [Fact]
    public void Parse_WithoutRequiredFlag_ThrowsMissingArgumentException()
    {
        // Arrange
        var flag = new FlagArgument<string>("Mode", "-m", value => value);
        var registration = CreateRegistration("connect", flag);
        var tokens = Tokenizer.Tokenize("connect");

        // Act
        var exception = Assert.Throws<MissingArgumentException>(() => ArgumentParser.Parse(registration, tokens));

        // Assert
        Assert.Contains("обязательный флаг '-m'", exception.Message, StringComparison.Ordinal);
    }

    // Проверяем положительный сценарий обязательного флага и преобразование его значения.
    [Fact]
    public void Parse_WithRequiredFlag_ReturnsConvertedValue()
    {
        // Arrange
        var flag = new FlagArgument<int>("Depth", "-d", int.Parse);
        var registration = CreateRegistration("tree list", flag);
        var tokens = Tokenizer.Tokenize("tree list -d 3");

        // Act
        var arguments = ArgumentParser.Parse(registration, tokens);

        // Assert
        Assert.Equal(3, arguments.Get(flag));
    }

    // Проверяем, что отрицательное число не распознаётся как очередной флаг.
    [Fact]
    public void Parse_WithNegativeFlagValue_ReturnsNegativeNumber()
    {
        // Arrange
        var flag = new FlagArgument<int>("Offset", "-o", int.Parse);
        var registration = CreateRegistration("test", flag);
        var tokens = Tokenizer.Tokenize("test -o -5");

        // Act
        var arguments = ArgumentParser.Parse(registration, tokens);

        // Assert
        Assert.Equal(-5, arguments.Get(flag));
    }

    // Проверяем защиту внутренней точки входа от null.
    [Fact]
    public void Parse_WithNullRegistration_ThrowsArgumentNullException()
    {
        // Arrange
        var tokens = Tokenizer.Tokenize("test");

        // Act & Assert
        Assert.Throws<ArgumentNullException>("registration", () => ArgumentParser.Parse(null!, tokens));
    }

    [Fact]
    public void Parse_WithNullTokens_ThrowsArgumentNullException()
    {
        // Arrange
        var registration = CreateRegistration("test");

        // Act & Assert
        Assert.Throws<ArgumentNullException>("tokens", () => ArgumentParser.Parse(registration, null!));
    }

    // Создаём настоящую регистрацию; выполнение команды здесь не проверяется.
    private static CommandRegistration CreateRegistration(string name, params IArgument[] arguments)
    {
        var command = new Mock<IFileSystemCommand>();
        var definition = new CommandDefinition(name);

        foreach (var argument in arguments)
            definition = definition.Append(argument);

        return definition.CreateRegistration(_ => command.Object);
    }
}
