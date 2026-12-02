namespace FilePilot.Core.Paths;

public sealed class PathResolution
{
    public AbsoluteVirtualPath Target { get; }

    public IReadOnlyList<AbsoluteVirtualPath> RequiredDirectories { get; }

    // Резолвер передаёт владение списком и больше его не изменяет.
    internal PathResolution(AbsoluteVirtualPath target, List<AbsoluteVirtualPath> requiredDirectories)
    {
        Target = target;
        RequiredDirectories = requiredDirectories.Count == 0
            ? Array.Empty<AbsoluteVirtualPath>()
            : requiredDirectories.AsReadOnly();
    }
}
