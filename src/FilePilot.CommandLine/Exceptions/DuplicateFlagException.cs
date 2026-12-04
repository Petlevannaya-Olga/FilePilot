namespace FilePilot.CommandLine.Exceptions;

public sealed class DuplicateFlagException : CommandParsingException
{
    public DuplicateFlagException(string message)
        : base(message)
    {
    }

    public DuplicateFlagException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    private DuplicateFlagException()
    {
    }
}
