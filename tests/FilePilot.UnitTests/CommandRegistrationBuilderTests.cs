using System.Globalization;
using FilePilot.CommandLine.Exceptions;
using FilePilot.CommandLine.Parsing;
using FilePilot.CommandLine.Registration;
using FilePilot.Core.Commands;
using FilePilot.Core.Connections;
using static FilePilot.CommandLine.Arguments.Argument;

namespace FilePilot.UnitTests;

public sealed class CommandRegistrationBuilderTests
{
    [Fact]
    public void Build_BindsThreeParameters_WithoutCreatingCommandEarly()
    {
        var calls = 0;
        var registration = CommandRegistration.For("test")
            .WithArguments(
                Required("Path"),
                OptionalFlag("-d", "Depth", 1, text => int.Parse(text, CultureInfo.InvariantCulture)),
                RequiredFlag("-r", "Recursive", bool.Parse))
            .Build((path, depth, recursive) =>
            {
                calls++;
                return new TestCommand(path, depth, recursive);
            });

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
        var parser = CreateParser(Empty("test"));
        Assert.Equal("test", Assert.IsType<TestCommand>(parser.Parse("test")).Path);
        Assert.Throws<UnexpectedArgumentException>(() => parser.Parse("test extra"));
        Assert.Throws<UnknownFlagException>(() => parser.Parse("test -m local"));
    }

    [Fact]
    public void Build_IntermediateBuilderCanBeReusedIndependently()
    {
        var builder = CommandRegistration.For("test");
        var path = Required("Path");
        var local = builder.WithArguments(path, OptionalFlag("-m", "Mode", "local"))
            .Build((value, mode) => new TestCommand(value + mode, 0, false));
        var remote = builder.WithArguments(path, OptionalFlag("-m", "Mode", "remote"))
            .Build((value, mode) => new TestCommand(value + mode, 0, false));

        Assert.Equal("xlocal", Assert.IsType<TestCommand>(CreateParser(local).Parse("test x")).Path);
        Assert.Equal("xremote", Assert.IsType<TestCommand>(CreateParser(remote).Parse("test x")).Path);
    }

    [Fact]
    public void Build_RejectsDuplicateArgumentNamesAndFlags()
    {
        var builder = CommandRegistration.For("test");
        var mode = RequiredFlag("-m", "Mode");
        Assert.Throws<ArgumentException>(() => builder.WithArguments(mode, Required("Mode"))
            .Build((first, second) => new TestCommand(first + second, 0, false)));
        Assert.Throws<ArgumentException>(() => builder.WithArguments(mode, OptionalFlag("-m", "Other", "local"))
            .Build((first, second) => new TestCommand(first + second, 0, false)));
    }

    [Fact]
    public void Resolver_MatchesGroups_AndRejectsIncompleteOrQuotedNames()
    {
        var parser = CreateParser(Empty("connect"), Empty("file copy"), Empty("file show"), Empty("tree list"));
        Assert.Equal("file copy", Assert.IsType<TestCommand>(parser.Parse("file copy")).Path);
        Assert.Equal("file show", Assert.IsType<TestCommand>(parser.Parse("file show")).Path);
        Assert.Equal("tree list", Assert.IsType<TestCommand>(parser.Parse("tree list")).Path);
        Assert.Equal("connect", Assert.IsType<TestCommand>(parser.Parse("connect")).Path);
        Assert.Throws<UnknownCommandException>(() => parser.Parse("file"));
        Assert.Throws<UnknownCommandException>(() => parser.Parse("file unknown"));
        Assert.Throws<UnknownCommandException>(() => parser.Parse("file \"copy\""));
        Assert.Throws<UnknownCommandException>(() => parser.Parse("\"connect\""));
        Assert.Throws<UnknownCommandException>(() => parser.Parse(""));
    }

    [Theory]
    [InlineData("file", "file copy")]
    [InlineData("file copy", "file")]
    [InlineData("file copy", "file  copy")]
    public void Resolver_RejectsDuplicateAndPrefixNames(string first, string second)
    {
        Assert.Throws<ArgumentException>(() => CommandResolver.Create(Empty(first), Empty(second)));
    }

    [Fact]
    public void Parse_RejectsSyntaxErrorsBeforeInvokingConverters()
    {
        var calls = 0;
        var registration = CommandRegistration.For("test")
            .WithArguments(Required("Path", text => { calls++; return text; }), RequiredFlag("-m", "Mode"))
            .Build((path, mode) => new TestCommand(path + mode, 0, false));
        var parser = CreateParser(registration);

        Assert.Throws<MissingArgumentException>(() => parser.Parse("test -m local"));
        Assert.Throws<MissingArgumentException>(() => parser.Parse("test path"));
        Assert.Throws<MissingArgumentException>(() => parser.Parse("test path -m"));
        Assert.Throws<DuplicateFlagException>(() => parser.Parse("test path -m local -m remote"));
        Assert.Throws<UnknownFlagException>(() => parser.Parse("test path -q x"));
        Assert.Throws<UnexpectedArgumentException>(() => parser.Parse("test path extra -m local"));
        Assert.Equal(0, calls);
        Assert.Equal("pathlocal", Assert.IsType<TestCommand>(parser.Parse("test path -m local")).Path);
        Assert.Equal(1, calls);
    }

    private static CommandRegistration Empty(string name) =>
        CommandRegistration.For(name).Build(() => new TestCommand(name, 0, false));

    private static CommandParser CreateParser(params CommandRegistration[] registrations) =>
        CommandParser.Create(CommandResolver.Create(registrations));

    private sealed class TestCommand(string path, int depth, bool recursive) : IFileSystemCommand
    {
        public string Path { get; } = path;
        public int Depth { get; } = depth;
        public bool Recursive { get; } = recursive;
        public void Execute(FileSystemSession session) => throw new NotSupportedException();
    }
}
