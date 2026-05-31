using rut_fitness_club.net.dto.request;
using rut_fitness_club.net.model;

namespace rut_fitness_club.net.interfaces;

public interface ICoachService
{
    Task<IReadOnlyList<Coach>> GetAllAsync();
    Task<Coach?> GetByIdAsync(Guid id);
    Task<Coach> CreateAsync(CreateCoachRequest request);
    Task<Coach?> UpdateAsync(Guid id, UpdateCoachRequest request);
    Task<bool> DeleteAsync(Guid id);
    Task<Coach?> DismissAsync(Guid id);
}
