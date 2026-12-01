namespace FilePilot.Core.Paths;

public sealed class PathResolution
{
    public AbsoluteVirtualPath Target { get; }

    public IReadOnlyList<AbsoluteVirtualPath> RequiredDirectories { get; }

    internal PathResolution(AbsoluteVirtualPath target, IReadOnlyList<AbsoluteVirtualPath> requiredDirectories)
    {
        ArgumentNullException.ThrowIfNull(target);
        ArgumentNullException.ThrowIfNull(requiredDirectories);

        Target = target;
        RequiredDirectories = requiredDirectories.Count == 0
            ? Array.Empty<AbsoluteVirtualPath>()
            : Array.AsReadOnly(requiredDirectories.ToArray());
    }
}
