using FilePilot.Core.Exceptions;
using FilePilot.Core.Policies.Connections;
using FilePilot.Infrastructure.FileSystems.Local;
using Moq;

namespace FilePilot.FunctionalTests.Infrastructure;

public sealed class LocalFileSystemBuilderTests : IDisposable
{
    private readonly string _root;

    // Перед каждым тестом создаём отдельный временный каталог.
    public LocalFileSystemBuilderTests()
    {
        _root = Directory
            .CreateTempSubdirectory("FilePilot-")
            .FullName;
    }

    // Проверяем, что Default создаёт экземпляр билдера.
    [Fact]
    public void Default_WithoutArguments_ReturnsBuilder()
    {
        // Act
        var builder = LocalFileSystemBuilder.Default();

        // Assert
        Assert.IsType<LocalFileSystemBuilder>(builder);
    }

    // Проверяем, что каждый вызов Default
    // создаёт новый независимый экземпляр билдера.
    [Fact]
    public void Default_WithRepeatedCalls_ReturnsNewInstances()
    {
        // Act
        var first = LocalFileSystemBuilder.Default();
        var second = LocalFileSystemBuilder.Default();

        // Assert
        Assert.NotSame(first, second);
    }

    // Проверяем, что AddAddressPolicy возвращает
    // текущий экземпляр билдера.
    // Это необходимо для реализации Fluent Interface.
    [Fact]
    public void AddAddressPolicy_WithValidPolicy_ReturnsSameBuilder()
    {
        // Arrange
        var builder = LocalFileSystemBuilder.Default();

        var policy = new NoWhitespaceConnectionAddressPolicy();

        // Act
        var result = builder.AddAddressPolicy(policy);

        // Assert
        Assert.Same(builder, result);
    }

    // Проверяем передачу null вместо политики.
    [Fact]
    public void AddAddressPolicy_WithNullPolicy_ThrowsArgumentNullException()
    {
        // Arrange
        var builder = LocalFileSystemBuilder.Default();

        // Act & Assert
        Assert.Throws<ArgumentNullException>(
            () => builder.AddAddressPolicy(null!));
    }

    // Проверяем создание фабрики без дополнительных политик.
    [Fact]
    public void Build_WithoutPolicies_ReturnsFactory()
    {
        // Arrange
        var builder = LocalFileSystemBuilder.Default();

        // Act
        var factory = builder.Build();

        // Assert
        Assert.IsType<LocalFileSystemFactory>(factory);
    }

    // Проверяем, что повторные вызовы Build
    // создают разные экземпляры фабрики.
    [Fact]
    public void Build_WithRepeatedCalls_ReturnsNewFactories()
    {
        // Arrange
        var builder = LocalFileSystemBuilder.Default();

        // Act
        var first = builder.Build();
        var second = builder.Build();

        // Assert
        Assert.NotSame(first, second);
    }

    // Проверяем, что фабрика без дополнительных политик
    // разрешает подключение к каталогу с пробелами.
    [Fact]
    public void Build_WithoutPolicies_ReturnsUnrestrictedFactory()
    {
        // Arrange
        var address = CreateDirectory("My Documents");

        var builder = LocalFileSystemBuilder.Default();

        // Act
        var factory = builder.Build();

        using var resource = factory.Create(address);

        // Assert
        Assert.IsType<LocalFileSystem>(resource);
    }

    // Проверяем, что добавление новой политики в билдер
    // не изменяет ранее созданную фабрику.
    //
    // Первая фабрика создаётся без ограничений.
    // Вторая фабрика получает политику запрета пробелов.
    [Fact]
    public void Build_WithModifiedBuilder_PreservesPreviousFactoryConfiguration()
    {
        // Arrange
        var address = CreateDirectory("My Documents");

        var builder = LocalFileSystemBuilder.Default();

        var firstFactory = builder.Build();

        // Act
        builder.AddAddressPolicy(
            new NoWhitespaceConnectionAddressPolicy());

        var secondFactory = builder.Build();

        // Assert

        // Первая фабрика по-прежнему разрешает пробелы.
        using var resource = firstFactory.Create(address);

        Assert.IsType<LocalFileSystem>(resource);

        // Вторая фабрика использует новую политику.
        Assert.Throws<InvalidConnectionAddressException>(
            () => secondFactory.Create(address));
    }

    // Проверяем независимость конфигураций разных билдеров.
    // Добавление политики в один билдер
    // не должно изменять другой билдер.
    [Fact]
    public void Build_WithSeparateBuilders_ReturnsIndependentlyConfiguredFactories()
    {
        // Arrange
        var address = CreateDirectory("Documents#");

        var firstBuilder = LocalFileSystemBuilder.Default();

        var secondBuilder = LocalFileSystemBuilder.Default();

        firstBuilder.AddAddressPolicy(
            new ForbiddenCharactersConnectionAddressPolicy('#'));

        // Act
        var firstFactory = firstBuilder.Build();
        var secondFactory = secondBuilder.Build();

        // Assert

        // Первая фабрика запрещает символ #.
        Assert.Throws<InvalidConnectionAddressException>(
            () => firstFactory.Create(address));

        // Вторая фабрика не содержит этого ограничения.
        using var resource = secondFactory.Create(address);

        Assert.IsType<LocalFileSystem>(resource);
    }

    // Проверяем, что Build не запускает проверку адреса.
    // Билдер только создаёт и конфигурирует фабрику.
    [Fact]
    public void Build_WithRegisteredPolicy_DoesNotInvokeValidation()
    {
        // Arrange
        var policy = new Mock<IConnectionAddressPolicy>();

        var builder = LocalFileSystemBuilder
            .Default()
            .AddAddressPolicy(policy.Object);

        // Act
        var factory = builder.Build();

        // Assert
        Assert.NotNull(factory);
        policy.Verify(x => x.Validate(It.IsAny<string>()), Times.Never());
    }

    // Проверяем, что зарегистрированная политика
    // вызывается при создании файловой системы,
    // а не при построении фабрики.
    [Fact]
    public void Build_WithRegisteredPolicy_ReturnsFactoryThatInvokesPolicy()
    {
        // Arrange
        var address = CreateDirectory("Documents");

        var policy = new Mock<IConnectionAddressPolicy>();

        var builder = LocalFileSystemBuilder
            .Default()
            .AddAddressPolicy(policy.Object);

        // Act
        var factory = builder.Build();

        using var resource = factory.Create(address);

        // Assert
        policy.Verify(x => x.Validate(address), Times.Once());
        policy.Verify(x => x.Validate(It.IsAny<string>()), Times.Once());
    }

    // Проверяем, что политики применяются
    // в порядке их добавления в билдер.
    [Fact]
    public void Build_WithOrderedPolicies_ReturnsFactoryThatPreservesPolicyOrder()
    {
        // Arrange
        var address = CreateDirectory("Documents");

        var calls = new List<string>();

        var firstPolicy = new Mock<IConnectionAddressPolicy>();
        firstPolicy.Setup(x => x.Validate(It.IsAny<string>()))
            .Callback<string>(_ => calls.Add("First"));

        var secondPolicy = new Mock<IConnectionAddressPolicy>();
        secondPolicy.Setup(x => x.Validate(It.IsAny<string>()))
            .Callback<string>(_ => calls.Add("Second"));

        var thirdPolicy = new Mock<IConnectionAddressPolicy>();
        thirdPolicy.Setup(x => x.Validate(It.IsAny<string>()))
            .Callback<string>(_ => calls.Add("Third"));

        var builder = LocalFileSystemBuilder
            .Default()
            .AddAddressPolicy(firstPolicy.Object)
            .AddAddressPolicy(secondPolicy.Object)
            .AddAddressPolicy(thirdPolicy.Object);

        // Act
        var factory = builder.Build();

        using var resource = factory.Create(address);

        // Assert
        Assert.Equal(
            new[] { "First", "Second", "Third" },
            calls);
    }

    // =========================================================
    // Вспомогательные методы
    // =========================================================

    // Создаём подкаталог внутри временного каталога.
    // Возвращаем адрес в формате, используемом FilePilot.
    private string CreateDirectory(string name)
    {
        var directory = Directory.CreateDirectory(
            Path.Combine(_root, name));

        return directory.FullName.Replace('\\', '/');
    }

    // После завершения теста удаляем временный каталог
    // вместе со всеми его файлами и подкаталогами.
    public void Dispose()
    {
        if (Directory.Exists(_root))
        {
            Directory.Delete(_root, recursive: true);
        }
    }
}
