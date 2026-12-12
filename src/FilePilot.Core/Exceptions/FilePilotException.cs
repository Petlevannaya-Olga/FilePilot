namespace FilePilot.Core.Exceptions;

public abstract class FilePilotException(
    string message,
    Exception? innerException = null)
    : Exception(message, innerException)
{
}