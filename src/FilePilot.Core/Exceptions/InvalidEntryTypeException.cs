namespace FilePilot.Core.Exceptions;

public sealed class InvalidEntryTypeException : FileSystemException
{
    public InvalidEntryTypeException(string message)
        : base(message)
    {
    }

    public InvalidEntryTypeException(
        string message,
        Exception innerException)
        : base(message, innerException)
    {
    }

    private InvalidEntryTypeException()
    {
    }
}
