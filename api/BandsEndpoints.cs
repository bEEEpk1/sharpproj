using rut_fitness_club.net.dto;
using rut_fitness_club.net.dto.request;
using rut_fitness_club.net.dto.response;
using rut_fitness_club.net.interfaces;

namespace rut_fitness_club.net.api;

public static class BandsEndpoints
{
    public static RouteGroupBuilder MapBandsEndpoints(this RouteGroupBuilder api)
    {
        var group = api.MapGroup("/bands").WithTags("Bands");

        group.MapGet("/", async (IBandService bands, IMapper mapper) =>
            Results.Ok((await bands.GetAllAsync()).Select(mapper.Map)))
            .WithSummary("Получить список браслетов")
            .Produces<IEnumerable<BandResponse>>(StatusCodes.Status200OK);

        group.MapGet("/{bandId:guid}", async (Guid bandId, IBandService bands, IMapper mapper) =>
        {
            var band = await bands.GetByIdAsync(bandId);
            return band is null
                ? Results.NotFound(new ErrorResponse { Message = "Браслет не найден." })
                : Results.Ok(mapper.Map(band));
        })
        .WithSummary("Получить браслет по идентификатору")
        .Produces<BandResponse>(StatusCodes.Status200OK)
        .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapPost("/", async (CreateBandRequest request, IBandService bands, IMapper mapper) =>
        {
            try
            {
                var band = await bands.CreateAsync(request);
                return Results.Created($"/api/bands/{band.Id}", mapper.Map(band));
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or KeyNotFoundException)
            {
                return EndpointErrors.ToProblemResult(ex);
            }
        })
        .WithSummary("Создать браслет")
        .Produces<BandResponse>(StatusCodes.Status201Created)
        .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);

        group.MapPut("/{bandId:guid}", async (Guid bandId, UpdateBandRequest request, IBandService bands, IMapper mapper) =>
        {
            try
            {
                var band = await bands.UpdateAsync(bandId, request);
                return band is null
                    ? Results.NotFound(new ErrorResponse { Message = "Браслет не найден." })
                    : Results.Ok(mapper.Map(band));
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or KeyNotFoundException)
            {
                return EndpointErrors.ToProblemResult(ex);
            }
        })
        .WithSummary("Изменить браслет")
        .Produces<BandResponse>(StatusCodes.Status200OK)
        .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
        .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapPost("/{bandId:guid}/assign", async (Guid bandId, AssignBandRequest request, IBandService bands, IMapper mapper) =>
        {
            try
            {
                var band = await bands.AssignAsync(bandId, request);
                return band is null
                    ? Results.NotFound(new ErrorResponse { Message = "Браслет не найден." })
                    : Results.Ok(mapper.Map(band));
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or KeyNotFoundException)
            {
                return EndpointErrors.ToProblemResult(ex);
            }
        })
        .WithSummary("Привязать браслет к клиенту или тренеру")
        .Produces<BandResponse>(StatusCodes.Status200OK)
        .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
        .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapPost("/{bandId:guid}/block", async (Guid bandId, IBandService bands, IMapper mapper) =>
        {
            try
            {
                var band = await bands.BlockAsync(bandId);
                return band is null
                    ? Results.NotFound(new ErrorResponse { Message = "Браслет не найден." })
                    : Results.Ok(mapper.Map(band));
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or KeyNotFoundException)
            {
                return EndpointErrors.ToProblemResult(ex);
            }
        })
        .WithSummary("Заблокировать браслет")
        .Produces<BandResponse>(StatusCodes.Status200OK)
        .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
        .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapDelete("/{bandId:guid}", async (Guid bandId, IBandService bands) =>
        {
            try
            {
                var deleted = await bands.DeleteAsync(bandId);
                return deleted
                    ? Results.NoContent()
                    : Results.NotFound(new ErrorResponse { Message = "Браслет не найден." });
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or KeyNotFoundException)
            {
                return EndpointErrors.ToProblemResult(ex);
            }
        })
        .WithSummary("Удалить браслет")
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
        .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        return api;
    }
}
