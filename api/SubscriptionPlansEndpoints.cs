using rut_fitness_club.net.dto;
using rut_fitness_club.net.dto.request;
using rut_fitness_club.net.dto.response;
using rut_fitness_club.net.interfaces;

namespace rut_fitness_club.net.api;

public static class SubscriptionPlansEndpoints
{
    public static RouteGroupBuilder MapSubscriptionPlansEndpoints(this RouteGroupBuilder api)
    {
        var group = api.MapGroup("/subscription-plans").WithTags("SubscriptionPlans");

        group.MapGet("/", async (ISubscriptionPlanService plans, IMapper mapper) =>
            Results.Ok((await plans.GetAllAsync()).Select(mapper.Map)))
            .WithSummary("Получить список тарифов")
            .Produces<IEnumerable<SubscriptionPlanResponse>>(StatusCodes.Status200OK);

        group.MapGet("/{planId:guid}", async (Guid planId, ISubscriptionPlanService plans, IMapper mapper) =>
        {
            var plan = await plans.GetByIdAsync(planId);
            return plan is null
                ? Results.NotFound(new ErrorResponse { Message = "Тарифный план не найден." })
                : Results.Ok(mapper.Map(plan));
        })
        .WithSummary("Получить тариф по идентификатору")
        .Produces<SubscriptionPlanResponse>(StatusCodes.Status200OK)
        .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapPost("/", async (CreateSubscriptionPlanRequest request, ISubscriptionPlanService plans, IMapper mapper) =>
        {
            try
            {
                var plan = await plans.CreateAsync(request);
                return Results.Created($"/api/subscription-plans/{plan.Id}", mapper.Map(plan));
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or KeyNotFoundException)
            {
                return EndpointErrors.ToProblemResult(ex);
            }
        })
        .WithSummary("Создать тариф")
        .Produces<SubscriptionPlanResponse>(StatusCodes.Status201Created)
        .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);

        group.MapPut("/{planId:guid}", async (Guid planId, UpdateSubscriptionPlanRequest request, ISubscriptionPlanService plans, IMapper mapper) =>
        {
            try
            {
                var plan = await plans.UpdateAsync(planId, request);
                return plan is null
                    ? Results.NotFound(new ErrorResponse { Message = "Тарифный план не найден." })
                    : Results.Ok(mapper.Map(plan));
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or KeyNotFoundException)
            {
                return EndpointErrors.ToProblemResult(ex);
            }
        })
        .WithSummary("Изменить тариф")
        .Produces<SubscriptionPlanResponse>(StatusCodes.Status200OK)
        .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
        .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapDelete("/{planId:guid}", async (Guid planId, ISubscriptionPlanService plans) =>
        {
            try
            {
                var deleted = await plans.DeleteAsync(planId);
                return deleted
                    ? Results.NoContent()
                    : Results.NotFound(new ErrorResponse { Message = "Тарифный план не найден." });
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or KeyNotFoundException)
            {
                return EndpointErrors.ToProblemResult(ex);
            }
        })
        .WithSummary("Удалить тариф")
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
        .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        return api;
    }
}
