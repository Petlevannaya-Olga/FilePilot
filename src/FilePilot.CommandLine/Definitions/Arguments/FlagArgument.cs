using FilePilot.CommandLine.Parsing;

namespace FilePilot.CommandLine.Definitions.Arguments;

public sealed class FlagArgument<T> : ArgumentDefinition<T>, IFlagArgumentDefinition
{
    public string FlagName { get; }
    public bool IsRequired => DefaultValue is null;
    public IArgumentValue? DefaultValue { get; }

    internal FlagArgument(
        string name,
        string flag,
        Func<string, T> converter)
        : base(name, converter)
    {
        ArgumentNullException.ThrowIfNull(flag);

        if (flag.Length != 2 || flag[0] != '-' || !char.IsAsciiLetter(flag[1]))
        {
            throw new ArgumentException("Флаг должен состоять из дефиса и одной латинской буквы.", nameof(flag));
        }

        FlagName = flag;
    }

    internal FlagArgument(
        string name,
        string flag,
        Func<string, T> converter,
        T defaultValue)
        : this(name, flag, converter)
    {
        DefaultValue = new ArgumentValue<T>(defaultValue);
    }
}
