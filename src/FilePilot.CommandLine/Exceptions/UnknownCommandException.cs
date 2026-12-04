namespace FilePilot.CommandLine.Exceptions;

public sealed class UnknownCommandException : CommandParsingException
{
    public UnknownCommandException(string message)
        : base(message)
    {
    }

    public UnknownCommandException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    private UnknownCommandException() 
    {
    }
}
