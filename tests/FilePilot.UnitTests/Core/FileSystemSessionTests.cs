using FilePilot.Core.Abstractions;
using FilePilot.Core.Connections;
using FilePilot.Core.Exceptions;
using Moq;

namespace FilePilot.UnitTests.Core;

public sealed class FileSystemSessionTests
{
    // Проверяем начальное состояние сессии.
    // После создания сессия не имеет активного подключения.
    [Fact]
    public void Constructor_WithoutConnection_IsDisconnected()
    {
        // Arrange & Act
        using var session = new FileSystemSession();

        // Assert
        Assert.False(session.IsConnected);
    }

    // Проверяем успешное установление подключения.
    [Fact]
    public void Connect_WithValidArguments_EstablishesConnection()
    {
        // Arrange
        using var session = new FileSystemSession();

        var resource = new Mock<IFileSystemResource>();
        var factory = CreateFactory(_ => resource.Object);

        // Act
        session.Connect(factory.Object, "C:/Users", "local");

        // Assert
        Assert.True(session.IsConnected);

        var connection = session.GetRequiredConnection();

        Assert.Equal("C:/Users", connection.Address);
        Assert.Equal("local", connection.Mode);
        Assert.Same(resource.Object, connection.FileSystem);
        resource.Verify(x => x.Dispose(), Times.Never());
    }

    // Проверяем, что сессия вызывает фабрику ровно один раз
    // и передаёт ей указанный адрес подключения.
    [Fact]
    public void Connect_WithValidAddress_CallsFactory()
    {
        // Arrange
        using var session = new FileSystemSession();

        var factory = CreateFactory(
            _ => Mock.Of<IFileSystemResource>());

        // Act
        session.Connect(factory.Object, "C:/Users", "local");

        // Assert
        factory.Verify(x => x.Create(It.IsAny<string>()), Times.Once());
        factory.Verify(x => x.Create("C:/Users"), Times.Once());
    }

    // Проверяем, что повторное получение подключения
    // возвращает тот же объект.
    [Fact]
    public void GetRequiredConnection_WithRepeatedCalls_ReturnsSameConnection()
    {
        // Arrange
        using var session = new FileSystemSession();

        var factory = CreateFactory(
            _ => Mock.Of<IFileSystemResource>());

        session.Connect(factory.Object, "C:/Users", "local");

        // Act
        var first = session.GetRequiredConnection();
        var second = session.GetRequiredConnection();

        // Assert
        Assert.Same(first, second);
    }

    // Проверяем попытку получить подключение,
    // когда файловая система ещё не подключена.
    [Fact]
    public void GetRequiredConnection_WithoutConnection_ThrowsNotConnectedException()
    {
        // Arrange
        using var session = new FileSystemSession();

        // Act & Assert
        Assert.Throws<NotConnectedException>(
            () => session.GetRequiredConnection());
    }

    // Проверяем освобождение предыдущего ресурса
    // при успешном повторном подключении.
    [Fact]
    public void Connect_WithExistingConnection_DisposesPreviousResource()
    {
        // Arrange
        using var session = new FileSystemSession();

        var firstResource = new Mock<IFileSystemResource>();
        var secondResource = new Mock<IFileSystemResource>();

        var firstFactory = CreateFactory(
            _ => firstResource.Object);

        var secondFactory = CreateFactory(
            _ => secondResource.Object);

        session.Connect(firstFactory.Object, "C:/Users", "local");
        var previous = session.GetRequiredConnection();

        // Act
        session.Connect(secondFactory.Object, "D:/Documents", "local");

        // Assert
        Assert.True(session.IsConnected);
        Assert.NotSame(previous, session.GetRequiredConnection());
        Assert.Equal("D:/Documents", session.GetRequiredConnection().Address);
        Assert.Same(secondResource.Object, session.GetRequiredConnection().FileSystem);
        firstResource.Verify(x => x.Dispose(), Times.Once());
        secondResource.Verify(x => x.Dispose(), Times.Never());
    }

    // Проверяем, что ошибка создания файловой системы
    // не переводит сессию в подключённое состояние.
    [Fact]
    public void Connect_WithFactoryFailure_RemainsDisconnected()
    {
        // Arrange
        using var session = new FileSystemSession();

        var factory = CreateFactory(
            _ => throw new InvalidConnectionAddressException(
                "Каталог не существует."));

        // Act & Assert
        Assert.Throws<InvalidConnectionAddressException>(
            () => session.Connect(factory.Object, "C:/Unknown", "local"));

        Assert.False(session.IsConnected);
    }

    // Проверяем сохранение предыдущего подключения,
    // если создание новой файловой системы завершилось ошибкой.
    [Fact]
    public void Connect_WithFactoryFailure_PreservesExistingConnection()
    {
        // Arrange
        using var session = new FileSystemSession();

        var resource = new Mock<IFileSystemResource>();

        var successfulFactory = CreateFactory(
            _ => resource.Object);

        var failingFactory = CreateFactory(
            _ => throw new InvalidConnectionAddressException(
                "Каталог не существует."));

        session.Connect(successfulFactory.Object, "C:/Users", "local");

        var previous = session.GetRequiredConnection();

        // Act
        Assert.Throws<InvalidConnectionAddressException>(
            () => session.Connect(
                failingFactory.Object, "D:/Unknown", "local"));

        // Assert
        Assert.True(session.IsConnected);

        Assert.Same(
            previous,
            session.GetRequiredConnection());

        resource.Verify(x => x.Dispose(), Times.Never());
    }

    // Проверяем ситуацию, когда фабрика нарушает контракт
    // и возвращает null вместо ресурса файловой системы.
    [Fact]
    public void Connect_WithNullFactoryResult_ThrowsInvalidOperationException()
    {
        // Arrange
        using var session = new FileSystemSession();

        var factory = CreateFactory(_ => null!);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(
            () => session.Connect(factory.Object, "C:/Users", "local"));

        Assert.False(session.IsConnected);
    }

    // Проверяем сохранение предыдущего подключения,
    // если новая фабрика вернула null.
    [Fact]
    public void Connect_WithNullFactoryResult_PreservesExistingConnection()
    {
        // Arrange
        using var session = new FileSystemSession();

        var resource = new Mock<IFileSystemResource>();

        var firstFactory = CreateFactory(
            _ => resource.Object);

        var secondFactory = CreateFactory(
            _ => null!);

        session.Connect(firstFactory.Object, "C:/Users", "local");

        var previous = session.GetRequiredConnection();

        // Act
        Assert.Throws<InvalidOperationException>(
            () => session.Connect(
                secondFactory.Object, "D:/Documents", "local"));

        // Assert
        Assert.Same(
            previous,
            session.GetRequiredConnection());

        resource.Verify(x => x.Dispose(), Times.Never());
    }

    // Проверяем передачу null вместо фабрики.
    [Fact]
    public void Connect_WithNullFactory_ThrowsArgumentNullException()
    {
        // Arrange
        using var session = new FileSystemSession();

        // Act & Assert
        Assert.Throws<ArgumentNullException>(
            () => session.Connect(null!, "C:/Users", "local"));

        Assert.False(session.IsConnected);
    }

    // Проверяем передачу пустого адреса.
    // При некорректном адресе фабрика не должна вызываться.
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t")]
    public void Connect_WithEmptyAddress_ThrowsInvalidConnectionAddressException(
        string address)
    {
        // Arrange
        using var session = new FileSystemSession();

        var factory = CreateFactory(
            _ => Mock.Of<IFileSystemResource>());

        // Act & Assert
        Assert.Throws<InvalidConnectionAddressException>(
            () => session.Connect(factory.Object, address, "local"));

        Assert.False(session.IsConnected);
        factory.Verify(x => x.Create(It.IsAny<string>()), Times.Never());
    }

    // Проверяем передачу null вместо адреса.
    [Fact]
    public void Connect_WithNullAddress_ThrowsInvalidConnectionAddressException()
    {
        // Arrange
        using var session = new FileSystemSession();

        var factory = CreateFactory(
            _ => Mock.Of<IFileSystemResource>());

        // Act & Assert
        Assert.Throws<InvalidConnectionAddressException>(
            () => session.Connect(factory.Object, null!, "local"));

        factory.Verify(x => x.Create(It.IsAny<string>()), Times.Never());
        Assert.False(session.IsConnected);
    }

    // Проверяем передачу пустого режима подключения.
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t")]
    public void Connect_WithEmptyMode_ThrowsArgumentException(
        string mode)
    {
        // Arrange
        using var session = new FileSystemSession();

        var factory = CreateFactory(
            _ => Mock.Of<IFileSystemResource>());

        // Act & Assert
        Assert.Throws<ArgumentException>(
            () => session.Connect(factory.Object, "C:/Users", mode));

        factory.Verify(x => x.Create(It.IsAny<string>()), Times.Never());
        Assert.False(session.IsConnected);
    }

    // Проверяем передачу null вместо режима подключения.
    [Fact]
    public void Connect_WithNullMode_ThrowsArgumentNullException()
    {
        // Arrange
        using var session = new FileSystemSession();

        var factory = CreateFactory(
            _ => Mock.Of<IFileSystemResource>());

        // Act & Assert
        Assert.Throws<ArgumentNullException>(
            () => session.Connect(factory.Object, "C:/Users", null!));

        factory.Verify(x => x.Create(It.IsAny<string>()), Times.Never());
    }

    // Проверяем ошибку освобождения предыдущего ресурса.
    // Новое подключение уже установлено и должно сохраниться.
    [Fact]
    public void Connect_WithPreviousResourceDisposalFailure_PreservesNewConnection()
    {
        // Arrange
        using var session = new FileSystemSession();

        var disposalException = new FileSystemOperationException(
            "Не удалось освободить ресурс.");

        var firstResource = CreateResource(disposalException);
        var secondResource = new Mock<IFileSystemResource>();

        var firstFactory = CreateFactory(
            _ => firstResource.Object);

        var secondFactory = CreateFactory(
            _ => secondResource.Object);

        session.Connect(firstFactory.Object, "C:/Users", "local");

        // Act
        var exception = Assert.Throws<FileSystemOperationException>(
            () => session.Connect(
                secondFactory.Object, "D:/Documents", "local"));

        // Assert
        Assert.Same(disposalException, exception.InnerException);

        Assert.True(session.IsConnected);

        var connection = session.GetRequiredConnection();

        Assert.Equal("D:/Documents", connection.Address);
        Assert.Same(secondResource.Object, connection.FileSystem);

        firstResource.Verify(x => x.Dispose(), Times.Once());
        secondResource.Verify(x => x.Dispose(), Times.Never());
    }

    // Проверяем успешное отключение файловой системы.
    [Fact]
    public void Disconnect_WithActiveConnection_RemovesConnection()
    {
        // Arrange
        using var session = new FileSystemSession();

        var factory = CreateFactory(
            _ => Mock.Of<IFileSystemResource>());

        session.Connect(factory.Object, "C:/Users", "local");

        // Act
        session.Disconnect();

        // Assert
        Assert.False(session.IsConnected);

        Assert.Throws<NotConnectedException>(
            () => session.GetRequiredConnection());
    }

    // Проверяем освобождение ресурса при отключении.
    [Fact]
    public void Disconnect_WithActiveConnection_DisposesResource()
    {
        // Arrange
        using var session = new FileSystemSession();

        var resource = new Mock<IFileSystemResource>();

        var factory = CreateFactory(
            _ => resource.Object);

        session.Connect(factory.Object, "C:/Users", "local");

        // Act
        session.Disconnect();

        // Assert
        resource.Verify(x => x.Dispose(), Times.Once());
    }

    // Проверяем попытку отключения при отсутствии
    // активного подключения.
    [Fact]
    public void Disconnect_WithoutConnection_ThrowsNotConnectedException()
    {
        // Arrange
        using var session = new FileSystemSession();

        // Act & Assert
        Assert.Throws<NotConnectedException>(
            () => session.Disconnect());
    }

    // Проверяем состояние сессии при ошибке
    // освобождения ресурса во время отключения.
    [Fact]
    public void Disconnect_WithResourceDisposalFailure_RemainsDisconnected()
    {
        // Arrange
        using var session = new FileSystemSession();

        var disposalException = new FileSystemOperationException(
            "Не удалось освободить ресурс.");

        var resource = CreateResource(disposalException);

        var factory = CreateFactory(
            _ => resource.Object);

        session.Connect(factory.Object, "C:/Users", "local");

        // Act
        var exception = Assert.Throws<FileSystemOperationException>(
            () => session.Disconnect());

        // Assert
        Assert.False(session.IsConnected);
        resource.Verify(x => x.Dispose(), Times.Once());

        Assert.Same(disposalException, exception.InnerException);
    }

    // Проверяем возможность повторного подключения
    // после отключения файловой системы.
    [Fact]
    public void Connect_WithPreviouslyDisconnectedSession_EstablishesConnection()
    {
        // Arrange
        using var session = new FileSystemSession();

        var factory = CreateFactory(
            _ => Mock.Of<IFileSystemResource>());

        session.Connect(factory.Object, "C:/Users", "local");
        session.Disconnect();

        // Act
        session.Connect(factory.Object, "D:/Documents", "local");

        // Assert
        Assert.True(session.IsConnected);

        Assert.Equal(
            "D:/Documents",
            session.GetRequiredConnection().Address);

        factory.Verify(x => x.Create(It.IsAny<string>()), Times.Exactly(2));
    }

    // Проверяем освобождение активного ресурса
    // при завершении жизненного цикла сессии.
    [Fact]
    public void Dispose_WithActiveConnection_DisposesResource()
    {
        // Arrange
        using var session = new FileSystemSession();

        var resource = new Mock<IFileSystemResource>();

        var factory = CreateFactory(
            _ => resource.Object);

        session.Connect(factory.Object, "C:/Users", "local");

        // Act
        session.Dispose();

        // Assert
        resource.Verify(x => x.Dispose(), Times.Once());
        Assert.False(session.IsConnected);
    }

    // Проверяем освобождение сессии,
    // которая не имеет активного подключения.
    [Fact]
    public void Dispose_WithoutConnection_DoesNotThrow()
    {
        // Arrange
        using var session = new FileSystemSession();

        // Act
        var exception = Record.Exception(
            () => session.Dispose());

        // Assert
        Assert.Null(exception);
        Assert.False(session.IsConnected);
    }

    // Проверяем идемпотентность Dispose.
    // Повторный вызов не должен повторно освобождать ресурс.
    [Fact]
    public void Dispose_WithRepeatedCalls_DisposesResourceOnce()
    {
        // Arrange
        using var session = new FileSystemSession();

        var resource = new Mock<IFileSystemResource>();

        var factory = CreateFactory(
            _ => resource.Object);

        session.Connect(factory.Object, "C:/Users", "local");

        // Act
        session.Dispose();
        session.Dispose();
        session.Dispose();

        // Assert
        resource.Verify(x => x.Dispose(), Times.Once());
    }

    // Проверяем, что Dispose не освобождает ресурс,
    // который уже был освобождён методом Disconnect.
    [Fact]
    public void Dispose_WithPreviouslyDisconnectedSession_DoesNotDisposeResourceAgain()
    {
        // Arrange
        using var session = new FileSystemSession();

        var resource = new Mock<IFileSystemResource>();

        var factory = CreateFactory(
            _ => resource.Object);

        session.Connect(factory.Object, "C:/Users", "local");
        session.Disconnect();

        // Act
        session.Dispose();

        // Assert
        resource.Verify(x => x.Dispose(), Times.Once());
    }

    // Проверяем поведение Dispose при ошибке освобождения.
    // Сессия должна остаться завершённой даже при исключении.
    [Fact]
    public void Dispose_WithResourceDisposalFailure_RemainsDisposed()
    {
        // Arrange
        using var session = new FileSystemSession();

        var disposalException = new FileSystemOperationException(
            "Не удалось освободить ресурс.");

        var resource = CreateResource(disposalException);

        var factory = CreateFactory(
            _ => resource.Object);

        session.Connect(factory.Object, "C:/Users", "local");

        // Act
        var exception = Assert.Throws<FileSystemOperationException>(
            () => session.Dispose());

        // Assert
        Assert.Same(disposalException, exception);
        Assert.False(session.IsConnected);

        Assert.Throws<ObjectDisposedException>(
            () => session.GetRequiredConnection());

        // Повторный вызов не должен освобождать ресурс снова.
        session.Dispose();

        resource.Verify(x => x.Dispose(), Times.Once());
    }

    // Проверяем запрет подключения после завершения
    // жизненного цикла сессии.
    [Fact]
    public void Connect_WithDisposedSession_ThrowsObjectDisposedException()
    {
        // Arrange
        using var session = new FileSystemSession();

        var factory = CreateFactory(
            _ => Mock.Of<IFileSystemResource>());

        session.Dispose();

        // Act & Assert
        Assert.Throws<ObjectDisposedException>(
            () => session.Connect(factory.Object, "C:/Users", "local"));

        factory.Verify(x => x.Create(It.IsAny<string>()), Times.Never());
    }

    // Проверяем запрет получения подключения
    // после освобождения сессии.
    [Fact]
    public void GetRequiredConnection_WithDisposedSession_ThrowsObjectDisposedException()
    {
        // Arrange
        using var session = new FileSystemSession();

        session.Dispose();

        // Act & Assert
        Assert.Throws<ObjectDisposedException>(
            () => session.GetRequiredConnection());
    }

    // Проверяем запрет отключения после завершения
    // жизненного цикла сессии.
    [Fact]
    public void Disconnect_WithDisposedSession_ThrowsObjectDisposedException()
    {
        // Arrange
        using var session = new FileSystemSession();

        session.Dispose();

        // Act & Assert
        Assert.Throws<ObjectDisposedException>(
            () => session.Disconnect());
    }

    // Настраиваем фабрику через Moq: делегат выполняется только при Create.
    private static Mock<IFileSystemFactory> CreateFactory(
        Func<string, IFileSystemResource> create)
    {
        var factory = new Mock<IFileSystemFactory>();
        factory.Setup(x => x.Create(It.IsAny<string>())).Returns(create);
        return factory;
    }

    // Моделируем исключение при освобождении ресурса.
    private static Mock<IFileSystemResource> CreateResource(Exception exception)
    {
        var resource = new Mock<IFileSystemResource>();
        resource.Setup(x => x.Dispose()).Throws(exception);
        return resource;
    }
}
