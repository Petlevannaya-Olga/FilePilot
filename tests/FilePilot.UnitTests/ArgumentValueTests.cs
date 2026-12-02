using System.Globalization;
using FilePilot.CommandLine.Definitions;
using FilePilot.CommandLine.Definitions.Arguments;
using FilePilot.CommandLine.Exceptions;
using FilePilot.CommandLine.Parsing;
using FilePilot.CommandLine.Tokenization;
using Xunit;

namespace FilePilot.UnitTests;

public sealed class ArgumentValueTests
{
    [Fact]
    public void Parse_PreservesDifferentValueTypes_AndConvertsOnlyOnce()
    {
        var calls = 0;
        var address = Argument.Required("Address", text => text);
        var depth = Flag.Required("-d", text =>
        {
            calls++;
            return int.Parse(text, CultureInfo.InvariantCulture);
        });
        var recursive = Flag.Required("-r", bool.Parse);
        var definition = new CommandDefinitionBuilder("test")
            .Add(address)
            .Add(depth)
            .Add(recursive)
            .CreateWith(_ => throw new InvalidOperationException())
            .Build();

        var parsed = ArgumentParser.Parse(definition,
            Tokenizer.Tokenize("C:/Work -d 3 -r true"), 0);

        Assert.Equal(1, calls);
        Assert.Equal("C:/Work", parsed.Get(address));
        Assert.Equal(3, parsed.Get(depth));
        Assert.Equal(3, parsed.Get(depth));
        Assert.True(parsed.Get(recursive));
        Assert.Equal(1, calls);
    }

    [Fact]
    public void Parse_UsesTypedDefaults_IncludingNull_WithoutConversion()
    {
        var calls = 0;
        var depth = Flag.Optional("-d", text =>
        {
            calls++;
            return int.Parse(text, CultureInfo.InvariantCulture);
        }, 5);
        var mode = Flag.Optional<string?>("-m", text => text, null);
        var definition = new CommandDefinitionBuilder("test")
            .Add(depth)
            .Add(mode)
            .CreateWith(_ => throw new InvalidOperationException())
            .Build();

        var parsed = ArgumentParser.Parse(definition, Tokenizer.Tokenize(""), 0);

        Assert.Equal(5, parsed.Get(depth));
        Assert.Null(parsed.Get(mode));
        Assert.Equal(0, calls);

        var explicitValues = ArgumentParser.Parse(definition,
            Tokenizer.Tokenize("-d 7 -m local"), 0);
        Assert.Equal(7, explicitValues.Get(depth));
        Assert.Equal("local", explicitValues.Get(mode));
        Assert.Equal(1, calls);
        Assert.Equal(5, parsed.Get(depth));
        Assert.Null(parsed.Get(mode));
    }

    [Fact]
    public void Parse_PreservesCustomValueType()
    {
        var date = Argument.Required("Date", text =>
            DateOnly.ParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture));
        var definition = new CommandDefinitionBuilder("test")
            .Add(date)
            .CreateWith(_ => throw new InvalidOperationException())
            .Build();

        var parsed = ArgumentParser.Parse(definition,
            Tokenizer.Tokenize("2026-12-02"), 0);

        Assert.Equal(new DateOnly(2026, 12, 2), parsed.Get(date));
    }

    [Fact]
    public void Parse_RejectsInvalidValueBeforeGet()
    {
        var depth = Flag.Required("-d", text =>
            int.Parse(text, CultureInfo.InvariantCulture));
        var definition = new CommandDefinitionBuilder("test")
            .Add(depth)
            .CreateWith(_ => throw new InvalidOperationException())
            .Build();

        var exception = Assert.Throws<InvalidArgumentException>(() =>
            ArgumentParser.Parse(definition, Tokenizer.Tokenize("-d wrong"), 0));

        Assert.IsType<FormatException>(exception.InnerException);
    }

    [Fact]
    public void Get_RejectsDefinitionFromAnotherCommand()
    {
        var address = Argument.Required("Address", text => text);
        var otherAddress = Argument.Required("Address", text => text);
        var definition = new CommandDefinitionBuilder("test")
            .Add(address)
            .CreateWith(_ => throw new InvalidOperationException())
            .Build();

        var parsed = ArgumentParser.Parse(definition,
            Tokenizer.Tokenize("C:/Work"), 0);

        Assert.Throws<InvalidOperationException>(() => parsed.Get(otherAddress));
    }
}
