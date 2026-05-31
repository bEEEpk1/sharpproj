using Microsoft.EntityFrameworkCore;
using rut_fitness_club.net.database;
using rut_fitness_club.net.dto.request;
using rut_fitness_club.net.interfaces;
using rut_fitness_club.net.model;

namespace rut_fitness_club.net.services;

/// <summary>
/// Сервис групповых тренировок.
/// </summary>
public class TrainingSessionService(FitnessClubDbContext db) : ITrainingSessionService
{
    public async Task<IReadOnlyList<TrainingSession>> GetAllAsync()
        => await db.TrainingSessions.AsNoTracking().OrderBy(x => x.StartsAtUtc).ToListAsync();

    public async Task<TrainingSession?> GetByIdAsync(Guid id)
        => await db.TrainingSessions.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<TrainingSession> CreateAsync(CreateTrainingSessionRequest request)
    {
        ValidateSession(request.Name, request.TrainingType, request.DurationMinutes, request.Capacity);

        var coach = await db.Coaches.FirstOrDefaultAsync(x => x.Id == request.CoachId);
        if (coach is null)
        {
            throw new KeyNotFoundException("Тренер не найден.");
        }

        if (coach.Status != "Active")
        {
            throw new InvalidOperationException("Тренировку может вести только активный тренер.");
        }

        var session = new TrainingSession
        {
            Id = request.Id ?? Guid.NewGuid(),
            CoachId = coach.Id,
            CoachName = $"{coach.LastName} {coach.FirstName}",
            Name = request.Name.Trim(),
            TrainingType = request.TrainingType.Trim(),
            StartsAtUtc = request.StartsAtUtc,
            DurationMinutes = request.DurationMinutes,
            Capacity = request.Capacity,
            AvailableSlots = request.Capacity,
            Status = "Scheduled"
        };

        db.TrainingSessions.Add(session);
        await db.SaveChangesAsync();
        return session;
    }

    public async Task<TrainingSession?> UpdateAsync(Guid id, UpdateTrainingSessionRequest request)
    {
        ValidateSession(request.Name, request.TrainingType, request.DurationMinutes, request.Capacity);
        ValidateSessionStatus(request.Status);

        var session = await db.TrainingSessions.FirstOrDefaultAsync(x => x.Id == id);
        if (session is null)
        {
            return null;
        }

        var activeBookings = await db.TrainingBookings.CountAsync(x => x.TrainingSessionId == id && x.Status == "Active");
        if (request.Capacity < activeBookings)
        {
            throw new InvalidOperationException("Вместимость не может быть меньше количества активных записей.");
        }

        var coach = await db.Coaches.FirstOrDefaultAsync(x => x.Id == request.CoachId);
        if (coach is null)
        {
            throw new KeyNotFoundException("Тренер не найден.");
        }

        if (coach.Status != "Active")
        {
            throw new InvalidOperationException("Тренировку может вести только активный тренер.");
        }

        session.CoachId = coach.Id;
        session.CoachName = $"{coach.LastName} {coach.FirstName}";
        session.Name = request.Name.Trim();
        session.TrainingType = request.TrainingType.Trim();
        session.StartsAtUtc = request.StartsAtUtc;
        session.DurationMinutes = request.DurationMinutes;
        session.Capacity = request.Capacity;
        session.AvailableSlots = request.Capacity - activeBookings;
        session.Status = request.Status.Trim();

        await db.SaveChangesAsync();
        return session;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var session = await db.TrainingSessions.FirstOrDefaultAsync(x => x.Id == id);
        if (session is null)
        {
            return false;
        }

        var hasActiveBookings = await db.TrainingBookings.AnyAsync(x => x.TrainingSessionId == id && x.Status == "Active");
        if (hasActiveBookings)
        {
            throw new InvalidOperationException("Нельзя удалить тренировку: на нее есть активные записи.");
        }

        db.TrainingSessions.Remove(session);
        await db.SaveChangesAsync();
        return true;
    }

    private static void ValidateSession(string name, string type, int durationMinutes, int capacity)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Название тренировки не должно быть пустым.");
        }

        if (string.IsNullOrWhiteSpace(type))
        {
            throw new ArgumentException("Тип тренировки не должен быть пустым.");
        }

        if (durationMinutes <= 0)
        {
            throw new ArgumentException("Длительность тренировки должна быть положительной.");
        }

        if (capacity <= 0)
        {
            throw new ArgumentException("Вместимость тренировки должна быть положительной.");
        }
    }

    private static void ValidateSessionStatus(string status)
    {
        if (status is not ("Scheduled" or "Cancelled" or "Completed"))
        {
            throw new ArgumentException("Статус тренировки должен быть Scheduled, Cancelled или Completed.");
        }
    }
}
