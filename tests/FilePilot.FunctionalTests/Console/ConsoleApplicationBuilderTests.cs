using FilePilot.CommandLine.Registration;
using FilePilot.ConsoleApp;
using FilePilot.Core.Abstractions;
using FilePilot.Core.Connections;
using Moq;

namespace FilePilot.FunctionalTests.Console;

public sealed class ConsoleApplicationBuilderTests
{
    // Проверяем создание нового билдера.
    [Fact]
    public void Default_WithoutArguments_ReturnsBuilder()
    {
        // Act
        var builder = ConsoleApplicationBuilder.Default();

        // Assert
        Assert.IsType<ConsoleApplicationBuilder>(builder);
    }

    // Проверяем, что каждый вызов Default
    // создаёт новый экземпляр билдера.
    [Fact]
    public void Default_WithRepeatedCalls_ReturnsNewInstances()
    {
        // Act
        var first = ConsoleApplicationBuilder.Default();
        var second = ConsoleApplicationBuilder.Default();

        // Assert
        Assert.NotSame(first, second);
    }

    // Проверяем поддержку Fluent Interface
    // при конфигурировании реестра файловых систем.
    [Fact]
    public void ConfigureFileSystems_WithValidAction_ReturnsSameBuilder()
    {
        // Arrange
        var builder = ConsoleApplicationBuilder.Default();

        // Act
        var result = builder.ConfigureFileSystems(_ => { });

        // Assert
        Assert.Same(builder, result);
    }

    // Проверяем поддержку Fluent Interface
    // при конфигурировании реестра команд.
    [Fact]
    public void ConfigureCommands_WithValidAction_ReturnsSameBuilder()
    {
        // Arrange
        var builder = ConsoleApplicationBuilder.Default();

        // Act
        var result = builder.ConfigureCommands((_, _) => { });

        // Assert
        Assert.Same(builder, result);
    }

    // Проверяем поддержку Fluent Interface
    // при конфигурировании консольного интерфейса.
    [Fact]
    public void ConfigureConsole_WithValidAction_ReturnsSameBuilder()
    {
        // Arrange
        var builder = ConsoleApplicationBuilder.Default();

        // Act
        var result = builder.ConfigureConsole(_ => { });

        // Assert
        Assert.Same(builder, result);
    }

    // Проверяем передачу null вместо делегата
    // конфигурирования файловых систем.
    [Fact]
    public void ConfigureFileSystems_WithNullAction_ThrowsArgumentNullException()
    {
        // Arrange
        var builder = ConsoleApplicationBuilder.Default();

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => builder.ConfigureFileSystems(null!));
    }

    // Проверяем передачу null вместо делегата
    // конфигурирования команд.
    [Fact]
    public void ConfigureCommands_WithNullAction_ThrowsArgumentNullException()
    {
        // Arrange
        var builder = ConsoleApplicationBuilder.Default();

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => builder.ConfigureCommands(null!));
    }

    // Проверяем передачу null вместо делегата
    // конфигурирования консольного интерфейса.
    [Fact]
    public void ConfigureConsole_WithNullAction_ThrowsArgumentNullException()
    {
        // Arrange
        var builder = ConsoleApplicationBuilder.Default();

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => builder.ConfigureConsole(null!));
    }

    // Проверяем, что приложение можно создать
    // без дополнительного конфигурирования.
    [Fact]
    public void Build_WithoutConfiguration_ReturnsApplication()
    {
        // Arrange
        var builder = ConsoleApplicationBuilder.Default();

        // Act
        var application = builder.Build();

        // Assert
        Assert.IsType<ConsoleApplication>(application);
    }

    // Проверяем отложенное выполнение конфигурации.
    //
    // Методы Configure только сохраняют делегаты.
    // Сами делегаты выполняются позднее в Build.
    [Fact]
    public void ConfigureFileSystems_WithOtherConfigurations_DoesNotInvokeActions()
    {
        // Arrange
        var calls = new List<string>();

        var builder = ConsoleApplicationBuilder.Default();

        // Act
        builder
            .ConfigureFileSystems(_ => calls.Add("FileSystems"))
            .ConfigureCommands((_, _) => calls.Add("Commands"))
            .ConfigureConsole(_ => calls.Add("Console"));

        // Assert
        Assert.Empty(calls);
    }

    // Проверяем порядок конфигурирования.
    //
    // Независимо от порядка вызовов Configure,
    // сначала должны настраиваться файловые системы,
    // затем команды и только потом консоль.
    [Fact]
    public void Build_WithUnorderedConfiguration_InvokesActionsInRequiredOrder()
    {
        // Arrange
        var calls = new List<string>();

        var builder = ConsoleApplicationBuilder
            .Default()
            .ConfigureConsole(_ => calls.Add("Console"))
            .ConfigureCommands((_, _) => calls.Add("Commands"))
            .ConfigureFileSystems(_ => calls.Add("FileSystems"));

        // Act
        var application = builder.Build();

        // Assert
        Assert.Equal(
            new[] { "FileSystems", "Commands", "Console" },
            calls);
    }

    // Проверяем сохранение порядка регистрации
    // нескольких конфигураций файловых систем.
    [Fact]
    public void Build_WithMultipleFileSystemActions_InvokesActionsInRegistrationOrder()
    {
        // Arrange
        var calls = new List<string>();

        var builder = ConsoleApplicationBuilder
            .Default()
            .ConfigureFileSystems(_ => calls.Add("First"))
            .ConfigureFileSystems(_ => calls.Add("Second"))
            .ConfigureFileSystems(_ => calls.Add("Third"));

        // Act
        var application = builder.Build();

        // Assert
        Assert.Equal(
            new[] { "First", "Second", "Third" },
            calls);
    }

    // Проверяем сохранение порядка регистрации
    // нескольких конфигураций команд.
    [Fact]
    public void Build_WithMultipleCommandActions_InvokesActionsInRegistrationOrder()
    {
        // Arrange
        var calls = new List<string>();

        var builder = ConsoleApplicationBuilder
            .Default()
            .ConfigureCommands((_, _) => calls.Add("First"))
            .ConfigureCommands((_, _) => calls.Add("Second"))
            .ConfigureCommands((_, _) => calls.Add("Third"));

        // Act
        var application = builder.Build();

        // Assert
        Assert.Equal(
            new[] { "First", "Second", "Third" },
            calls);
    }

    // Проверяем сохранение порядка регистрации
    // нескольких конфигураций консоли.
    [Fact]
    public void Build_WithMultipleConsoleActions_InvokesActionsInRegistrationOrder()
    {
        // Arrange
        var calls = new List<string>();

        var builder = ConsoleApplicationBuilder
            .Default()
            .ConfigureConsole(_ => calls.Add("First"))
            .ConfigureConsole(_ => calls.Add("Second"))
            .ConfigureConsole(_ => calls.Add("Third"));

        // Act
        var application = builder.Build();

        // Assert
        Assert.Equal(
            new[] { "First", "Second", "Third" },
            calls);
    }

    // Проверяем, что все конфигурации файловых систем
    // получают один и тот же экземпляр реестра
    // в рамках одного вызова Build.
    [Fact]
    public void Build_WithMultipleFileSystemActions_PassesSameRegistry()
    {
        // Arrange
        var registries = new List<FileSystemFactoryRegistry>();

        var builder = ConsoleApplicationBuilder
            .Default()
            .ConfigureFileSystems(registry => registries.Add(registry))
            .ConfigureFileSystems(registry => registries.Add(registry));

        // Act
        var application = builder.Build();

        // Assert
        Assert.Equal(2, registries.Count);

        Assert.Same(registries[0], registries[1]);
    }

    // Проверяем, что все конфигурации команд
    // получают один и тот же экземпляр реестра команд.
    [Fact]
    public void Build_WithMultipleCommandActions_PassesSameRegistry()
    {
        // Arrange
        var registries = new List<CommandRegistry>();

        var builder = ConsoleApplicationBuilder
            .Default()
            .ConfigureCommands((commands, _) => registries.Add(commands))
            .ConfigureCommands((commands, _) => registries.Add(commands));

        // Act
        var application = builder.Build();

        // Assert
        Assert.Equal(2, registries.Count);

        Assert.Same(registries[0], registries[1]);
    }

    // Проверяем, что все конфигурации консоли
    // получают один экземпляр ConsoleConfigurationBuilder.
    [Fact]
    public void Build_WithMultipleConsoleActions_PassesSameConfigurationBuilder()
    {
        // Arrange
        var configurations =
            new List<ConsoleConfigurationBuilder>();

        var builder = ConsoleApplicationBuilder
            .Default()
            .ConfigureConsole(console => configurations.Add(console))
            .ConfigureConsole(console => configurations.Add(console));

        // Act
        var application = builder.Build();

        // Assert
        Assert.Equal(2, configurations.Count);

        Assert.Same(configurations[0], configurations[1]);
    }

    // Проверяем, что конфигурация команд получает
    // ранее настроенный реестр файловых систем.
    //
    // Это необходимо, поскольку команды зависят
    // от зарегистрированных фабрик.
    [Fact]
    public void Build_WithCommandConfiguration_PassesConfiguredFileSystemRegistry()
    {
        // Arrange
        var factory = new Mock<IFileSystemFactory>();

        FileSystemFactoryRegistry? configuredRegistry = null;
        FileSystemFactoryRegistry? receivedRegistry = null;
        IFileSystemFactory? receivedFactory = null;

        var builder = ConsoleApplicationBuilder
            .Default()
            .ConfigureFileSystems(fileSystems =>
            {
                configuredRegistry = fileSystems;

                fileSystems.Register("local", factory.Object);
            })
            .ConfigureCommands((_, fileSystems) =>
            {
                receivedRegistry = fileSystems;

                receivedFactory = fileSystems.Get("local");
            });

        // Act
        var application = builder.Build();

        // Assert
        Assert.NotNull(configuredRegistry);

        Assert.Same(configuredRegistry, receivedRegistry);

        Assert.Same(factory.Object, receivedFactory);
    }

    // Проверяем, что каждый вызов Build
    // создаёт новый экземпляр приложения.
    [Fact]
    public void Build_WithRepeatedCalls_ReturnsNewApplications()
    {
        // Arrange
        var builder = ConsoleApplicationBuilder.Default();

        // Act
        var first = builder.Build();
        var second = builder.Build();

        // Assert
        Assert.NotSame(first, second);
    }

    // Проверяем, что при каждом вызове Build
    // создаётся новый реестр файловых систем.
    [Fact]
    public void Build_WithRepeatedCalls_CreatesIndependentFileSystemRegistries()
    {
        // Arrange
        var registries = new List<FileSystemFactoryRegistry>();

        var builder = ConsoleApplicationBuilder
            .Default()
            .ConfigureFileSystems(registry => registries.Add(registry));

        // Act
        builder.Build();
        builder.Build();

        // Assert
        Assert.Equal(2, registries.Count);

        Assert.NotSame(registries[0], registries[1]);
    }

    // Проверяем, что при каждом вызове Build
    // создаётся новый реестр команд.
    [Fact]
    public void Build_WithRepeatedCalls_CreatesIndependentCommandRegistries()
    {
        // Arrange
        var registries = new List<CommandRegistry>();

        var builder = ConsoleApplicationBuilder
            .Default()
            .ConfigureCommands((commands, _) => registries.Add(commands));

        // Act
        builder.Build();
        builder.Build();

        // Assert
        Assert.Equal(2, registries.Count);

        Assert.NotSame(registries[0], registries[1]);
    }

    // Проверяем, что при каждом вызове Build
    // создаётся новый билдер конфигурации консоли.
    [Fact]
    public void Build_WithRepeatedCalls_CreatesIndependentConsoleConfigurations()
    {
        // Arrange
        var configurations =
            new List<ConsoleConfigurationBuilder>();

        var builder = ConsoleApplicationBuilder
            .Default()
            .ConfigureConsole(console => configurations.Add(console));

        // Act
        builder.Build();
        builder.Build();

        // Assert
        Assert.Equal(2, configurations.Count);

        Assert.NotSame(configurations[0], configurations[1]);
    }

    // Проверяем, что конфигурационные делегаты
    // выполняются заново при каждом вызове Build.
    [Fact]
    public void Build_WithRepeatedCalls_InvokesActionsEveryTime()
    {
        // Arrange
        var fileSystemCalls = 0;
        var commandCalls = 0;
        var consoleCalls = 0;

        var builder = ConsoleApplicationBuilder
            .Default()
            .ConfigureFileSystems(_ => fileSystemCalls++)
            .ConfigureCommands((_, _) => commandCalls++)
            .ConfigureConsole(_ => consoleCalls++);

        // Act
        builder.Build();
        builder.Build();
        builder.Build();

        // Assert
        Assert.Equal(3, fileSystemCalls);
        Assert.Equal(3, commandCalls);
        Assert.Equal(3, consoleCalls);
    }

    // Проверяем передачу исключения,
    // возникшего при конфигурировании файловых систем.
    [Fact]
    public void Build_WithFailingFileSystemAction_ThrowsInvalidOperationException()
    {
        // Arrange
        var expected = new InvalidOperationException(
            "Ошибка конфигурации файловых систем.");

        var builder = ConsoleApplicationBuilder
            .Default()
            .ConfigureFileSystems(_ => throw expected);

        // Act
        var exception = Assert.Throws<InvalidOperationException>(() => builder.Build());

        // Assert
        Assert.Same(expected, exception);
    }

    // Проверяем, что при ошибке конфигурирования
    // файловых систем последующие этапы не выполняются.
    [Fact]
    public void Build_WithFailingFileSystemAction_SkipsRemainingConfiguration()
    {
        // Arrange
        var calls = new List<string>();

        var builder = ConsoleApplicationBuilder
            .Default()
            .ConfigureFileSystems(_ =>
            {
                calls.Add("FileSystems");

                throw new InvalidOperationException();
            })
            .ConfigureFileSystems(_ => calls.Add("SecondFileSystems"))
            .ConfigureCommands((_, _) => calls.Add("Commands"))
            .ConfigureConsole(_ => calls.Add("Console"));

        // Act
        Assert.Throws<InvalidOperationException>(() => builder.Build());

        // Assert
        Assert.Equal(
            new[] { "FileSystems" },
            calls);
    }

    // Проверяем, что при ошибке конфигурирования команд
    // оставшиеся конфигурации команд и консоли не выполняются.
    [Fact]
    public void Build_WithFailingCommandAction_SkipsRemainingConfiguration()
    {
        // Arrange
        var calls = new List<string>();

        var builder = ConsoleApplicationBuilder
            .Default()
            .ConfigureFileSystems(_ => calls.Add("FileSystems"))
            .ConfigureCommands((_, _) =>
            {
                calls.Add("Commands");

                throw new InvalidOperationException();
            })
            .ConfigureCommands((_, _) => calls.Add("SecondCommands"))
            .ConfigureConsole(_ => calls.Add("Console"));

        // Act
        Assert.Throws<InvalidOperationException>(() => builder.Build());

        // Assert
        Assert.Equal(
            new[] { "FileSystems", "Commands" },
            calls);
    }

    // Проверяем передачу исключения,
    // возникшего при настройке консоли.
    [Fact]
    public void Build_WithFailingConsoleAction_ThrowsInvalidOperationException()
    {
        // Arrange
        var expected = new InvalidOperationException(
            "Ошибка конфигурации консоли.");

        var builder = ConsoleApplicationBuilder
            .Default()
            .ConfigureConsole(_ => throw expected);

        // Act
        var exception = Assert.Throws<InvalidOperationException>(() => builder.Build());

        // Assert
        Assert.Same(expected, exception);
    }

    // Проверяем, что созданное приложение использует
    // переданные потоки ввода и вывода.
    [Fact]
    public void Build_WithConfiguredStreams_ReturnsApplicationUsingStreams()
    {
        // Arrange
        using var input = new StringReader(string.Empty);
        using var output = new StringWriter();
        using var error = new StringWriter();

        var builder = ConsoleApplicationBuilder
            .Default()
            .ConfigureConsole(console => console
                .UseStreams(input, output, error)
                .ShowInteractiveUi()
                .UseOutputColors(false)
                .UseErrorColors(false));

        // Act
        var application = builder.Build();

        application.Run();

        // Assert
        Assert.Contains("FILE PILOT", output.ToString());

        Assert.Contains("disconnected> ", output.ToString());

        Assert.Empty(error.ToString());
    }

    // Проверяем совместную работу всех настроек билдера:
    // регистрации фабрики, регистрации команды
    // и конфигурирования консоли.
    //
    // Используем тестовую фабрику, чтобы не обращаться
    // к реальным файлам и каталогам.
    [Fact]
    public void Build_WithFullConfiguration_ReturnsWorkingApplication()
    {
        // Arrange
        var factory = new Mock<IFileSystemFactory>();

        factory.Setup(x => x.Create(It.IsAny<string>()))
            .Returns(() => Mock.Of<IFileSystemResource>());

        using var input = new StringReader(
            "connect C:/Documents -m local");

        using var output = new StringWriter();
        using var error = new StringWriter();

        var builder = ConsoleApplicationBuilder
            .Default()
            .ConfigureFileSystems(fileSystems => fileSystems
                .Register("local", factory.Object))
            .ConfigureCommands((commands, fileSystems) => commands
                .RegisterStandard(fileSystems))
            .ConfigureConsole(console => console
                .UseStreams(input, output, error)
                .ShowInteractiveUi()
                .UseOutputColors(false)
                .UseErrorColors(false));

        // Act
        var application = builder.Build();

        application.Run();

        // Assert
        factory.Verify(x => x.Create("C:/Documents"), Times.Once());
        factory.Verify(x => x.Create(It.IsAny<string>()), Times.Once());

        Assert.EndsWith("/> ", output.ToString());

        Assert.Empty(error.ToString());
    }
}
