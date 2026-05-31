using rut_fitness_club.net.dto;
using rut_fitness_club.net.dto.request;
using rut_fitness_club.net.dto.response;
using rut_fitness_club.net.interfaces;

namespace rut_fitness_club.net.api;

public static class ClientsEndpoints
{
    public static RouteGroupBuilder MapClientsEndpoints(this RouteGroupBuilder api)
    {
        var group = api.MapGroup("/clients").WithTags("Clients");

        group.MapGet("/", async (IClientService clients, IMapper mapper) =>
            Results.Ok((await clients.GetAllAsync()).Select(mapper.Map)))
            .WithSummary("Получить список клиентов")
            .Produces<IEnumerable<ClientResponse>>(StatusCodes.Status200OK);

        group.MapGet("/{clientId:guid}/profile", async (Guid clientId, IClientService clients) =>
        {
            var profile = await clients.GetProfileAsync(clientId);
            return profile is null
                ? Results.NotFound(new ErrorResponse { Message = "Клиент не найден." })
                : Results.Ok(profile);
        })
        .WithSummary("Получить профиль клиента")
        .Produces<ClientProfileResponse>(StatusCodes.Status200OK)
        .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapGet("/{clientId:guid}", async (Guid clientId, IClientService clients, IMapper mapper) =>
        {
            var client = await clients.GetByIdAsync(clientId);
            return client is null
                ? Results.NotFound(new ErrorResponse { Message = "Клиент не найден." })
                : Results.Ok(mapper.Map(client));
        })
        .WithSummary("Получить клиента по идентификатору")
        .Produces<ClientResponse>(StatusCodes.Status200OK)
        .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapPost("/", async (CreateClientRequest request, IClientService clients, IMapper mapper) =>
        {
            try
            {
                var client = await clients.CreateAsync(request);
                return Results.Created($"/api/clients/{client.Id}", mapper.Map(client));
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or KeyNotFoundException)
            {
                return EndpointErrors.ToProblemResult(ex);
            }
        })
        .WithSummary("Создать клиента")
        .Produces<ClientResponse>(StatusCodes.Status201Created)
        .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);

        group.MapPut("/{clientId:guid}", async (Guid clientId, UpdateClientRequest request, IClientService clients, IMapper mapper) =>
        {
            try
            {
                var client = await clients.UpdateAsync(clientId, request);
                return client is null
                    ? Results.NotFound(new ErrorResponse { Message = "Клиент не найден." })
                    : Results.Ok(mapper.Map(client));
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or KeyNotFoundException)
            {
                return EndpointErrors.ToProblemResult(ex);
            }
        })
        .WithSummary("Изменить клиента")
        .Produces<ClientResponse>(StatusCodes.Status200OK)
        .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
        .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapDelete("/{clientId:guid}", async (Guid clientId, IClientService clients) =>
        {
            try
            {
                var deleted = await clients.DeleteAsync(clientId);
                return deleted
                    ? Results.NoContent()
                    : Results.NotFound(new ErrorResponse { Message = "Клиент не найден." });
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or KeyNotFoundException)
            {
                return EndpointErrors.ToProblemResult(ex);
            }
        })
        .WithSummary("Удалить клиента")
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
        .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        return api;
    }
}
