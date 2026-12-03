using FilePilot.CommandLine.Exceptions;
using FilePilot.CommandLine.Definitions;
using FilePilot.Core.Commands;
using FilePilot.Core.Abstractions;
using FilePilot.Core.Exceptions;
using FilePilot.Core.Output;
using FilePilot.Core.Paths;
using FilePilot.CommandLine.Parsing;
using FilePilot.CommandLine.Registration;
using FilePilot.CommandLine.Tokenization;
using FilePilot.Core.Commands.Connection;
using FilePilot.Core.Connections;
using Xunit;

namespace FilePilot.UnitTests;

public sealed class CommandLineParsingTests
{
    private static CommandParser CreateParser()
    {
        var registry = new CommandRegistry();
        var fileSystems = new FileSystemFactoryRegistry();
        StandardCommandDefinitions.Register(registry, fileSystems);
        return new CommandParser(new CommandResolver(registry.Definitions));
    }

    [Theory]
    [InlineData(@"connect C:\Work", @"C:\Work", "local")]
    [InlineData(@"connect C:\Work -m local", @"C:\Work", "local")]
    [InlineData(@"connect -m remote C:\Work", @"C:\Work", "remote")]
    [InlineData("connect -m remote \"C:/My Documents\"", "C:/My Documents", "remote")]
    [InlineData(@"connect C:\Absent -m remote", @"C:\Absent", "remote")]
    public void Parse_Connect_CreatesCommandWithoutExecuting(
        string input, string address, string mode)
    {
        var command = Assert.IsType<ConnectFileSystemCommand>(CreateParser().Parse(input));
        Assert.Equal(address, command.Address);
        Assert.Equal(mode, command.Mode);
    }

    [Fact]
    public void Tokenize_SplitsInputAndPreservesPositions()
    {
        var tokens = Tokenizer.Tokenize(@"connect C:\Work -m local");
        Assert.Equal(4, tokens.Count);
        Assert.Equal(new Token("connect", false, 0), tokens[0]);
        Assert.Equal(new Token(@"C:\Work", false, 8), tokens[1]);
        Assert.Equal(new Token("-m", false, 16), tokens[2]);
        Assert.Equal(new Token("local", false, 19), tokens[3]);
    }

    [Fact]
    public void Tokenize_Whitespace_ReturnsEmptyList()
        => Assert.Empty(Tokenizer.Tokenize(" \t  "));

    [Fact]
    public void Parse_UnknownCommand_Throws()
        => Assert.Throws<UnknownCommandException>(() => CreateParser().Parse("other"));

    [Theory]
    [InlineData("connect")]
    [InlineData(@"connect C:\Work -m")]
    [InlineData(@"connect C:\Work -m -m local")]
    public void Parse_MissingArgument_Throws(string input)
        => Assert.Throws<MissingArgumentException>(() => CreateParser().Parse(input));

    [Fact]
    public void Parse_UnknownFlag_Throws()
        => Assert.Throws<UnknownFlagException>(() => CreateParser().Parse(@"connect C:\Work -x local"));

    [Fact]
    public void Parse_DuplicateFlag_Throws()
        => Assert.Throws<DuplicateFlagException>(() => CreateParser().Parse(@"connect C:\Work -m local -m local"));

    [Fact]
    public void Parse_UnexpectedArgument_Throws()
        => Assert.Throws<UnexpectedArgumentException>(() => CreateParser().Parse(@"connect C:\Work extra"));

    [Theory]
    [InlineData("connect \"C:/My Documents/My Project\"", "C:/My Documents/My Project")]
    [InlineData("connect \"C:\\new\\test\"", "C:\\new\\test")]
    [InlineData("connect \"C:/work\\u0041\"", "C:/work\\u0041")]
    public void Parse_QuotedAddress_PreservesText(string input, string expected)
    {
        var command = Assert.IsType<ConnectFileSystemCommand>(CreateParser().Parse(input));
        Assert.Equal(expected, command.Address);
    }

    [Theory]
    [InlineData("connect C:/work\0")]
    [InlineData("connect C:/work\n")]
    [InlineData("connect \"C:/work\r\"")]
    [InlineData("connect C:/work\u001b")]
    public void Tokenize_ControlCharacters_Throws(string input)
        => Assert.Throws<TokenizationException>(() => Tokenizer.Tokenize(input));

    [Theory]
    [InlineData("connect \"C:/work")]
    [InlineData("connect C:/wo\"rk")]
    [InlineData("connect \"C:/work\"extra")]
    public void Tokenize_InvalidQuotes_Throws(string input)
        => Assert.Throws<TokenizationException>(() => Tokenizer.Tokenize(input));

    [Fact]
    public void Registry_CompoundCommands_RejectsAmbiguousNames()
    {
        var registry = new CommandRegistry();
        registry.Register(Define("tree goto"));
        Assert.Throws<ArgumentException>(() => registry.Register(Define("tree")));
        Assert.Throws<ArgumentException>(() => registry.Register(Define("tree goto")));
        registry.Register(Define("tree list"));
        var parser = new CommandParser(new CommandResolver(registry.Definitions));
        Assert.IsType<TestFileSystemCommand>(parser.Parse("tree goto"));
        Assert.IsType<TestFileSystemCommand>(parser.Parse("tree list"));
        Assert.Throws<UnknownCommandException>(() => parser.Parse("tree"));
        Assert.Throws<UnknownCommandException>(() => parser.Parse("tree \"goto\""));
    }

    [Fact]
    public void Registry_ExistingShortCommand_RejectsLongerName()
    {
        var registry = new CommandRegistry();
        registry.Register(Define("tree"));
        Assert.Throws<ArgumentException>(() => registry.Register(Define("tree goto")));
        Assert.IsType<TestFileSystemCommand>(new CommandParser(new CommandResolver(registry.Definitions)).Parse("tree"));
    }

    [Fact]
    public void Registry_PrefixWithoutSeparator_IsNotAmbiguous()
    {
        var registry = new CommandRegistry();
        registry.Register(Define("tree"));
        registry.Register(Define("trees goto"));
        var parser = new CommandParser(new CommandResolver(registry.Definitions));

        Assert.IsType<TestFileSystemCommand>(parser.Parse("tree"));
        Assert.IsType<TestFileSystemCommand>(parser.Parse("trees goto"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Connect_EmptyAddress_IsRejectedDuringExecution(string address)
    {
        var registry = new CommandRegistry();
        var factories = new FileSystemFactoryRegistry();
        factories.Register("local", new UnexpectedCallFactory());
        StandardCommandDefinitions.Register(registry, factories);
        var parser = new CommandParser(new CommandResolver(registry.Definitions));
        using var session = new FileSystemSession();

        var command = parser.Parse($"connect \"{address}\"");

        Assert.Throws<InvalidConnectionAddressException>(() => command.Execute(session));
        Assert.False(session.IsConnected);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("unknown")]
    public void Connect_InvalidMode_IsRejectedDuringExecution(string mode)
    {
        var registry = new CommandRegistry();
        var factories = new FileSystemFactoryRegistry();
        factories.Register("local", new UnexpectedCallFactory());
        StandardCommandDefinitions.Register(registry, factories);
        var parser = new CommandParser(new CommandResolver(registry.Definitions));
        using var session = new FileSystemSession();

        var command = Assert.IsType<ConnectFileSystemCommand>(
            parser.Parse($"connect C:/Work -m \"{mode}\""));
        Assert.Equal(mode, command.Mode);

        Assert.Throws<UnsupportedFileSystemException>(() => command.Execute(session));
        Assert.False(session.IsConnected);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void FileSystemFactoryRegistry_RejectsEmptyMode(string? mode)
    {
        var registry = new FileSystemFactoryRegistry();

        Assert.Throws<UnsupportedFileSystemException>(() => registry.Get(mode!));
    }

    private sealed class UnexpectedCallFactory : IFileSystemFactory
    {
        public IFileSystemResource Create(string address)
            => throw new InvalidOperationException("Фабрика не должна вызываться.");
    }

    private static CommandDefinition Define(string name)
        => new CommandDefinitionBuilder(name).CreateWith(_ => new TestFileSystemCommand()).Build();

    private sealed class TestFileSystemCommand : IFileSystemCommand
    {
        public void Execute(FileSystemSession session) { }
    }

    [Theory]
    [InlineData("/", "/", "/")]
    [InlineData("/folder/file", "/other", "/folder/file")]
    [InlineData("../file", "/folder", "/file")]
    [InlineData("folder//./file", "/", "/folder/file")]
    public void Resolve_NormalizesPath(string path, string current, string expected)
    {
        var result = VirtualPathResolver.Resolve(
            VirtualPath.Parse(path), AbsoluteVirtualPath.Parse(current));
        Assert.Equal(expected, result.Target.Value);
    }

    [Fact]
    public void Resolve_PreservesIntermediateDirectoryRequirements()
    {
        var result = VirtualPathResolver.Resolve(
            VirtualPath.Parse("/a/../b/"), AbsoluteVirtualPath.Root);
        Assert.Equal("/b", result.Target.Value);
        Assert.Equal(new[] { "/a", "/b" }, result.RequiredDirectories.Select(x => x.Value));
    }

    [Fact]
    public void Resolve_RequiredDirectories_AreReadOnly()
    {
        var result = VirtualPathResolver.Resolve(
            VirtualPath.Parse("/a/../b/"), AbsoluteVirtualPath.Root);
        var directories = Assert.IsAssignableFrom<IList<AbsoluteVirtualPath>>(
            result.RequiredDirectories);

        Assert.Throws<NotSupportedException>(() => directories.Clear());
        Assert.Equal(new[] { "/a", "/b" }, result.RequiredDirectories.Select(x => x.Value));
    }

    [Fact]
    public void Resolve_ReturnsRoot_WhenAllSegmentsAreRemoved()
    {
        var result = VirtualPathResolver.Resolve(
            VirtualPath.Parse("/a/.."), AbsoluteVirtualPath.Root);

        Assert.Same(AbsoluteVirtualPath.Root, result.Target);
        Assert.Equal("/a", Assert.Single(result.RequiredDirectories).Value);
    }

    [Fact]
    public void Resolve_OutsideRoot_Throws()
        => Assert.Throws<PathOutsideRootException>(() =>
            VirtualPathResolver.Resolve(VirtualPath.Parse("/../file"), AbsoluteVirtualPath.Root));

    [Theory]
    [InlineData("/a//b")]
    [InlineData("/a/.")]
    [InlineData("/a/..")]
    [InlineData("/a/")]
    public void AbsolutePath_RejectsNonNormalizedPaths(string path)
        => Assert.Throws<InvalidVirtualPathException>(() => AbsoluteVirtualPath.Parse(path));

    [Fact]
    public void Escape_PreservesOrdinaryTextAndEscapesUnsafeCharacters()
    {
        Assert.Equal("Документы 😀", DisplayTextEscaper.Escape("Документы 😀"));
        Assert.Equal(@"a\n\u0000\u001B\u202E\\", DisplayTextEscaper.Escape("a\n\0\u001B\u202E\\"));
        Assert.Equal(@"\uD800", DisplayTextEscaper.Escape(new string('\uD800', 1)));
        Assert.Equal(@"\uDB40\uDC61", DisplayTextEscaper.Escape("\U000E0061"));
        Assert.Equal(@"\r\t\u2028\u2029😀x", DisplayTextEscaper.Escape("\r\t\u2028\u2029😀x"));
        Assert.Equal(@"😀\uDB40\uDC61\n😀", DisplayTextEscaper.Escape("😀\U000E0061\n😀"));
        Assert.Equal(@"\uDC00x\uD800", DisplayTextEscaper.Escape("\uDC00x\uD800"));
    }
}
