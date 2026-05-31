namespace rut_fitness_club.net.dto.response;

public record BandResponse
{
    public Guid Id { get; init; }
    public string RfidUid { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public string? HolderType { get; init; }
    public Guid? ClientId { get; init; }
    public Guid? CoachId { get; init; }
    public string? HolderName { get; init; }
    public DateTime CreatedAtUtc { get; init; }
    public DateTime? IssuedAtUtc { get; init; }
}
