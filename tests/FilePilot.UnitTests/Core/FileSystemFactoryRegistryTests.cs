using FilePilot.Core.Abstractions;
using FilePilot.Core.Connections;
using FilePilot.Core.Exceptions;
using Moq;

namespace FilePilot.UnitTests.Core;

public sealed class FileSystemFactoryRegistryTests
{
    // Проверяем, что Register возвращает тот же экземпляр
    // реестра для поддержки Fluent Interface.
    [Fact]
    public void Register_WithValidFactory_ReturnsSameRegistry()
    {
        // Arrange
        var registry = new FileSystemFactoryRegistry();
        var factory = new Mock<IFileSystemFactory>();

        // Act
        var result = registry.Register("local", factory.Object);

        // Assert
        Assert.Same(registry, result);
    }

    // Проверяем возможность регистрации нескольких фабрик
    // с помощью цепочки вызовов.
    [Fact]
    public void Register_WithFluentChain_AddsAllFactories()
    {
        // Arrange
        var registry = new FileSystemFactoryRegistry();

        var localFactory = new Mock<IFileSystemFactory>();
        var remoteFactory = new Mock<IFileSystemFactory>();

        // Act
        var result = registry
            .Register("local", localFactory.Object)
            .Register("remote", remoteFactory.Object);

        // Assert
        Assert.Same(registry, result);

        Assert.Same(localFactory.Object, registry.Get("local"));
        Assert.Same(remoteFactory.Object, registry.Get("remote"));
    }

    // Проверяем, что при попытке повторной регистрации
    // ранее зарегистрированная фабрика не заменяется.
    [Fact]
    public void Register_WithDuplicateMode_PreservesOriginalFactory()
    {
        // Arrange
        var registry = new FileSystemFactoryRegistry();

        var original = new Mock<IFileSystemFactory>();
        var duplicate = new Mock<IFileSystemFactory>();

        registry.Register("local", original.Object);

        // Act
        Assert.Throws<ArgumentException>(
            () => registry.Register("local", duplicate.Object));

        // Assert
        Assert.Same(original.Object, registry.Get("local"));
    }

    // Проверяем, что реестр учитывает регистр символов.
    // local и Local являются разными ключами,
    // поскольку используется StringComparer.Ordinal.
    [Fact]
    public void Register_WithDifferentModeCase_AddsBothFactories()
    {
        // Arrange
        var registry = new FileSystemFactoryRegistry();

        var first = new Mock<IFileSystemFactory>();
        var second = new Mock<IFileSystemFactory>();

        // Act
        registry.Register("local", first.Object);
        registry.Register("Local", second.Object);

        // Assert
        Assert.Same(first.Object, registry.Get("local"));
        Assert.Same(second.Object, registry.Get("Local"));
    }

    // Проверяем запрет регистрации фабрики
    // с пустым режимом подключения.
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t")]
    public void Register_WithEmptyMode_ThrowsArgumentException(
        string mode)
    {
        // Arrange
        var registry = new FileSystemFactoryRegistry();
        var factory = new Mock<IFileSystemFactory>();

        // Act & Assert
        Assert.Throws<ArgumentException>(
            () => registry.Register(mode, factory.Object));
    }

    // Проверяем передачу null вместо режима подключения.
    [Fact]
    public void Register_WithNullMode_ThrowsArgumentNullException()
    {
        // Arrange
        var registry = new FileSystemFactoryRegistry();
        var factory = new Mock<IFileSystemFactory>();

        // Act & Assert
        Assert.Throws<ArgumentNullException>(
            () => registry.Register(null!, factory.Object));
    }

    // Проверяем передачу null вместо фабрики.
    [Fact]
    public void Register_WithNullFactory_ThrowsArgumentNullException()
    {
        // Arrange
        var registry = new FileSystemFactoryRegistry();

        // Act & Assert
        Assert.Throws<ArgumentNullException>(
            () => registry.Register("local", null!));
    }

    // Проверяем получение фабрики по зарегистрированному режиму.
    [Fact]
    public void Get_WithRegisteredMode_ReturnsFactory()
    {
        // Arrange
        var registry = new FileSystemFactoryRegistry();
        var factory = new Mock<IFileSystemFactory>();

        registry.Register("local", factory.Object);

        // Act
        var result = registry.Get("local");

        // Assert
        Assert.Same(factory.Object, result);
    }

    // Проверяем получение фабрики из пустого реестра.
    [Fact]
    public void Get_WithEmptyRegistry_ThrowsUnsupportedFileSystemException()
    {
        // Arrange
        var registry = new FileSystemFactoryRegistry();

        // Act & Assert
        Assert.Throws<UnsupportedFileSystemException>(
            () => registry.Get("local"));
    }

    // Проверяем поиск незарегистрированного режима.
    // Наличие других фабрик не должно влиять на результат.
    [Theory]
    [InlineData("ftp")]
    [InlineData("remote")]
    [InlineData("unknown")]
    public void Get_WithUnknownMode_ThrowsUnsupportedFileSystemException(
        string mode)
    {
        // Arrange
        var registry = new FileSystemFactoryRegistry();

        registry.Register("local", Mock.Of<IFileSystemFactory>());

        // Act & Assert
        Assert.Throws<UnsupportedFileSystemException>(
            () => registry.Get(mode));
    }

    // Проверяем поиск режима с другим регистром символов.
    [Theory]
    [InlineData("Local")]
    [InlineData("LOCAL")]
    public void Get_WithDifferentModeCase_ThrowsUnsupportedFileSystemException(
        string mode)
    {
        // Arrange
        var registry = new FileSystemFactoryRegistry();

        registry.Register("local", Mock.Of<IFileSystemFactory>());

        // Act & Assert
        Assert.Throws<UnsupportedFileSystemException>(
            () => registry.Get(mode));
    }

    // Проверяем, что реестр не удаляет пробелы
    // из переданного ключа при поиске.
    [Theory]
    [InlineData(" local")]
    [InlineData("local ")]
    public void Get_WithWhitespaceInMode_ThrowsUnsupportedFileSystemException(
        string mode)
    {
        // Arrange
        var registry = new FileSystemFactoryRegistry();

        registry.Register("local", Mock.Of<IFileSystemFactory>());

        // Act & Assert
        Assert.Throws<UnsupportedFileSystemException>(
            () => registry.Get(mode));
    }

    // Проверяем передачу пустого режима при поиске фабрики.
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t")]
    public void Get_WithEmptyMode_ThrowsUnsupportedFileSystemException(
        string mode)
    {
        // Arrange
        var registry = new FileSystemFactoryRegistry();

        // Act & Assert
        Assert.Throws<UnsupportedFileSystemException>(
            () => registry.Get(mode));
    }

    // Проверяем передачу null при поиске фабрики.
    // В отличие от Register, метод Get выбрасывает
    // предметное исключение UnsupportedFileSystemException.
    [Fact]
    public void Get_WithNullMode_ThrowsUnsupportedFileSystemException()
    {
        // Arrange
        var registry = new FileSystemFactoryRegistry();

        // Act & Assert
        Assert.Throws<UnsupportedFileSystemException>(
            () => registry.Get(null!));
    }

    // Проверяем, что регистрация фабрики не приводит
    // к созданию объекта файловой системы.
    [Fact]
    public void Register_WithValidFactory_DoesNotInvokeCreate()
    {
        // Arrange
        var registry = new FileSystemFactoryRegistry();
        var factory = new Mock<IFileSystemFactory>();

        // Act
        registry.Register("local", factory.Object);

        // Assert
        factory.Verify(x => x.Create(It.IsAny<string>()), Times.Never());
    }

    // Проверяем, что получение фабрики из реестра
    // также не приводит к созданию файловой системы.
    [Fact]
    public void Get_WithRegisteredMode_DoesNotInvokeCreate()
    {
        // Arrange
        var registry = new FileSystemFactoryRegistry();
        var factory = new Mock<IFileSystemFactory>();

        registry.Register("local", factory.Object);

        // Act
        var result = registry.Get("local");

        // Assert
        Assert.Same(factory.Object, result);
        factory.Verify(x => x.Create(It.IsAny<string>()), Times.Never());
    }

    // Проверяем независимость разных экземпляров реестра.
    // Регистрация фабрики в одном реестре
    // не должна изменять другой реестр.
    [Fact]
    public void Get_WithSeparateRegistry_ThrowsUnsupportedFileSystemException()
    {
        // Arrange
        var first = new FileSystemFactoryRegistry();
        var second = new FileSystemFactoryRegistry();

        first.Register("local", Mock.Of<IFileSystemFactory>());

        // Act & Assert
        Assert.Throws<UnsupportedFileSystemException>(
            () => second.Get("local"));
    }
}
