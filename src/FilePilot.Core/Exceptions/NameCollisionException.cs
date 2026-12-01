namespace FilePilot.Core.Exceptions;

public sealed class NameCollisionException : FileSystemException
{
    public NameCollisionException(string message)
        : base(message)
    {
    }

    public NameCollisionException(
        string message,
        Exception innerException)
        : base(message, innerException)
    {
    }

    private NameCollisionException()
    {
    }
}
