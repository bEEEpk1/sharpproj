namespace rut_fitness_club.net.dto.request;

public record CreateAccessContractRequest
{
    public Guid? Id { get; init; }
    public string HolderType { get; init; } = string.Empty;
    public Guid HolderId { get; init; }
    public Guid PlanId { get; init; }
    public DateTime StartDateUtc { get; init; }
}
