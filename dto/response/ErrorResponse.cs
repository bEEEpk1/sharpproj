namespace rut_fitness_club.net.dto.response;

public record ErrorResponse
{
    public string Message { get; init; } = string.Empty;
}
