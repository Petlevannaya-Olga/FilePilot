using FilePilot.ConsoleApp;

namespace FilePilot.FunctionalTests.Console;

public sealed class CompositionRootTests
{
    // Проверяем стандартную сборку приложения с системными потоками.
    // Run не вызываем: реальный терминал не должен ожидать пользовательского ввода.
    [Fact]
    public void Create_WithoutArguments_ReturnsApplication()
    {
        // Act
        var application = CompositionRoot.Create();

        // Assert
        Assert.IsType<ConsoleApplication>(application);
    }
}
