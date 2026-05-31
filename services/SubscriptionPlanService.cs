using Microsoft.EntityFrameworkCore;
using rut_fitness_club.net.database;
using rut_fitness_club.net.dto.request;
using rut_fitness_club.net.interfaces;
using rut_fitness_club.net.model;

namespace rut_fitness_club.net.services;

/// <summary>
/// Сервис тарифных планов.
/// </summary>
public class SubscriptionPlanService(FitnessClubDbContext db) : ISubscriptionPlanService
{
    public async Task<IReadOnlyList<SubscriptionPlan>> GetAllAsync()
        => await db.SubscriptionPlans.AsNoTracking().OrderBy(x => x.PlanType).ThenBy(x => x.Name).ToListAsync();

    public async Task<SubscriptionPlan?> GetByIdAsync(Guid id)
        => await db.SubscriptionPlans.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<SubscriptionPlan> CreateAsync(CreateSubscriptionPlanRequest request)
    {
        ValidatePlan(request.Name, request.PlanType, request.Price, request.DurationDays, request.VisitLimit);

        var plan = new SubscriptionPlan
        {
            Id = request.Id ?? Guid.NewGuid(),
            Name = request.Name.Trim(),
            PlanType = request.PlanType.Trim(),
            Price = request.Price,
            DurationDays = request.DurationDays,
            VisitLimit = request.VisitLimit,
            AllowsGroupTraining = request.AllowsGroupTraining,
            Description = request.Description.Trim()
        };

        db.SubscriptionPlans.Add(plan);
        await db.SaveChangesAsync();
        return plan;
    }

    public async Task<SubscriptionPlan?> UpdateAsync(Guid id, UpdateSubscriptionPlanRequest request)
    {
        ValidatePlan(request.Name, request.PlanType, request.Price, request.DurationDays, request.VisitLimit);

        var plan = await db.SubscriptionPlans.FirstOrDefaultAsync(x => x.Id == id);
        if (plan is null)
        {
            return null;
        }

        plan.Name = request.Name.Trim();
        plan.PlanType = request.PlanType.Trim();
        plan.Price = request.Price;
        plan.DurationDays = request.DurationDays;
        plan.VisitLimit = request.VisitLimit;
        plan.AllowsGroupTraining = request.AllowsGroupTraining;
        plan.Description = request.Description.Trim();

        await db.SaveChangesAsync();
        return plan;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var plan = await db.SubscriptionPlans.FirstOrDefaultAsync(x => x.Id == id);
        if (plan is null)
        {
            return false;
        }

        var isUsed = await db.AccessContracts.AnyAsync(x => x.PlanId == id);
        if (isUsed)
        {
            throw new InvalidOperationException("Нельзя удалить тариф: по нему уже есть договоры доступа.");
        }

        db.SubscriptionPlans.Remove(plan);
        await db.SaveChangesAsync();
        return true;
    }

    private static void ValidatePlan(string name, string planType, decimal price, int? durationDays, int? visitLimit)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Название тарифа не должно быть пустым.");
        }

        if (planType is not ("Client" or "Staff"))
        {
            throw new ArgumentException("PlanType должен быть Client или Staff.");
        }

        if (price < 0)
        {
            throw new ArgumentException("Цена тарифа не может быть отрицательной.");
        }

        if (planType == "Client" && durationDays != 30)
        {
            throw new ArgumentException("Клиентский тариф должен длиться 30 дней.");
        }

        if (planType == "Staff" && durationDays is not null)
        {
            throw new ArgumentException("Служебный тариф тренера должен быть бессрочным: DurationDays = null.");
        }

        if (visitLimit <= 0)
        {
            throw new ArgumentException("Лимит посещений должен быть положительным или null для безлимита.");
        }
    }
}
