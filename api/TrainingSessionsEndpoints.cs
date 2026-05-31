using rut_fitness_club.net.dto;
using rut_fitness_club.net.dto.request;
using rut_fitness_club.net.dto.response;
using rut_fitness_club.net.interfaces;

namespace rut_fitness_club.net.api;

public static class TrainingSessionsEndpoints
{
    public static RouteGroupBuilder MapTrainingSessionsEndpoints(this RouteGroupBuilder api)
    {
        var group = api.MapGroup("/training-sessions").WithTags("TrainingSessions");

        group.MapGet("/", async (ITrainingSessionService sessions, IMapper mapper) =>
            Results.Ok((await sessions.GetAllAsync()).Select(mapper.Map)))
            .WithSummary("Получить список тренировок")
            .Produces<IEnumerable<TrainingSessionResponse>>(StatusCodes.Status200OK);

        group.MapGet("/{sessionId:guid}", async (Guid sessionId, ITrainingSessionService sessions, IMapper mapper) =>
        {
            var session = await sessions.GetByIdAsync(sessionId);
            return session is null
                ? Results.NotFound(new ErrorResponse { Message = "Тренировка не найдена." })
                : Results.Ok(mapper.Map(session));
        })
        .WithSummary("Получить тренировку по идентификатору")
        .Produces<TrainingSessionResponse>(StatusCodes.Status200OK)
        .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapPost("/", async (CreateTrainingSessionRequest request, ITrainingSessionService sessions, IMapper mapper) =>
        {
            try
            {
                var session = await sessions.CreateAsync(request);
                return Results.Created($"/api/training-sessions/{session.Id}", mapper.Map(session));
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or KeyNotFoundException)
            {
                return EndpointErrors.ToProblemResult(ex);
            }
        })
        .WithSummary("Создать тренировку")
        .Produces<TrainingSessionResponse>(StatusCodes.Status201Created)
        .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
        .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapPut("/{sessionId:guid}", async (Guid sessionId, UpdateTrainingSessionRequest request, ITrainingSessionService sessions, IMapper mapper) =>
        {
            try
            {
                var session = await sessions.UpdateAsync(sessionId, request);
                return session is null
                    ? Results.NotFound(new ErrorResponse { Message = "Тренировка не найдена." })
                    : Results.Ok(mapper.Map(session));
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or KeyNotFoundException)
            {
                return EndpointErrors.ToProblemResult(ex);
            }
        })
        .WithSummary("Изменить тренировку")
        .Produces<TrainingSessionResponse>(StatusCodes.Status200OK)
        .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
        .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapDelete("/{sessionId:guid}", async (Guid sessionId, ITrainingSessionService sessions) =>
        {
            try
            {
                var deleted = await sessions.DeleteAsync(sessionId);
                return deleted
                    ? Results.NoContent()
                    : Results.NotFound(new ErrorResponse { Message = "Тренировка не найдена." });
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or KeyNotFoundException)
            {
                return EndpointErrors.ToProblemResult(ex);
            }
        })
        .WithSummary("Удалить тренировку")
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
        .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        return api;
    }
}
