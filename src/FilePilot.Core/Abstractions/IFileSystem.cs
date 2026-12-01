using FilePilot.Core.FileSystems;
using FilePilot.Core.Paths;

namespace FilePilot.Core.Abstractions;

/// <summary>
/// Контракт выполнения файловых операций без управления временем жизни.
/// </summary>
public interface IFileSystem
{
    /// <summary>
    /// Проверяет, что указанный каталог существует и допустим для перехода.
    /// </summary>
    void EnsureDirectoryExists(AbsoluteVirtualPath path);

    /// <summary>
    /// Лениво перечисляет непосредственные дочерние элементы каталога,
    /// без рекурсивного обхода, кэширования и перехода по ссылкам.
    /// Каталог должен существовать и быть доступен, даже если он пуст.
    /// </summary>
    IEnumerable<FileSystemEntry> EnumerateEntries(AbsoluteVirtualPath directory);

    /// <summary>
    /// Открывает читаемый поток обычного файла без загрузки всего файла в память.
    /// </summary>
    Stream OpenRead(AbsoluteVirtualPath path);

    /// <summary>
    /// Копирует обычный файл по полному пути назначения.
    /// </summary>
    void CopyFile(AbsoluteVirtualPath source, AbsoluteVirtualPath destination);

    /// <summary>
    /// Перемещает или переименовывает обычный файл по полному пути назначения.
    /// </summary>
    void MoveFile(AbsoluteVirtualPath source, AbsoluteVirtualPath destination);

    /// <summary>
    /// Удаляет обычный файл. Отсутствие файла является ошибкой.
    /// </summary>
    void DeleteFile(AbsoluteVirtualPath path);
}
