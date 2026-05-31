namespace rut_fitness_club.net.dto.request;

public record CreateTrainingBookingRequest
{
    public Guid? Id { get; init; }
    public Guid ClientId { get; init; }
    public Guid TrainingSessionId { get; init; }
}
