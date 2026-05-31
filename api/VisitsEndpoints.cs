using rut_fitness_club.net.dto;
using rut_fitness_club.net.dto.request;
using rut_fitness_club.net.dto.response;
using rut_fitness_club.net.interfaces;

namespace rut_fitness_club.net.api;

public static class VisitsEndpoints
{
    public static RouteGroupBuilder MapVisitsEndpoints(this RouteGroupBuilder api)
    {
        var group = api.MapGroup("/visits").WithTags("Visits");

        group.MapGet("/", async (IVisitService visits, IMapper mapper) =>
            Results.Ok((await visits.GetAllAsync()).Select(mapper.Map)))
            .WithSummary("Получить историю посещений")
            .Produces<IEnumerable<VisitSessionResponse>>(StatusCodes.Status200OK);

        group.MapGet("/{visitId:guid}", async (Guid visitId, IVisitService visits, IMapper mapper) =>
        {
            var visit = await visits.GetByIdAsync(visitId);
            return visit is null
                ? Results.NotFound(new ErrorResponse { Message = "Посещение не найдено." })
                : Results.Ok(mapper.Map(visit));
        })
        .WithSummary("Получить посещение по идентификатору")
        .Produces<VisitSessionResponse>(StatusCodes.Status200OK)
        .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapPost("/check-in", async (RfidRequest request, IVisitService visits, IMapper mapper) =>
        {
            try
            {
                var visit = await visits.CheckInAsync(request);
                return Results.Created($"/api/visits/{visit.Id}", mapper.Map(visit));
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or KeyNotFoundException)
            {
                return EndpointErrors.ToProblemResult(ex);
            }
        })
        .WithSummary("Вход через турникет")
        .WithDescription("Проверяет браслет, владельца и договор доступа; для лимитного тарифа списывает одно посещение.")
        .Produces<VisitSessionResponse>(StatusCodes.Status201Created)
        .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
        .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapPost("/checkout", async (RfidRequest request, IVisitService visits, IMapper mapper) =>
        {
            try
            {
                var visit = await visits.CheckOutAsync(request);
                return Results.Ok(mapper.Map(visit));
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or KeyNotFoundException)
            {
                return EndpointErrors.ToProblemResult(ex);
            }
        })
        .WithSummary("Выход через турникет")
        .WithDescription("Находит открытое посещение по браслету, закрывает его и рассчитывает длительность.")
        .Produces<VisitSessionResponse>(StatusCodes.Status200OK)
        .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
        .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        return api;
    }
}
