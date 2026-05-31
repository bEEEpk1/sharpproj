namespace rut_fitness_club.net.dto.response;

public record VisitSessionResponse
{
    public Guid Id { get; init; }
    public string HolderType { get; init; } = string.Empty;
    public Guid? ClientId { get; init; }
    public Guid? CoachId { get; init; }
    public string HolderName { get; init; } = string.Empty;
    public Guid BandId { get; init; }
    public string RfidUid { get; init; } = string.Empty;
    public Guid ContractId { get; init; }
    public DateTime CheckInAtUtc { get; init; }
    public DateTime? CheckOutAtUtc { get; init; }
    public int? DurationMinutes { get; init; }
    public string Status { get; init; } = string.Empty;
}
