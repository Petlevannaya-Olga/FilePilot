using FilePilot.CommandLine.Parsing.Arguments;

namespace FilePilot.CommandLine.Arguments;

public sealed class FlagArgument<T> : Argument<T>
{
    public string FlagName { get; }
    public bool IsRequired { get; }

    internal FlagArgument(string name, string flag, Func<string, T> converter)
        : this(name, flag, true, RequiredReader(converter))
    {
    }

    internal FlagArgument(string name, string flag, T defaultValue, Func<string, T> converter)
        : this(name, flag, false, OptionalReader(defaultValue, converter))
    {
    }

    private FlagArgument(string name, string flag, bool isRequired, Func<string?, T> reader)
        : base(name, reader)
    {
        ArgumentNullException.ThrowIfNull(flag);

        if (flag.Length != 2 || flag[0] != '-' || !char.IsAsciiLetter(flag[1]))
        {
            throw new ArgumentException(
                "Флаг должен состоять из дефиса и одной латинской буквы.", nameof(flag));
        }

        FlagName = flag;
        IsRequired = isRequired;
    }

    internal override void Configure(ArgumentParser.Layout layout, int index)
    {
        layout.AddFlag(index, FlagName, IsRequired);
    }
}
