using FilePilot.CommandLine.Exceptions;

namespace FilePilot.UnitTests.CommandLine;

public sealed class CommandLineExceptionTests
{
    // Проверяем публичные конструкторы исключений парсинга.
    [Fact]
    public void Constructor_WithMessage_PreservesMessage()
    {
        // Arrange
        const string message = "Ошибка разбора команды.";

        // Act
        CommandParsingException[] exceptions =
        [
            new DuplicateFlagException(message),
            new InvalidArgumentException(message),
            new MissingArgumentException(message),
            new TokenizationException(message),
            new UnexpectedArgumentException(message),
            new UnknownCommandException(message),
            new UnknownFlagException(message)
        ];

        // Assert
        Assert.All(exceptions, exception =>
        {
            Assert.Equal(message, exception.Message);
            Assert.Null(exception.InnerException);
        });
    }

    // При обёртывании исключения сохраняем его исходную причину.
    [Fact]
    public void Constructor_WithInnerException_PreservesMessageAndInnerException()
    {
        // Arrange
        const string message = "Ошибка разбора команды.";
        var inner = new FormatException("Исходная ошибка.");

        // Act
        CommandParsingException[] exceptions =
        [
            new DuplicateFlagException(message, inner),
            new InvalidArgumentException(message, inner),
            new MissingArgumentException(message, inner),
            new TokenizationException(message, inner),
            new UnexpectedArgumentException(message, inner),
            new UnknownCommandException(message, inner),
            new UnknownFlagException(message, inner)
        ];

        // Assert
        Assert.All(exceptions, exception =>
        {
            Assert.Equal(message, exception.Message);
            Assert.Same(inner, exception.InnerException);
        });
    }
}
