namespace FilePilot.Core.Exceptions;

public sealed class AccessDeniedException : FileSystemException
{
    public AccessDeniedException(string message)
        : base(message)
    {
    }

    public AccessDeniedException(
        string message,
        Exception innerException)
        : base(message, innerException)
    {
    }

    private AccessDeniedException()
    {
    }
}
