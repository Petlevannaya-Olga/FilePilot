namespace FilePilot.Core.Exceptions;

public sealed class InvalidEntryTypeException(
    string message,
    Exception? innerException)
    : FileSystemException(message, innerException)
{
    public InvalidEntryTypeException(string message)
        : this(message, null)
    {
    }
}
