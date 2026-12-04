namespace FilePilot.CommandLine.Exceptions;

public sealed class InvalidArgumentException : CommandParsingException
{
    public InvalidArgumentException(string message)
        : base(message)
    {
    }

    public InvalidArgumentException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    private InvalidArgumentException()
    {
    }
}
