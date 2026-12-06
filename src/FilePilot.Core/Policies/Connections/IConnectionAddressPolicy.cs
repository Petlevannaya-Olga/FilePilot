using FilePilot.Core.Exceptions;

namespace FilePilot.Core.Policies.Connections;

/// <summary>
/// Дополнительное ограничение исходного адреса подключения до его нормализации.
/// </summary>
public interface IConnectionAddressPolicy
{
    void Validate(string address);
}
