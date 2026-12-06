namespace FilePilot.Core.Exceptions;

public sealed class AccessDeniedException(
    string message,
    Exception? innerException)
    : FileSystemException(message, innerException)
{
    public AccessDeniedException(string message)
        : this(message, null)
    {
    }
}
