namespace rut_fitness_club.net.model;

/// <summary>
/// Групповая тренировка в расписании клуба.
/// </summary>
public class TrainingSession
{
    public Guid Id { get; set; }
    public Guid CoachId { get; set; }
    public string CoachName { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string TrainingType { get; set; } = string.Empty;
    public DateTime StartsAtUtc { get; set; }
    public int DurationMinutes { get; set; }
    public int Capacity { get; set; }
    public int AvailableSlots { get; set; }
    public string Status { get; set; } = "Scheduled";
}
