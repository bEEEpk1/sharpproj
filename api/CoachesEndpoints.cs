using rut_fitness_club.net.dto;
using rut_fitness_club.net.dto.request;
using rut_fitness_club.net.dto.response;
using rut_fitness_club.net.interfaces;

namespace rut_fitness_club.net.api;

public static class CoachesEndpoints
{
    public static RouteGroupBuilder MapCoachesEndpoints(this RouteGroupBuilder api)
    {
        var group = api.MapGroup("/coaches").WithTags("Coaches");

        group.MapGet("/", async (ICoachService coaches, IMapper mapper) =>
            Results.Ok((await coaches.GetAllAsync()).Select(mapper.Map)))
            .WithSummary("Получить список тренеров")
            .Produces<IEnumerable<CoachResponse>>(StatusCodes.Status200OK);

        group.MapGet("/{coachId:guid}", async (Guid coachId, ICoachService coaches, IMapper mapper) =>
        {
            var coach = await coaches.GetByIdAsync(coachId);
            return coach is null
                ? Results.NotFound(new ErrorResponse { Message = "Тренер не найден." })
                : Results.Ok(mapper.Map(coach));
        })
        .WithSummary("Получить тренера по идентификатору")
        .Produces<CoachResponse>(StatusCodes.Status200OK)
        .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapPost("/", async (CreateCoachRequest request, ICoachService coaches, IMapper mapper) =>
        {
            try
            {
                var coach = await coaches.CreateAsync(request);
                return Results.Created($"/api/coaches/{coach.Id}", mapper.Map(coach));
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or KeyNotFoundException)
            {
                return EndpointErrors.ToProblemResult(ex);
            }
        })
        .WithSummary("Создать тренера")
        .Produces<CoachResponse>(StatusCodes.Status201Created)
        .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);

        group.MapPut("/{coachId:guid}", async (Guid coachId, UpdateCoachRequest request, ICoachService coaches, IMapper mapper) =>
        {
            try
            {
                var coach = await coaches.UpdateAsync(coachId, request);
                return coach is null
                    ? Results.NotFound(new ErrorResponse { Message = "Тренер не найден." })
                    : Results.Ok(mapper.Map(coach));
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or KeyNotFoundException)
            {
                return EndpointErrors.ToProblemResult(ex);
            }
        })
        .WithSummary("Изменить тренера")
        .Produces<CoachResponse>(StatusCodes.Status200OK)
        .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
        .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapPost("/{coachId:guid}/dismiss", async (Guid coachId, ICoachService coaches, IMapper mapper) =>
        {
            try
            {
                var coach = await coaches.DismissAsync(coachId);
                return coach is null
                    ? Results.NotFound(new ErrorResponse { Message = "Тренер не найден." })
                    : Results.Ok(mapper.Map(coach));
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or KeyNotFoundException)
            {
                return EndpointErrors.ToProblemResult(ex);
            }
        })
        .WithSummary("Уволить тренера")
        .WithDescription("Переводит тренера в Fired, отменяет служебный доступ и блокирует его активный браслет.")
        .Produces<CoachResponse>(StatusCodes.Status200OK)
        .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
        .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapDelete("/{coachId:guid}", async (Guid coachId, ICoachService coaches) =>
        {
            try
            {
                var deleted = await coaches.DeleteAsync(coachId);
                return deleted
                    ? Results.NoContent()
                    : Results.NotFound(new ErrorResponse { Message = "Тренер не найден." });
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or KeyNotFoundException)
            {
                return EndpointErrors.ToProblemResult(ex);
            }
        })
        .WithSummary("Удалить тренера")
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
        .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        return api;
    }
}
