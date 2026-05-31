namespace rut_fitness_club.net.dto.request;

public record UpdateTrainingSessionRequest
{
    public Guid CoachId { get; init; }
    public string Name { get; init; } = string.Empty;
    public string TrainingType { get; init; } = string.Empty;
    public DateTime StartsAtUtc { get; init; }
    public int DurationMinutes { get; init; }
    public int Capacity { get; init; }
    public string Status { get; init; } = "Scheduled";
}
