namespace FilePilot.Core.Exceptions;

public sealed class NotConnectedException : FilePilotException
{
    public NotConnectedException(string message)
        : base(message)
    {
    }

    public NotConnectedException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    private NotConnectedException() 
    {
    }
}
