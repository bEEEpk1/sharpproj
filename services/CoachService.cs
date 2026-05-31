using Microsoft.EntityFrameworkCore;
using rut_fitness_club.net.database;
using rut_fitness_club.net.dto.request;
using rut_fitness_club.net.interfaces;
using rut_fitness_club.net.model;

namespace rut_fitness_club.net.services;

/// <summary>
/// Сервис тренеров.
/// </summary>
public class CoachService(FitnessClubDbContext db) : ICoachService
{
    public async Task<IReadOnlyList<Coach>> GetAllAsync()
        => await db.Coaches.AsNoTracking().OrderBy(x => x.LastName).ThenBy(x => x.FirstName).ToListAsync();

    public async Task<Coach?> GetByIdAsync(Guid id)
        => await db.Coaches.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<Coach> CreateAsync(CreateCoachRequest request)
    {
        ValidateCoach(request.LastName, request.FirstName, request.Specialization, request.Phone, request.Email);

        if (await db.Coaches.AnyAsync(x => x.Email == request.Email))
        {
            throw new InvalidOperationException("Тренер с такой почтой уже существует.");
        }

        if (await db.Coaches.AnyAsync(x => x.Phone == request.Phone))
        {
            throw new InvalidOperationException("Тренер с таким телефоном уже существует.");
        }

        var coach = new Coach
        {
            Id = request.Id ?? Guid.NewGuid(),
            LastName = request.LastName.Trim(),
            FirstName = request.FirstName.Trim(),
            Specialization = request.Specialization.Trim(),
            Phone = request.Phone.Trim(),
            Email = request.Email.Trim(),
            JoinedAtUtc = DateTime.UtcNow,
            Status = "Active"
        };

        db.Coaches.Add(coach);
        await db.SaveChangesAsync();
        return coach;
    }

    public async Task<Coach?> UpdateAsync(Guid id, UpdateCoachRequest request)
    {
        ValidateCoach(request.LastName, request.FirstName, request.Specialization, request.Phone, request.Email);
        ValidateCoachStatus(request.Status);

        var coach = await db.Coaches.FirstOrDefaultAsync(x => x.Id == id);
        if (coach is null)
        {
            return null;
        }

        if (await db.Coaches.AnyAsync(x => x.Id != id && x.Email == request.Email))
        {
            throw new InvalidOperationException("Тренер с такой почтой уже существует.");
        }

        if (await db.Coaches.AnyAsync(x => x.Id != id && x.Phone == request.Phone))
        {
            throw new InvalidOperationException("Тренер с таким телефоном уже существует.");
        }

        coach.LastName = request.LastName.Trim();
        coach.FirstName = request.FirstName.Trim();
        coach.Specialization = request.Specialization.Trim();
        coach.Phone = request.Phone.Trim();
        coach.Email = request.Email.Trim();
        coach.Status = request.Status.Trim();

        await db.SaveChangesAsync();
        return coach;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var coach = await db.Coaches.FirstOrDefaultAsync(x => x.Id == id);
        if (coach is null)
        {
            return false;
        }

        var hasFutureSessions = await db.TrainingSessions.AnyAsync(x => x.CoachId == id && x.Status == "Scheduled");
        if (hasFutureSessions)
        {
            throw new InvalidOperationException("Нельзя удалить тренера: у него есть запланированные тренировки.");
        }

        db.Coaches.Remove(coach);
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<Coach?> DismissAsync(Guid id)
    {
        var coach = await db.Coaches.FirstOrDefaultAsync(x => x.Id == id);
        if (coach is null)
        {
            return null;
        }

        if (coach.Status == "Fired")
        {
            throw new InvalidOperationException("Тренер уже уволен.");
        }

        var hasOpenVisit = await db.VisitSessions.AnyAsync(x => x.CoachId == id && x.HolderType == "Coach" && x.Status == "Open");
        if (hasOpenVisit)
        {
            throw new InvalidOperationException("Нельзя уволить тренера: у него есть открытое посещение клуба.");
        }

        coach.Status = "Fired";

        var contracts = await db.AccessContracts
            .Where(x => x.CoachId == id && x.HolderType == "Coach" && (x.Status == "Active" || x.Status == "Frozen"))
            .ToListAsync();

        foreach (var contract in contracts)
        {
            contract.Status = "Cancelled";
        }

        var bands = await db.Bands
            .Where(x => x.CoachId == id && x.HolderType == "Coach" && x.Status == "Active")
            .ToListAsync();

        foreach (var band in bands)
        {
            band.Status = "Blocked";
        }

        await db.SaveChangesAsync();
        return coach;
    }

    private static void ValidateCoach(string lastName, string firstName, string specialization, string phone, string email)
    {
        if (string.IsNullOrWhiteSpace(lastName))
        {
            throw new ArgumentException("Фамилия тренера не должна быть пустой.");
        }

        if (string.IsNullOrWhiteSpace(firstName))
        {
            throw new ArgumentException("Имя тренера не должно быть пустым.");
        }

        if (string.IsNullOrWhiteSpace(specialization))
        {
            throw new ArgumentException("Специализация тренера не должна быть пустой.");
        }

        if (string.IsNullOrWhiteSpace(phone))
        {
            throw new ArgumentException("Телефон тренера не должен быть пустым.");
        }

        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
        {
            throw new ArgumentException("Некорректная почта тренера.");
        }
    }

    private static void ValidateCoachStatus(string status)
    {
        if (status is not ("Active" or "Suspended" or "Fired"))
        {
            throw new ArgumentException("Статус тренера должен быть Active, Suspended или Fired.");
        }
    }
}
