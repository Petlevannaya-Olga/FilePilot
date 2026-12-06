namespace FilePilot.Core.Exceptions;

public sealed class UnsupportedFileSystemException(
    string message,
    Exception? innerException)
    : FilePilotException(message, innerException)
{
    public UnsupportedFileSystemException(string message)
        : this(message, null)
    {
    }
}
