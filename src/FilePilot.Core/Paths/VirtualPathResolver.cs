using FilePilot.Core.Exceptions;

namespace FilePilot.Core.Paths;

public static class VirtualPathResolver
{
    public static AbsoluteVirtualPath Resolve(
        VirtualPath path,
        AbsoluteVirtualPath currentDirectory)
    {
        ArgumentNullException.ThrowIfNull(path);
        ArgumentNullException.ThrowIfNull(currentDirectory);

        var segments = new List<string>();

        if (!path.IsAbsolute && !currentDirectory.IsRoot)
        {
            segments.AddRange(currentDirectory.Value.Split('/', StringSplitOptions.RemoveEmptyEntries));
        }

        foreach (var segment in path.Value.Split('/', StringSplitOptions.RemoveEmptyEntries))
        {
            if (string.Equals(segment, ".", StringComparison.Ordinal))
            {
                continue;
            }

            if (string.Equals(segment, "..", StringComparison.Ordinal))
            {
                if (segments.Count == 0)
                {
                    throw new PathOutsideRootException(
                        $"Путь '{path.Value}' выходит за корень подключения.");
                }

                segments.RemoveAt(segments.Count - 1);
                continue;
            }

            segments.Add(segment);
        }

        if (segments.Count == 0)
        {
            return AbsoluteVirtualPath.Root;
        }

        var value = "/" + string.Join('/', segments);

        return AbsoluteVirtualPath.Parse(value);
    }
}
