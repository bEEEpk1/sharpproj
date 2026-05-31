using rut_fitness_club.net.dto.request;
using rut_fitness_club.net.dto.response;
using rut_fitness_club.net.model;

namespace rut_fitness_club.net.interfaces;

public interface IClientService
{
    Task<IReadOnlyList<Client>> GetAllAsync();
    Task<Client?> GetByIdAsync(Guid id);
    Task<ClientProfileResponse?> GetProfileAsync(Guid id);
    Task<Client> CreateAsync(CreateClientRequest request);
    Task<Client?> UpdateAsync(Guid id, UpdateClientRequest request);
    Task<bool> DeleteAsync(Guid id);
}
