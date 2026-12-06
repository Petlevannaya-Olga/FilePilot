namespace FilePilot.Core.Exceptions;

public abstract class FilePilotException : Exception
{
    protected FilePilotException(string message)
        : base(message)
    {
    }

    protected FilePilotException(
        string message,
        Exception? innerException)
        : base(message, innerException)
    {
    }

    protected FilePilotException()
    {
    }
}
