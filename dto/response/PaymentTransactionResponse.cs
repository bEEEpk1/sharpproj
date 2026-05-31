namespace rut_fitness_club.net.dto.response;

public record PaymentTransactionResponse
{
    public Guid Id { get; init; }
    public Guid ContractId { get; init; }
    public Guid ClientId { get; init; }
    public string ClientName { get; init; } = string.Empty;
    public DateTime CreatedAtUtc { get; init; }
    public string Type { get; init; } = string.Empty;
    public decimal Amount { get; init; }
    public string Status { get; init; } = string.Empty;
}
