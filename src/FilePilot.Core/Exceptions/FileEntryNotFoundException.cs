namespace FilePilot.Core.Exceptions;

public sealed class FileEntryNotFoundException : FileSystemException
{
    public FileEntryNotFoundException(string message)
        : base(message)
    {
    }

    public FileEntryNotFoundException(
        string message,
        Exception innerException)
        : base(message, innerException)
    {
    }

    private FileEntryNotFoundException()
    {
    }
}
