namespace FilePilot.Core.Exceptions;

public sealed class PathOutsideRootException(string message) : FilePilotException(message);
