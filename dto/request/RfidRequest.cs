namespace rut_fitness_club.net.dto.request;

public record RfidRequest
{
    public string RfidUid { get; init; } = string.Empty;
}
