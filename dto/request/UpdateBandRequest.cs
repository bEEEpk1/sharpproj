namespace rut_fitness_club.net.dto.request;

public record UpdateBandRequest
{
    public string RfidUid { get; init; } = string.Empty;
    public string Status { get; init; } = "Available";
}
