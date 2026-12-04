namespace FilePilot.CommandLine.Exceptions;

public sealed class UnexpectedArgumentException : CommandParsingException
{
    public UnexpectedArgumentException(string message)
        : base(message)
    {
    }

    public UnexpectedArgumentException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    private UnexpectedArgumentException()
    {
    }
}
