using FilePilot.Core.Policies.Connections;

namespace FilePilot.Infrastructure.FileSystems.Local;

public sealed class LocalFileSystemBuilder
{
    private readonly List<IConnectionAddressPolicy> _addressPolicies = [];

    public LocalFileSystemBuilder AddAddressPolicy(IConnectionAddressPolicy policy)
    {
        ArgumentNullException.ThrowIfNull(policy);

        _addressPolicies.Add(policy);
        return this;
    }

    public LocalFileSystemBuilder ForbidWhitespace() =>
        AddAddressPolicy(new NoWhitespaceConnectionAddressPolicy());

    public LocalFileSystemBuilder ForbidCharacters(params char[] characters) =>
        AddAddressPolicy(new ForbiddenCharactersConnectionAddressPolicy(characters));

    public LocalFileSystemFactory Build() => new(_addressPolicies);
}
