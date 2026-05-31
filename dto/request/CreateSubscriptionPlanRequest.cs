namespace rut_fitness_club.net.dto.request;

public record CreateSubscriptionPlanRequest
{
    public Guid? Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string PlanType { get; init; } = "Client";
    public decimal Price { get; init; }
    public int? DurationDays { get; init; }
    public int? VisitLimit { get; init; }
    public bool AllowsGroupTraining { get; init; }
    public string Description { get; init; } = string.Empty;
}
