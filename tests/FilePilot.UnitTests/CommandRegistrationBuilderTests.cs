using System.Globalization;
using FilePilot.CommandLine.Parsing;
using FilePilot.CommandLine.Registration;
using FilePilot.Core.Commands;
using FilePilot.Core.Connections;

namespace FilePilot.UnitTests;

public sealed class CommandRegistrationBuilderTests
{
    [Fact]
    public void Build_BindsThreeParameters_WithoutCreatingCommandEarly()
    {
        var calls = 0;
        var registration = CommandRegistrationBuilder
            .For("test", (string path, int depth, bool recursive) =>
            {
                calls++;
                return new TestCommand(path, depth, recursive);
            })
            .Required("Path")
            .OptionalFlag("-d", text => int.Parse(text, CultureInfo.InvariantCulture), 1)
            .RequiredFlag("-r", bool.Parse)
            .Build();

        Assert.Equal(0, calls);
        var parser = CreateParser(registration);

        var first = Assert.IsType<TestCommand>(parser.Parse("test C:/Work -r true"));
        var second = Assert.IsType<TestCommand>(parser.Parse("test C:/Other -d 7 -r false"));

        Assert.Equal("C:/Work", first.Path);
        Assert.Equal(1, first.Depth);
        Assert.True(first.Recursive);
        Assert.Equal("C:/Other", second.Path);
        Assert.Equal(7, second.Depth);
        Assert.False(second.Recursive);
        Assert.Equal(2, calls);
    }

    [Fact]
    public void Build_SupportsCommandsWithoutArguments()
    {
        var registration = CommandRegistrationBuilder
            .For("test", () => new TestCommand("none", 0, false))
            .Build();

        var command = Assert.IsType<TestCommand>(CreateParser(registration).Parse("test"));

        Assert.Equal("none", command.Path);
    }

    [Fact]
    public void Build_IntermediateBuilderCanBeReusedIndependently()
    {
        var builder = CommandRegistrationBuilder
            .For("test", (string path, string mode) => new TestCommand(path + mode, 0, false))
            .Required("Path");

        var local = builder.OptionalFlag("-m", "local").Build();
        var remote = builder.OptionalFlag("-m", "remote").Build();

        var localCommand = Assert.IsType<TestCommand>(CreateParser(local).Parse("test x"));
        var remoteCommand = Assert.IsType<TestCommand>(CreateParser(remote).Parse("test x"));

        Assert.Equal("xlocal", localCommand.Path);
        Assert.Equal("xremote", remoteCommand.Path);
    }

    [Fact]
    public void Build_RejectsDuplicateArgumentNamesAndFlags()
    {
        var builder = CommandRegistrationBuilder
            .For("test", (string first, string second) => new TestCommand(first + second, 0, false))
            .RequiredFlag("-m", name: "Mode");

        Assert.Throws<ArgumentException>(() => builder.Required("Mode"));
        Assert.Throws<ArgumentException>(() => builder.OptionalFlag("-m", "local", name: "Other"));
    }

    private static CommandParser CreateParser(CommandRegistration registration)
    {
        var registry = new CommandRegistry();
        registry.Register(registration);

        return CommandParser.Create(new CommandResolver(registry.Registrations));
    }

    private sealed class TestCommand(string path, int depth, bool recursive) : IFileSystemCommand
    {
        public string Path { get; } = path;
        public int Depth { get; } = depth;
        public bool Recursive { get; } = recursive;

        public void Execute(FileSystemSession session)
        {
            throw new NotSupportedException();
        }
    }
}
