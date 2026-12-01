namespace FilePilot.Core.Exceptions;

public sealed class InvalidFileSystemPathException : FileSystemException
{
    public InvalidFileSystemPathException(string message)
        : base(message)
    {
    }

    public InvalidFileSystemPathException(
        string message,
        Exception innerException)
        : base(message, innerException)
    {
    }

    private InvalidFileSystemPathException()
    {
    }
}
