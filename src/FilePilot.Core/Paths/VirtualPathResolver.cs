using FilePilot.Core.Exceptions;

namespace FilePilot.Core.Paths;

public static class VirtualPathResolver
{
    public static PathResolution Resolve(
        VirtualPath path,
        AbsoluteVirtualPath currentDirectory)
    {
        ArgumentNullException.ThrowIfNull(path);
        ArgumentNullException.ThrowIfNull(currentDirectory);

        // Для нормализованных абсолютных путей не нужны Split, Join и повторная проверка.
        if (AbsoluteVirtualPath.TryFromNormalized(path, out var normalized))
        {
            return new PathResolution(normalized, normalized.IsRoot
                ? new[] { normalized }
                : Array.Empty<AbsoluteVirtualPath>());
        }

        var segments = new List<string>();
        List<AbsoluteVirtualPath>? requiredDirectories = null;

        AbsoluteVirtualPath? resolved = path.IsAbsolute
            ? AbsoluteVirtualPath.Root
            : currentDirectory;

        if (!path.IsAbsolute && !currentDirectory.IsRoot)
        {
            segments.AddRange(currentDirectory.Value.Split('/', StringSplitOptions.RemoveEmptyEntries));
        }

        foreach (var segment in path.Value.Split('/', StringSplitOptions.RemoveEmptyEntries))
        {
            if (segment == ".")
            {
                AddRequirement(GetCurrentPath());
                continue;
            }

            if (segment == "..")
            {
                if (segments.Count == 0)
                {
                    throw new PathOutsideRootException(
                        $"Путь '{path.Value}' выходит за корень подключения.");
                }

                AddRequirement(GetCurrentPath());
                segments.RemoveAt(segments.Count - 1);
                resolved = null;
                continue;
            }

            segments.Add(segment);
            resolved = null;
        }

        var target = GetCurrentPath();

        if (path.Value.EndsWith('/'))
        {
            AddRequirement(target);
        }

        return new PathResolution(
            target,
            requiredDirectories is null
                ? Array.Empty<AbsoluteVirtualPath>()
                : requiredDirectories);

        AbsoluteVirtualPath GetCurrentPath() => resolved ??= BuildPath(segments);

        void AddRequirement(AbsoluteVirtualPath directory)
        {
            requiredDirectories ??= [];

            if (requiredDirectories.Count == 0 || requiredDirectories[^1] != directory)
            {
                requiredDirectories.Add(directory);
            }
        }
    }

    private static AbsoluteVirtualPath BuildPath(List<string> segments)
    {
        return segments.Count == 0
            ? AbsoluteVirtualPath.Root
            : AbsoluteVirtualPath.Parse("/" + string.Join('/', segments));
    }
}
