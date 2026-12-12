using FilePilot.Core.Abstractions;
using FilePilot.Core.Commands.Connection;
using FilePilot.Core.Connections;
using FilePilot.Core.Exceptions;
using Moq;

namespace FilePilot.UnitTests.Core;

public sealed class ConnectFileSystemCommandTests
{
    // Конструктор сохраняет параметры, но не вызывает фабрику.
    [Fact]
    public void Constructor_WithValidArguments_StoresArgumentsWithoutCreatingResource()
    {
        // Arrange
        var factory = new Mock<IFileSystemFactory>();
        var registry = new FileSystemFactoryRegistry()
            .Register("local", factory.Object);

        // Act
        var command = new ConnectFileSystemCommand("C:/Users", "local", registry);

        // Assert
        Assert.Equal("C:/Users", command.Address);
        Assert.Equal("local", command.Mode);
        factory.Verify(x => x.Create(It.IsAny<string>()), Times.Never());
    }

    // Реестр является обязательной зависимостью.
    [Fact]
    public void Constructor_WithNullRegistry_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(
            () => new ConnectFileSystemCommand("C:/Users", "local", null!));
    }

    // Команда выбирает нужную фабрику, передаёт ей исходный адрес
    // и устанавливает подключение в настоящей сессии.
    [Theory]
    [InlineData("local")]
    [InlineData("remote")]
    public void Execute_WithRegisteredMode_EstablishesConnectionUsingMatchingFactory(string mode)
    {
        // Arrange
        using var session = new FileSystemSession();
        const string address = "C:/My Documents";
        var resource = new Mock<IFileSystemResource>();
        var expectedFactory = new Mock<IFileSystemFactory>();
        var unusedFactory = new Mock<IFileSystemFactory>();
        expectedFactory.Setup(x => x.Create(address)).Returns(resource.Object);

        var registry = new FileSystemFactoryRegistry()
            .Register(mode, expectedFactory.Object)
            .Register(mode == "local" ? "remote" : "local", unusedFactory.Object);
        var command = new ConnectFileSystemCommand(address, mode, registry);

        // Act
        command.Execute(session);

        // Assert
        Assert.True(session.IsConnected);
        var connection = session.GetRequiredConnection();
        Assert.Equal(address, connection.Address);
        Assert.Equal(mode, connection.Mode);
        Assert.Same(resource.Object, connection.FileSystem);
        expectedFactory.Verify(x => x.Create(address), Times.Once());
        expectedFactory.Verify(x => x.Create(It.IsAny<string>()), Times.Once());
        unusedFactory.Verify(x => x.Create(It.IsAny<string>()), Times.Never());
        resource.Verify(x => x.Dispose(), Times.Never());
    }

    // Неизвестный или отсутствующий режим не должен вызывать фабрику.
    [Theory]
    [InlineData("ftp")]
    [InlineData("unknown")]
    [InlineData("LOCAL")]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t")]
    public void Execute_WithUnsupportedMode_ThrowsUnsupportedFileSystemException(string? mode)
    {
        // Arrange
        using var session = new FileSystemSession();
        var factory = new Mock<IFileSystemFactory>();
        var registry = new FileSystemFactoryRegistry()
            .Register("local", factory.Object);
        var command = new ConnectFileSystemCommand("C:/Users", mode!, registry);

        // Act & Assert
        Assert.Throws<UnsupportedFileSystemException>(() => command.Execute(session));
        Assert.False(session.IsConnected);
        factory.Verify(x => x.Create(It.IsAny<string>()), Times.Never());
    }

    // Проверка обязательности адреса выполняется сессией.
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t")]
    public void Execute_WithMissingAddress_ThrowsInvalidConnectionAddressException(string? address)
    {
        // Arrange
        using var session = new FileSystemSession();
        var factory = new Mock<IFileSystemFactory>();
        var registry = new FileSystemFactoryRegistry()
            .Register("local", factory.Object);
        var command = new ConnectFileSystemCommand(address!, "local", registry);

        // Act & Assert
        Assert.Throws<InvalidConnectionAddressException>(() => command.Execute(session));
        Assert.False(session.IsConnected);
        factory.Verify(x => x.Create(It.IsAny<string>()), Times.Never());
    }

    // Команда требует ненулевую сессию.
    [Fact]
    public void Execute_WithNullSession_ThrowsArgumentNullException()
    {
        // Arrange
        var factory = new Mock<IFileSystemFactory>();
        var registry = new FileSystemFactoryRegistry()
            .Register("local", factory.Object);
        var command = new ConnectFileSystemCommand("C:/Users", "local", registry);

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => command.Execute(null!));
        factory.Verify(x => x.Create(It.IsAny<string>()), Times.Never());
    }

    // Исключение фабрики передаётся вызывающему коду без замены.
    [Fact]
    public void Execute_WithFactoryFailure_ThrowsInvalidConnectionAddressException()
    {
        // Arrange
        using var session = new FileSystemSession();
        var expected = new InvalidConnectionAddressException("Каталог не существует.");
        var factory = new Mock<IFileSystemFactory>();
        factory.Setup(x => x.Create("C:/Unknown")).Throws(expected);
        var registry = new FileSystemFactoryRegistry()
            .Register("local", factory.Object);
        var command = new ConnectFileSystemCommand("C:/Unknown", "local", registry);

        // Act
        var exception = Assert.Throws<InvalidConnectionAddressException>(
            () => command.Execute(session));

        // Assert
        Assert.Same(expected, exception);
        Assert.False(session.IsConnected);
        factory.Verify(x => x.Create("C:/Unknown"), Times.Once());
    }

    // Неудачное переподключение не сбрасывает активный ресурс.
    [Fact]
    public void Execute_WithUnknownMode_PreservesExistingConnection()
    {
        // Arrange
        using var session = new FileSystemSession();
        var resource = new Mock<IFileSystemResource>();
        var localFactory = new Mock<IFileSystemFactory>();
        localFactory.Setup(x => x.Create("C:/Users")).Returns(resource.Object);
        var remoteFactory = new Mock<IFileSystemFactory>();
        remoteFactory.Setup(x => x.Create("D:/Unknown"))
            .Throws(new InvalidConnectionAddressException("Каталог не существует."));
        var registry = new FileSystemFactoryRegistry()
            .Register("local", localFactory.Object)
            .Register("remote", remoteFactory.Object);
        new ConnectFileSystemCommand("C:/Users", "local", registry).Execute(session);
        var previous = session.GetRequiredConnection();
        var command = new ConnectFileSystemCommand("D:/Unknown", "unknown", registry);

        // Act & Assert
        Assert.Throws<UnsupportedFileSystemException>(() => command.Execute(session));
        remoteFactory.Verify(x => x.Create(It.IsAny<string>()), Times.Never());

        Assert.True(session.IsConnected);
        Assert.Same(previous, session.GetRequiredConnection());
        resource.Verify(x => x.Dispose(), Times.Never());
    }

    // Неудачное переподключение не сбрасывает активный ресурс.
    [Fact]
    public void Execute_WithFactoryFailure_PreservesExistingConnection()
    {
        // Arrange
        using var session = new FileSystemSession();
        var resource = new Mock<IFileSystemResource>();
        var localFactory = new Mock<IFileSystemFactory>();
        localFactory.Setup(x => x.Create("C:/Users")).Returns(resource.Object);
        var remoteFactory = new Mock<IFileSystemFactory>();
        remoteFactory.Setup(x => x.Create("D:/Unknown"))
            .Throws(new InvalidConnectionAddressException("Каталог не существует."));
        var registry = new FileSystemFactoryRegistry()
            .Register("local", localFactory.Object)
            .Register("remote", remoteFactory.Object);
        new ConnectFileSystemCommand("C:/Users", "local", registry).Execute(session);
        var previous = session.GetRequiredConnection();
        var command = new ConnectFileSystemCommand("D:/Unknown", "remote", registry);

        // Act & Assert
        Assert.Throws<InvalidConnectionAddressException>(() => command.Execute(session));
        remoteFactory.Verify(x => x.Create("D:/Unknown"), Times.Once());

        Assert.True(session.IsConnected);
        Assert.Same(previous, session.GetRequiredConnection());
        resource.Verify(x => x.Dispose(), Times.Never());
    }

    // После Dispose сессия не может устанавливать подключение.
    [Fact]
    public void Execute_WithDisposedSession_ThrowsObjectDisposedException()
    {
        // Arrange
        using var session = new FileSystemSession();
        session.Dispose();
        var factory = new Mock<IFileSystemFactory>();
        var registry = new FileSystemFactoryRegistry()
            .Register("local", factory.Object);
        var command = new ConnectFileSystemCommand("C:/Users", "local", registry);

        // Act & Assert
        Assert.Throws<ObjectDisposedException>(() => command.Execute(session));
        factory.Verify(x => x.Create(It.IsAny<string>()), Times.Never());
    }
}
