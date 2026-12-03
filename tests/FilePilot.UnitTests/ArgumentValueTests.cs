using System.Globalization;
using FilePilot.CommandLine.Registration;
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
        var definition = new CommandRegistrationBuilder("test")
            .Add(address)
            .Add(depth)
            .Add(recursive)
            .Build(_ => throw new InvalidOperationException("Создание команды не входит в этот тест."))
            .Definition;

        var parsed = ArgumentParser.Parse(definition,
            Tokenizer.Tokenize("test C:/Work -d 3 -r true"));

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
        var definition = new CommandRegistrationBuilder("test")
            .Add(depth)
            .Add(mode)
            .Build(_ => throw new InvalidOperationException("Создание команды не входит в этот тест."))
            .Definition;

        var parsed = ArgumentParser.Parse(definition, Tokenizer.Tokenize("test"));

        Assert.Equal(5, parsed.Get(depth));
        Assert.Null(parsed.Get(mode));
        Assert.Equal(0, calls);

        var explicitValues = ArgumentParser.Parse(definition,
            Tokenizer.Tokenize("test -d 7 -m local"));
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
        var definition = new CommandRegistrationBuilder("test")
            .Add(date)
            .Build(_ => throw new InvalidOperationException("Создание команды не входит в этот тест."))
            .Definition;

        var parsed = ArgumentParser.Parse(definition,
            Tokenizer.Tokenize("test 2026-12-02"));

        Assert.Equal(new DateOnly(2026, 12, 2), parsed.Get(date));
    }

    [Fact]
    public void Parse_RejectsInvalidValueBeforeGet()
    {
        var depth = Flag.Required("-d", text =>
            int.Parse(text, CultureInfo.InvariantCulture));
        var definition = new CommandRegistrationBuilder("test")
            .Add(depth)
            .Build(_ => throw new InvalidOperationException("Создание команды не входит в этот тест."))
            .Definition;

        var exception = Assert.Throws<InvalidArgumentException>(() =>
            ArgumentParser.Parse(definition, Tokenizer.Tokenize("test -d wrong")));

        Assert.IsType<FormatException>(exception.InnerException);
    }

    [Fact]
    public void Get_RejectsDefinitionFromAnotherCommand()
    {
        var address = Argument.Required("Address", text => text);
        var otherAddress = Argument.Required("Address", text => text);
        var definition = new CommandRegistrationBuilder("test")
            .Add(address)
            .Build(_ => throw new InvalidOperationException("Создание команды не входит в этот тест."))
            .Definition;

        var parsed = ArgumentParser.Parse(definition,
            Tokenizer.Tokenize("test C:/Work"));

        Assert.Throws<InvalidOperationException>(() => parsed.Get(otherAddress));
    }
}
