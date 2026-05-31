namespace rut_fitness_club.net.model;

/// <summary>
/// Клиент фитнес-клуба.
/// </summary>
public class Client
{
    public Guid Id { get; set; }
    public string LastName { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }
    public string Gender { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime JoinedAtUtc { get; set; }
    public string Status { get; set; } = "Active";
}
