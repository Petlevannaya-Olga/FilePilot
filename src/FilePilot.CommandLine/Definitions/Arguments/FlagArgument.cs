namespace FilePilot.CommandLine.Definitions.Arguments;

public sealed class FlagArgument<T> : ArgumentDefinition<T>
{
    public override string FlagName { get; }

    internal FlagArgument(
        string name,
        string flag,
        Func<string, T> converter,
        bool required,
        T defaultValue)
        : base(name, converter, required, defaultValue)
    {
        ArgumentNullException.ThrowIfNull(flag);

        if (flag.Length != 2 || flag[0] != '-' || !char.IsAsciiLetter(flag[1]))
        {
            throw new ArgumentException(
                "Флаг должен состоять из дефиса и одной латинской буквы.",
                nameof(flag));
        }

        FlagName = flag;
    }
}