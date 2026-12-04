using FilePilot.CommandLine.Parsing.Arguments;

namespace FilePilot.CommandLine.Arguments;

public sealed class PositionalArgument<T> : Argument<T>
{
    internal PositionalArgument(string name, Func<string, T> converter)
        : base(name, RequiredReader(converter))
    {
    }

    internal override void Configure(ArgumentParser.Layout layout, int index)
    {
        layout.AddPositional(index, Name);
    }
}
