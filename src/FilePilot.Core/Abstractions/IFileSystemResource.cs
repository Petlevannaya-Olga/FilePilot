namespace FilePilot.Core.Abstractions;

// Разделение ответственности и управления временем жизни объекта
public interface IFileSystemResource : IFileSystem, IDisposable;