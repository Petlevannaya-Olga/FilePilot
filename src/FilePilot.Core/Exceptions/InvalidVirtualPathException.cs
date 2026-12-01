namespace FilePilot.Core.Exceptions;

public sealed class InvalidVirtualPathException(string message) : FilePilotException(message);
