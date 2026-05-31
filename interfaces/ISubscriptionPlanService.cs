using rut_fitness_club.net.dto.request;
using rut_fitness_club.net.model;

namespace rut_fitness_club.net.interfaces;

public interface ISubscriptionPlanService
{
    Task<IReadOnlyList<SubscriptionPlan>> GetAllAsync();
    Task<SubscriptionPlan?> GetByIdAsync(Guid id);
    Task<SubscriptionPlan> CreateAsync(CreateSubscriptionPlanRequest request);
    Task<SubscriptionPlan?> UpdateAsync(Guid id, UpdateSubscriptionPlanRequest request);
    Task<bool> DeleteAsync(Guid id);
}
