using FilePilot.Core.Policies.Connections;

namespace FilePilot.Infrastructure.FileSystems.Local;

public static class LocalFileSystemBuilderExtensions
{
    public static LocalFileSystemBuilder ForbidWhitespace(
        this LocalFileSystemBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        return builder.AddAddressPolicy(new NoWhitespaceConnectionAddressPolicy());
    }

    public static LocalFileSystemBuilder ForbidCharacters(
        this LocalFileSystemBuilder builder,
        params char[] characters)
    {
        ArgumentNullException.ThrowIfNull(builder);

        return builder.AddAddressPolicy(
            new ForbiddenCharactersConnectionAddressPolicy(characters));
    }
}
