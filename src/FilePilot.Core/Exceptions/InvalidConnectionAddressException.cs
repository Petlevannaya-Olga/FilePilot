namespace FilePilot.Core.Exceptions;

public sealed class InvalidConnectionAddressException(
    string message,
    Exception? innerException = null)
    : FilePilotException(message, innerException);