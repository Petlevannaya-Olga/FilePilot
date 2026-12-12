namespace FilePilot.Core.Exceptions;

public sealed class UnsupportedFileSystemException(
    string message,
    Exception? innerException = null)
    : FilePilotException(message, innerException);