namespace rut_fitness_club.net.model;

/// <summary>
/// Тарифный план: клиентский тариф или служебный тариф тренера.
/// </summary>
public class SubscriptionPlan
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string PlanType { get; set; } = "Client";
    public decimal Price { get; set; }
    public int? DurationDays { get; set; }
    public int? VisitLimit { get; set; }
    public bool AllowsGroupTraining { get; set; }
    public string Description { get; set; } = string.Empty;
}
