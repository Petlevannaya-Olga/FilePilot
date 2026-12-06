namespace FilePilot.Core.Exceptions;

public sealed class FileSystemOperationException(
    string message,
    Exception? innerException)
    : FileSystemException(message, innerException)
{
    public FileSystemOperationException(string message)
        : this(message, null)
    {
    }
}
