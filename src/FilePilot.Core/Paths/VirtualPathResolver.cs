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
            if (segment == ".")
            {
                AddRequirement(requiredDirectories, BuildPath(segments));
            }
            else if (segment == "..")
            {
                if (segments.Count == 0)
                {
                    throw new PathOutsideRootException(
                        $"Путь '{path.Value}' выходит за корень подключения.");
                }

                AddRequirement(requiredDirectories, BuildPath(segments));
                segments.RemoveAt(segments.Count - 1);
            }
            else
            {
                segments.Add(segment);
            }
        }

        var target = BuildPath(segments);

        if (path.Value.EndsWith('/'))
            AddRequirement(requiredDirectories, target);

        return new PathResolution(target, requiredDirectories);
    }

    private static void AddRequirement(
        List<AbsoluteVirtualPath> directories, AbsoluteVirtualPath directory)
    {
        if (directories.Count == 0 || directories[^1] != directory)
            directories.Add(directory);
    }

    private static AbsoluteVirtualPath BuildPath(List<string> segments)
    {
        return segments.Count == 0
            ? AbsoluteVirtualPath.Root
            : AbsoluteVirtualPath.Parse("/" + string.Join('/', segments));
    }
}
