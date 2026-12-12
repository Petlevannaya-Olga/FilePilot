using FilePilot.ConsoleApp.Presentation;

namespace FilePilot.FunctionalTests.Console;

public sealed class DisplayTextEscaperTests
{
    // Обычные символы, включая корректную суррогатную пару, остаются без изменений.
    [Theory]
    [InlineData("")]
    [InlineData("Обычный текст 123")]
    [InlineData("A\U0001F600B")]
    public void Escape_WithSafeText_ReturnsOriginalText(string input)
    {
        // Act
        var result = DisplayTextEscaper.Escape(input);

        // Assert
        Assert.Equal(input, result);
    }

    // Проверяем короткие текстовые представления специальных символов.
    [Theory]
    [InlineData("a\nb", @"a\nb")]
    [InlineData("a\rb", @"a\rb")]
    [InlineData("a\tb", @"a\tb")]
    [InlineData("a\\b", @"a\\b")]
    [InlineData("a\r\n\tb", @"a\r\n\tb")]
    public void Escape_WithSpecialCharacters_ReturnsEscapedText(string input, string expected)
    {
        // Act
        var result = DisplayTextEscaper.Escape(input);

        // Assert
        Assert.Equal(expected, result);
    }

    // Проверяем категории Unicode, которые не должны попадать в вывод без экранирования.
    [Theory]
    [InlineData("a\u001Bb", @"a\u001Bb")]
    [InlineData("a\u202Eb", @"a\u202Eb")]
    [InlineData("a\u2028b", @"a\u2028b")]
    [InlineData("a\u2029b", @"a\u2029b")]
    [InlineData("a\U000E0001b", @"a\uDB40\uDC01b")]
    public void Escape_WithUnsafeUnicode_ReturnsEscapedText(string input, string expected)
    {
        // Act
        var result = DisplayTextEscaper.Escape(input);

        // Assert
        Assert.Equal(expected, result);
    }

    // Одиночные суррогаты проверяем внутри метода, не передавая их через InlineData.
    [Fact]
    public void Escape_WithUnpairedSurrogates_ReturnsEscapedText()
    {
        // Arrange
        var input = "a\uD800b\uDC00c";

        // Act
        var result = DisplayTextEscaper.Escape(input);

        // Assert
        Assert.Equal(@"a\uD800b\uDC00c", result);
    }

    // Проверяем, что после нескольких экранированных символов обычный текст сохраняется.
    [Fact]
    public void Escape_WithMixedText_PreservesSafeSegments()
    {
        // Arrange
        var input = "start\\middle\U0001F600\tend\u202E!";

        // Act
        var result = DisplayTextEscaper.Escape(input);

        // Assert
        Assert.Equal("start\\\\middle\U0001F600\\tend\\u202E!", result);
    }

    [Fact]
    public void Escape_WithNullValue_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>("value", () => DisplayTextEscaper.Escape(null!));
    }
}
