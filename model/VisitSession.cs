namespace rut_fitness_club.net.model;

/// <summary>
/// Посещение клуба: вход через турникет и последующий выход.
/// </summary>
public class VisitSession
{
    public Guid Id { get; set; }
    public string HolderType { get; set; } = string.Empty;
    public Guid? ClientId { get; set; }
    public Guid? CoachId { get; set; }
    public string HolderName { get; set; } = string.Empty;
    public Guid BandId { get; set; }
    public string RfidUid { get; set; } = string.Empty;
    public Guid ContractId { get; set; }
    public DateTime CheckInAtUtc { get; set; }
    public DateTime? CheckOutAtUtc { get; set; }
    public int? DurationMinutes { get; set; }
    public string Status { get; set; } = "Open";
}
