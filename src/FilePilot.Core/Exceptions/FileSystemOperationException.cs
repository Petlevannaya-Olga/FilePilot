namespace FilePilot.Core.Exceptions;

public sealed class FileSystemOperationException(
    string message,
    Exception? innerException = null)
    : FileSystemException(message, innerException);