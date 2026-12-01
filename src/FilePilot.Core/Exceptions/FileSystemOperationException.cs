namespace FilePilot.Core.Exceptions;

public sealed class FileSystemOperationException : FileSystemException
{
    public FileSystemOperationException(string message)
        : base(message)
    {
    }

    public FileSystemOperationException(
        string message,
        Exception innerException)
        : base(message, innerException)
    {
    }

    private FileSystemOperationException()
    {
    }
}
