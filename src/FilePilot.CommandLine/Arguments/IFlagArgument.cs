namespace FilePilot.CommandLine.Arguments;

public interface IFlagArgument : IArgument
{
    string FlagName { get; }

    IArgumentValue? DefaultValue { get; }
}
