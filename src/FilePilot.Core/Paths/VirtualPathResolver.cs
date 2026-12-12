using FilePilot.Core.Exceptions;

namespace FilePilot.Core.Paths;

/// <summary>
/// Определяет, куда ведёт указанный пользователем путь, не позволяет выйти за корень подключения и
/// запоминает каталоги, которые необходимо проверить при переходе.
/// </summary>
public static class VirtualPathResolver
{
    public static PathResolution Resolve(
        VirtualPath path,
        AbsoluteVirtualPath currentDirectory)
    {
        ArgumentNullException.ThrowIfNull(path);
        ArgumentNullException.ThrowIfNull(currentDirectory);

        // Сегменты, из которых будет построен абсолютный путь.
        // Например, /home/documents: ["home", "documents"].
        var segments = new List<string>();

        // Каталоги, существование которых необходимо
        // проверить при последующей работе с файловой системой.
        var requiredDirectories = new List<AbsoluteVirtualPath>();

        // Если путь относительный, начинаем построение абсолютного пути с текущего каталога.
        // Если путь абсолютный — начинаем с корня.
        if (!path.IsAbsolute)
        {
            segments.AddRange(currentDirectory.Value.Split('/', StringSplitOptions.RemoveEmptyEntries));
        }

        // Разбиваем путь на отдельные сегменты.
        // Пустые сегменты, образованные разделителями, игнорируются.
        foreach (var segment in path.Value.Split('/', StringSplitOptions.RemoveEmptyEntries))
        {
            switch (segment)
            {
                case ".":
                    // Точка означает текущий каталог.
                    // Путь не изменяется, но каталог, на который указывает точка, должен существовать.
                    AddRequirement(
                        requiredDirectories,
                        AbsoluteVirtualPath.FromNormalizedSegments(segments));

                    break;

                case "..":
                    // Две точки означают переход в родительский каталог.

                    // Если сегментов нет, мы уже находимся в корне подключения.
                    // Подниматься выше корня запрещено.
                    if (segments.Count == 0)
                    {
                        throw new PathOutsideRootException(
                            $"Путь '{path.Value}' выходит за корень подключения.");
                    }

                    // Перед переходом в родительский каталог запоминаем каталог, из которого выполняется переход.
                    // Он должен существовать.
                    AddRequirement(
                        requiredDirectories,
                        AbsoluteVirtualPath.FromNormalizedSegments(segments));

                    // Удаляем последний сегмент, тем самым переходя на уровень выше.
                    segments.RemoveAt(segments.Count - 1);

                    break;

                default:
                    // Обычное имя файла или каталога.
                    // Добавляем его к строящемуся пути.
                    segments.Add(segment);

                    break;
            }
        }

        // Формируем итоговый абсолютный нормализованный путь.
        var target = AbsoluteVirtualPath.FromNormalizedSegments(segments);

        // Завершающий символ '/' означает, что итоговый путь должен указывать на каталог.
        if (path.Value.EndsWith('/'))
            AddRequirement(requiredDirectories, target);

        // Возвращаем результат разрешения пути:
        // 1. Итоговый абсолютный путь.
        // 2. Каталоги, существование которых нужно проверить.
        return new PathResolution(target, requiredDirectories);
    }

    private static void AddRequirement(
        List<AbsoluteVirtualPath> directories,
        AbsoluteVirtualPath directory)
    {
        // Добавляем каталог, если список пока пуст или последний добавленный каталог отличается от текущего.
        // Это исключает последовательные дубликаты.
        if (directories.Count == 0 || directories[^1] != directory)
            directories.Add(directory);
    }
}
