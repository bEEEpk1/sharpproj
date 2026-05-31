namespace rut_fitness_club.net.model;

/// <summary>
/// Запись клиента на групповую тренировку.
/// </summary>
public class TrainingBooking
{
    public Guid Id { get; set; }
    public Guid ClientId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public Guid TrainingSessionId { get; set; }
    public string TrainingSessionName { get; set; } = string.Empty;
    public Guid ContractId { get; set; }
    public DateTime BookedAtUtc { get; set; }
    public string Status { get; set; } = "Active";
}
