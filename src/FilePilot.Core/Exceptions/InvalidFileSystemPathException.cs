namespace FilePilot.Core.Exceptions;

public sealed class InvalidFileSystemPathException(
    string message,
    Exception? innerException)
    : FileSystemException(message, innerException)
{
    public InvalidFileSystemPathException(string message)
        : this(message, null)
    {
    }
}
