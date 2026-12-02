namespace FilePilot.Core.Exceptions;

public sealed class InvalidConnectionAddressException : FilePilotException
{
    public InvalidConnectionAddressException(string message)
        : base(message)
    {
    }

    public InvalidConnectionAddressException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    private InvalidConnectionAddressException()
    {
    }
}
