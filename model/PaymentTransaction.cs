namespace rut_fitness_club.net.model;

/// <summary>
/// Фиктивная платежная операция. Создается при покупке клиентского абонемента.
/// </summary>
public class PaymentTransaction
{
    public Guid Id { get; set; }
    public Guid ContractId { get; set; }
    public Guid ClientId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
    public string Type { get; set; } = "MembershipPurchase";
    public decimal Amount { get; set; }
    public string Status { get; set; } = "Paid";
}
