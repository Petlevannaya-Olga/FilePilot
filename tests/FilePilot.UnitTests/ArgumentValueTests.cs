using System.Globalization;
using FilePilot.CommandLine.Registration;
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
        var definition = new CommandRegistrationBuilder("test")
            .Required("Address", out var address)
            .RequiredFlag("-d", text =>
            {
                calls++;
                return int.Parse(text, CultureInfo.InvariantCulture);
            }, out var depth)
            .RequiredFlag("-r", bool.Parse, out var recursive)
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
        var definition = new CommandRegistrationBuilder("test")
            .OptionalFlag("-d", text =>
            {
                calls++;
                return int.Parse(text, CultureInfo.InvariantCulture);
            }, 5, out var depth)
            .OptionalFlag<string?>("-m", text => text, null, out var mode)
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
        var definition = new CommandRegistrationBuilder("test")
            .Required("Date", text =>
                DateOnly.ParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture), out var date)
            .Build(_ => throw new InvalidOperationException("Создание команды не входит в этот тест."))
            .Definition;

        var parsed = ArgumentParser.Parse(definition,
            Tokenizer.Tokenize("test 2026-12-02"));

        Assert.Equal(new DateOnly(2026, 12, 2), parsed.Get(date));
    }

    [Fact]
    public void Parse_RejectsInvalidValueBeforeGet()
    {
        var definition = new CommandRegistrationBuilder("test")
            .RequiredFlag("-d", text =>
                int.Parse(text, CultureInfo.InvariantCulture), out _)
            .Build(_ => throw new InvalidOperationException("Создание команды не входит в этот тест."))
            .Definition;

        var exception = Assert.Throws<InvalidArgumentException>(() =>
            ArgumentParser.Parse(definition, Tokenizer.Tokenize("test -d wrong")));

        Assert.IsType<FormatException>(exception.InnerException);
    }

    [Fact]
    public void Get_RejectsDefinitionFromAnotherCommand()
    {
        var definition = new CommandRegistrationBuilder("test")
            .Required("Address", out var address)
            .Build(_ => throw new InvalidOperationException("Создание команды не входит в этот тест."))
            .Definition;

        var parsed = ArgumentParser.Parse(definition,
            Tokenizer.Tokenize("test C:/Work"));

        new CommandRegistrationBuilder("other")
            .Required("Address", out var otherAddress);

        Assert.Throws<InvalidOperationException>(() => parsed.Get(otherAddress));
    }
}
