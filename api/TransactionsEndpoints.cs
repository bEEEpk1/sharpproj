using rut_fitness_club.net.dto;
using rut_fitness_club.net.dto.response;
using rut_fitness_club.net.interfaces;

namespace rut_fitness_club.net.api;

public static class TransactionsEndpoints
{
    public static RouteGroupBuilder MapTransactionsEndpoints(this RouteGroupBuilder api)
    {
        var group = api.MapGroup("/transactions").WithTags("Transactions");

        group.MapGet("/", async (IPaymentTransactionService transactions, IMapper mapper) =>
            Results.Ok((await transactions.GetAllAsync()).Select(mapper.Map)))
            .WithSummary("Получить список платежных операций")
            .Produces<IEnumerable<PaymentTransactionResponse>>(StatusCodes.Status200OK);

        group.MapGet("/{transactionId:guid}", async (Guid transactionId, IPaymentTransactionService transactions, IMapper mapper) =>
        {
            var transaction = await transactions.GetByIdAsync(transactionId);
            return transaction is null
                ? Results.NotFound(new ErrorResponse { Message = "Платежная операция не найдена." })
                : Results.Ok(mapper.Map(transaction));
        })
        .WithSummary("Получить платежную операцию по идентификатору")
        .Produces<PaymentTransactionResponse>(StatusCodes.Status200OK)
        .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        return api;
    }
}
