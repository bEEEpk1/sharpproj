using Microsoft.EntityFrameworkCore;
using rut_fitness_club.net.database;
using rut_fitness_club.net.dto.request;
using rut_fitness_club.net.interfaces;
using rut_fitness_club.net.model;

namespace rut_fitness_club.net.services;

/// <summary>
/// Сервис входа и выхода через турникет.
/// </summary>
public class VisitService(FitnessClubDbContext db) : IVisitService
{
    public async Task<IReadOnlyList<VisitSession>> GetAllAsync()
        => await db.VisitSessions.AsNoTracking().OrderByDescending(x => x.CheckInAtUtc).ToListAsync();

    public async Task<VisitSession?> GetByIdAsync(Guid id)
        => await db.VisitSessions.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<VisitSession> CheckInAsync(RfidRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.RfidUid))
        {
            throw new ArgumentException("RFID браслета не должен быть пустым.");
        }

        var band = await db.Bands.FirstOrDefaultAsync(x => x.RfidUid == request.RfidUid);
        if (band is null)
        {
            throw new KeyNotFoundException("Браслет не найден.");
        }

        if (band.Status != "Active")
        {
            throw new InvalidOperationException($"Вход запрещен: браслет имеет статус {band.Status}.");
        }

        var holder = await ResolveHolderAsync(band);
        var hasOpenVisit = await HasOpenVisitAsync(holder.HolderType, holder.ClientId, holder.CoachId);
        if (hasOpenVisit)
        {
            throw new InvalidOperationException("Повторный вход запрещен: у владельца браслета уже есть открытое посещение.");
        }

        var contract = await FindCurrentContractAsync(holder.HolderType, holder.ClientId, holder.CoachId);
        var now = DateTime.UtcNow;

        if (contract.Status == "Frozen")
        {
            throw new InvalidOperationException("Вход запрещен: абонемент заморожен.");
        }

        if (contract.Status != "Active")
        {
            throw new InvalidOperationException($"Вход запрещен: договор имеет статус {contract.Status}.");
        }

        if (contract.StartDateUtc > now)
        {
            throw new InvalidOperationException("Вход запрещен: договор еще не начал действовать.");
        }

        if (contract.EndDateUtc is not null && contract.EndDateUtc < now)
        {
            throw new InvalidOperationException("Вход запрещен: срок действия договора истек.");
        }

        if (contract.RemainingVisits is not null)
        {
            if (contract.RemainingVisits <= 0)
            {
                throw new InvalidOperationException("Вход запрещен: посещения по абонементу закончились.");
            }

            contract.RemainingVisits -= 1;
        }

        var visit = new VisitSession
        {
            Id = Guid.NewGuid(),
            HolderType = holder.HolderType,
            ClientId = holder.ClientId,
            CoachId = holder.CoachId,
            HolderName = holder.HolderName,
            BandId = band.Id,
            RfidUid = band.RfidUid,
            ContractId = contract.Id,
            CheckInAtUtc = now,
            CheckOutAtUtc = null,
            DurationMinutes = null,
            Status = "Open"
        };

        db.VisitSessions.Add(visit);
        await db.SaveChangesAsync();
        return visit;
    }

    public async Task<VisitSession> CheckOutAsync(RfidRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.RfidUid))
        {
            throw new ArgumentException("RFID браслета не должен быть пустым.");
        }

        var band = await db.Bands.FirstOrDefaultAsync(x => x.RfidUid == request.RfidUid);
        if (band is null)
        {
            throw new KeyNotFoundException("Браслет не найден.");
        }

        if (band.Status != "Active")
        {
            throw new InvalidOperationException($"Выход не зарегистрирован: браслет имеет статус {band.Status}.");
        }

        var holder = await ResolveHolderAsync(band);
        var visit = await db.VisitSessions
            .Where(x => x.BandId == band.Id && x.Status == "Open" && x.CheckOutAtUtc == null)
            .Where(x => x.HolderType == holder.HolderType)
            .Where(x => holder.HolderType == "Client" ? x.ClientId == holder.ClientId : x.CoachId == holder.CoachId)
            .OrderByDescending(x => x.CheckInAtUtc)
            .FirstOrDefaultAsync();

        if (visit is null)
        {
            throw new InvalidOperationException("Открытое посещение для этого браслета не найдено.");
        }

        var now = DateTime.UtcNow;
        visit.CheckOutAtUtc = now;
        visit.DurationMinutes = Math.Max(0, (int)Math.Ceiling((now - visit.CheckInAtUtc).TotalMinutes));
        visit.Status = "Closed";

        await db.SaveChangesAsync();
        return visit;
    }

    private async Task<HolderInfo> ResolveHolderAsync(Band band)
    {
        if (band.HolderType == "Client" && band.ClientId is not null)
        {
            var client = await db.Clients.FirstOrDefaultAsync(x => x.Id == band.ClientId.Value);
            if (client is null)
            {
                throw new KeyNotFoundException("Клиент, привязанный к браслету, не найден.");
            }

            if (client.Status != "Active")
            {
                throw new InvalidOperationException($"Доступ запрещен: клиент имеет статус {client.Status}.");
            }

            return new HolderInfo("Client", client.Id, null, $"{client.LastName} {client.FirstName}");
        }

        if (band.HolderType == "Coach" && band.CoachId is not null)
        {
            var coach = await db.Coaches.FirstOrDefaultAsync(x => x.Id == band.CoachId.Value);
            if (coach is null)
            {
                throw new KeyNotFoundException("Тренер, привязанный к браслету, не найден.");
            }

            if (coach.Status != "Active")
            {
                throw new InvalidOperationException($"Доступ запрещен: тренер имеет статус {coach.Status}.");
            }

            return new HolderInfo("Coach", null, coach.Id, $"{coach.LastName} {coach.FirstName}");
        }

        throw new InvalidOperationException("Браслет не привязан к клиенту или тренеру.");
    }

    private async Task<bool> HasOpenVisitAsync(string holderType, Guid? clientId, Guid? coachId)
    {
        return holderType == "Client"
            ? await db.VisitSessions.AnyAsync(x => x.HolderType == "Client" && x.ClientId == clientId && x.Status == "Open")
            : await db.VisitSessions.AnyAsync(x => x.HolderType == "Coach" && x.CoachId == coachId && x.Status == "Open");
    }

    private async Task<AccessContract> FindCurrentContractAsync(string holderType, Guid? clientId, Guid? coachId)
    {
        var query = db.AccessContracts.Where(x => x.HolderType == holderType && (x.Status == "Active" || x.Status == "Frozen"));

        query = holderType == "Client"
            ? query.Where(x => x.ClientId == clientId)
            : query.Where(x => x.CoachId == coachId);

        var contract = await query.OrderByDescending(x => x.CreatedAtUtc).FirstOrDefaultAsync();
        if (contract is null)
        {
            throw new InvalidOperationException("Действующий договор доступа не найден.");
        }

        return contract;
    }

    private record HolderInfo(string HolderType, Guid? ClientId, Guid? CoachId, string HolderName);
}
