using FilePilot.CommandLine.Tokenization;
using FilePilot.CommandLine.Exceptions;

namespace FilePilot.UnitTests.CommandLine;

public sealed class TokenizerTests
{
    // Проверка разбора обычной команды.
    [Fact]
    public void Tokenize_WithValidCommand_ReturnsTokens()
    {
        // Arrange
        const string input = "connect C:/Users -m local";

        // Act
        var tokens = Tokenizer.Tokenize(input);

        // Assert
        Assert.Equal(4, tokens.Count);

        Assert.Equal("connect", tokens[0].Value);
        Assert.False(tokens[0].IsQuoted);
        Assert.Equal("C:/Users", tokens[1].Value);
        Assert.Equal("-m", tokens[2].Value);
        Assert.Equal("local", tokens[3].Value);
    }

    // Проверка пути с пробелами, заключённого в кавычки.
    [Fact]
    public void Tokenize_WithQuotedPath_ReturnsSinglePathToken()
    {
        // Arrange
        const string input = "connect \"C:/My Documents\" -m local";

        // Act
        var tokens = Tokenizer.Tokenize(input);

        // Assert
        Assert.Equal(4, tokens.Count);
        Assert.Equal("C:/My Documents", tokens[1].Value);
        Assert.True(tokens[1].IsQuoted);
    }

    // Проверка обработки пробелов и табуляции.
    [Theory]
    [InlineData("connect C:/Users")]
    [InlineData("  connect   C:/Users  ")]
    [InlineData("connect\tC:/Users")]
    public void Tokenize_WithExtraWhitespace_ReturnsTokens(string input)
    {
        // Act
        var tokens = Tokenizer.Tokenize(input);

        // Assert
        Assert.Equal(2, tokens.Count);
        Assert.Equal("connect", tokens[0].Value);
        Assert.Equal("C:/Users", tokens[1].Value);
    }

    // Проверка пустого ввода.
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t")]
    public void Tokenize_WithEmptyInput_ReturnsEmptyCollection(string input)
    {
        // Act
        var tokens = Tokenizer.Tokenize(input);

        // Assert
        Assert.Empty(tokens);
    }

    // Проверка некорректного использования кавычек.
    [Theory]
    [InlineData("connect \"C:/Users")]
    [InlineData("connect C:/Us\"ers")]
    [InlineData("connect \"C:/Users\"local")]
    public void Tokenize_WithInvalidQuotes_ThrowsTokenizationException(string input)
    {
        // Act & Assert
        Assert.Throws<TokenizationException>(() => Tokenizer.Tokenize(input));
    }

    // Проверка недопустимых управляющих символов.
    [Theory]
    [InlineData("connect\nC:/Users")]
    [InlineData("connect\rC:/Users")]
    [InlineData("connect\0C:/Users")]
    public void Tokenize_WithControlCharacter_ThrowsTokenizationException(string input)
    {
        // Act & Assert
        Assert.Throws<TokenizationException>(() => Tokenizer.Tokenize(input));
    }

    // Проверка позиций токенов в исходной строке.
    [Fact]
    public void Tokenize_WithValidCommand_ReturnsCorrectPositions()
    {
        // Arrange
        const string input = "connect C:/Users -m local";

        // Act
        var tokens = Tokenizer.Tokenize(input);

        // Assert
        Assert.Equal(0, tokens[0].Position);
        Assert.Equal(8, tokens[1].Position);
        Assert.Equal(17, tokens[2].Position);
        Assert.Equal(20, tokens[3].Position);
    }

    // Проверка передачи null вместо строки.
    [Fact]
    public void Tokenize_WithNullInput_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => Tokenizer.Tokenize(null!));
    }

    // Пустые кавычки — один пустой токен, а не отсутствие токена.
    [Fact]
    public void Tokenize_WithEmptyQuotedValue_ReturnsEmptyQuotedToken()
    {
        // Arrange
        const string input = "connect \"\"";

        // Act
        var tokens = Tokenizer.Tokenize(input);

        // Assert
        Assert.Equal(2, tokens.Count);
        Assert.Equal(new Token(string.Empty, true, 8), tokens[1]);
    }
}
