using FilePilot.Core.Policies.Connections;

namespace FilePilot.Infrastructure.FileSystems.Local;

public sealed class LocalFileSystemBuilder
{
    private readonly List<IConnectionAddressPolicy> _addressPolicies = [];

    private LocalFileSystemBuilder()
    {
    }

    public static LocalFileSystemBuilder Default() => new();

    public LocalFileSystemBuilder AddAddressPolicy(IConnectionAddressPolicy policy)
    {
        ArgumentNullException.ThrowIfNull(policy);

        _addressPolicies.Add(policy);
        return this;
    }

    public LocalFileSystemFactory Build() => new(_addressPolicies);
}
