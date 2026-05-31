using rut_fitness_club.net.dto.request;
using rut_fitness_club.net.model;

namespace rut_fitness_club.net.interfaces;

public interface ITrainingBookingService
{
    Task<IReadOnlyList<TrainingBooking>> GetAllAsync();
    Task<TrainingBooking?> GetByIdAsync(Guid id);
    Task<TrainingBooking> CreateAsync(CreateTrainingBookingRequest request);
    Task<TrainingBooking?> CancelAsync(Guid id);
}
