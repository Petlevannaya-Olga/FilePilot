namespace FilePilot.Core.Exceptions;

public sealed class UnsupportedFileSystemException : FilePilotException
{
    public UnsupportedFileSystemException(string message)
        : base(message)
    {
    }

    public UnsupportedFileSystemException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    private UnsupportedFileSystemException()
    {
    }
}