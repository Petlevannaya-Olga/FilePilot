using FilePilot.CommandLine.Exceptions;
using FilePilot.CommandLine.Parsing;
using FilePilot.CommandLine.Registration;
using FilePilot.Core.Commands;
using FilePilot.Core.Commands.Connection;
using FilePilot.Core.Connections;

namespace FilePilot.UnitTests.CommandLine;

public sealed class CommandRegistrationBuilderTests
{
    // Проверяем, что For создаёт начальный билдер,
    // в котором ещё нет зарегистрированных аргументов.
    [Fact]
    public void For_WithValidName_ReturnsBuilder()
    {
        // Act
        var builder = CommandRegistrationBuilder.For("connect");

        // Assert
        Assert.IsType<CommandRegistrationBuilder>(builder);
    }

    // Проверяем, что после добавления первого аргумента
    // создаётся билдер с одним обобщённым параметром.
    [Fact]
    public void Required_WithStringArgument_ReturnsTypedBuilder()
    {
        // Arrange
        var builder = CommandRegistrationBuilder.For("connect");

        // Act
        var result = builder.Required("Address");

        // Assert
        Assert.IsType<CommandRegistrationBuilder<string>>(result);
    }

    // Проверяем, что после добавления второго аргумента
    // создаётся билдер с двумя обобщёнными параметрами.
    [Fact]
    public void OptionalFlag_WithStringArgument_ReturnsTypedBuilder()
    {
        // Arrange
        var builder = CommandRegistrationBuilder
            .For("connect")
            .Required("Address");

        // Act
        var result = builder.OptionalFlag(
            "-m", "local", name: "Mode");

        // Assert
        Assert.IsType<
            CommandRegistrationBuilder<string, string>>(result);
    }

    // Проверяем, что Build возвращает готовое описание команды.
    [Fact]
    public void Build_WithValidDefinition_ReturnsRegistration()
    {
        // Act
        var registration = CreateRegistration("connect");

        // Assert
        Assert.IsType<CommandRegistration>(registration);
        Assert.Equal("connect", registration.Name);
        Assert.Single(registration.NameParts);
        Assert.Equal("connect", registration.NameParts[0]);
    }

    // Проверяем обработку составного имени команды.
    // Лишние пробелы между частями имени удаляются.
    [Fact]
    public void Build_WithCompoundName_NormalizesName()
    {
        // Act
        var registration = CreateRegistration("  tree   list  ");

        // Assert
        Assert.Equal("tree list", registration.Name);

        Assert.Equal(2, registration.NameParts.Count);
        Assert.Equal("tree", registration.NameParts[0]);
        Assert.Equal("list", registration.NameParts[1]);
    }

    // Проверяем, что Required добавляет
    // обязательный позиционный аргумент.
    [Fact]
    public void Build_WithRequiredArgument_ContainsPositional()
    {
        // Act
        var registration = CreateRegistration("connect");

        // Assert
        var argument = Assert.Single(registration.Positionals);

        Assert.Equal("Address", argument.Name);
    }

    // Проверяем, что OptionalFlag добавляет описание флага
    // с правильным именем и значением по умолчанию.
    [Fact]
    public void Build_WithOptionalFlag_ContainsFlag()
    {
        // Act
        var registration = CreateRegistration("connect");

        // Assert
        Assert.Single(registration.Flags);
        Assert.True(registration.Flags.ContainsKey("-m"));

        var flag = registration.Flags["-m"];

        Assert.Equal("Mode", flag.Name);
        Assert.Equal("-m", flag.FlagName);
        Assert.NotNull(flag.DefaultValue);
    }

    // Если отдельное имя аргумента не указано,
    // в качестве имени используется сам флаг.
    [Fact]
    public void OptionalFlag_WithoutName_UsesFlagAsName()
    {
        // Arrange
        var fileSystems = new FileSystemFactoryRegistry();

        // Act
        var registration = CommandRegistrationBuilder
            .For("connect")
            .Required("Address")
            .OptionalFlag("-m", "local")
            .Build((address, mode) =>
                new ConnectFileSystemCommand(
                    address, mode, fileSystems));

        // Assert
        Assert.Equal("-m", registration.Flags["-m"].Name);
    }

    // Проверяем, что Build создаёт только описание команды.
    // Фабричный делегат на этапе регистрации не выполняется.
    [Fact]
    public void Build_WithValidCreator_DoesNotInvokeCreator()
    {
        // Arrange
        var fileSystems = new FileSystemFactoryRegistry();
        var callCount = 0;

        // Act
        var registration = CommandRegistrationBuilder
            .For("connect")
            .Required("Address")
            .OptionalFlag("-m", "local", name: "Mode")
            .Build((address, mode) =>
            {
                callCount++;

                return new ConnectFileSystemCommand(
                    address, mode, fileSystems);
            });

        // Assert
        Assert.NotNull(registration);
        Assert.Equal(0, callCount);
    }

    // Проверяем, что фабричный делегат вызывается
    // при разборе пользовательского ввода.
    [Fact]
    public void Build_WithCreator_InvokesCreatorDuringParsing()
    {
        // Arrange
        var fileSystems = new FileSystemFactoryRegistry();
        var callCount = 0;

        var registration = CommandRegistrationBuilder
            .For("connect")
            .Required("Address")
            .OptionalFlag("-m", "local", name: "Mode")
            .Build((address, mode) =>
            {
                callCount++;

                return new ConnectFileSystemCommand(
                    address, mode, fileSystems);
            });

        var parser = CreateParser(registration);

        // До разбора команды делегат ещё не вызывался.
        Assert.Equal(0, callCount);

        // Act
        var command = parser.Parse("connect C:/Users");

        // Assert
        Assert.Equal(1, callCount);
        Assert.IsType<ConnectFileSystemCommand>(command);
    }

    // Проверяем, что зарегистрированные аргументы
    // передаются в фабричный делегат в правильном порядке.
    [Fact]
    public void Build_WithCreator_PassesArgumentsInRegistrationOrder()
    {
        // Arrange
        var registration = CreateRegistration("connect");
        var parser = CreateParser(registration);

        // Act
        var command = parser.Parse("connect C:/Users -m ftp");

        // Assert
        var connect = Assert.IsType<ConnectFileSystemCommand>(
            command);

        Assert.Equal("C:/Users", connect.Address);
        Assert.Equal("ftp", connect.Mode);
    }

    // Проверяем передачу значения флага по умолчанию
    // в фабричный делегат.
    [Fact]
    public void Build_WithOptionalFlag_PassesDefaultValueToCreator()
    {
        // Arrange
        var registration = CreateRegistration("connect");
        var parser = CreateParser(registration);

        // Act
        var command = parser.Parse("connect C:/Users");

        // Assert
        var connect = Assert.IsType<ConnectFileSystemCommand>(
            command);

        Assert.Equal("local", connect.Mode);
    }

    // Проверяем, что билдер поддерживает аргументы
    // разных типов, а не только строки.
    [Fact]
    public void Build_WithTypedArguments_ConvertsValues()
    {
        // Arrange
        var registration = CommandRegistrationBuilder
            .For("test")
            .Required("Number", value => int.Parse(value))
            .OptionalFlag(
                "-b", bool.Parse, false, name: "Enabled")
            .Build((number, enabled) =>
                new TestCommand(number, enabled));

        var parser = CreateParser(registration);

        // Act
        var command = parser.Parse("test 42 -b true");

        // Assert
        var result = Assert.IsType<TestCommand>(command);

        Assert.Equal(42, result.Number);
        Assert.True(result.Enabled);
    }

    // Проверяем использование типизированного
    // значения по умолчанию.
    [Fact]
    public void Build_WithTypedOptionalFlag_UsesDefaultValue()
    {
        // Arrange
        var registration = CommandRegistrationBuilder
            .For("test")
            .Required("Number", value => int.Parse(value))
            .OptionalFlag(
                "-b", bool.Parse, false, name: "Enabled")
            .Build((number, enabled) =>
                new TestCommand(number, enabled));

        var parser = CreateParser(registration);

        // Act
        var command = parser.Parse("test 42");

        // Assert
        var result = Assert.IsType<TestCommand>(command);

        Assert.Equal(42, result.Number);
        Assert.False(result.Enabled);
    }

    // Проверяем обработку ошибки преобразования аргумента.
    // Строку abc невозможно преобразовать в int.
    [Fact]
    public void Build_WithInvalidTypedArgument_ThrowsInvalidArgumentException()
    {
        // Arrange
        var registration = CommandRegistrationBuilder
            .For("test")
            .Required("Number", value => int.Parse(value))
            .OptionalFlag(
                "-b", bool.Parse, false, name: "Enabled")
            .Build((number, enabled) =>
                new TestCommand(number, enabled));

        var parser = CreateParser(registration);

        // Act & Assert
        Assert.Throws<InvalidArgumentException>(
            () => parser.Parse("test abc"));
    }

    // Проверяем, что каждый вызов Build с последующим
    // разбором команды может использовать своё описание.
    // Добавление аргумента не изменяет исходный билдер.
    [Fact]
    public void OptionalFlag_WithMultipleCalls_ReturnsIndependentBuilders()
    {
        // Arrange
        var fileSystems = new FileSystemFactoryRegistry();

        var builder = CommandRegistrationBuilder
            .For("connect")
            .Required("Address");

        // Act
        var first = builder
            .OptionalFlag("-m", "local", name: "Mode")
            .Build((address, mode) =>
                new ConnectFileSystemCommand(
                    address, mode, fileSystems));

        var second = builder
            .OptionalFlag("-t", "test", name: "Type")
            .Build((address, mode) =>
                new ConnectFileSystemCommand(
                    address, mode, fileSystems));

        // Assert
        Assert.Single(first.Flags);
        Assert.Single(second.Flags);

        Assert.True(first.Flags.ContainsKey("-m"));
        Assert.False(first.Flags.ContainsKey("-t"));

        Assert.True(second.Flags.ContainsKey("-t"));
        Assert.False(second.Flags.ContainsKey("-m"));
    }

    // Проверяем запрет пустого имени команды.
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t")]
    public void For_WithEmptyName_ThrowsArgumentException(string name)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(
            () => CommandRegistrationBuilder.For(name));
    }

    // Проверяем передачу null вместо имени команды.
    [Fact]
    public void For_WithNullName_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(
            () => CommandRegistrationBuilder.For(null!));
    }

    // Проверяем запрет недопустимых имён команд.
    // Каждая часть имени должна начинаться с латинской
    // буквы и содержать только латинские буквы,
    // цифры или дефис.
    [Theory]
    [InlineData("123connect")]
    [InlineData("-connect")]
    [InlineData("connect!")]
    [InlineData("connect_file")]
    [InlineData("команда")]
    [InlineData("tree 123")]
    public void For_WithInvalidName_ThrowsArgumentException(string name)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(
            () => CommandRegistrationBuilder.For(name));
    }

    // Проверяем запрет пустого имени аргумента.
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Required_WithEmptyName_ThrowsArgumentException(string name)
    {
        // Arrange
        var builder = CommandRegistrationBuilder.For("connect");

        // Act & Assert
        Assert.Throws<ArgumentException>(
            () => builder.Required(name));
    }

    // Проверяем передачу null вместо имени аргумента.
    [Fact]
    public void Required_WithNullName_ThrowsArgumentNullException()
    {
        // Arrange
        var builder = CommandRegistrationBuilder.For("connect");

        // Act & Assert
        Assert.Throws<ArgumentNullException>(
            () => builder.Required(null!));
    }

    // Проверяем передачу null вместо функции преобразования.
    [Fact]
    public void Required_WithNullConverter_ThrowsArgumentNullException()
    {
        // Arrange
        var builder = CommandRegistrationBuilder.For("connect");

        // Act & Assert
        Assert.Throws<ArgumentNullException>(
            () => builder.Required<int>("Number", null!));
    }

    // Проверяем запрет некорректных обозначений флагов.
    // Флаг должен состоять из дефиса и одной латинской буквы.
    [Theory]
    [InlineData("")]
    [InlineData("m")]
    [InlineData("-")]
    [InlineData("--m")]
    [InlineData("-mode")]
    [InlineData("-1")]
    [InlineData("-м")]
    public void OptionalFlag_WithInvalidFlag_ThrowsArgumentException(
        string flag)
    {
        // Arrange
        var builder = CommandRegistrationBuilder
            .For("connect")
            .Required("Address");

        // Act & Assert
        Assert.Throws<ArgumentException>(
            () => builder.OptionalFlag(flag, "local"));
    }

    // Проверяем передачу null вместо обозначения флага.
    [Fact]
    public void OptionalFlag_WithNullFlag_ThrowsArgumentNullException()
    {
        // Arrange
        var builder = CommandRegistrationBuilder
            .For("connect")
            .Required("Address");

        // Act & Assert
        Assert.Throws<ArgumentNullException>(
            () => builder.OptionalFlag(null!, "local"));
    }

    // Проверяем передачу null вместо функции
    // преобразования значения флага.
    [Fact]
    public void OptionalFlag_WithNullConverter_ThrowsArgumentNullException()
    {
        // Arrange
        var builder = CommandRegistrationBuilder
            .For("connect")
            .Required("Address");

        // Act & Assert
        Assert.Throws<ArgumentNullException>(
            () => builder.OptionalFlag<int>(
                "-n", null!, 0));
    }

    // Проверяем запрет регистрации аргументов
    // с одинаковыми именами.
    [Fact]
    public void OptionalFlag_WithDuplicateArgumentName_ThrowsArgumentException()
    {
        // Arrange
        var builder = CommandRegistrationBuilder
            .For("connect")
            .Required("Address");

        // Act & Assert
        Assert.Throws<ArgumentException>(
            () => builder.OptionalFlag(
                "-m", "local", name: "Address"));
    }

    // Проверяем передачу null вместо фабричного делегата.
    [Fact]
    public void Build_WithNullCreator_ThrowsArgumentNullException()
    {
        // Arrange
        var builder = CommandRegistrationBuilder
            .For("connect")
            .Required("Address")
            .OptionalFlag("-m", "local", name: "Mode");

        // Act & Assert
        Assert.Throws<ArgumentNullException>(
            () => builder.Build(null!));
    }

    // Проверяем ситуацию, когда фабричный делегат
    // вместо команды возвращает null.
    [Fact]
    public void Build_WithNullCreatorResult_ThrowsInvalidOperationException()
    {
        // Arrange
        var registration = CommandRegistrationBuilder
            .For("connect")
            .Required("Address")
            .OptionalFlag("-m", "local", name: "Mode")
            .Build((address, mode) => null!);

        var parser = CreateParser(registration);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(
            () => parser.Parse("connect C:/Users"));
    }

    // Вспомогательный метод создания стандартного
    // описания команды connect.
    private static CommandRegistration CreateRegistration(
        string name)
    {
        var fileSystems = new FileSystemFactoryRegistry();

        return CommandRegistrationBuilder
            .For(name)
            .Required("Address")
            .OptionalFlag("-m", "local", name: "Mode")
            .Build((address, mode) =>
                new ConnectFileSystemCommand(
                    address, mode, fileSystems));
    }

    // Вспомогательный метод создания парсера
    // с одной зарегистрированной командой.
    private static CommandParser CreateParser(
        CommandRegistration registration)
    {
        var registry = new CommandRegistry()
            .Register(registration);

        return CommandParser.From(registry);
    }

    // Вспомогательная тестовая команда.
    // Нужна для проверки аргументов разных типов.
    // Реальных файловых операций не выполняет.
    private sealed class TestCommand(
        int number,
        bool enabled) : IFileSystemCommand
    {
        public int Number { get; } = number;

        public bool Enabled { get; } = enabled;

        public void Execute(FileSystemSession session)
        {
        }
    }
}
