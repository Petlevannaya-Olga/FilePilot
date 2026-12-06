using FilePilot.Core.Abstractions;
using FilePilot.Core.Exceptions;

namespace FilePilot.Core.Connections;

public sealed class FileSystemFactoryRegistry
{
    private readonly Dictionary<string, IFileSystemFactory> _factories =
        new(StringComparer.Ordinal);

    public FileSystemFactoryRegistry Register(string mode, IFileSystemFactory factory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(mode);
        ArgumentNullException.ThrowIfNull(factory);

        if (!_factories.TryAdd(mode, factory))
        {
            throw new ArgumentException(
                $"Режим '{mode}' уже зарегистрирован.", nameof(mode));
        }

        return this;
    }

    public IFileSystemFactory Get(string mode)
    {
        if (string.IsNullOrWhiteSpace(mode))
        {
            throw new UnsupportedFileSystemException("Режим файловой системы не указан.");
        }

        return _factories.TryGetValue(mode, out var factory)
            ? factory
            : throw new UnsupportedFileSystemException(
                $"Неизвестный режим файловой системы: '{mode}'.");
    }
}
