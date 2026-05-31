namespace rut_fitness_club.net.dto.request;

public record CreateBandRequest
{
    public Guid? Id { get; init; }
    public string RfidUid { get; init; } = string.Empty;
}
