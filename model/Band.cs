namespace rut_fitness_club.net.model;

/// <summary>
/// Физический RFID-браслет доступа.
/// Браслет может быть выдан либо клиенту, либо тренеру.
/// </summary>
public class Band
{
    public Guid Id { get; set; }
    public string RfidUid { get; set; } = string.Empty;
    public string Status { get; set; } = "Available";
    public string? HolderType { get; set; }
    public Guid? ClientId { get; set; }
    public Guid? CoachId { get; set; }
    public string? HolderName { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? IssuedAtUtc { get; set; }
}
