namespace FilePilot.Core.Abstractions;

public interface IFileSystemFactory
{
    /// <summary>
    /// Создаёт новую готовую файловую систему и передаёт владение вызывающему коду.
    /// При неудаче фабрика сама освобождает приобретённые ресурсы.
    /// </summary>
    IFileSystemResource Create(string address);
}
