using rut_fitness_club.net.dto.request;
using rut_fitness_club.net.model;

namespace rut_fitness_club.net.interfaces;

public interface IBandService
{
    Task<IReadOnlyList<Band>> GetAllAsync();
    Task<Band?> GetByIdAsync(Guid id);
    Task<Band> CreateAsync(CreateBandRequest request);
    Task<Band?> UpdateAsync(Guid id, UpdateBandRequest request);
    Task<bool> DeleteAsync(Guid id);
    Task<Band?> AssignAsync(Guid id, AssignBandRequest request);
    Task<Band?> BlockAsync(Guid id);
}
