using FilePilot.ConsoleApp.Presentation;
using Moq;

namespace FilePilot.FunctionalTests.Console;

// Цвет терминала является глобальным состоянием процесса.
// Эти тесты не должны выполняться одновременно с другими коллекциями.
[CollectionDefinition("Console color tests", DisableParallelization = true)]
public sealed class ConsoleColorTestCollection
{
}

[Collection("Console color tests")]
public sealed class ColoredConsoleWriterTests
{
    // Проверяем передачу текста в Write и принудительную запись
    // буфера только при включённом цветном выводе.
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Write_WithColorOption_WritesTextAndFlushesWhenEnabled(bool useColors)
    {
        // Arrange
        const string text = "Сообщение";
        var output = new Mock<TextWriter>();
        var writer = new ColoredConsoleWriter(output.Object, useColors);
        var previousColor = System.Console.ForegroundColor;

        // Act
        var result = writer.Write(text, ConsoleColor.Cyan);

        // Assert
        Assert.Same(writer, result);
        output.Verify(x => x.Write(text), Times.Once());
        output.Verify(x => x.Flush(), Times.Exactly(useColors ? 1 : 0));
        AssertKnownColorRestored(previousColor);
    }

    // Проверяем использование WriteLine и сохранение Fluent Interface.
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void WriteLine_WithColorOption_WritesLineAndFlushesWhenEnabled(bool useColors)
    {
        // Arrange
        const string text = "Сообщение";
        var output = new Mock<TextWriter>();
        var writer = new ColoredConsoleWriter(output.Object, useColors);
        var previousColor = System.Console.ForegroundColor;

        // Act
        var result = writer.WriteLine(text, ConsoleColor.Yellow);

        // Assert
        Assert.Same(writer, result);
        output.Verify(x => x.WriteLine(text), Times.Once());
        output.Verify(x => x.Flush(), Times.Exactly(useColors ? 1 : 0));
        AssertKnownColorRestored(previousColor);
    }

    // Проверяем выполнение finally при ошибке записи или сброса буфера.
    // Если терминал сообщает исходный цвет, он должен быть восстановлен.
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Write_WithOutputFailure_PropagatesExceptionAndRestoresKnownColor(bool failOnFlush)
    {
        // Arrange
        const string text = "Сообщение";
        var expected = new IOException("Ошибка вывода.");
        var output = new Mock<TextWriter>();

        if (failOnFlush)
        {
            output.Setup(x => x.Flush()).Throws(expected);
        }
        else
        {
            output.Setup(x => x.Write(text)).Throws(expected);
        }

        var writer = new ColoredConsoleWriter(output.Object, useColors: true);
        var previousColor = System.Console.ForegroundColor;

        // Act
        var exception = Assert.Throws<IOException>(() =>
        {
            writer.Write(text, ConsoleColor.Green);
        });

        // Assert
        Assert.Same(expected, exception);
        output.Verify(x => x.Write(text), Times.Once());
        output.Verify(x => x.Flush(), Times.Exactly(failOnFlush ? 1 : 0));
        AssertKnownColorRestored(previousColor);
    }

    // Проверяем реальные данные в текстовом потоке независимо от цвета.
    [Fact]
    public void WriteLine_WithColorEnabled_PreservesTextAndNewLine()
    {
        // Arrange
        using var output = new StringWriter();
        var writer = new ColoredConsoleWriter(output, useColors: true);
        var previousColor = System.Console.ForegroundColor;

        // Act
        writer.Write("Первое ", ConsoleColor.Cyan)
            .WriteLine("сообщение", ConsoleColor.Yellow);

        // Assert
        Assert.Equal("Первое сообщение" + output.NewLine, output.ToString());
        AssertKnownColorRestored(previousColor);
    }

    private static void AssertKnownColorRestored(ConsoleColor previousColor)
    {
        // При перенаправлении вывода исходный цвет может быть неизвестен.
        // В таком окружении не делаем неподтверждаемого предположения
        // о том, какое значение вернёт Console.ForegroundColor после ResetColor.
        if (Enum.IsDefined(previousColor))
        {
            Assert.Equal(previousColor, System.Console.ForegroundColor);
        }
    }
}
