using Microsoft.EntityFrameworkCore;
using rut_fitness_club.net.database;
using rut_fitness_club.net.dto.request;
using rut_fitness_club.net.interfaces;
using rut_fitness_club.net.model;

namespace rut_fitness_club.net.services;

/// <summary>
/// Сервис записей клиентов на групповые тренировки.
/// </summary>
public class TrainingBookingService(FitnessClubDbContext db) : ITrainingBookingService
{
    public async Task<IReadOnlyList<TrainingBooking>> GetAllAsync()
        => await db.TrainingBookings.AsNoTracking().OrderByDescending(x => x.BookedAtUtc).ToListAsync();

    public async Task<TrainingBooking?> GetByIdAsync(Guid id)
        => await db.TrainingBookings.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<TrainingBooking> CreateAsync(CreateTrainingBookingRequest request)
    {
        var now = DateTime.UtcNow;

        var client = await db.Clients.FirstOrDefaultAsync(x => x.Id == request.ClientId);
        if (client is null)
        {
            throw new KeyNotFoundException("Клиент не найден.");
        }

        if (client.Status != "Active")
        {
            throw new InvalidOperationException("На тренировку можно записать только активного клиента.");
        }

        var session = await db.TrainingSessions.FirstOrDefaultAsync(x => x.Id == request.TrainingSessionId);
        if (session is null)
        {
            throw new KeyNotFoundException("Тренировка не найдена.");
        }

        if (session.Status != "Scheduled")
        {
            throw new InvalidOperationException("Запись возможна только на запланированную тренировку.");
        }

        if (session.StartsAtUtc <= now)
        {
            throw new InvalidOperationException("Нельзя записаться на тренировку, которая уже началась или прошла.");
        }

        if (session.AvailableSlots <= 0)
        {
            throw new InvalidOperationException("На тренировке нет свободных мест.");
        }

        var alreadyBooked = await db.TrainingBookings.AnyAsync(x =>
            x.ClientId == client.Id && x.TrainingSessionId == session.Id && x.Status == "Active");
        if (alreadyBooked)
        {
            throw new InvalidOperationException("Клиент уже записан на эту тренировку.");
        }

        var contract = await db.AccessContracts
            .Where(x => x.ClientId == client.Id && x.HolderType == "Client" && (x.Status == "Active" || x.Status == "Frozen"))
            .OrderByDescending(x => x.CreatedAtUtc)
            .FirstOrDefaultAsync();

        if (contract is null)
        {
            throw new InvalidOperationException("У клиента нет активного абонемента.");
        }

        if (contract.Status == "Frozen")
        {
            throw new InvalidOperationException("Нельзя записаться на тренировку: абонемент заморожен.");
        }

        if (contract.EndDateUtc is not null && contract.EndDateUtc < now)
        {
            throw new InvalidOperationException("Нельзя записаться на тренировку: абонемент истек.");
        }

        var plan = await db.SubscriptionPlans.FirstAsync(x => x.Id == contract.PlanId);
        if (!plan.AllowsGroupTraining)
        {
            throw new InvalidOperationException("Тариф клиента не разрешает групповые тренировки.");
        }

        session.AvailableSlots -= 1;

        var booking = new TrainingBooking
        {
            Id = request.Id ?? Guid.NewGuid(),
            ClientId = client.Id,
            ClientName = $"{client.LastName} {client.FirstName}",
            TrainingSessionId = session.Id,
            TrainingSessionName = session.Name,
            ContractId = contract.Id,
            BookedAtUtc = now,
            Status = "Active"
        };

        db.TrainingBookings.Add(booking);
        await db.SaveChangesAsync();
        return booking;
    }

    public async Task<TrainingBooking?> CancelAsync(Guid id)
    {
        var booking = await db.TrainingBookings.FirstOrDefaultAsync(x => x.Id == id);
        if (booking is null)
        {
            return null;
        }

        if (booking.Status != "Active")
        {
            throw new InvalidOperationException("Отменить можно только активную запись.");
        }

        var session = await db.TrainingSessions.FirstOrDefaultAsync(x => x.Id == booking.TrainingSessionId);
        if (session is null)
        {
            throw new KeyNotFoundException("Тренировка не найдена.");
        }

        booking.Status = "Cancelled";
        session.AvailableSlots += 1;

        await db.SaveChangesAsync();
        return booking;
    }
}
