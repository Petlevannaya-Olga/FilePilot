namespace FilePilot.CommandLine.Exceptions;

public sealed class MissingArgumentException : CommandParsingException
{
    public MissingArgumentException(string message)
        : base(message)
    {
    }

    public MissingArgumentException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    private MissingArgumentException()
    {
    }
}
