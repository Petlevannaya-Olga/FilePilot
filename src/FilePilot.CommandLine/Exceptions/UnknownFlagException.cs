namespace FilePilot.CommandLine.Exceptions;

public sealed class UnknownFlagException : CommandParsingException
{
    public UnknownFlagException(string message)
        : base(message)
    {
    }

    public UnknownFlagException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    private UnknownFlagException()
    {
    }
}
