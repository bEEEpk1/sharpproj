using rut_fitness_club.net.dto;
using rut_fitness_club.net.dto.request;
using rut_fitness_club.net.dto.response;
using rut_fitness_club.net.interfaces;

namespace rut_fitness_club.net.api;

public static class ContractsEndpoints
{
    public static RouteGroupBuilder MapContractsEndpoints(this RouteGroupBuilder api)
    {
        var group = api.MapGroup("/contracts").WithTags("Contracts");

        group.MapGet("/", async (IAccessContractService contracts, IMapper mapper) =>
            Results.Ok((await contracts.GetAllAsync()).Select(mapper.Map)))
            .WithSummary("Получить список договоров доступа")
            .Produces<IEnumerable<AccessContractResponse>>(StatusCodes.Status200OK);

        group.MapGet("/{contractId:guid}/receipt", async (Guid contractId, IAccessContractService contracts, IReceiptService receipts) =>
        {
            var contract = await contracts.GetByIdAsync(contractId);
            if (contract is null)
            {
                return Results.NotFound(new ErrorResponse { Message = "Договор доступа не найден." });
            }

            var receipt = receipts.BuildContractReceipt(contract);
            return Results.File(receipt.Content, receipt.ContentType, receipt.FileName);
        })
        .WithSummary("Скачать подтверждение договора")
        .Produces(StatusCodes.Status200OK, contentType: "text/plain")
        .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapGet("/{contractId:guid}", async (Guid contractId, IAccessContractService contracts, IMapper mapper) =>
        {
            var contract = await contracts.GetByIdAsync(contractId);
            return contract is null
                ? Results.NotFound(new ErrorResponse { Message = "Договор доступа не найден." })
                : Results.Ok(mapper.Map(contract));
        })
        .WithSummary("Получить договор доступа по идентификатору")
        .Produces<AccessContractResponse>(StatusCodes.Status200OK)
        .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapPost("/", async (CreateAccessContractRequest request, IAccessContractService contracts, IMapper mapper) =>
        {
            try
            {
                var contract = await contracts.CreateAsync(request);
                return Results.Created($"/api/contracts/{contract.Id}", mapper.Map(contract));
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or KeyNotFoundException)
            {
                return EndpointErrors.ToProblemResult(ex);
            }
        })
        .WithSummary("Оформить договор доступа")
        .WithDescription("Создает клиентский абонемент или служебный доступ тренера.")
        .Produces<AccessContractResponse>(StatusCodes.Status201Created)
        .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
        .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapPost("/{contractId:guid}/freeze", async (Guid contractId, FreezeContractRequest request, IAccessContractService contracts, IMapper mapper) =>
        {
            try
            {
                var contract = await contracts.FreezeAsync(contractId, request);
                return contract is null
                    ? Results.NotFound(new ErrorResponse { Message = "Договор доступа не найден." })
                    : Results.Ok(mapper.Map(contract));
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or KeyNotFoundException)
            {
                return EndpointErrors.ToProblemResult(ex);
            }
        })
        .WithSummary("Заморозить клиентский абонемент")
        .Produces<AccessContractResponse>(StatusCodes.Status200OK)
        .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
        .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapPost("/{contractId:guid}/unfreeze", async (Guid contractId, IAccessContractService contracts, IMapper mapper) =>
        {
            try
            {
                var contract = await contracts.UnfreezeAsync(contractId);
                return contract is null
                    ? Results.NotFound(new ErrorResponse { Message = "Договор доступа не найден." })
                    : Results.Ok(mapper.Map(contract));
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or KeyNotFoundException)
            {
                return EndpointErrors.ToProblemResult(ex);
            }
        })
        .WithSummary("Разморозить клиентский абонемент")
        .Produces<AccessContractResponse>(StatusCodes.Status200OK)
        .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
        .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapDelete("/{contractId:guid}", async (Guid contractId, IAccessContractService contracts) =>
        {
            try
            {
                var cancelled = await contracts.CancelAsync(contractId);
                return cancelled
                    ? Results.NoContent()
                    : Results.NotFound(new ErrorResponse { Message = "Договор доступа не найден." });
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or KeyNotFoundException)
            {
                return EndpointErrors.ToProblemResult(ex);
            }
        })
        .WithSummary("Отменить договор доступа")
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
        .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        return api;
    }
}
