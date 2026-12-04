using FilePilot.CommandLine.Definitions.Arguments;
using System.Globalization;
using FilePilot.CommandLine.Registration;
using FilePilot.CommandLine.Exceptions;
using FilePilot.CommandLine.Parsing;
using FilePilot.CommandLine.Parsing.Arguments;
using FilePilot.CommandLine.Tokenization;
using Xunit;

namespace FilePilot.UnitTests;

public sealed class ArgumentValueTests
{
    [Fact]
    public void Parse_PreservesDifferentValueTypes_AndConvertsOnlyOnce()
    {
        var calls = 0;
        var definition = CommandRegistrationBuilder
            .For("test", (string ignoredAddress, int ignoredDepth, bool ignoredRecursive) =>
                throw new InvalidOperationException("Создание команды не входит в этот тест."))
            .Required("Address")
            .RequiredFlag("-d", text =>
            {
                calls++;
                return int.Parse(text, CultureInfo.InvariantCulture);
            })
            .RequiredFlag("-r", bool.Parse)
            .Build()
            .Definition;

        var address = Assert.IsType<PositionalArgument<string>>(definition.Positionals[0]);
        var depth = Assert.IsType<FlagArgument<int>>(definition.Flags["-d"]);
        var recursive = Assert.IsType<FlagArgument<bool>>(definition.Flags["-r"]);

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
        var definition = CommandRegistrationBuilder
            .For("test", (int ignoredDepth, string? ignoredMode) =>
                throw new InvalidOperationException("Создание команды не входит в этот тест."))
            .OptionalFlag("-d", text =>
            {
                calls++;
                return int.Parse(text, CultureInfo.InvariantCulture);
            }, 5)
            .OptionalFlag("-m", static text => (string?)text, (string?)null)
            .Build()
            .Definition;

        var depth = Assert.IsType<FlagArgument<int>>(definition.Flags["-d"]);
        var mode = Assert.IsType<FlagArgument<string?>>(definition.Flags["-m"]);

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
        var definition = CommandRegistrationBuilder
            .For("test", (DateOnly ignoredDate) =>
                throw new InvalidOperationException("Создание команды не входит в этот тест."))
            .Required("Date", text =>
                DateOnly.ParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture))
            .Build()
            .Definition;

        var date = Assert.IsType<PositionalArgument<DateOnly>>(definition.Positionals[0]);

        var parsed = ArgumentParser.Parse(definition,
            Tokenizer.Tokenize("test 2026-12-02"));

        Assert.Equal(new DateOnly(2026, 12, 2), parsed.Get(date));
    }

    [Fact]
    public void Parse_RejectsInvalidValueBeforeGet()
    {
        var definition = CommandRegistrationBuilder
            .For("test", (int ignoredDepth) =>
                throw new InvalidOperationException("Создание команды не входит в этот тест."))
            .RequiredFlag("-d", text =>
                int.Parse(text, CultureInfo.InvariantCulture))
            .Build()
            .Definition;

        var exception = Assert.Throws<InvalidArgumentException>(() =>
            ArgumentParser.Parse(definition, Tokenizer.Tokenize("test -d wrong")));

        Assert.IsType<FormatException>(exception.InnerException);
    }

    [Fact]
    public void Get_RejectsDefinitionFromAnotherCommand()
    {
        var definition = CommandRegistrationBuilder
            .For("test", (string ignoredAddress) =>
                throw new InvalidOperationException("Создание команды не входит в этот тест."))
            .Required("Address")
            .Build()
            .Definition;

        var parsed = ArgumentParser.Parse(definition,
            Tokenizer.Tokenize("test C:/Work"));

        var otherDefinition = CommandRegistrationBuilder
            .For("other", (string ignoredAddress) =>
                throw new InvalidOperationException("Создание команды не входит в этот тест."))
            .Required("Address")
            .Build()
            .Definition;

        var otherAddress = Assert.IsType<PositionalArgument<string>>(otherDefinition.Positionals[0]);

        Assert.Throws<InvalidOperationException>(() => parsed.Get(otherAddress));
    }
}
