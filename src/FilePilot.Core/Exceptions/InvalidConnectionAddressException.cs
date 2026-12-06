namespace FilePilot.Core.Exceptions;

public sealed class InvalidConnectionAddressException(
    string message,
    Exception? innerException)
    : FilePilotException(message, innerException)
{
    public InvalidConnectionAddressException(string message)
        : this(message, null)
    {
    }
}
