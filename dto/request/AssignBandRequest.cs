namespace rut_fitness_club.net.dto.request;

public record AssignBandRequest
{
    public string HolderType { get; init; } = string.Empty;
    public Guid HolderId { get; init; }
}
