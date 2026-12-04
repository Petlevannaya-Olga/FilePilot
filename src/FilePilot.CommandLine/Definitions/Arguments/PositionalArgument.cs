namespace FilePilot.CommandLine.Definitions.Arguments;

public sealed class PositionalArgument<T> : Argument<T>
{
    internal PositionalArgument(string name, Func<string, T> converter)
        : base(name, converter)
    {
    }
}
