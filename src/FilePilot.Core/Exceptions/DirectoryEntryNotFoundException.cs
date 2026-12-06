namespace FilePilot.Core.Exceptions;

public sealed class DirectoryEntryNotFoundException(
    string message,
    Exception? innerException)
    : FileSystemException(message, innerException)
{
    public DirectoryEntryNotFoundException(string message)
        : this(message, null)
    {
    }
}
