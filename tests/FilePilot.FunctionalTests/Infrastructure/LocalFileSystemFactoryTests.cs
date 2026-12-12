using FilePilot.Core.Exceptions;
using FilePilot.Core.Policies.Connections;
using FilePilot.Infrastructure.FileSystems.Local;

namespace FilePilot.FunctionalTests.Infrastructure;

public sealed class LocalFileSystemFactoryTests : IDisposable
{
    private readonly string _root = Directory
        .CreateTempSubdirectory("FilePilot-")
        .FullName;
    private readonly LocalFileSystemFactory _factory = new();

    // Перед каждым тестом xUnit создаёт новый экземпляр
    // тестового класса и вызывает его конструктор.
    //
    // Создаём уникальный временный каталог,
    // чтобы тесты не зависели друг от друга.

    // Проверяем, что созданная файловая система
    // содержит правильный физический корень.
    [Fact]
    public void Create_WithExistingDirectory_ReturnsCorrectRoot()
    {
        // Arrange
        var address = ToConnectionAddress(_root);

        // Act
        using var resource = _factory.Create(address);

        // Assert
        var fileSystem = Assert.IsType<LocalFileSystem>(resource);

        Assert.Equal(_root, fileSystem.Root);
    }

    // Проверяем подключение к вложенному каталогу.
    [Fact]
    public void Create_WithNestedDirectory_ReturnsCorrectRoot()
    {
        // Arrange
        var directory = Directory.CreateDirectory(
            Path.Combine(_root, "Documents", "Reports"));

        var address = ToConnectionAddress(directory.FullName);

        // Act
        using var resource = _factory.Create(address);

        // Assert
        var fileSystem = Assert.IsType<LocalFileSystem>(resource);

        Assert.Equal(directory.FullName, fileSystem.Root);
    }

    // Проверяем удаление завершающего разделителя пути
    // при нормализации адреса подключения.
    [Fact]
    public void Create_WithTrailingSeparator_ReturnsNormalizedRoot()
    {
        // Arrange
        var address = ToConnectionAddress(_root) + "/";

        // Act
        using var resource = _factory.Create(address);

        // Assert
        var fileSystem = Assert.IsType<LocalFileSystem>(resource);

        Assert.Equal(_root, fileSystem.Root);
    }

    // Проверяем нормализацию сегмента ".",
    // обозначающего текущий каталог.
    [Fact]
    public void Create_WithCurrentDirectorySegment_ReturnsNormalizedRoot()
    {
        // Arrange
        var address = ToConnectionAddress(_root) + "/.";

        // Act
        using var resource = _factory.Create(address);

        // Assert
        var fileSystem = Assert.IsType<LocalFileSystem>(resource);

        Assert.Equal(_root, fileSystem.Root);
    }

    // Проверяем нормализацию сегмента "..",
    // обозначающего родительский каталог.
    [Fact]
    public void Create_WithParentDirectorySegment_ReturnsNormalizedRoot()
    {
        // Arrange
        var directory = Directory.CreateDirectory(
            Path.Combine(_root, "Documents"));

        var address = ToConnectionAddress(directory.FullName) + "/..";

        // Act
        using var resource = _factory.Create(address);

        // Assert
        var fileSystem = Assert.IsType<LocalFileSystem>(resource);

        Assert.Equal(_root, fileSystem.Root);
    }

    // Проверяем подключение к каталогу с пробелами в имени.
    //
    // Фабрика без дополнительных политик
    // не запрещает пробельные символы.
    [Fact]
    public void Create_WithWhitespaceInAddress_ReturnsLocalFileSystem()
    {
        // Arrange
        var directory = Directory.CreateDirectory(
            Path.Combine(_root, "My Documents"));

        var address = ToConnectionAddress(directory.FullName);

        // Act
        using var resource = _factory.Create(address);

        // Assert
        var fileSystem = Assert.IsType<LocalFileSystem>(resource);

        Assert.Equal(directory.FullName, fileSystem.Root);
    }

    // Проверяем создание независимых экземпляров
    // файловой системы при повторных вызовах Create.
    [Fact]
    public void Create_WithSameAddress_ReturnsNewInstances()
    {
        // Arrange
        var address = ToConnectionAddress(_root);

        // Act
        using var first = _factory.Create(address);
        using var second = _factory.Create(address);

        // Assert
        Assert.NotSame(first, second);
    }

    // Проверяем подключение к несуществующему каталогу.
    [Fact]
    public void Create_WithNonexistentDirectory_ThrowsInvalidConnectionAddressException()
    {
        // Arrange
        var path = Path.Combine(_root, "UnknownDirectory");

        var address = ToConnectionAddress(path);

        // Act & Assert
        Assert.Throws<InvalidConnectionAddressException>(() => _factory.Create(address));

        Assert.False(Directory.Exists(path));
    }

    // Проверяем попытку подключения к обычному файлу.
    // Корнем файловой системы может быть только каталог.
    [Fact]
    public void Create_WithFileAddress_ThrowsInvalidConnectionAddressException()
    {
        // Arrange
        var path = Path.Combine(_root, "test.txt");

        File.WriteAllText(path, "Test content");

        var address = ToConnectionAddress(path);

        // Act & Assert
        Assert.Throws<InvalidConnectionAddressException>(() => _factory.Create(address));
    }

    // Проверяем передачу отсутствующего адреса.
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t")]
    public void Create_WithEmptyAddress_ThrowsInvalidConnectionAddressException(
        string? address)
    {
        // Act & Assert
        Assert.Throws<InvalidConnectionAddressException>(() => _factory.Create(address!));
    }

    // Проверяем запрет относительных физических путей.
    // Для подключения требуется абсолютный путь.
    [Theory]
    [InlineData("Documents")]
    [InlineData("./Documents")]
    [InlineData("../Documents")]
    [InlineData(".")]
    [InlineData("..")]
    public void Create_WithRelativeAddress_ThrowsInvalidConnectionAddressException(
        string address)
    {
        // Act & Assert
        Assert.Throws<InvalidConnectionAddressException>(() => _factory.Create(address));
    }

    // Проверяем запрет обратного слеша.
    // Согласно правилам FilePilot пользователь должен
    // использовать прямой слеш в адресе подключения.
    [Theory]
    [InlineData(@"C:\Users")]
    [InlineData(@"C:/Users\Documents")]
    [InlineData(@"D:\Documents")]
    public void Create_WithBackslash_ThrowsInvalidConnectionAddressException(
        string address)
    {
        // Act & Assert
        Assert.Throws<InvalidConnectionAddressException>(() => _factory.Create(address));
    }

    // Проверяем запрет специальных путей устройств.
    [Theory]
    [InlineData("//?/C:/Users")]
    [InlineData("//./C:/Users")]
    public void Create_WithDevicePath_ThrowsInvalidConnectionAddressException(
        string address)
    {
        // Act & Assert
        Assert.Throws<InvalidConnectionAddressException>(() => _factory.Create(address));
    }

    // Проверяем обработку недопустимого символа
    // при нормализации физического пути.
    [Fact]
    public void Create_WithInvalidPathCharacter_ThrowsInvalidConnectionAddressException()
    {
        // Arrange
        var address = ToConnectionAddress(_root) + "/Doc\0uments";

        // Act & Assert
        Assert.Throws<InvalidConnectionAddressException>(() => _factory.Create(address));
    }

    // =========================================================
    // Проверка дополнительных политик подключения
    // =========================================================

    // Проверяем, что дополнительная политика применяется
    // даже к существующему каталогу.
    [Fact]
    public void Create_WithWhitespacePolicy_ThrowsInvalidConnectionAddressException()
    {
        // Arrange
        var directory = Directory.CreateDirectory(
            Path.Combine(_root, "My Documents"));

        var factory = LocalFileSystemBuilder
            .Default()
            .AddAddressPolicy(
                new NoWhitespaceConnectionAddressPolicy())
            .Build();

        var address = ToConnectionAddress(directory.FullName);

        // Act & Assert
        Assert.Throws<InvalidConnectionAddressException>(() => factory.Create(address));
    }

    // Проверяем применение политики запрещённых символов.
    //
    // Символ # допустим в имени обычного каталога,
    // но запрещён нашей дополнительной политикой.
    [Fact]
    public void Create_WithForbiddenCharactersPolicy_ThrowsInvalidConnectionAddressException()
    {
        // Arrange
        var directory = Directory.CreateDirectory(
            Path.Combine(_root, "Documents#"));

        var factory = LocalFileSystemBuilder
            .Default()
            .AddAddressPolicy(
                new ForbiddenCharactersConnectionAddressPolicy('#'))
            .Build();

        var address = ToConnectionAddress(directory.FullName);

        // Act & Assert
        Assert.Throws<InvalidConnectionAddressException>(() => factory.Create(address));
    }

    // Проверяем, что наличие дополнительной политики
    // не мешает подключению к разрешённому каталогу.
    [Fact]
    public void Create_WithSatisfiedPolicy_ReturnsLocalFileSystem()
    {
        // Arrange
        var factory = LocalFileSystemBuilder
            .Default()
            .AddAddressPolicy(
                new ForbiddenCharactersConnectionAddressPolicy('\0'))
            .Build();

        var address = ToConnectionAddress(_root);

        // Act
        using var resource = factory.Create(address);

        // Assert
        Assert.IsType<LocalFileSystem>(resource);
    }

    // Проверяем применение нескольких политик.
    // Адрес должен удовлетворять каждой из них.
    [Theory]
    [InlineData("Documents#")]
    [InlineData("Documents@")]
    public void Create_WithMultiplePolicies_ThrowsInvalidConnectionAddressException(
        string directoryName)
    {
        // Arrange
        var directory = Directory.CreateDirectory(
            Path.Combine(_root, directoryName));

        var factory = LocalFileSystemBuilder
            .Default()
            .AddAddressPolicy(
                new ForbiddenCharactersConnectionAddressPolicy('#'))
            .AddAddressPolicy(
                new ForbiddenCharactersConnectionAddressPolicy('@'))
            .Build();

        var address = ToConnectionAddress(directory.FullName);

        // Act & Assert
        Assert.Throws<InvalidConnectionAddressException>(() => factory.Create(address));
    }

    // Проверяем, что политики применяются к исходному
    // адресу до его нормализации.
    //
    // Хотя сегмент Documents#/.. исчезнет после
    // нормализации, политика должна обнаружить символ #.
    [Fact]
    public void Create_WithForbiddenCharacterBeforeNormalization_ThrowsInvalidConnectionAddressException()
    {
        // Arrange
        var directory = Directory.CreateDirectory(
            Path.Combine(_root, "Documents#"));

        var factory = LocalFileSystemBuilder
            .Default()
            .AddAddressPolicy(
                new ForbiddenCharactersConnectionAddressPolicy('#'))
            .Build();

        var address =
            ToConnectionAddress(directory.FullName) + "/..";

        // Act & Assert
        Assert.Throws<InvalidConnectionAddressException>(() => factory.Create(address));
    }

    // =========================================================
    // Проверка конструктора фабрики
    // =========================================================

    // Проверяем передачу null вместо коллекции политик.
    [Fact]
    public void Constructor_WithNullPolicies_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => new LocalFileSystemFactory(null!));
    }

    // Проверяем передачу коллекции,
    // содержащей null вместо политики.
    [Fact]
    public void Constructor_WithNullPolicy_ThrowsArgumentException()
    {
        // Arrange
        IConnectionAddressPolicy[] policies = [null!];

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new LocalFileSystemFactory(policies));
    }

    // Проверяем, что изменение исходной коллекции
    // не влияет на конфигурацию созданной фабрики.
    [Fact]
    public void Constructor_WithMutablePolicies_CreatesIndependentCopy()
    {
        // Arrange
        var policies = new List<IConnectionAddressPolicy> { new ForbiddenCharactersConnectionAddressPolicy('#') };

        var factory = new LocalFileSystemFactory(policies);

        var directory = Directory.CreateDirectory(
            Path.Combine(_root, "Documents#"));

        var address = ToConnectionAddress(directory.FullName);

        // Удаляем политику из исходной коллекции.
        policies.Clear();

        // Act & Assert
        Assert.Throws<InvalidConnectionAddressException>(() => factory.Create(address));
    }

    // =========================================================
    // Проверка освобождения файловой системы
    // =========================================================

    // Проверяем, что Dispose не удаляет физический каталог
    // и находящиеся в нём файлы.
    //
    // Освобождение ресурса не означает удаление данных.
    [Fact]
    public void Dispose_WithExistingDirectory_PreservesDirectoryAndFiles()
    {
        // Arrange
        var file = Path.Combine(_root, "test.txt");

        File.WriteAllText(file, "Test content");

        var address = ToConnectionAddress(_root);

        using var resource = _factory.Create(address);

        // Act
        resource.Dispose();

        // Assert
        Assert.True(Directory.Exists(_root));
        Assert.True(File.Exists(file));

        Assert.Equal(
            "Test content",
            File.ReadAllText(file));
    }

    // =========================================================
    // Вспомогательные методы
    // =========================================================

    // Преобразуем физический путь в формат адреса,
    // который принимает FilePilot.
    //
    // На Windows системные пути могут содержать
    // обратные слеши, поэтому заменяем их прямыми.
    private static string ToConnectionAddress(string path)
    {
        return path.Replace('\\', '/');
    }

    // После каждого теста xUnit вызывает Dispose
    // тестового класса.
    //
    // Удаляем временный каталог вместе со всеми
    // созданными в нём файлами и подкаталогами.
    public void Dispose()
    {
        if (Directory.Exists(_root))
        {
            Directory.Delete(_root, recursive: true);
        }
    }
}