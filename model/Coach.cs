namespace rut_fitness_club.net.model;

/// <summary>
/// Тренер клуба. Может иметь служебный браслет и бессрочный служебный доступ.
/// </summary>
public class Coach
{
    public Guid Id { get; set; }
    public string LastName { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime JoinedAtUtc { get; set; }
    public string Status { get; set; } = "Active";
}
