using Microsoft.EntityFrameworkCore;
using rut_fitness_club.net.database;
using rut_fitness_club.net.dto.request;
using rut_fitness_club.net.interfaces;
using rut_fitness_club.net.model;

namespace rut_fitness_club.net.services;

/// <summary>
/// Сервис договоров доступа: клиентских абонементов и служебных доступов тренеров.
/// </summary>
public class AccessContractService(FitnessClubDbContext db) : IAccessContractService
{
    public async Task<IReadOnlyList<AccessContract>> GetAllAsync()
        => await db.AccessContracts.AsNoTracking().OrderByDescending(x => x.CreatedAtUtc).ToListAsync();

    public async Task<AccessContract?> GetByIdAsync(Guid id)
        => await db.AccessContracts.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<AccessContract> CreateAsync(CreateAccessContractRequest request)
    {
        if (request.HolderType is not ("Client" or "Coach"))
        {
            throw new ArgumentException("HolderType должен быть Client или Coach.");
        }

        if (request.StartDateUtc == default)
        {
            throw new ArgumentException("Дата начала договора должна быть указана.");
        }

        var plan = await db.SubscriptionPlans.FirstOrDefaultAsync(x => x.Id == request.PlanId);
        if (plan is null)
        {
            throw new KeyNotFoundException("Тарифный план не найден.");
        }

        if (request.HolderType == "Client")
        {
            if (plan.PlanType != "Client")
            {
                throw new InvalidOperationException("Клиенту можно оформить только клиентский тариф.");
            }

            return await CreateForClientAsync(request, plan);
        }

        if (plan.PlanType != "Staff")
        {
            throw new InvalidOperationException("Тренеру можно оформить только служебный тариф Staff.");
        }

        return await CreateForCoachAsync(request, plan);
    }

    public async Task<AccessContract?> FreezeAsync(Guid id, FreezeContractRequest request)
    {
        var contract = await db.AccessContracts.FirstOrDefaultAsync(x => x.Id == id);
        if (contract is null)
        {
            return null;
        }

        if (contract.HolderType != "Client")
        {
            throw new InvalidOperationException("Заморозка доступна только клиентскому абонементу.");
        }

        if (contract.Status != "Active")
        {
            throw new InvalidOperationException("Заморозить можно только активный абонемент.");
        }

        if (contract.FreeFreezeUsed)
        {
            throw new InvalidOperationException("Бесплатная заморозка для этого абонемента уже использована.");
        }

        if (request.Days is < 1 or > 7)
        {
            throw new ArgumentException("Заморозка должна длиться от 1 до 7 дней.");
        }

        if (contract.EndDateUtc is null)
        {
            throw new InvalidOperationException("Бессрочный договор нельзя замораживать.");
        }

        var now = DateTime.UtcNow;
        if (contract.EndDateUtc < now)
        {
            throw new InvalidOperationException("Нельзя заморозить истекший абонемент.");
        }

        var hasOpenVisit = await db.VisitSessions.AnyAsync(x =>
            x.ClientId == contract.ClientId && x.HolderType == "Client" && x.Status == "Open");
        if (hasOpenVisit)
        {
            throw new InvalidOperationException("Нельзя заморозить абонемент: клиент сейчас находится в клубе.");
        }

        var activeBookingSessionIds = await db.TrainingBookings
            .Where(x => x.ClientId == contract.ClientId && x.Status == "Active")
            .Select(x => x.TrainingSessionId)
            .ToListAsync();

        if (activeBookingSessionIds.Count > 0)
        {
            var hasFutureBookings = await db.TrainingSessions.AnyAsync(x =>
                activeBookingSessionIds.Contains(x.Id) && x.Status == "Scheduled" && x.StartsAtUtc > now);
            if (hasFutureBookings)
            {
                throw new InvalidOperationException("Нельзя заморозить абонемент: есть активные записи на будущие тренировки.");
            }
        }

        contract.Status = "Frozen";
        contract.FreeFreezeUsed = true;
        contract.FrozenFromUtc = now;
        contract.FrozenUntilUtc = now.AddDays(request.Days);
        contract.FrozenDaysTotal += request.Days;
        contract.EndDateUtc = contract.EndDateUtc.Value.AddDays(request.Days);

        await db.SaveChangesAsync();
        return contract;
    }

    public async Task<AccessContract?> UnfreezeAsync(Guid id)
    {
        var contract = await db.AccessContracts.FirstOrDefaultAsync(x => x.Id == id);
        if (contract is null)
        {
            return null;
        }

        if (contract.HolderType != "Client")
        {
            throw new InvalidOperationException("Разморозка доступна только клиентскому абонементу.");
        }

        if (contract.Status != "Frozen")
        {
            throw new InvalidOperationException("Разморозить можно только замороженный абонемент.");
        }

        contract.Status = "Active";
        contract.FrozenFromUtc = null;
        contract.FrozenUntilUtc = null;

        await db.SaveChangesAsync();
        return contract;
    }

    public async Task<bool> CancelAsync(Guid id)
    {
        var contract = await db.AccessContracts.FirstOrDefaultAsync(x => x.Id == id);
        if (contract is null)
        {
            return false;
        }

        var hasOpenVisit = await db.VisitSessions.AnyAsync(x => x.ContractId == id && x.Status == "Open");
        if (hasOpenVisit)
        {
            throw new InvalidOperationException("Нельзя отменить договор: по нему есть открытое посещение.");
        }

        contract.Status = "Cancelled";
        await db.SaveChangesAsync();
        return true;
    }

    private async Task<AccessContract> CreateForClientAsync(CreateAccessContractRequest request, SubscriptionPlan plan)
    {
        var client = await db.Clients.FirstOrDefaultAsync(x => x.Id == request.HolderId);
        if (client is null)
        {
            throw new KeyNotFoundException("Клиент не найден.");
        }

        if (client.Status != "Active")
        {
            throw new InvalidOperationException("Абонемент можно оформить только активному клиенту.");
        }

        var hasActiveBand = await db.Bands.AnyAsync(x =>
            x.ClientId == client.Id && x.HolderType == "Client" && x.Status == "Active");
        if (!hasActiveBand)
        {
            throw new InvalidOperationException("Перед оформлением абонемента клиенту нужно выдать активный браслет.");
        }

        var hasCurrentContract = await db.AccessContracts.AnyAsync(x =>
            x.ClientId == client.Id && x.HolderType == "Client" && (x.Status == "Active" || x.Status == "Frozen"));
        if (hasCurrentContract)
        {
            throw new InvalidOperationException("У клиента уже есть активный или замороженный абонемент.");
        }

        var contract = BuildContract(
            request,
            plan,
            "Client",
            client.Id,
            null,
            $"{client.LastName} {client.FirstName}");

        db.AccessContracts.Add(contract);

        if (plan.Price > 0)
        {
            db.PaymentTransactions.Add(new PaymentTransaction
            {
                Id = Guid.NewGuid(),
                ContractId = contract.Id,
                ClientId = client.Id,
                ClientName = contract.HolderName,
                CreatedAtUtc = DateTime.UtcNow,
                Type = "MembershipPurchase",
                Amount = plan.Price,
                Status = "Paid"
            });
        }

        await db.SaveChangesAsync();
        return contract;
    }

    private async Task<AccessContract> CreateForCoachAsync(CreateAccessContractRequest request, SubscriptionPlan plan)
    {
        var coach = await db.Coaches.FirstOrDefaultAsync(x => x.Id == request.HolderId);
        if (coach is null)
        {
            throw new KeyNotFoundException("Тренер не найден.");
        }

        if (coach.Status != "Active")
        {
            throw new InvalidOperationException("Служебный доступ можно оформить только активному тренеру.");
        }

        var hasActiveBand = await db.Bands.AnyAsync(x =>
            x.CoachId == coach.Id && x.HolderType == "Coach" && x.Status == "Active");
        if (!hasActiveBand)
        {
            throw new InvalidOperationException("Перед оформлением служебного доступа тренеру нужно выдать активный браслет.");
        }

        var hasCurrentContract = await db.AccessContracts.AnyAsync(x =>
            x.CoachId == coach.Id && x.HolderType == "Coach" && x.Status == "Active");
        if (hasCurrentContract)
        {
            throw new InvalidOperationException("У тренера уже есть активный служебный доступ.");
        }

        var contract = BuildContract(
            request,
            plan,
            "Coach",
            null,
            coach.Id,
            $"{coach.LastName} {coach.FirstName}");

        db.AccessContracts.Add(contract);
        await db.SaveChangesAsync();
        return contract;
    }

    private static AccessContract BuildContract(
        CreateAccessContractRequest request,
        SubscriptionPlan plan,
        string holderType,
        Guid? clientId,
        Guid? coachId,
        string holderName)
    {
        return new AccessContract
        {
            Id = request.Id ?? Guid.NewGuid(),
            HolderType = holderType,
            ClientId = clientId,
            CoachId = coachId,
            HolderName = holderName,
            PlanId = plan.Id,
            PlanName = plan.Name,
            StartDateUtc = request.StartDateUtc,
            EndDateUtc = plan.DurationDays is null ? null : request.StartDateUtc.AddDays(plan.DurationDays.Value),
            Status = "Active",
            RemainingVisits = plan.VisitLimit,
            PriceSnapshot = plan.Price,
            CreatedAtUtc = DateTime.UtcNow,
            FreeFreezeUsed = false,
            FrozenDaysTotal = 0
        };
    }
}
