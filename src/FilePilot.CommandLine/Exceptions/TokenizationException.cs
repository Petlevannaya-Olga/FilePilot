namespace FilePilot.CommandLine.Exceptions;

public sealed class TokenizationException : CommandParsingException
{
    public TokenizationException(string message)
        : base(message)
    {
    }

    public TokenizationException(
        string message,
        Exception innerException)
        : base(message, innerException)
    {
    }

    private TokenizationException()
    {
    }
}
