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

        var segments = new List<string>();
        List<AbsoluteVirtualPath>? requiredDirectories = null;

        if (!path.IsAbsolute && !currentDirectory.IsRoot)
        {
            segments.AddRange(currentDirectory.Value.Split('/', StringSplitOptions.RemoveEmptyEntries));
        }

        foreach (var segment in path.Value.Split('/', StringSplitOptions.RemoveEmptyEntries))
        {
            if (string.Equals(segment, ".", StringComparison.OrdinalIgnoreCase))
            {
                AddRequirement(BuildPath(segments));
                continue;
            }

            if (string.Equals(segment, "..", StringComparison.OrdinalIgnoreCase))
            {
                if (segments.Count == 0)
                {
                    throw new PathOutsideRootException(
                        $"Путь '{path.Value}' выходит за корень подключения.");
                }

                AddRequirement(BuildPath(segments));
                segments.RemoveAt(segments.Count - 1);
                continue;
            }

            segments.Add(segment);
        }

        var target = BuildPath(segments);

        if (path.Value.EndsWith('/'))
        {
            AddRequirement(target);
        }

        return new PathResolution(
            target,
            requiredDirectories is null
                ? Array.Empty<AbsoluteVirtualPath>()
                : requiredDirectories);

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