using Microsoft.EntityFrameworkCore;
using rut_fitness_club.net.database;
using rut_fitness_club.net.dto.request;
using rut_fitness_club.net.interfaces;
using rut_fitness_club.net.model;

namespace rut_fitness_club.net.services;

/// <summary>
/// Сервис физических RFID-браслетов.
/// </summary>
public class BandService(FitnessClubDbContext db) : IBandService
{
    public async Task<IReadOnlyList<Band>> GetAllAsync()
        => await db.Bands.AsNoTracking().OrderBy(x => x.RfidUid).ToListAsync();

    public async Task<Band?> GetByIdAsync(Guid id)
        => await db.Bands.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<Band> CreateAsync(CreateBandRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.RfidUid))
        {
            throw new ArgumentException("RFID браслета не должен быть пустым.");
        }

        if (await db.Bands.AnyAsync(x => x.RfidUid == request.RfidUid))
        {
            throw new InvalidOperationException("Браслет с таким RFID уже существует.");
        }

        var band = new Band
        {
            Id = request.Id ?? Guid.NewGuid(),
            RfidUid = request.RfidUid.Trim(),
            Status = "Available",
            CreatedAtUtc = DateTime.UtcNow
        };

        db.Bands.Add(band);
        await db.SaveChangesAsync();
        return band;
    }

    public async Task<Band?> UpdateAsync(Guid id, UpdateBandRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.RfidUid))
        {
            throw new ArgumentException("RFID браслета не должен быть пустым.");
        }

        ValidateBandStatus(request.Status);

        var band = await db.Bands.FirstOrDefaultAsync(x => x.Id == id);
        if (band is null)
        {
            return null;
        }

        if (await db.Bands.AnyAsync(x => x.Id != id && x.RfidUid == request.RfidUid))
        {
            throw new InvalidOperationException("Браслет с таким RFID уже существует.");
        }

        band.RfidUid = request.RfidUid.Trim();
        band.Status = request.Status.Trim();
        await db.SaveChangesAsync();
        return band;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var band = await db.Bands.FirstOrDefaultAsync(x => x.Id == id);
        if (band is null)
        {
            return false;
        }

        var hasOpenVisit = await db.VisitSessions.AnyAsync(x => x.BandId == id && x.Status == "Open");
        if (hasOpenVisit)
        {
            throw new InvalidOperationException("Нельзя удалить браслет: по нему есть открытое посещение.");
        }

        db.Bands.Remove(band);
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<Band?> AssignAsync(Guid id, AssignBandRequest request)
    {
        var band = await db.Bands.FirstOrDefaultAsync(x => x.Id == id);
        if (band is null)
        {
            return null;
        }

        if (band.Status != "Available")
        {
            throw new InvalidOperationException("Браслет должен быть свободен для привязки.");
        }

        if (request.HolderType == "Client")
        {
            var client = await db.Clients.FirstOrDefaultAsync(x => x.Id == request.HolderId);
            if (client is null)
            {
                throw new KeyNotFoundException("Клиент не найден.");
            }

            if (client.Status != "Active")
            {
                throw new InvalidOperationException("Браслет можно выдать только активному клиенту.");
            }

            var clientHasActiveBand = await db.Bands.AnyAsync(x =>
                x.ClientId == client.Id && x.HolderType == "Client" && x.Status == "Active");
            if (clientHasActiveBand)
            {
                throw new InvalidOperationException("У клиента уже есть активный браслет.");
            }

            band.HolderType = "Client";
            band.ClientId = client.Id;
            band.CoachId = null;
            band.HolderName = $"{client.LastName} {client.FirstName}";
        }
        else if (request.HolderType == "Coach")
        {
            var coach = await db.Coaches.FirstOrDefaultAsync(x => x.Id == request.HolderId);
            if (coach is null)
            {
                throw new KeyNotFoundException("Тренер не найден.");
            }

            if (coach.Status != "Active")
            {
                throw new InvalidOperationException("Браслет можно выдать только активному тренеру.");
            }

            var coachHasActiveBand = await db.Bands.AnyAsync(x =>
                x.CoachId == coach.Id && x.HolderType == "Coach" && x.Status == "Active");
            if (coachHasActiveBand)
            {
                throw new InvalidOperationException("У тренера уже есть активный браслет.");
            }

            band.HolderType = "Coach";
            band.ClientId = null;
            band.CoachId = coach.Id;
            band.HolderName = $"{coach.LastName} {coach.FirstName}";
        }
        else
        {
            throw new ArgumentException("HolderType должен быть Client или Coach.");
        }

        band.Status = "Active";
        band.IssuedAtUtc = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return band;
    }

    public async Task<Band?> BlockAsync(Guid id)
    {
        var band = await db.Bands.FirstOrDefaultAsync(x => x.Id == id);
        if (band is null)
        {
            return null;
        }

        var hasOpenVisit = await db.VisitSessions.AnyAsync(x => x.BandId == id && x.Status == "Open");
        if (hasOpenVisit)
        {
            throw new InvalidOperationException("Нельзя заблокировать браслет: по нему есть открытое посещение.");
        }

        band.Status = "Blocked";
        await db.SaveChangesAsync();
        return band;
    }

    private static void ValidateBandStatus(string status)
    {
        if (status is not ("Available" or "Active" or "Blocked" or "Lost"))
        {
            throw new ArgumentException("Статус браслета должен быть Available, Active, Blocked или Lost.");
        }
    }
}
