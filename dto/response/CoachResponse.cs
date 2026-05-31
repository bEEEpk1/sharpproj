namespace rut_fitness_club.net.dto.response;

public record CoachResponse
{
    public Guid Id { get; init; }
    public string LastName { get; init; } = string.Empty;
    public string FirstName { get; init; } = string.Empty;
    public string Specialization { get; init; } = string.Empty;
    public string Phone { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public DateTime JoinedAtUtc { get; init; }
    public string Status { get; init; } = string.Empty;
}
