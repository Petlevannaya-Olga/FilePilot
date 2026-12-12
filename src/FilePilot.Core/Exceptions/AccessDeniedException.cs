namespace FilePilot.Core.Exceptions;

public sealed class AccessDeniedException(
    string message,
    Exception? innerException = null)
    : FileSystemException(message, innerException);