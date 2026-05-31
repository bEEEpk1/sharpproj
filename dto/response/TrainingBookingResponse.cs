namespace rut_fitness_club.net.dto.response;

public record TrainingBookingResponse
{
    public Guid Id { get; init; }
    public Guid ClientId { get; init; }
    public string ClientName { get; init; } = string.Empty;
    public Guid TrainingSessionId { get; init; }
    public string TrainingSessionName { get; init; } = string.Empty;
    public Guid ContractId { get; init; }
    public DateTime BookedAtUtc { get; init; }
    public string Status { get; init; } = string.Empty;
}
