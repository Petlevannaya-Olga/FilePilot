using FilePilot.CommandLine.Arguments;
using FilePilot.CommandLine.Registration;
using FilePilot.Core.Commands;
using Moq;

namespace FilePilot.UnitTests.CommandLine;

public sealed class CommandDefinitionTests
{
    // Имена аргументов различаются, но обозначение флага повторяется.
    [Fact]
    public void Append_WithDuplicateFlagName_ThrowsArgumentException()
    {
        // Arrange
        var first = new FlagArgument<string>("Mode", "-m", value => value, "local");
        var second = new FlagArgument<int>("Depth", "-m", int.Parse, 1);
        var definition = new CommandDefinition("test").Append(first);

        // Act
        var exception = Assert.Throws<ArgumentException>("argument", () => definition.Append(second));

        // Assert
        Assert.Contains("Флаг '-m' уже добавлен", exception.Message, StringComparison.Ordinal);
    }

    // Разные обозначения флагов разрешены, а исходная конфигурация не изменяется.
    [Fact]
    public void Append_WithDifferentFlagNames_ReturnsDefinitionWithBothFlags()
    {
        // Arrange
        var first = new FlagArgument<string>("Mode", "-m", value => value, "local");
        var second = new FlagArgument<int>("Depth", "-d", int.Parse, 1);
        var command = new Mock<IFileSystemCommand>();
        var original = new CommandDefinition("test").Append(first);

        // Act
        var extended = original.Append(second);
        var registration = extended.CreateRegistration(_ => command.Object);
        var originalRegistration = original.CreateRegistration(_ => command.Object);

        // Assert
        Assert.NotSame(original, extended);
        Assert.Equal(2, registration.Flags.Count);
        Assert.Same(first, registration.Flags["-m"]);
        Assert.Same(second, registration.Flags["-d"]);
        Assert.Single(originalRegistration.Flags);
        Assert.False(originalRegistration.Flags.ContainsKey("-d"));
    }
}
