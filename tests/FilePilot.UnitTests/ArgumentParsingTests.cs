using System.Globalization;
using FilePilot.CommandLine.Exceptions;
using FilePilot.CommandLine.Parsing;
using FilePilot.CommandLine.Registration;
using FilePilot.Core.Commands;
using FilePilot.Core.Connections;
using static FilePilot.CommandLine.Arguments.Argument;

namespace FilePilot.UnitTests;

public sealed class ArgumentParsingTests
{
    [Fact]
    public void Parse_ConvertsDifferentTypesExactlyOnce()
    {
        var calls = 0;
        var registration = CommandRegistration.For("test")
            .WithArguments(
                Required("Address"),
                RequiredFlag("-d", "Depth", text =>
                {
                    calls++;
                    return int.Parse(text, CultureInfo.InvariantCulture);
                }),
                RequiredFlag("-r", "Recursive", bool.Parse))
            .Build((address, depth, recursive) => new TestCommand(address, depth, recursive));

        Assert.Equal(0, calls);
        var command = Assert.IsType<TestCommand>(CreateParser(registration).Parse("test -r true C:/Work -d 3"));
        Assert.Equal("C:/Work", command.Address);
        Assert.Equal(3, command.Depth);
        Assert.True(command.Recursive);
        Assert.Equal(1, calls);
    }

    [Fact]
    public void Parse_UsesTypedDefaultsIncludingNull_WithoutConversion()
    {
        var calls = 0;
        var registration = CommandRegistration.For("test")
            .WithArguments(
                OptionalFlag("-d", "Depth", 5, text =>
                {
                    calls++;
                    return int.Parse(text, CultureInfo.InvariantCulture);
                }),
                OptionalFlag<string?>("-m", "Mode", null, static text => text))
            .Build((depth, mode) => new TestCommand(mode, depth, false));

        var parser = CreateParser(registration);
        var first = Assert.IsType<TestCommand>(parser.Parse("test"));
        Assert.Equal(5, first.Depth);
        Assert.Null(first.Address);
        Assert.Equal(0, calls);

        var second = Assert.IsType<TestCommand>(parser.Parse("test -d 7 -m local"));
        Assert.Equal(7, second.Depth);
        Assert.Equal("local", second.Address);
        Assert.Equal(1, calls);
        Assert.Equal(5, first.Depth);
        Assert.Null(first.Address);
    }

    [Fact]
    public void Parse_PreservesCustomValueType()
    {
        var registration = CommandRegistration.For("test")
            .WithArguments(Required("Date", text =>
                DateOnly.ParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture)))
            .Build(date => new DateCommand(date));

        var command = Assert.IsType<DateCommand>(CreateParser(registration).Parse("test 2026-12-02"));
        Assert.Equal(new DateOnly(2026, 12, 2), command.Date);
    }

    [Fact]
    public void Parse_WrapsConversionError_WithoutCreatingCommand()
    {
        var calls = 0;
        var registration = CommandRegistration.For("test")
            .WithArguments(RequiredFlag("-d", "Depth", text => int.Parse(text, CultureInfo.InvariantCulture)))
            .Build(depth =>
            {
                calls++;
                return new TestCommand(null, depth, false);
            });

        var exception = Assert.Throws<InvalidArgumentException>(() => CreateParser(registration).Parse("test -d wrong"));
        Assert.IsType<FormatException>(exception.InnerException);
        Assert.Equal(0, calls);
    }

    [Theory]
    [InlineData("test -5 -m \"-m\"", "-5", "-m")]
    [InlineData("test \"\" -m \"\"", "", "")]
    [InlineData("test -m local path", "path", "local")]
    public void Parse_PreservesTokenRules(string input, string address, string mode)
    {
        var registration = CommandRegistration.For("test")
            .WithArguments(Required("Address"), OptionalFlag("-m", "Mode", "default"))
            .Build((path, value) => new TestCommand(path + "|" + value, 0, false));
        var command = Assert.IsType<TestCommand>(CreateParser(registration).Parse(input));
        Assert.Equal(address + "|" + mode, command.Address);
    }

    private static CommandParser CreateParser(CommandRegistration registration) =>
        CommandParser.Create(CommandResolver.Create(registration));

    private sealed class TestCommand(string? address, int depth, bool recursive) : IFileSystemCommand
    {
        public string? Address { get; } = address;
        public int Depth { get; } = depth;
        public bool Recursive { get; } = recursive;
        public void Execute(FileSystemSession session) => throw new NotSupportedException();
    }

    private sealed class DateCommand(DateOnly date) : IFileSystemCommand
    {
        public DateOnly Date { get; } = date;
        public void Execute(FileSystemSession session) => throw new NotSupportedException();
    }
}
