namespace FilePilot.Core.Exceptions;

public abstract class FileSystemException : FilePilotException
{
    protected FileSystemException(string message)
        : base(message)
    {
    }

    protected FileSystemException(
        string message,
        Exception? innerException)
        : base(message, innerException)
    {
    }

    protected FileSystemException()
    {
    }
}
