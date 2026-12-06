namespace FilePilot.Core.Exceptions;

public sealed class LinkNotAllowedException(
    string message,
    Exception? innerException)
    : FileSystemException(message, innerException)
{
    public LinkNotAllowedException(string message)
        : this(message, null)
    {
    }
}
