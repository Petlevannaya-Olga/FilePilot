namespace FilePilot.Core.Exceptions;

public sealed class InvalidFileNameException(string message) : FilePilotException(message);
