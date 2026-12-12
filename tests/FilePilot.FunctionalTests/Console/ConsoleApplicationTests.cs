using FilePilot.CommandLine.Parsing;
using FilePilot.CommandLine.Registration;
using FilePilot.ConsoleApp;

namespace FilePilot.FunctionalTests.Console;

public sealed class ConsoleApplicationTests : IDisposable
{
    private readonly string _root;

    // Перед каждым тестом создаём отдельный временный каталог.
    public ConsoleApplicationTests()
    {
        _root = Directory
            .CreateTempSubdirectory("FilePilot-")
            .FullName;
    }

    // Проверяем отображение приветствия
    // при запуске приложения в интерактивном режиме.
    [Fact]
    public void Run_WithInteractiveMode_DisplaysWelcomeMessage()
    {
        // Act
        var result = RunApplication(
            string.Empty,
            interactive: true);

        // Assert
        Assert.Contains(
            "FILE PILOT | File System Manager",
            result.Output);

        Assert.Contains(
            "Введите команду для начала работы.",
            result.Output);

        Assert.Empty(result.Error);
    }

    // Проверяем отображение приглашения к вводу,
    // когда файловая система ещё не подключена.
    [Fact]
    public void Run_WithoutConnection_DisplaysDisconnectedPrompt()
    {
        // Act
        var result = RunApplication(
            string.Empty,
            interactive: true);

        // Assert
        Assert.EndsWith("disconnected> ", result.Output);
        Assert.Empty(result.Error);
    }

    // Проверяем отсутствие приветствия и приглашения
    // к вводу при отключённом интерактивном режиме.
    [Fact]
    public void Run_WithoutInteractiveMode_DoesNotDisplayInterface()
    {
        // Act
        var result = RunApplication(
            string.Empty,
            interactive: false);

        // Assert
        Assert.Empty(result.Output);
        Assert.Empty(result.Error);
    }

    // Проверяем, что пустые строки и строки,
    // состоящие только из пробельных символов,
    // не передаются парсеру команд.
    [Theory]
    [InlineData("\n")]
    [InlineData("   \n")]
    [InlineData("\t\n")]
    [InlineData("\n   \n\t\n")]
    public void Run_WithWhitespaceInput_IgnoresInput(string input)
    {
        // Act
        var result = RunApplication(input);

        // Assert
        Assert.Empty(result.Output);
        Assert.Empty(result.Error);
    }

    // Проверяем изменение приглашения к вводу
    // после успешного подключения файловой системы.
    [Fact]
    public void Run_WithSuccessfulConnection_DisplaysConnectedPrompt()
    {
        // Arrange
        var address = CreateDirectory("Documents");

        var input = $"connect \"{address}\" -m local";

        // Act
        var result = RunApplication(
            input,
            interactive: true);

        // Assert
        Assert.Contains("disconnected> ", result.Output);
        Assert.EndsWith("/> ", result.Output);

        Assert.Empty(result.Error);
    }

    // Проверяем подключение к каталогу,
    // имя которого содержит пробелы.
    [Fact]
    public void Run_WithQuotedAddress_DisplaysConnectedPrompt()
    {
        // Arrange
        var address = CreateDirectory("My Documents");

        var input = $"connect \"{address}\"";

        // Act
        var result = RunApplication(
            input,
            interactive: true);

        // Assert
        Assert.EndsWith("/> ", result.Output);
        Assert.Empty(result.Error);
    }

    // Проверяем выполнение корректной команды
    // при отключённом интерактивном режиме.
    //
    // В текущей реализации команда connect не выводит
    // отдельное сообщение об успешном подключении.
    [Fact]
    public void Run_WithSuccessfulNonInteractiveConnection_ProducesNoOutput()
    {
        // Arrange
        var address = CreateDirectory("Documents");

        var input = $"connect \"{address}\"";

        // Act
        var result = RunApplication(
            input,
            interactive: false);

        // Assert
        Assert.Empty(result.Output);
        Assert.Empty(result.Error);
    }

    // Проверяем отображение ошибки
    // при вводе неизвестной команды.
    [Fact]
    public void Run_WithUnknownCommand_WritesError()
    {
        // Arrange
        var input = "unknown";

        // Act
        var result = RunApplication(input);

        // Assert
        Assert.Empty(result.Output);

        Assert.Contains("Ошибка:", result.Error);
        Assert.Contains("unknown", result.Error);
    }

    // Проверяем отображение ошибки при отсутствии
    // обязательного позиционного аргумента Address.
    [Fact]
    public void Run_WithoutAddress_WritesError()
    {
        // Arrange
        var input = "connect";

        // Act
        var result = RunApplication(input);

        // Assert
        Assert.Empty(result.Output);

        Assert.Contains("Ошибка:", result.Error);

        Assert.Contains(
            "Не указан обязательный аргумент 'Address'.",
            result.Error);
    }

    // Проверяем отображение ошибки при отсутствии
    // значения необязательного флага -m.
    [Fact]
    public void Run_WithoutModeValue_WritesError()
    {
        // Arrange
        var address = CreateDirectory("Documents");

        var input = $"connect \"{address}\" -m";

        // Act
        var result = RunApplication(input);

        // Assert
        Assert.Contains("Ошибка:", result.Error);

        Assert.Contains(
            "Не указано значение флага '-m'.",
            result.Error);
    }

    // Проверяем отображение ошибки
    // при использовании неизвестного флага.
    [Fact]
    public void Run_WithUnknownFlag_WritesError()
    {
        // Arrange
        var address = CreateDirectory("Documents");

        var input = $"connect \"{address}\" -x local";

        // Act
        var result = RunApplication(input);

        // Assert
        Assert.Contains("Ошибка:", result.Error);

        Assert.Contains(
            "Неизвестный флаг '-x'",
            result.Error);
    }

    // Проверяем отображение ошибки токенизации.
    // В данном случае пользователь не закрыл кавычку.
    [Fact]
    public void Run_WithInvalidQuotes_WritesError()
    {
        // Arrange
        var input = "connect \"C:/Documents";

        // Act
        var result = RunApplication(input);

        // Assert
        Assert.Contains("Ошибка:", result.Error);
        Assert.Contains("Незакрытая кавычка", result.Error);
    }

    // Проверяем отображение ошибки при использовании
    // неподдерживаемого режима файловой системы.
    [Fact]
    public void Run_WithUnsupportedMode_WritesError()
    {
        // Arrange
        var address = CreateDirectory("Documents");

        var input = $"connect \"{address}\" -m ftp";

        // Act
        var result = RunApplication(input);

        // Assert
        Assert.Contains("Ошибка:", result.Error);

        Assert.Contains(
            "Неизвестный режим файловой системы: 'ftp'.",
            result.Error);
    }

    // Проверяем отображение ошибки при попытке
    // подключения к несуществующему каталогу.
    [Fact]
    public void Run_WithNonexistentDirectory_WritesError()
    {
        // Arrange
        var address = GetNonexistentAddress();

        var input = $"connect \"{address}\"";

        // Act
        var result = RunApplication(input);

        // Assert
        Assert.Contains("Ошибка:", result.Error);

        Assert.Contains(
            "не существует или недоступен",
            result.Error);
    }

    // Проверяем, что после неудачного первого подключения
    // приложение остаётся в отключённом состоянии.
    [Fact]
    public void Run_WithFailedConnection_DisplaysDisconnectedPrompt()
    {
        // Arrange
        var address = GetNonexistentAddress();

        var input = $"connect \"{address}\"";

        // Act
        var result = RunApplication(
            input,
            interactive: true);

        // Assert
        Assert.EndsWith("disconnected> ", result.Output);

        Assert.Contains("Ошибка:", result.Error);
    }

    // Проверяем, что ошибка разбора команды
    // не приводит к завершению приложения.
    //
    // После неизвестной команды пользователь вводит
    // корректную команду connect.
    [Fact]
    public void Run_WithParsingFailure_ContinuesProcessingCommands()
    {
        // Arrange
        var address = CreateDirectory("Documents");

        var input = string.Join(
            Environment.NewLine,
            "unknown",
            $"connect \"{address}\"");

        // Act
        var result = RunApplication(
            input,
            interactive: true);

        // Assert
        Assert.Contains("Ошибка:", result.Error);
        Assert.Contains("unknown", result.Error);

        Assert.EndsWith("/> ", result.Output);
    }

    // Проверяем, что ошибка подключения
    // не приводит к завершению приложения.
    //
    // После неудачного подключения пользователь
    // вводит адрес существующего каталога.
    [Fact]
    public void Run_WithConnectionFailure_ContinuesProcessingCommands()
    {
        // Arrange
        var unknownAddress = GetNonexistentAddress();
        var validAddress = CreateDirectory("Documents");

        var input = string.Join(
            Environment.NewLine,
            $"connect \"{unknownAddress}\"",
            $"connect \"{validAddress}\"");

        // Act
        var result = RunApplication(
            input,
            interactive: true);

        // Assert
        Assert.Contains("Ошибка:", result.Error);

        Assert.Contains(
            "не существует или недоступен",
            result.Error);

        Assert.EndsWith("/> ", result.Output);
    }

    // Проверяем, что после успешного подключения
    // синтаксическая ошибка не сбрасывает состояние сессии.
    [Fact]
    public void Run_WithParsingFailureAfterConnection_DisplaysConnectedPrompt()
    {
        // Arrange
        var address = CreateDirectory("Documents");

        var input = string.Join(
            Environment.NewLine,
            $"connect \"{address}\"",
            "unknown");

        // Act
        var result = RunApplication(
            input,
            interactive: true);

        // Assert
        Assert.Contains("Ошибка:", result.Error);

        Assert.EndsWith("/> ", result.Output);
    }

    // Проверяем сохранение предыдущего подключения
    // при неудачной попытке переподключения.
    [Fact]
    public void Run_WithFailedReconnection_DisplaysConnectedPrompt()
    {
        // Arrange
        var validAddress = CreateDirectory("Documents");
        var unknownAddress = GetNonexistentAddress();

        var input = string.Join(
            Environment.NewLine,
            $"connect \"{validAddress}\"",
            $"connect \"{unknownAddress}\"");

        // Act
        var result = RunApplication(
            input,
            interactive: true);

        // Assert
        Assert.Contains("Ошибка:", result.Error);

        Assert.Contains(
            "не существует или недоступен",
            result.Error);

        Assert.EndsWith("/> ", result.Output);
    }

    // Проверяем последовательное выполнение
    // нескольких корректных команд подключения.
    [Fact]
    public void Run_WithMultipleConnections_CompletesWithoutErrors()
    {
        // Arrange
        var firstAddress = CreateDirectory("Documents");
        var secondAddress = CreateDirectory("Reports");

        var input = string.Join(
            Environment.NewLine,
            $"connect \"{firstAddress}\"",
            $"connect \"{secondAddress}\"");

        // Act
        var result = RunApplication(
            input,
            interactive: true);

        // Assert
        Assert.Empty(result.Error);
        Assert.EndsWith("/> ", result.Output);
    }

    // Проверяем, что приложение обрабатывает
    // несколько ошибочных команд подряд.
    //
    // Каждая ошибка должна быть выведена отдельно.
    [Fact]
    public void Run_WithMultipleInvalidCommands_WritesAllErrors()
    {
        // Arrange
        var input = string.Join(
            Environment.NewLine,
            "unknown",
            "connect",
            "another");

        // Act
        var result = RunApplication(input);

        // Assert
        var errors = result.Error.Split(
            Environment.NewLine,
            StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(3, errors.Length);

        Assert.All(
            errors,
            error => Assert.StartsWith("Ошибка:", error));
    }

    // Проверяем разделение обычного вывода
    // и сообщений об ошибках.
    //
    // Приветствие и приглашение должны поступать в output,
    // а сообщения об ошибках — в error.
    [Fact]
    public void Run_WithInvalidInteractiveCommand_SeparatesOutputAndErrors()
    {
        // Arrange
        var input = "unknown";

        // Act
        var result = RunApplication(
            input,
            interactive: true);

        // Assert
        Assert.Contains("FILE PILOT", result.Output);
        Assert.Contains("disconnected> ", result.Output);

        Assert.DoesNotContain("Ошибка:", result.Output);

        Assert.Contains("Ошибка:", result.Error);
        Assert.DoesNotContain("FILE PILOT", result.Error);
    }

    // Проверяем безопасное отображение специальных
    // символов в сообщениях об ошибках.
    //
    // DisplayTextEscaper заменяет управляющие
    // и форматирующие символы текстовыми представлениями.
    [Fact]
    public void Run_WithUnsafeDisplayCharacter_WritesEscapedError()
    {
        // Arrange
        // U+202E — управляющий форматированием Unicode символ.
        var input = "unknown\u202Ecommand";

        // Act
        var result = RunApplication(input);

        // Assert
        Assert.Contains(@"\u202E", result.Error, StringComparison.Ordinal);

        Assert.DoesNotContain(
            "\u202E",
            result.Error,
            StringComparison.Ordinal);
    }

    // Проверяем, что завершение работы приложения
    // не приводит к удалению файлов и каталогов.
    [Fact]
    public void Run_WithActiveConnection_PreservesPhysicalFiles()
    {
        // Arrange
        var address = CreateDirectory("Documents");

        var file = Path.Combine(address, "test.txt");

        File.WriteAllText(file, "Test content");

        var input = $"connect \"{address}\"";

        // Act
        var result = RunApplication(input);

        // Assert
        Assert.Empty(result.Error);

        Assert.True(Directory.Exists(address));
        Assert.True(File.Exists(file));

        Assert.Equal(
            "Test content",
            File.ReadAllText(file));
    }

    // Проверяем перегрузку конструктора, использующую стандартную тему.
    // Запуск через StringReader не обращается к реальному терминалу.
    [Fact]
    public void Constructor_WithoutExplicitTheme_CreatesWorkingApplication()
    {
        // Arrange
        var parser = CommandParser.From(new CommandRegistry());
        using var input = new StringReader(string.Empty);
        using var output = new StringWriter();
        using var error = new StringWriter();
        var options = new ConsoleApplicationOptions
        {
            ShowInteractiveUi = true,
            UseOutputColors = false,
            UseErrorColors = false
        };

        // Act
        var application = new ConsoleApplication(parser, input, output, error, options);
        application.Run();

        // Assert
        Assert.Contains("FILE PILOT", output.ToString(), StringComparison.Ordinal);
        Assert.EndsWith("disconnected> ", output.ToString(), StringComparison.Ordinal);
        Assert.Empty(error.ToString());
    }

    // =========================================================
    // Вспомогательные методы
    // =========================================================

    // Создаём и запускаем настоящее консольное приложение.
    //
    // Вместо Console.In используем StringReader.
    // Вместо Console.Out и Console.Error — StringWriter.
    //
    // Это позволяет передавать команды программно
    // и проверять результат без участия пользователя.
    private static (string Output, string Error) RunApplication(
        string input,
        bool interactive = false)
    {
        using var reader = new StringReader(input);

        using var output = new StringWriter();
        using var error = new StringWriter();

        // Отключаем цвета, чтобы тесты не зависели
        // от настроек реального терминала.
        var options = new ConsoleApplicationOptions
        {
            ShowInteractiveUi = interactive,
            UseOutputColors = false,
            UseErrorColors = false
        };

        // Используем настоящую точку сборки приложения.
        // Она создаёт и настраивает все зависимости.
        var application = CompositionRoot.Create(
            reader,
            output,
            error,
            options);

        application.Run();

        // Возвращаем результаты обоих потоков вывода.
        return (
            output.ToString(),
            error.ToString());
    }

    // Создаём физический каталог и возвращаем
    // его адрес в формате FilePilot.
    private string CreateDirectory(string name)
    {
        var directory = Directory.CreateDirectory(
            Path.Combine(_root, name));

        return directory.FullName.Replace('\\', '/');
    }

    // Формируем адрес несуществующего каталога.
    // Сам каталог при этом не создаём.
    private string GetNonexistentAddress()
    {
        return Path
            .Combine(_root, "UnknownDirectory")
            .Replace('\\', '/');
    }

    // После каждого теста удаляем временный каталог
    // вместе со всеми созданными файлами.
    public void Dispose()
    {
        if (Directory.Exists(_root))
        {
            Directory.Delete(_root, recursive: true);
        }
    }
}
