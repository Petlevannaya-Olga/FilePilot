using FilePilot.Core.Exceptions;

namespace FilePilot.Core.Policies.Connections;

public sealed class NoWhitespaceConnectionAddressPolicy : IConnectionAddressPolicy
{
    public void Validate(string address)
    {
        ArgumentNullException.ThrowIfNull(address);

        if (address.Any(char.IsWhiteSpace))
        {
            throw new InvalidConnectionAddressException(
                "Адрес подключения не должен содержать пробельные символы.");
        }
    }
}
