namespace rut_fitness_club.net.model;

/// <summary>
/// Договор доступа: клиентский абонемент или служебный доступ тренера.
/// </summary>
public class AccessContract
{
    public Guid Id { get; set; }
    public string HolderType { get; set; } = string.Empty;
    public Guid? ClientId { get; set; }
    public Guid? CoachId { get; set; }
    public string HolderName { get; set; } = string.Empty;
    public Guid PlanId { get; set; }
    public string PlanName { get; set; } = string.Empty;
    public DateTime StartDateUtc { get; set; }
    public DateTime? EndDateUtc { get; set; }
    public string Status { get; set; } = "Active";
    public int? RemainingVisits { get; set; }
    public decimal PriceSnapshot { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public bool FreeFreezeUsed { get; set; }
    public DateTime? FrozenFromUtc { get; set; }
    public DateTime? FrozenUntilUtc { get; set; }
    public int FrozenDaysTotal { get; set; }
}
