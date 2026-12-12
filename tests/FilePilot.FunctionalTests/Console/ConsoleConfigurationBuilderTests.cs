using FilePilot.ConsoleApp;
using FilePilot.ConsoleApp.Presentation;

namespace FilePilot.FunctionalTests.Console;

public sealed class ConsoleConfigurationBuilderTests
{
    // Проверяем создание нового экземпляра билдера.
    [Fact]
    public void Default_WithoutArguments_ReturnsBuilder()
    {
        // Act
        var builder = ConsoleConfigurationBuilder.Default();

        // Assert
        Assert.IsType<ConsoleConfigurationBuilder>(builder);
    }

    // Проверяем, что каждый вызов Default
    // создаёт новый независимый экземпляр билдера.
    [Fact]
    public void Default_WithRepeatedCalls_ReturnsNewInstances()
    {
        // Act
        var first = ConsoleConfigurationBuilder.Default();
        var second = ConsoleConfigurationBuilder.Default();

        // Assert
        Assert.NotSame(first, second);
    }

    // Проверяем, что по умолчанию используются
    // стандартные системные потоки ввода и вывода.
    [Fact]
    public void Default_WithoutConfiguration_UsesSystemStreams()
    {
        // Act
        var builder = ConsoleConfigurationBuilder.Default();

        // Assert
        Assert.Same(System.Console.In, builder.Input);
        Assert.Same(System.Console.Out, builder.Output);
        Assert.Same(System.Console.Error, builder.Error);
    }

    // Проверяем настройки приложения по умолчанию.
    // Все логические свойства структуры имеют значение false.
    [Fact]
    public void Default_WithoutConfiguration_UsesDefaultOptions()
    {
        // Act
        var builder = ConsoleConfigurationBuilder.Default();

        // Assert
        Assert.False(builder.Options.ShowInteractiveUi);
        Assert.False(builder.Options.UseOutputColors);
        Assert.False(builder.Options.UseErrorColors);
    }

    // Проверяем использование стандартной темы оформления.
    [Fact]
    public void Default_WithoutConfiguration_UsesDefaultTheme()
    {
        // Act
        var builder = ConsoleConfigurationBuilder.Default();

        // Assert
        Assert.Same(ConsoleTheme.Default, builder.Theme);
    }

    // Проверяем установку пользовательских потоков
    // ввода, обычного вывода и вывода ошибок.
    [Fact]
    public void UseStreams_WithValidStreams_StoresStreams()
    {
        // Arrange
        var builder = ConsoleConfigurationBuilder.Default();

        using var input = new StringReader(string.Empty);
        using var output = new StringWriter();
        using var error = new StringWriter();

        // Act
        builder.UseStreams(input, output, error);

        // Assert
        Assert.Same(input, builder.Input);
        Assert.Same(output, builder.Output);
        Assert.Same(error, builder.Error);
    }

    // Проверяем поддержку Fluent Interface.
    [Fact]
    public void UseStreams_WithValidStreams_ReturnsSameBuilder()
    {
        // Arrange
        var builder = ConsoleConfigurationBuilder.Default();

        using var input = new StringReader(string.Empty);
        using var output = new StringWriter();
        using var error = new StringWriter();

        // Act
        var result = builder.UseStreams(input, output, error);

        // Assert
        Assert.Same(builder, result);
    }

    // Проверяем передачу null вместо потока ввода.
    [Fact]
    public void UseStreams_WithNullInput_ThrowsArgumentNullException()
    {
        // Arrange
        var builder = ConsoleConfigurationBuilder.Default();

        using var output = new StringWriter();
        using var error = new StringWriter();

        // Act & Assert
        Assert.Throws<ArgumentNullException>(
            () => builder.UseStreams(null!, output, error));
    }

    // Проверяем передачу null вместо потока обычного вывода.
    [Fact]
    public void UseStreams_WithNullOutput_ThrowsArgumentNullException()
    {
        // Arrange
        var builder = ConsoleConfigurationBuilder.Default();

        using var input = new StringReader(string.Empty);
        using var error = new StringWriter();

        // Act & Assert
        Assert.Throws<ArgumentNullException>(
            () => builder.UseStreams(input, null!, error));
    }

    // Проверяем передачу null вместо потока ошибок.
    [Fact]
    public void UseStreams_WithNullError_ThrowsArgumentNullException()
    {
        // Arrange
        var builder = ConsoleConfigurationBuilder.Default();

        using var input = new StringReader(string.Empty);
        using var output = new StringWriter();

        // Act & Assert
        Assert.Throws<ArgumentNullException>(
            () => builder.UseStreams(input, output, null!));
    }

    // Проверяем, что при передаче некорректного потока
    // ранее установленная конфигурация не изменяется.
    [Fact]
    public void UseStreams_WithInvalidStream_PreservesPreviousStreams()
    {
        // Arrange
        using var input = new StringReader(string.Empty);
        using var output = new StringWriter();
        using var error = new StringWriter();

        using var newInput = new StringReader("connect");
        using var newOutput = new StringWriter();

        var builder = ConsoleConfigurationBuilder
            .Default()
            .UseStreams(input, output, error);

        // Act
        Assert.Throws<ArgumentNullException>(
            () => builder.UseStreams(
                newInput, newOutput, null!));

        // Assert
        Assert.Same(input, builder.Input);
        Assert.Same(output, builder.Output);
        Assert.Same(error, builder.Error);
    }

    // Проверяем восстановление системных потоков
    // после установки пользовательских потоков.
    [Fact]
    public void UseSystemStreams_WithCustomStreams_RestoresSystemStreams()
    {
        // Arrange
        using var input = new StringReader(string.Empty);
        using var output = new StringWriter();
        using var error = new StringWriter();

        var builder = ConsoleConfigurationBuilder
            .Default()
            .UseStreams(input, output, error);

        // Act
        builder.UseSystemStreams();

        // Assert
        Assert.Same(System.Console.In, builder.Input);
        Assert.Same(System.Console.Out, builder.Output);
        Assert.Same(System.Console.Error, builder.Error);
    }

    // Проверяем поддержку Fluent Interface
    // при восстановлении системных потоков.
    [Fact]
    public void UseSystemStreams_WithoutArguments_ReturnsSameBuilder()
    {
        // Arrange
        var builder = ConsoleConfigurationBuilder.Default();

        // Act
        var result = builder.UseSystemStreams();

        // Assert
        Assert.Same(builder, result);
    }

    // Проверяем включение интерактивного режима
    // при вызове метода без аргументов.
    [Fact]
    public void ShowInteractiveUi_WithoutArguments_EnablesInteractiveMode()
    {
        // Arrange
        var builder = ConsoleConfigurationBuilder.Default();

        // Act
        builder.ShowInteractiveUi();

        // Assert
        Assert.True(builder.Options.ShowInteractiveUi);
    }

    // Проверяем явное включение и отключение
    // интерактивного режима.
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ShowInteractiveUi_WithExplicitValue_UpdatesOption(
        bool enabled)
    {
        // Arrange
        var builder = ConsoleConfigurationBuilder
            .Default()
            .ShowInteractiveUi(!enabled);

        // Act
        builder.ShowInteractiveUi(enabled);

        // Assert
        Assert.Equal(
            enabled,
            builder.Options.ShowInteractiveUi);
    }

    // Проверяем поддержку Fluent Interface
    // при настройке интерактивного режима.
    [Fact]
    public void ShowInteractiveUi_WithExplicitValue_ReturnsSameBuilder()
    {
        // Arrange
        var builder = ConsoleConfigurationBuilder.Default();

        // Act
        var result = builder.ShowInteractiveUi(true);

        // Assert
        Assert.Same(builder, result);
    }

    // Проверяем включение цветного обычного вывода
    // при вызове метода без аргументов.
    [Fact]
    public void UseOutputColors_WithoutArguments_EnablesOutputColors()
    {
        // Arrange
        var builder = ConsoleConfigurationBuilder.Default();

        // Act
        builder.UseOutputColors();

        // Assert
        Assert.True(builder.Options.UseOutputColors);
    }

    // Проверяем явное включение и отключение
    // цветного обычного вывода.
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void UseOutputColors_WithExplicitValue_UpdatesOption(
        bool enabled)
    {
        // Arrange
        var builder = ConsoleConfigurationBuilder
            .Default()
            .UseOutputColors(!enabled);

        // Act
        builder.UseOutputColors(enabled);

        // Assert
        Assert.Equal(
            enabled,
            builder.Options.UseOutputColors);
    }

    // Проверяем поддержку Fluent Interface
    // при настройке цветного обычного вывода.
    [Fact]
    public void UseOutputColors_WithExplicitValue_ReturnsSameBuilder()
    {
        // Arrange
        var builder = ConsoleConfigurationBuilder.Default();

        // Act
        var result = builder.UseOutputColors(true);

        // Assert
        Assert.Same(builder, result);
    }

    // Проверяем включение цветного вывода ошибок
    // при вызове метода без аргументов.
    [Fact]
    public void UseErrorColors_WithoutArguments_EnablesErrorColors()
    {
        // Arrange
        var builder = ConsoleConfigurationBuilder.Default();

        // Act
        builder.UseErrorColors();

        // Assert
        Assert.True(builder.Options.UseErrorColors);
    }

    // Проверяем явное включение и отключение
    // цветного вывода ошибок.
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void UseErrorColors_WithExplicitValue_UpdatesOption(
        bool enabled)
    {
        // Arrange
        var builder = ConsoleConfigurationBuilder
            .Default()
            .UseErrorColors(!enabled);

        // Act
        builder.UseErrorColors(enabled);

        // Assert
        Assert.Equal(
            enabled,
            builder.Options.UseErrorColors);
    }

    // Проверяем поддержку Fluent Interface
    // при настройке цветного вывода ошибок.
    [Fact]
    public void UseErrorColors_WithExplicitValue_ReturnsSameBuilder()
    {
        // Arrange
        var builder = ConsoleConfigurationBuilder.Default();

        // Act
        var result = builder.UseErrorColors(true);

        // Assert
        Assert.Same(builder, result);
    }

    // Проверяем, что изменение интерактивного режима
    // не изменяет остальные настройки.
    [Fact]
    public void ShowInteractiveUi_WithExistingOptions_PreservesOtherOptions()
    {
        // Arrange
        var builder = ConsoleConfigurationBuilder
            .Default()
            .UseOutputColors(true)
            .UseErrorColors(true);

        // Act
        builder.ShowInteractiveUi(true);

        // Assert
        Assert.True(builder.Options.ShowInteractiveUi);
        Assert.True(builder.Options.UseOutputColors);
        Assert.True(builder.Options.UseErrorColors);
    }

    // Проверяем, что изменение цветного обычного вывода
    // не изменяет остальные настройки.
    [Fact]
    public void UseOutputColors_WithExistingOptions_PreservesOtherOptions()
    {
        // Arrange
        var builder = ConsoleConfigurationBuilder
            .Default()
            .ShowInteractiveUi(true)
            .UseErrorColors(true);

        // Act
        builder.UseOutputColors(true);

        // Assert
        Assert.True(builder.Options.ShowInteractiveUi);
        Assert.True(builder.Options.UseOutputColors);
        Assert.True(builder.Options.UseErrorColors);
    }

    // Проверяем, что изменение цветного вывода ошибок
    // не изменяет остальные настройки.
    [Fact]
    public void UseErrorColors_WithExistingOptions_PreservesOtherOptions()
    {
        // Arrange
        var builder = ConsoleConfigurationBuilder
            .Default()
            .ShowInteractiveUi(true)
            .UseOutputColors(true);

        // Act
        builder.UseErrorColors(true);

        // Assert
        Assert.True(builder.Options.ShowInteractiveUi);
        Assert.True(builder.Options.UseOutputColors);
        Assert.True(builder.Options.UseErrorColors);
    }

    // Проверяем установку сразу всех настроек приложения
    // с помощью структуры ConsoleApplicationOptions.
    [Theory]
    [InlineData(true, true, true)]
    [InlineData(true, false, true)]
    [InlineData(false, true, false)]
    [InlineData(false, false, false)]
    public void UseOptions_WithValidOptions_StoresOptions(
        bool interactive,
        bool outputColors,
        bool errorColors)
    {
        // Arrange
        var builder = ConsoleConfigurationBuilder.Default();

        var options = new ConsoleApplicationOptions
        {
            ShowInteractiveUi = interactive,
            UseOutputColors = outputColors,
            UseErrorColors = errorColors
        };

        // Act
        builder.UseOptions(options);

        // Assert
        Assert.Equal(
            interactive,
            builder.Options.ShowInteractiveUi);

        Assert.Equal(
            outputColors,
            builder.Options.UseOutputColors);

        Assert.Equal(
            errorColors,
            builder.Options.UseErrorColors);
    }

    // Проверяем, что UseOptions полностью заменяет
    // ранее установленные настройки.
    [Fact]
    public void UseOptions_WithExistingOptions_ReplacesOptions()
    {
        // Arrange
        var builder = ConsoleConfigurationBuilder
            .Default()
            .ShowInteractiveUi(true)
            .UseOutputColors(true)
            .UseErrorColors(true);

        var options = new ConsoleApplicationOptions
        {
            ShowInteractiveUi = false,
            UseOutputColors = false,
            UseErrorColors = false
        };

        // Act
        builder.UseOptions(options);

        // Assert
        Assert.False(builder.Options.ShowInteractiveUi);
        Assert.False(builder.Options.UseOutputColors);
        Assert.False(builder.Options.UseErrorColors);
    }

    // Проверяем поддержку Fluent Interface
    // при установке готовой структуры настроек.
    [Fact]
    public void UseOptions_WithValidOptions_ReturnsSameBuilder()
    {
        // Arrange
        var builder = ConsoleConfigurationBuilder.Default();

        var options = new ConsoleApplicationOptions();

        // Act
        var result = builder.UseOptions(options);

        // Assert
        Assert.Same(builder, result);
    }

    // Проверяем, что изменение настроек билдера
    // не изменяет исходную структуру options.
    //
    // ConsoleApplicationOptions является типом значения,
    // поэтому при присваивании копируется.
    [Fact]
    public void ShowInteractiveUi_WithPreviouslyAssignedOptions_PreservesOriginalOptions()
    {
        // Arrange
        var options = new ConsoleApplicationOptions
        {
            ShowInteractiveUi = true,
            UseOutputColors = true,
            UseErrorColors = true
        };

        var builder = ConsoleConfigurationBuilder
            .Default()
            .UseOptions(options);

        // Act
        builder.ShowInteractiveUi(false);

        // Assert
        Assert.True(options.ShowInteractiveUi);
        Assert.False(builder.Options.ShowInteractiveUi);

        Assert.True(builder.Options.UseOutputColors);
        Assert.True(builder.Options.UseErrorColors);
    }

    // Проверяем установку пользовательской темы оформления.
    [Fact]
    public void UseTheme_WithValidTheme_StoresTheme()
    {
        // Arrange
        var builder = ConsoleConfigurationBuilder.Default();

        var theme = new ConsoleTheme
        {
            Title = ConsoleColor.Blue,
            Connected = ConsoleColor.White,
            Disconnected = ConsoleColor.Magenta,
            Error = ConsoleColor.DarkRed,
            Information = ConsoleColor.DarkGray
        };

        // Act
        builder.UseTheme(theme);

        // Assert
        Assert.Same(theme, builder.Theme);
    }

    // Проверяем поддержку Fluent Interface
    // при установке темы оформления.
    [Fact]
    public void UseTheme_WithValidTheme_ReturnsSameBuilder()
    {
        // Arrange
        var builder = ConsoleConfigurationBuilder.Default();

        var theme = new ConsoleTheme();

        // Act
        var result = builder.UseTheme(theme);

        // Assert
        Assert.Same(builder, result);
    }

    // Проверяем передачу null вместо темы оформления.
    [Fact]
    public void UseTheme_WithNullTheme_ThrowsArgumentNullException()
    {
        // Arrange
        var builder = ConsoleConfigurationBuilder.Default();

        // Act & Assert
        Assert.Throws<ArgumentNullException>(
            () => builder.UseTheme(null!));

        Assert.Same(ConsoleTheme.Default, builder.Theme);
    }

    // Проверяем замену ранее установленной темы.
    [Fact]
    public void UseTheme_WithExistingTheme_ReplacesTheme()
    {
        // Arrange
        var firstTheme = new ConsoleTheme
        {
            Title = ConsoleColor.Blue
        };

        var secondTheme = new ConsoleTheme
        {
            Title = ConsoleColor.White
        };

        var builder = ConsoleConfigurationBuilder
            .Default()
            .UseTheme(firstTheme);

        // Act
        builder.UseTheme(secondTheme);

        // Assert
        Assert.Same(secondTheme, builder.Theme);
        Assert.NotSame(firstTheme, builder.Theme);
    }

    // Проверяем автоматическое определение
    // интерактивного режима при пользовательских потоках.
    //
    // StringReader и StringWriter не являются
    // стандартными потоками терминала.
    [Fact]
    public void DetectInteractiveMode_WithCustomStreams_DisablesInteractiveMode()
    {
        // Arrange
        using var input = new StringReader(string.Empty);
        using var output = new StringWriter();
        using var error = new StringWriter();

        var builder = ConsoleConfigurationBuilder
            .Default()
            .UseStreams(input, output, error)
            .ShowInteractiveUi(true);

        // Act
        builder.DetectInteractiveMode();

        // Assert
        Assert.False(builder.Options.ShowInteractiveUi);
    }

    // Проверяем автоматическое определение интерактивного
    // режима при использовании системных потоков.
    //
    // Ожидаемый результат зависит от окружения,
    // в котором запускаются тесты.
    [Fact]
    public void DetectInteractiveMode_WithSystemStreams_UsesEnvironmentState()
    {
        // Arrange
        var builder = ConsoleConfigurationBuilder
            .Default()
            .UseSystemStreams();

        var expected =
            !System.Console.IsInputRedirected &&
            !System.Console.IsOutputRedirected;

        // Act
        builder.DetectInteractiveMode();

        // Assert
        Assert.Equal(
            expected,
            builder.Options.ShowInteractiveUi);
    }

    // Проверяем, что автоматическое определение режима
    // возвращает текущий экземпляр билдера.
    [Fact]
    public void DetectInteractiveMode_WithoutArguments_ReturnsSameBuilder()
    {
        // Arrange
        var builder = ConsoleConfigurationBuilder.Default();

        // Act
        var result = builder.DetectInteractiveMode();

        // Assert
        Assert.Same(builder, result);
    }

    // Проверяем автоматическое отключение цветов
    // при использовании пользовательских потоков вывода.
    [Fact]
    public void DetectColorSupport_WithCustomStreams_DisablesColors()
    {
        // Arrange
        using var input = new StringReader(string.Empty);
        using var output = new StringWriter();
        using var error = new StringWriter();

        var builder = ConsoleConfigurationBuilder
            .Default()
            .UseStreams(input, output, error)
            .UseOutputColors(true)
            .UseErrorColors(true);

        // Act
        builder.DetectColorSupport();

        // Assert
        Assert.False(builder.Options.UseOutputColors);
        Assert.False(builder.Options.UseErrorColors);
    }

    // Проверяем автоматическое определение поддержки
    // цветов при использовании системных потоков.
    [Fact]
    public void DetectColorSupport_WithSystemStreams_UsesEnvironmentState()
    {
        // Arrange
        var builder = ConsoleConfigurationBuilder
            .Default()
            .UseSystemStreams();

        var expectedOutputColors =
            !System.Console.IsOutputRedirected;

        var expectedErrorColors =
            !System.Console.IsErrorRedirected;

        // Act
        builder.DetectColorSupport();

        // Assert
        Assert.Equal(
            expectedOutputColors,
            builder.Options.UseOutputColors);

        Assert.Equal(
            expectedErrorColors,
            builder.Options.UseErrorColors);
    }

    // Проверяем, что поддержка цветов определяется
    // отдельно для каждого потока вывода.
    [Fact]
    public void DetectColorSupport_WithMixedStreams_ConfiguresStreamsIndependently()
    {
        // Arrange
        using var output = new StringWriter();

        var builder = ConsoleConfigurationBuilder
            .Default()
            .UseStreams(
                System.Console.In,
                output,
                System.Console.Error);

        // Act
        builder.DetectColorSupport();

        // Assert
        Assert.False(builder.Options.UseOutputColors);

        Assert.Equal(
            !System.Console.IsErrorRedirected,
            builder.Options.UseErrorColors);
    }

    // Проверяем поддержку Fluent Interface
    // при автоматическом определении цветов.
    [Fact]
    public void DetectColorSupport_WithoutArguments_ReturnsSameBuilder()
    {
        // Arrange
        var builder = ConsoleConfigurationBuilder.Default();

        // Act
        var result = builder.DetectColorSupport();

        // Assert
        Assert.Same(builder, result);
    }

    // Проверяем, что определение поддержки цветов
    // не изменяет интерактивный режим приложения.
    [Fact]
    public void DetectColorSupport_WithInteractiveMode_PreservesInteractiveMode()
    {
        // Arrange
        using var input = new StringReader(string.Empty);
        using var output = new StringWriter();
        using var error = new StringWriter();

        var builder = ConsoleConfigurationBuilder
            .Default()
            .UseStreams(input, output, error)
            .ShowInteractiveUi(true);

        // Act
        builder.DetectColorSupport();

        // Assert
        Assert.True(builder.Options.ShowInteractiveUi);
        Assert.False(builder.Options.UseOutputColors);
        Assert.False(builder.Options.UseErrorColors);
    }

    // Проверяем независимость конфигураций
    // разных экземпляров билдера.
    [Fact]
    public void Default_WithSeparateBuilders_PreservesIndependentConfiguration()
    {
        // Arrange
        var first = ConsoleConfigurationBuilder.Default();
        var second = ConsoleConfigurationBuilder.Default();

        var theme = new ConsoleTheme
        {
            Title = ConsoleColor.Blue
        };

        // Act
        first
            .ShowInteractiveUi(true)
            .UseOutputColors(true)
            .UseErrorColors(true)
            .UseTheme(theme);

        // Assert
        Assert.True(first.Options.ShowInteractiveUi);
        Assert.True(first.Options.UseOutputColors);
        Assert.True(first.Options.UseErrorColors);
        Assert.Same(theme, first.Theme);

        Assert.False(second.Options.ShowInteractiveUi);
        Assert.False(second.Options.UseOutputColors);
        Assert.False(second.Options.UseErrorColors);
        Assert.Same(ConsoleTheme.Default, second.Theme);
    }

    // Проверяем возможность полной настройки консоли
    // с помощью единой цепочки вызовов.
    [Fact]
    public void UseStreams_WithFluentChain_StoresAllConfiguration()
    {
        // Arrange
        using var input = new StringReader(string.Empty);
        using var output = new StringWriter();
        using var error = new StringWriter();

        var theme = new ConsoleTheme
        {
            Title = ConsoleColor.Blue
        };

        var builder = ConsoleConfigurationBuilder.Default();

        // Act
        var result = builder
            .UseStreams(input, output, error)
            .ShowInteractiveUi(true)
            .UseOutputColors(false)
            .UseErrorColors(true)
            .UseTheme(theme);

        // Assert
        Assert.Same(builder, result);

        Assert.Same(input, builder.Input);
        Assert.Same(output, builder.Output);
        Assert.Same(error, builder.Error);

        Assert.True(builder.Options.ShowInteractiveUi);
        Assert.False(builder.Options.UseOutputColors);
        Assert.True(builder.Options.UseErrorColors);

        Assert.Same(theme, builder.Theme);
    }

    // Проверяем смешанные потоки: одного системного потока недостаточно
    // для включения интерактивного режима.
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void DetectInteractiveMode_WithMixedStreams_DisablesInteractiveMode(bool systemInput)
    {
        // Arrange
        using var input = new StringReader(string.Empty);
        using var output = new StringWriter();

        var builder = ConsoleConfigurationBuilder
            .Default()
            .UseStreams(
                systemInput ? System.Console.In : input,
                systemInput ? output : System.Console.Out,
                System.Console.Error)
            .ShowInteractiveUi(true);

        // Act
        builder.DetectInteractiveMode();

        // Assert
        Assert.False(builder.Options.ShowInteractiveUi);
    }
}
