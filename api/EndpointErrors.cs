using rut_fitness_club.net.dto.response;

namespace rut_fitness_club.net.api;

public static class EndpointErrors
{
    public static IResult ToProblemResult(Exception ex)
        => ex is KeyNotFoundException
            ? Results.NotFound(new ErrorResponse { Message = ex.Message })
            : Results.BadRequest(new ErrorResponse { Message = ex.Message });
}
