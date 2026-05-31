namespace rut_fitness_club.net.dto.response;

public record TrainingSessionResponse
{
    public Guid Id { get; init; }
    public Guid CoachId { get; init; }
    public string CoachName { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string TrainingType { get; init; } = string.Empty;
    public DateTime StartsAtUtc { get; init; }
    public int DurationMinutes { get; init; }
    public int Capacity { get; init; }
    public int AvailableSlots { get; init; }
    public string Status { get; init; } = string.Empty;
}
