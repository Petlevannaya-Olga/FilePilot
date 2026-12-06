using FilePilot.Core.Exceptions;

namespace FilePilot.Core.Policies.Connections;

public sealed class ForbiddenCharactersConnectionAddressPolicy : IConnectionAddressPolicy
{
    private readonly char[] _characters;

    public ForbiddenCharactersConnectionAddressPolicy(params char[] characters)
    {
        ArgumentNullException.ThrowIfNull(characters);

        _characters = characters.ToArray();
    }

    public void Validate(string address)
    {
        ArgumentNullException.ThrowIfNull(address);

        var index = address.IndexOfAny(_characters);

        if (index >= 0)
        {
            throw new InvalidConnectionAddressException(
                $"Адрес подключения содержит запрещённый символ '{address[index]}'.");
        }
    }
}
