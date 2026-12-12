using FilePilot.CommandLine.Pipelines;

namespace FilePilot.UnitTests.CommandLine;

public sealed class PipelineTests
{
    // Проверяем, что From создаёт экземпляр конвейера
    // с правильными типами входного и выходного значений.
    [Fact]
    public void From_WithValidStep_ReturnsPipeline()
    {
        // Act
        var pipeline = Pipeline<string>.From(int.Parse);

        // Assert
        Assert.IsType<Pipeline<string, int>>(pipeline);
    }

    // Проверяем передачу null вместо первого шага.
    [Fact]
    public void From_WithNullStep_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(
            () => Pipeline<string>.From<int>(null!));
    }

    // Проверяем, что From сохраняет делегат,
    // но не вызывает его при построении конвейера.
    [Fact]
    public void From_WithValidStep_DoesNotInvokeStep()
    {
        // Arrange
        var callCount = 0;

        // Act
        var pipeline = Pipeline<int>.From(number =>
        {
            callCount++;

            return number * 2;
        });

        // Assert
        Assert.NotNull(pipeline);
        Assert.Equal(0, callCount);
    }

    // Проверяем выполнение конвейера,
    // состоящего из одного шага.
    [Theory]
    [InlineData(2, 4)]
    [InlineData(5, 10)]
    [InlineData(0, 0)]
    [InlineData(-3, -6)]
    public void Execute_WithSingleStep_ReturnsExpectedResult(
        int input,
        int expected)
    {
        // Arrange
        var pipeline = Pipeline<int>
            .From(number => number * 2);

        // Act
        var result = pipeline.Execute(input);

        // Assert
        Assert.Equal(expected, result);
    }

    // Проверяем выполнение конвейера
    // с несколькими последовательными шагами.
    [Fact]
    public void Execute_WithMultipleSteps_ReturnsFinalResult()
    {
        // Arrange
        var pipeline = Pipeline<int>
            .From(number => number * 2)
            .Then(number => number + 3)
            .Then(number => number * 10)
            .Then(number => number - 5);

        // Act
        var result = pipeline.Execute(5);

        // Assert
        Assert.Equal(125, result);
    }

    // Проверяем возможность преобразования типов
    // при выполнении последовательных шагов.
    //
    // string -> int -> bool -> string
    [Fact]
    public void Execute_WithDifferentStepTypes_ReturnsConvertedResult()
    {
        // Arrange
        var pipeline = Pipeline<string>
            .From<int>(int.Parse)
            .Then(number => number > 10)
            .Then(result => result ? "Yes" : "No");

        // Act
        var result = pipeline.Execute("15");

        // Assert
        Assert.Equal("Yes", result);
    }

    // Проверяем, что Then создаёт новый конвейер
    // с соответствующим выходным типом.
    [Fact]
    public void Then_WithDifferentOutputType_ReturnsTypedPipeline()
    {
        // Arrange
        var pipeline = Pipeline<string>
            .From<int>(int.Parse);

        // Act
        var result = pipeline.Then(number => number > 10);

        // Assert
        Assert.IsType<Pipeline<string, bool>>(result);
    }

    // Проверяем передачу null вместо следующего шага.
    [Fact]
    public void Then_WithNullStep_ThrowsArgumentNullException()
    {
        // Arrange
        var pipeline = Pipeline<int>
            .From(number => number * 2);

        // Act & Assert
        Assert.Throws<ArgumentNullException>(
            () => pipeline.Then<int>(null!));
    }

    // Проверяем, что Then не выполняет ни предыдущий,
    // ни добавляемый шаг при построении конвейера.
    [Fact]
    public void Then_WithValidStep_DoesNotInvokeSteps()
    {
        // Arrange
        var firstCallCount = 0;
        var secondCallCount = 0;

        var pipeline = Pipeline<int>.From(number =>
        {
            firstCallCount++;

            return number * 2;
        });

        // Act
        var extended = pipeline.Then(number =>
        {
            secondCallCount++;

            return number + 3;
        });

        // Assert
        Assert.NotNull(extended);

        Assert.Equal(0, firstCallCount);
        Assert.Equal(0, secondCallCount);
    }

    // Проверяем, что добавление нового шага
    // не изменяет поведение исходного конвейера.
    [Fact]
    public void Then_WithAdditionalStep_PreservesOriginalPipeline()
    {
        // Arrange
        var original = Pipeline<int>
            .From(number => number * 2);

        // Act
        var extended = original
            .Then(number => number + 3);

        // Assert
        Assert.Equal(10, original.Execute(5));
        Assert.Equal(13, extended.Execute(5));
    }

    // Проверяем возможность создания нескольких
    // независимых конвейеров на основании одного.
    [Fact]
    public void Then_WithDifferentSteps_ReturnsIndependentPipelines()
    {
        // Arrange
        var original = Pipeline<int>
            .From(number => number * 2);

        // Act
        var first = original
            .Then(number => number + 3);

        var second = original
            .Then(number => number - 3);

        // Assert
        Assert.Equal(10, original.Execute(5));
        Assert.Equal(13, first.Execute(5));
        Assert.Equal(7, second.Execute(5));
    }

    // Проверяем, что шаги выполняются строго
    // в порядке их добавления в конвейер.
    [Fact]
    public void Execute_WithMultipleSteps_ExecutesStepsInOrder()
    {
        // Arrange
        var calls = new List<string>();

        var pipeline = Pipeline<int>
            .From(number =>
            {
                calls.Add("First");

                return number * 2;
            })
            .Then(number =>
            {
                calls.Add("Second");

                return number + 3;
            })
            .Then(number =>
            {
                calls.Add("Third");

                return number - 1;
            });

        // Act
        var result = pipeline.Execute(5);

        // Assert
        Assert.Equal(12, result);

        Assert.Equal(
            new[] { "First", "Second", "Third" },
            calls);
    }

    // Проверяем, что один конвейер можно выполнять
    // многократно с разными входными значениями.
    [Fact]
    public void Execute_WithDifferentInputs_ReturnsExpectedResults()
    {
        // Arrange
        var pipeline = Pipeline<int>
            .From(number => number * 2)
            .Then(number => number + 3);

        // Act
        var first = pipeline.Execute(5);
        var second = pipeline.Execute(10);
        var third = pipeline.Execute(0);

        // Assert
        Assert.Equal(13, first);
        Assert.Equal(23, second);
        Assert.Equal(3, third);
    }

    // Проверяем отсутствие кэширования результатов.
    // При каждом вызове Execute шаг выполняется заново.
    [Fact]
    public void Execute_WithRepeatedCalls_InvokesStepEveryTime()
    {
        // Arrange
        var callCount = 0;

        var pipeline = Pipeline<int>.From(number =>
        {
            callCount++;

            return number * 2;
        });

        // Act
        var first = pipeline.Execute(5);
        var second = pipeline.Execute(5);
        var third = pipeline.Execute(5);

        // Assert
        Assert.Equal(10, first);
        Assert.Equal(10, second);
        Assert.Equal(10, third);

        Assert.Equal(3, callCount);
    }

    // Проверяем передачу результата предыдущего шага
    // в качестве входного значения следующего шага.
    [Fact]
    public void Execute_WithMultipleSteps_PassesIntermediateResult()
    {
        // Arrange
        var receivedValue = 0;

        var pipeline = Pipeline<int>
            .From(number => number * 2)
            .Then(number =>
            {
                receivedValue = number;

                return number + 3;
            });

        // Act
        var result = pipeline.Execute(5);

        // Assert
        Assert.Equal(10, receivedValue);
        Assert.Equal(13, result);
    }

    // Проверяем передачу исключения,
    // возникшего на первом шаге конвейера.
    // Pipeline не должен скрывать или заменять исключение.
    [Fact]
    public void Execute_WithFailingFirstStep_ThrowsInvalidOperationException()
    {
        // Arrange
        var expected = new InvalidOperationException(
            "Ошибка первого шага.");

        var pipeline = Pipeline<int>
            .From<int>(_ => throw expected);

        // Act
        var exception = Assert.Throws<InvalidOperationException>(
            () => pipeline.Execute(5));

        // Assert
        Assert.Same(expected, exception);
    }

    // Проверяем передачу исключения,
    // возникшего на последующем шаге.
    [Fact]
    public void Execute_WithFailingNextStep_ThrowsInvalidOperationException()
    {
        // Arrange
        var expected = new InvalidOperationException(
            "Ошибка второго шага.");

        var pipeline = Pipeline<int>
            .From(number => number * 2)
            .Then<int>(_ => throw expected);

        // Act
        var exception = Assert.Throws<InvalidOperationException>(
            () => pipeline.Execute(5));

        // Assert
        Assert.Same(expected, exception);
    }

    // Проверяем, что при ошибке первого шага
    // следующий шаг не выполняется.
    [Fact]
    public void Execute_WithFailingFirstStep_SkipsRemainingSteps()
    {
        // Arrange
        var nextCallCount = 0;

        var pipeline = Pipeline<int>
            .From<int>(_ => throw new InvalidOperationException())
            .Then(number =>
            {
                nextCallCount++;

                return number + 3;
            });

        // Act
        Assert.Throws<InvalidOperationException>(
            () => pipeline.Execute(5));

        // Assert
        Assert.Equal(0, nextCallCount);
    }

    // Проверяем, что при ошибке промежуточного шага
    // конвейер не продолжает выполнение.
    [Fact]
    public void Execute_WithFailingIntermediateStep_SkipsRemainingSteps()
    {
        // Arrange
        var calls = new List<string>();

        var pipeline = Pipeline<int>
            .From(number =>
            {
                calls.Add("First");

                return number * 2;
            })
            .Then<int>(_ =>
            {
                calls.Add("Second");

                throw new InvalidOperationException();
            })
            .Then(number =>
            {
                calls.Add("Third");

                return number + 3;
            });

        // Act
        Assert.Throws<InvalidOperationException>(
            () => pipeline.Execute(5));

        // Assert
        Assert.Equal(
            new[] { "First", "Second" },
            calls);
    }

    // Проверяем, что исключение при одном выполнении
    // не делает конвейер непригодным для дальнейшей работы.
    [Fact]
    public void Execute_WithPreviousFailure_ReturnsResultForValidInput()
    {
        // Arrange
        var pipeline = Pipeline<string>
            .From<int>(int.Parse)
            .Then(number => number * 2);

        Assert.Throws<FormatException>(
            () => pipeline.Execute("abc"));

        // Act
        var result = pipeline.Execute("5");

        // Assert
        Assert.Equal(10, result);
    }

    // Проверяем, что Pipeline самостоятельно
    // не запрещает null в качестве входного значения.
    //
    // Обработку входных данных определяет сам шаг.
    [Fact]
    public void Execute_WithNullInput_PassesNullToStep()
    {
        // Arrange
        var pipeline = Pipeline<string?>
            .From(value => value ?? "Default");

        // Act
        var result = pipeline.Execute(null);

        // Assert
        Assert.Equal("Default", result);
    }

    // Проверяем возможность передачи null
    // между последовательными шагами конвейера.
    [Fact]
    public void Execute_WithNullIntermediateResult_PassesNullToNextStep()
    {
        // Arrange
        var pipeline = Pipeline<int>
            .From<string?>(_ => null)
            .Then(value => value ?? "Default");

        // Act
        var result = pipeline.Execute(5);

        // Assert
        Assert.Equal("Default", result);
    }

    // Проверяем, что конвейер может возвращать null,
    // если это допускается его выходным типом.
    [Fact]
    public void Execute_WithNullStepResult_ReturnsNull()
    {
        // Arrange
        var pipeline = Pipeline<int>.From<string?>(_ => null);

        // Act
        var result = pipeline.Execute(5);

        // Assert
        Assert.Null(result);
    }
}
