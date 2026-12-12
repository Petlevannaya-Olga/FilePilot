using FilePilot.CommandLine.Exceptions;
using FilePilot.CommandLine.Parsing;
using FilePilot.CommandLine.Registration;
using FilePilot.Core.Commands.Connection;
using FilePilot.Core.Connections;

namespace FilePilot.UnitTests.CommandLine;

public sealed class CommandParserTests
{
    private readonly CommandParser _parser;

    // Перед каждым тестом xUnit создаёт новый экземпляр
    // тестового класса и вызывает его конструктор.
    public CommandParserTests()
    {
        // Создаём реестр фабрик файловых систем.
        // Регистрировать реальные фабрики пока не требуется,
        // поскольку мы проверяем разбор, а не выполнение команды.
        var fileSystems = new FileSystemFactoryRegistry();

        // Создаём реестр и регистрируем стандартные команды.
        var registry = new CommandRegistry()
            .RegisterStandard(fileSystems);

        // Создаём парсер на основании реестра команд.
        _parser = CommandParser.From(registry);
    }

    // Проверяем правильность передачи адреса и режима
    // в созданный экземпляр команды.
    [Fact]
    public void Parse_WithExplicitMode_ReturnsCorrectArguments()
    {
        // Arrange
        const string input = "connect C:/Users -m local";

        // Act
        var command = _parser.Parse(input);

        // Assert
        var connect = Assert.IsType<ConnectFileSystemCommand>(command);

        Assert.Equal("C:/Users", connect.Address);
        Assert.Equal("local", connect.Mode);
    }

    // Проверяем использование значения по умолчанию,
    // если пользователь не указал необязательный флаг -m.
    [Fact]
    public void Parse_WithoutMode_UsesDefaultMode()
    {
        // Arrange
        const string input = "connect C:/Users";

        // Act
        var command = _parser.Parse(input);

        // Assert
        var connect = Assert.IsType<ConnectFileSystemCommand>(command);

        Assert.Equal("C:/Users", connect.Address);
        Assert.Equal("local", connect.Mode);
    }

    // Проверяем обработку пути с пробелами,
    // заключённого в кавычки.
    [Fact]
    public void Parse_WithQuotedAddress_ReturnsCorrectAddress()
    {
        // Arrange
        const string input = "connect \"C:/My Documents\" -m local";

        // Act
        var command = _parser.Parse(input);

        // Assert
        var connect = Assert.IsType<ConnectFileSystemCommand>(command);

        Assert.Equal("C:/My Documents", connect.Address);
        Assert.Equal("local", connect.Mode);
    }

    // Проверяем, что флаг может находиться
    // как до позиционного аргумента, так и после него.
    [Theory]
    [InlineData("connect C:/Users -m local")]
    [InlineData("connect -m local C:/Users")]
    public void Parse_WithDifferentArgumentOrder_ReturnsCorrectArguments(string input)
    {
        // Act
        var command = _parser.Parse(input);

        // Assert
        var connect = Assert.IsType<ConnectFileSystemCommand>(command);

        Assert.Equal("C:/Users", connect.Address);
        Assert.Equal("local", connect.Mode);
    }

    // Проверяем обработку лишних пробелов и табуляции.
    [Theory]
    [InlineData("  connect   C:/Users   -m   local  ")]
    [InlineData("connect\tC:/Users\t-m\tlocal")]
    public void Parse_WithExtraWhitespace_ReturnsCorrectArguments(string input)
    {
        // Act
        var command = _parser.Parse(input);

        // Assert
        var connect = Assert.IsType<ConnectFileSystemCommand>(command);

        Assert.Equal("C:/Users", connect.Address);
        Assert.Equal("local", connect.Mode);
    }

    // Проверяем, что парсер передаёт указанный режим
    // в команду без проверки его поддержки.
    // Проверка режима выполняется позже, при Execute().
    [Fact]
    public void Parse_WithUnsupportedMode_PreservesMode()
    {
        // Arrange
        const string input = "connect C:/Users -m ftp";

        // Act
        var command = _parser.Parse(input);

        // Assert
        var connect = Assert.IsType<ConnectFileSystemCommand>(command);

        Assert.Equal("ftp", connect.Mode);
    }

    // Проверяем, что парсер не проверяет существование
    // физического каталога.
    // За это отвечает фабрика файловой системы.
    [Fact]
    public void Parse_WithRelativeAddress_ReturnsUnvalidatedAddress()
    {
        // Arrange
        const string input = "connect relative/path";

        // Act
        var command = _parser.Parse(input);

        // Assert
        var connect = Assert.IsType<ConnectFileSystemCommand>(command);

        Assert.Equal("relative/path", connect.Address);
    }

    // Проверяем, что значение, заключённое в кавычки,
    // не воспринимается как название флага.
    [Fact]
    public void Parse_WithQuotedFlagLikeAddress_TreatsItAsAddress()
    {
        // Arrange
        const string input = "connect \"-folder\"";

        // Act
        var command = _parser.Parse(input);

        // Assert
        var connect = Assert.IsType<ConnectFileSystemCommand>(command);

        Assert.Equal("-folder", connect.Address);
        Assert.Equal("local", connect.Mode);
    }

    // Проверяем обработку неизвестной команды.
    // Имена команд чувствительны к регистру.
    [Theory]
    [InlineData("unknown")]
    [InlineData("CONNECT C:/Users")]
    [InlineData("Connect C:/Users")]
    public void Parse_WithUnknownCommand_ThrowsUnknownCommandException(string input)
    {
        // Act & Assert
        Assert.Throws<UnknownCommandException>(() => _parser.Parse(input));
    }

    // Проверяем обработку пустого пользовательского ввода.
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t")]
    public void Parse_WithEmptyInput_ThrowsUnknownCommandException(string input)
    {
        // Act & Assert
        Assert.Throws<UnknownCommandException>(() => _parser.Parse(input));
    }

    // Проверяем, что имя команды нельзя заключать в кавычки.
    [Fact]
    public void Parse_WithQuotedCommandName_ThrowsUnknownCommandException()
    {
        // Arrange
        const string input = "\"connect\" C:/Users";

        // Act & Assert
        Assert.Throws<UnknownCommandException>(() => _parser.Parse(input));
    }

    // Проверяем отсутствие обязательного
    // позиционного аргумента Address.
    [Theory]
    [InlineData("connect")]
    [InlineData("connect -m local")]
    public void Parse_WithMissingAddress_ThrowsMissingArgumentException(string input)
    {
        // Act & Assert
        Assert.Throws<MissingArgumentException>(() => _parser.Parse(input));
    }

    // Проверяем отсутствие значения после флага -m.
    [Theory]
    [InlineData("connect C:/Users -m")]
    [InlineData("connect C:/Users -m -x")]
    public void Parse_WithMissingFlagValue_ThrowsMissingArgumentException(string input)
    {
        // Act & Assert
        Assert.Throws<MissingArgumentException>(() => _parser.Parse(input));
    }

    // Проверяем обработку незарегистрированных флагов.
    [Theory]
    [InlineData("connect C:/Users -x local")]
    [InlineData("connect C:/Users --mode local")]
    [InlineData("connect C:/Users -M local")]
    public void Parse_WithUnknownFlag_ThrowsUnknownFlagException(string input)
    {
        // Act & Assert
        Assert.Throws<UnknownFlagException>(() => _parser.Parse(input));
    }

    // Проверяем, что один и тот же флаг
    // нельзя указывать несколько раз.
    [Fact]
    public void Parse_WithDuplicateFlag_ThrowsDuplicateFlagException()
    {
        // Arrange
        var input = "connect C:/Users -m local -m local";

        // Act & Assert
        Assert.Throws<DuplicateFlagException>(() => _parser.Parse(input));
    }

    // Проверяем обработку лишних позиционных аргументов.
    [Theory]
    [InlineData("connect C:/Users extra")]
    [InlineData("connect C:/Users -m local extra")]
    public void Parse_WithUnexpectedArgument_ThrowsUnexpectedArgumentException(string input)
    {
        // Act & Assert
        Assert.Throws<UnexpectedArgumentException>(() => _parser.Parse(input));
    }

    // Проверяем, что исключение токенизатора
    // передаётся вызывающему коду через Pipeline.
    [Fact]
    public void Parse_WithInvalidQuotes_ThrowsTokenizationException()
    {
        // Arrange
        const string input = "connect \"C:/Users";

        // Act & Assert
        Assert.Throws<TokenizationException>(() => _parser.Parse(input));
    }

    // Проверяем передачу null вместо пользовательского ввода.
    [Fact]
    public void Parse_WithNullInput_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => _parser.Parse(null!));
    }

    // Проверяем, что один экземпляр парсера можно использовать
    // многократно для разбора разных команд.
    [Fact]
    public void Parse_WithMultipleCalls_ReturnsIndependentCommands()
    {
        // Arrange
        const string firstInput = "connect C:/Users";
        const string secondInput = "connect D:/Documents -m local";

        // Act
        var first = Assert.IsType<ConnectFileSystemCommand>(
            _parser.Parse(firstInput));

        var second = Assert.IsType<ConnectFileSystemCommand>(
            _parser.Parse(secondInput));

        // Assert
        Assert.NotSame(first, second);

        Assert.Equal("C:/Users", first.Address);
        Assert.Equal("D:/Documents", second.Address);
    }

    // Проверяем, что после ошибочного ввода парсер
    // сохраняет возможность обрабатывать корректные команды.
    [Fact]
    public void Parse_WithPreviousInvalidCommand_ReturnsValidCommand()
    {
        // Arrange
        const string invalidInput = "connect";
        const string validInput = "connect C:/Users";

        // Act & Assert
        Assert.Throws<MissingArgumentException>(
            () => _parser.Parse(invalidInput));

        var command = _parser.Parse(validInput);

        var connect = Assert.IsType<ConnectFileSystemCommand>(command);

        Assert.Equal("C:/Users", connect.Address);
        Assert.Equal("local", connect.Mode);
    }
}
