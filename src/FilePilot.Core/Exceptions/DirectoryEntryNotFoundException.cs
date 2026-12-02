namespace FilePilot.Core.Exceptions;

public sealed class DirectoryEntryNotFoundException : FileSystemException
{
    public DirectoryEntryNotFoundException(string message)
        : base(message)
    {
    }

    public DirectoryEntryNotFoundException(
        string message,
        Exception innerException)
        : base(message, innerException)
    {
    }

    private DirectoryEntryNotFoundException()
    {
    }
}
