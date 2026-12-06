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
        var requiredDirectories = new List<AbsoluteVirtualPath>();

        if (!path.IsAbsolute)
        {
            segments.AddRange(currentDirectory.Value.Split('/', StringSplitOptions.RemoveEmptyEntries));
        }

        foreach (var segment in path.Value.Split('/', StringSplitOptions.RemoveEmptyEntries))
        {
            switch (segment)
            {
                case ".":
                    AddRequirement(requiredDirectories, AbsoluteVirtualPath.FromNormalizedSegments(segments));
                    break;

                case "..":
                    if (segments.Count == 0)
                    {
                        throw new PathOutsideRootException($"Путь '{path.Value}' выходит за корень подключения.");
                    }

                    AddRequirement(requiredDirectories, AbsoluteVirtualPath.FromNormalizedSegments(segments));
                    segments.RemoveAt(segments.Count - 1);
                    break;

                default:
                    segments.Add(segment);
                    break;
            }
        }

        var target = AbsoluteVirtualPath.FromNormalizedSegments(segments);

        if (path.Value.EndsWith('/'))
            AddRequirement(requiredDirectories, target);

        return new PathResolution(target, requiredDirectories);
    }

    private static void AddRequirement(List<AbsoluteVirtualPath> directories, AbsoluteVirtualPath directory)
    {
        if (directories.Count == 0 || directories[^1] != directory)
            directories.Add(directory);
    }
}
