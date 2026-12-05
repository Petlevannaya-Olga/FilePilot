namespace FilePilot.CommandLine.Arguments;

public interface IArgument
{
    string Name { get; }

    IArgumentValue Convert(string input);
}
