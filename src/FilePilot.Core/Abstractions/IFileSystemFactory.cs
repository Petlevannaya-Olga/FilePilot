namespace FilePilot.Core.Abstractions;

public interface IFileSystemFactory
{
    /// <summary>
    /// Создаёт новую готовую к работе файловую систему с проверенным адресом и корнем.
    /// </summary>
    IFileSystem Create(string address);
}
