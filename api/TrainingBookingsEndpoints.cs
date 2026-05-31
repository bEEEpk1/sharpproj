using rut_fitness_club.net.dto;
using rut_fitness_club.net.dto.request;
using rut_fitness_club.net.dto.response;
using rut_fitness_club.net.interfaces;

namespace rut_fitness_club.net.api;

public static class TrainingBookingsEndpoints
{
    public static RouteGroupBuilder MapTrainingBookingsEndpoints(this RouteGroupBuilder api)
    {
        var group = api.MapGroup("/training-bookings").WithTags("TrainingBookings");

        group.MapGet("/", async (ITrainingBookingService bookings, IMapper mapper) =>
            Results.Ok((await bookings.GetAllAsync()).Select(mapper.Map)))
            .WithSummary("Получить список записей на тренировки")
            .Produces<IEnumerable<TrainingBookingResponse>>(StatusCodes.Status200OK);

        group.MapGet("/{bookingId:guid}", async (Guid bookingId, ITrainingBookingService bookings, IMapper mapper) =>
        {
            var booking = await bookings.GetByIdAsync(bookingId);
            return booking is null
                ? Results.NotFound(new ErrorResponse { Message = "Запись на тренировку не найдена." })
                : Results.Ok(mapper.Map(booking));
        })
        .WithSummary("Получить запись на тренировку по идентификатору")
        .Produces<TrainingBookingResponse>(StatusCodes.Status200OK)
        .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapPost("/", async (CreateTrainingBookingRequest request, ITrainingBookingService bookings, IMapper mapper) =>
        {
            try
            {
                var booking = await bookings.CreateAsync(request);
                return Results.Created($"/api/training-bookings/{booking.Id}", mapper.Map(booking));
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or KeyNotFoundException)
            {
                return EndpointErrors.ToProblemResult(ex);
            }
        })
        .WithSummary("Записать клиента на групповую тренировку")
        .Produces<TrainingBookingResponse>(StatusCodes.Status201Created)
        .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
        .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapPost("/{bookingId:guid}/cancel", async (Guid bookingId, ITrainingBookingService bookings, IMapper mapper) =>
        {
            try
            {
                var booking = await bookings.CancelAsync(bookingId);
                return booking is null
                    ? Results.NotFound(new ErrorResponse { Message = "Запись на тренировку не найдена." })
                    : Results.Ok(mapper.Map(booking));
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or KeyNotFoundException)
            {
                return EndpointErrors.ToProblemResult(ex);
            }
        })
        .WithSummary("Отменить запись на тренировку")
        .Produces<TrainingBookingResponse>(StatusCodes.Status200OK)
        .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
        .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        return api;
    }
}
