using FilePilot.Core.Exceptions;

namespace FilePilot.UnitTests.Core;

public sealed class CoreExceptionTests
{
    // Проверяем публичные конструкторы исключений с сообщением.
    [Fact]
    public void Constructor_WithMessage_PreservesMessage()
    {
        // Arrange
        const string message = "Ошибка файлового менеджера.";

        // Act
        FilePilotException[] exceptions =
        [
            new AccessDeniedException(message),
            new FileSystemOperationException(message),
            new InvalidConnectionAddressException(message),
            new InvalidFileNameException(message),
            new InvalidVirtualPathException(message),
            new NotConnectedException(message),
            new UnsupportedFileSystemException(message)
        ];

        // Assert
        Assert.All(exceptions, exception =>
        {
            Assert.Equal(message, exception.Message);
            Assert.Null(exception.InnerException);
        });
    }

    // Проверяем сохранение исходной причины ошибки при обёртывании исключения.
    [Fact]
    public void Constructor_WithInnerException_PreservesMessageAndInnerException()
    {
        // Arrange
        const string message = "Ошибка операции.";
        var inner = new IOException("Исходная ошибка.");

        // Act
        FilePilotException[] exceptions =
        [
            new AccessDeniedException(message, inner),
            new FileSystemOperationException(message, inner),
            new InvalidConnectionAddressException(message, inner),
            new NotConnectedException(message, inner),
            new UnsupportedFileSystemException(message, inner)
        ];

        // Assert
        Assert.All(exceptions, exception =>
        {
            Assert.Equal(message, exception.Message);
            Assert.Same(inner, exception.InnerException);
        });
    }

    // Защищённый конструктор доступен наследникам FileSystemException.
    [Fact]
    public void Constructor_WithDerivedFileSystemException_PreservesMessage()
    {
        // Arrange
        const string message = "Ошибка файловой системы.";

        // Act
        var exception = new DerivedFileSystemException(message);

        // Assert
        Assert.Equal(message, exception.Message);
        Assert.Null(exception.InnerException);
    }

    // Минимальный наследник для проверки защищённых конструкторов.
    private sealed class DerivedFileSystemException : FileSystemException
    {
        public DerivedFileSystemException(string message) : base(message)
        {
        }

        private DerivedFileSystemException(string message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}
