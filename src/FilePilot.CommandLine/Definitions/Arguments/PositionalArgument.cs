namespace FilePilot.CommandLine.Definitions.Arguments;

public sealed class PositionalArgument<T> : ArgumentDefinition<T>
{
    public override string? FlagName => null;

    internal PositionalArgument(string name, Func<string, T> converter) :
        base(name, converter, isRequired: true, defaultValue: default!)
    {
    }
}