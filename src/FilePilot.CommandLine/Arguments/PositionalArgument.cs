namespace FilePilot.CommandLine.Arguments;

internal sealed class PositionalArgument<T> : Argument<T>
{
    internal PositionalArgument(string name, Func<string, T> converter)
        : base(name, converter)
    {
    }
}