using FilePilot.CommandLine.Exceptions;
using FilePilot.CommandLine.Parsing;
using FilePilot.CommandLine.Registration;
using FilePilot.Core.Connections;
using FilePilot.Core.Exceptions;
using FilePilot.Infrastructure.FileSystems.Local;

namespace FilePilot.FunctionalTests.Commands;

public sealed class ConnectCommandTests : IDisposable
{
    private readonly string _root;
    private readonly CommandParser _parser;
    private readonly FileSystemSession _session;

    // Перед каждым тестом создаём полноценное окружение:
    // временный каталог, реестры, парсер и сессию.
    public ConnectCommandTests()
    {
        _root = Directory
            .CreateTempSubdirectory("FilePilot-")
            .FullName;

        var fileSystems = new FileSystemFactoryRegistry()
            .Register("local", LocalFileSystemBuilder
                .Default()
                .Build());

        var commands = new CommandRegistry()
            .RegisterStandard(fileSystems);

        _parser = CommandParser.From(commands);

        _session = new FileSystemSession();
    }

    // Проверяем полный сценарий подключения
    // к существующему физическому каталогу.
    [Fact]
    public void Execute_WithExistingDirectory_EstablishesConnection()
    {
        // Arrange
        var address = CreateDirectory("Documents");

        var input = $"connect \"{address}\" -m local";

        // Act
        Execute(input);

        // Assert
        Assert.True(_session.IsConnected);

        var connection = _session.GetRequiredConnection();

        Assert.Equal(address, connection.Address);
        Assert.Equal("local", connection.Mode);

        var fileSystem = Assert.IsType<LocalFileSystem>(
            connection.FileSystem);

        Assert.Equal(
            Path.GetFullPath(address),
            fileSystem.Root);
    }

    // Проверяем подключение без явного указания режима.
    // Парсер должен использовать значение local по умолчанию.
    [Fact]
    public void Execute_WithoutMode_EstablishesLocalConnection()
    {
        // Arrange
        var address = CreateDirectory("Documents");

        var input = $"connect \"{address}\"";

        // Act
        Execute(input);

        // Assert
        Assert.True(_session.IsConnected);

        var connection = _session.GetRequiredConnection();

        Assert.Equal("local", connection.Mode);
        Assert.Equal(address, connection.Address);

        Assert.IsType<LocalFileSystem>(
            connection.FileSystem);
    }

    // Проверяем подключение к каталогу с пробелами.
    // Кавычки позволяют передать весь путь одним аргументом.
    [Fact]
    public void Execute_WithQuotedAddress_EstablishesConnection()
    {
        // Arrange
        var address = CreateDirectory("My Documents");

        var input = $"connect \"{address}\" -m local";

        // Act
        Execute(input);

        // Assert
        Assert.True(_session.IsConnected);

        var connection = _session.GetRequiredConnection();

        Assert.Equal(address, connection.Address);

        var fileSystem = Assert.IsType<LocalFileSystem>(
            connection.FileSystem);

        Assert.Equal(
            Path.GetFullPath(address),
            fileSystem.Root);
    }

    // Проверяем разные варианты расположения флага -m.
    // Порядок позиционного аргумента и флага
    // не должен влиять на результат подключения.
    [Theory]
    [InlineData("connect \"{0}\" -m local")]
    [InlineData("connect -m local \"{0}\"")]
    public void Execute_WithDifferentArgumentOrder_EstablishesConnection(
        string template)
    {
        // Arrange
        var address = CreateDirectory("Documents");

        var input = string.Format(template, address);

        // Act
        Execute(input);

        // Assert
        Assert.True(_session.IsConnected);

        var connection = _session.GetRequiredConnection();

        Assert.Equal(address, connection.Address);
        Assert.Equal("local", connection.Mode);
    }

    // Проверяем подключение по адресу,
    // содержащему завершающий разделитель.
    //
    // Сессия сохраняет исходный адрес пользователя,
    // а файловая система получает нормализованный путь.
    [Fact]
    public void Execute_WithTrailingSeparator_EstablishesNormalizedConnection()
    {
        // Arrange
        var address = CreateDirectory("Documents");

        var input = $"connect \"{address}/\"";

        // Act
        Execute(input);

        // Assert
        var connection = _session.GetRequiredConnection();

        Assert.Equal(address + "/", connection.Address);

        var fileSystem = Assert.IsType<LocalFileSystem>(
            connection.FileSystem);

        Assert.Equal(
            Path.GetFullPath(address),
            fileSystem.Root);
    }

    // Проверяем, что невозможно подключиться
    // к несуществующему каталогу.
    [Fact]
    public void Execute_WithNonexistentDirectory_ThrowsInvalidConnectionAddressException()
    {
        // Arrange
        var path = Path.Combine(_root, "UnknownDirectory");

        var address = ToConnectionAddress(path);

        var input = $"connect \"{address}\"";

        // Act & Assert
        Assert.Throws<InvalidConnectionAddressException>(
            () => Execute(input));

        Assert.False(_session.IsConnected);

        // Команда connect не должна создавать каталог.
        Assert.False(Directory.Exists(path));
    }

    // Проверяем попытку подключения к обычному файлу.
    // Корнем подключения может быть только каталог.
    [Fact]
    public void Execute_WithFileAddress_ThrowsInvalidConnectionAddressException()
    {
        // Arrange
        var path = Path.Combine(_root, "test.txt");

        File.WriteAllText(path, "Test content");

        var address = ToConnectionAddress(path);

        var input = $"connect \"{address}\"";

        // Act & Assert
        Assert.Throws<InvalidConnectionAddressException>(
            () => Execute(input));

        Assert.False(_session.IsConnected);

        // Существующий файл не должен быть изменён.
        Assert.Equal(
            "Test content",
            File.ReadAllText(path));
    }

    // Проверяем запрет относительных путей.
    [Theory]
    [InlineData("Documents")]
    [InlineData("./Documents")]
    [InlineData("../Documents")]
    public void Execute_WithRelativeAddress_ThrowsInvalidConnectionAddressException(
        string address)
    {
        // Arrange
        var input = $"connect \"{address}\"";

        // Act & Assert
        Assert.Throws<InvalidConnectionAddressException>(
            () => Execute(input));

        Assert.False(_session.IsConnected);
    }

    // Проверяем попытку подключения
    // с неподдерживаемым режимом файловой системы.
    //
    // Каталог существует, поэтому ошибка должна
    // возникнуть именно на этапе поиска фабрики.
    [Theory]
    [InlineData("ftp")]
    [InlineData("remote")]
    [InlineData("LOCAL")]
    public void Execute_WithUnsupportedMode_ThrowsUnsupportedFileSystemException(
        string mode)
    {
        // Arrange
        var address = CreateDirectory("Documents");

        var input = $"connect \"{address}\" -m {mode}";

        // Act & Assert
        Assert.Throws<UnsupportedFileSystemException>(
            () => Execute(input));

        Assert.False(_session.IsConnected);
    }

    // Проверяем отсутствие обязательного аргумента Address.
    // Ошибка возникает на этапе парсинга,
    // поэтому команда вообще не выполняется.
    [Theory]
    [InlineData("connect")]
    [InlineData("connect -m local")]
    public void Execute_WithoutAddress_ThrowsMissingArgumentException(
        string input)
    {
        // Act & Assert
        Assert.Throws<MissingArgumentException>(
            () => Execute(input));

        Assert.False(_session.IsConnected);
    }

    // Проверяем отсутствие значения после флага -m.
    [Fact]
    public void Execute_WithoutModeValue_ThrowsMissingArgumentException()
    {
        // Arrange
        var address = CreateDirectory("Documents");

        var input = $"connect \"{address}\" -m";

        // Act & Assert
        Assert.Throws<MissingArgumentException>(
            () => Execute(input));

        Assert.False(_session.IsConnected);
    }

    // Проверяем повторное успешное подключение.
    // Новая файловая система должна заменить предыдущую.
    [Fact]
    public void Execute_WithExistingConnection_ReplacesConnection()
    {
        // Arrange
        var firstAddress = CreateDirectory("Documents");
        var secondAddress = CreateDirectory("Reports");

        Execute($"connect \"{firstAddress}\"");

        var previous = _session.GetRequiredConnection();

        // Act
        Execute($"connect \"{secondAddress}\"");

        // Assert
        Assert.True(_session.IsConnected);

        var current = _session.GetRequiredConnection();

        Assert.NotSame(previous, current);
        Assert.NotSame(previous.FileSystem, current.FileSystem);

        Assert.Equal(secondAddress, current.Address);

        var fileSystem = Assert.IsType<LocalFileSystem>(
            current.FileSystem);

        Assert.Equal(
            Path.GetFullPath(secondAddress),
            fileSystem.Root);
    }

    // Проверяем повторное подключение к тому же каталогу.
    // Фабрика должна создать новый экземпляр файловой системы.
    [Fact]
    public void Execute_WithSameAddress_ReplacesFileSystem()
    {
        // Arrange
        var address = CreateDirectory("Documents");

        var input = $"connect \"{address}\"";

        Execute(input);

        var previous = _session.GetRequiredConnection();

        // Act
        Execute(input);

        // Assert
        var current = _session.GetRequiredConnection();

        Assert.True(_session.IsConnected);

        Assert.NotSame(previous, current);
        Assert.NotSame(previous.FileSystem, current.FileSystem);

        Assert.Equal(address, current.Address);
    }

    // Проверяем сохранение предыдущего подключения,
    // если пользователь попытался подключиться
    // к несуществующему каталогу.
    [Fact]
    public void Execute_WithNonexistentDirectory_PreservesExistingConnection()
    {
        // Arrange
        var address = CreateDirectory("Documents");

        Execute($"connect \"{address}\"");

        var previous = _session.GetRequiredConnection();

        var unknownAddress = ToConnectionAddress(
            Path.Combine(_root, "UnknownDirectory"));

        // Act
        Assert.Throws<InvalidConnectionAddressException>(
            () => Execute($"connect \"{unknownAddress}\""));

        // Assert
        Assert.True(_session.IsConnected);

        Assert.Same(
            previous,
            _session.GetRequiredConnection());
    }

    // Проверяем сохранение предыдущего подключения
    // при использовании неподдерживаемого режима.
    [Fact]
    public void Execute_WithUnsupportedMode_PreservesExistingConnection()
    {
        // Arrange
        var address = CreateDirectory("Documents");

        Execute($"connect \"{address}\"");

        var previous = _session.GetRequiredConnection();

        // Act
        Assert.Throws<UnsupportedFileSystemException>(
            () => Execute($"connect \"{address}\" -m ftp"));

        // Assert
        Assert.True(_session.IsConnected);

        Assert.Same(
            previous,
            _session.GetRequiredConnection());
    }

    // Проверяем сохранение предыдущего подключения
    // при синтаксической ошибке новой команды.
    [Theory]
    [InlineData("connect")]
    [InlineData("connect -m local")]
    public void Execute_WithInvalidSyntax_PreservesExistingConnection(
        string input)
    {
        // Arrange
        var address = CreateDirectory("Documents");

        Execute($"connect \"{address}\"");

        var previous = _session.GetRequiredConnection();

        // Act
        Assert.Throws<MissingArgumentException>(
            () => Execute(input));

        // Assert
        Assert.True(_session.IsConnected);

        Assert.Same(
            previous,
            _session.GetRequiredConnection());
    }

    // Проверяем, что после неудачного подключения
    // можно выполнить корректную команду connect.
    [Fact]
    public void Execute_WithPreviousConnectionFailure_EstablishesConnection()
    {
        // Arrange
        var unknownAddress = ToConnectionAddress(
            Path.Combine(_root, "UnknownDirectory"));

        Assert.Throws<InvalidConnectionAddressException>(
            () => Execute($"connect \"{unknownAddress}\""));

        var address = CreateDirectory("Documents");

        // Act
        Execute($"connect \"{address}\"");

        // Assert
        Assert.True(_session.IsConnected);

        Assert.Equal(
            address,
            _session.GetRequiredConnection().Address);
    }

    // Проверяем, что завершение работы сессии
    // не удаляет каталог и его содержимое.
    [Fact]
    public void Dispose_WithActiveConnection_PreservesPhysicalFiles()
    {
        // Arrange
        var address = CreateDirectory("Documents");

        var file = Path.Combine(address, "test.txt");

        File.WriteAllText(file, "Test content");

        Execute($"connect \"{address}\"");

        // Act
        _session.Dispose();

        // Assert
        Assert.False(_session.IsConnected);

        Assert.True(Directory.Exists(address));
        Assert.True(File.Exists(file));

        Assert.Equal(
            "Test content",
            File.ReadAllText(file));
    }

    // =========================================================
    // Вспомогательные методы
    // =========================================================

    // Выполняем команду так же, как это делает приложение:
    // сначала разбираем строку, затем вызываем Execute.
    private void Execute(string input)
    {
        var command = _parser.Parse(input);

        command.Execute(_session);
    }

    // Создаём реальный подкаталог внутри
    // временного тестового каталога.
    private string CreateDirectory(string name)
    {
        var directory = Directory.CreateDirectory(
            Path.Combine(_root, name));

        return ToConnectionAddress(directory.FullName);
    }

    // Преобразуем системный путь в формат FilePilot.
    private static string ToConnectionAddress(string path)
    {
        return path.Replace('\\', '/');
    }

    // После каждого теста сначала освобождаем сессию,
    // затем удаляем временный каталог и его содержимое.
    public void Dispose()
    {
        try
        {
            _session.Dispose();
        }
        finally
        {
            if (Directory.Exists(_root))
            {
                Directory.Delete(_root, recursive: true);
            }
        }
    }
}