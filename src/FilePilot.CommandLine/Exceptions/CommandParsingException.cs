using FilePilot.Core.Exceptions;

namespace FilePilot.CommandLine.Exceptions;

public abstract class CommandParsingException : FilePilotException
{
    protected CommandParsingException(string message)
        : base(message)
    {
    }

    protected CommandParsingException(
        string message,
        Exception innerException)
        : base(message, innerException)
    {
    }

    protected CommandParsingException()
    {
    }
}
