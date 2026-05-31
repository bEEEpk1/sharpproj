namespace rut_fitness_club.net.dto.response;

public record AccessContractResponse
{
    public Guid Id { get; init; }
    public string HolderType { get; init; } = string.Empty;
    public Guid? ClientId { get; init; }
    public Guid? CoachId { get; init; }
    public string HolderName { get; init; } = string.Empty;
    public Guid PlanId { get; init; }
    public string PlanName { get; init; } = string.Empty;
    public DateTime StartDateUtc { get; init; }
    public DateTime? EndDateUtc { get; init; }
    public string Status { get; init; } = string.Empty;
    public int? RemainingVisits { get; init; }
    public decimal PriceSnapshot { get; init; }
    public DateTime CreatedAtUtc { get; init; }
    public bool FreeFreezeUsed { get; init; }
    public DateTime? FrozenFromUtc { get; init; }
    public DateTime? FrozenUntilUtc { get; init; }
    public int FrozenDaysTotal { get; init; }
}
