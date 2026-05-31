using rut_fitness_club.net.dto.request;
using rut_fitness_club.net.model;

namespace rut_fitness_club.net.interfaces;

public interface IAccessContractService
{
    Task<IReadOnlyList<AccessContract>> GetAllAsync();
    Task<AccessContract?> GetByIdAsync(Guid id);
    Task<AccessContract> CreateAsync(CreateAccessContractRequest request);
    Task<AccessContract?> FreezeAsync(Guid id, FreezeContractRequest request);
    Task<AccessContract?> UnfreezeAsync(Guid id);
    Task<bool> CancelAsync(Guid id);
}
