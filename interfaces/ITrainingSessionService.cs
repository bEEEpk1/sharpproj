using rut_fitness_club.net.dto.request;
using rut_fitness_club.net.model;

namespace rut_fitness_club.net.interfaces;

public interface ITrainingSessionService
{
    Task<IReadOnlyList<TrainingSession>> GetAllAsync();
    Task<TrainingSession?> GetByIdAsync(Guid id);
    Task<TrainingSession> CreateAsync(CreateTrainingSessionRequest request);
    Task<TrainingSession?> UpdateAsync(Guid id, UpdateTrainingSessionRequest request);
    Task<bool> DeleteAsync(Guid id);
}
