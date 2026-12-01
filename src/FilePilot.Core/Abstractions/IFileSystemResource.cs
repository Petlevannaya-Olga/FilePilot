namespace FilePilot.Core.Abstractions;

/// <summary>
/// Файловая система, временем жизни которой управляет её владелец.
/// Потребителям файловых операций передаётся только IFileSystem.
/// </summary>
public interface IFileSystemResource : IFileSystem, IDisposable
{
}
