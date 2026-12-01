namespace FilePilot.Core.Exceptions;

public sealed class LinkNotAllowedException : FileSystemException
{
    public LinkNotAllowedException(string message)
        : base(message)
    {
    }

    public LinkNotAllowedException(
        string message,
        Exception innerException)
        : base(message, innerException)
    {
    }

    private LinkNotAllowedException()
    {
    }
}
