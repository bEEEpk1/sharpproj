using Microsoft.EntityFrameworkCore;
using rut_fitness_club.net.database;
using rut_fitness_club.net.dto;
using rut_fitness_club.net.dto.request;
using rut_fitness_club.net.dto.response;
using rut_fitness_club.net.interfaces;
using rut_fitness_club.net.model;

namespace rut_fitness_club.net.services;

/// <summary>
/// Сервис клиентов.
/// </summary>
public class ClientService(FitnessClubDbContext db, IMapper mapper) : IClientService
{
    public async Task<IReadOnlyList<Client>> GetAllAsync()
        => await db.Clients.AsNoTracking().OrderBy(x => x.LastName).ThenBy(x => x.FirstName).ToListAsync();

    public async Task<Client?> GetByIdAsync(Guid id)
        => await db.Clients.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<ClientProfileResponse?> GetProfileAsync(Guid id)
    {
        var client = await db.Clients.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (client is null)
        {
            return null;
        }

        var band = await db.Bands.AsNoTracking()
            .FirstOrDefaultAsync(x => x.ClientId == id && x.HolderType == "Client" && x.Status == "Active");

        var contract = await db.AccessContracts.AsNoTracking()
            .Where(x => x.ClientId == id && x.HolderType == "Client" && (x.Status == "Active" || x.Status == "Frozen"))
            .OrderByDescending(x => x.CreatedAtUtc)
            .FirstOrDefaultAsync();

        var openVisit = await db.VisitSessions.AsNoTracking()
            .FirstOrDefaultAsync(x => x.ClientId == id && x.HolderType == "Client" && x.Status == "Open");

        var activeBookings = await db.TrainingBookings.AsNoTracking()
            .Where(x => x.ClientId == id && x.Status == "Active")
            .OrderByDescending(x => x.BookedAtUtc)
            .ToListAsync();

        return new ClientProfileResponse
        {
            Client = mapper.Map(client),
            ActiveBand = band is null ? null : mapper.Map(band),
            CurrentContract = contract is null ? null : mapper.Map(contract),
            OpenVisit = openVisit is null ? null : mapper.Map(openVisit),
            ActiveTrainingBookings = activeBookings.Select(mapper.Map)
        };
    }

    public async Task<Client> CreateAsync(CreateClientRequest request)
    {
        ValidatePerson(request.LastName, request.FirstName, request.Phone, request.Email);

        if (await db.Clients.AnyAsync(x => x.Email == request.Email))
        {
            throw new InvalidOperationException("Клиент с такой почтой уже существует.");
        }

        if (await db.Clients.AnyAsync(x => x.Phone == request.Phone))
        {
            throw new InvalidOperationException("Клиент с таким телефоном уже существует.");
        }

        var client = new Client
        {
            Id = request.Id ?? Guid.NewGuid(),
            LastName = request.LastName.Trim(),
            FirstName = request.FirstName.Trim(),
            BirthDate = request.BirthDate,
            Gender = request.Gender.Trim(),
            Phone = request.Phone.Trim(),
            Email = request.Email.Trim(),
            JoinedAtUtc = DateTime.UtcNow,
            Status = "Active"
        };

        db.Clients.Add(client);
        await db.SaveChangesAsync();
        return client;
    }

    public async Task<Client?> UpdateAsync(Guid id, UpdateClientRequest request)
    {
        ValidatePerson(request.LastName, request.FirstName, request.Phone, request.Email);
        ValidateClientStatus(request.Status);

        var client = await db.Clients.FirstOrDefaultAsync(x => x.Id == id);
        if (client is null)
        {
            return null;
        }

        if (await db.Clients.AnyAsync(x => x.Id != id && x.Email == request.Email))
        {
            throw new InvalidOperationException("Клиент с такой почтой уже существует.");
        }

        if (await db.Clients.AnyAsync(x => x.Id != id && x.Phone == request.Phone))
        {
            throw new InvalidOperationException("Клиент с таким телефоном уже существует.");
        }

        client.LastName = request.LastName.Trim();
        client.FirstName = request.FirstName.Trim();
        client.BirthDate = request.BirthDate;
        client.Gender = request.Gender.Trim();
        client.Phone = request.Phone.Trim();
        client.Email = request.Email.Trim();
        client.Status = request.Status.Trim();

        await db.SaveChangesAsync();
        return client;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var client = await db.Clients.FirstOrDefaultAsync(x => x.Id == id);
        if (client is null)
        {
            return false;
        }

        var hasOpenVisit = await db.VisitSessions.AnyAsync(x => x.ClientId == id && x.HolderType == "Client" && x.Status == "Open");
        if (hasOpenVisit)
        {
            throw new InvalidOperationException("Нельзя удалить клиента: у него есть открытое посещение.");
        }

        db.Clients.Remove(client);
        await db.SaveChangesAsync();
        return true;
    }

    private static void ValidatePerson(string lastName, string firstName, string phone, string email)
    {
        if (string.IsNullOrWhiteSpace(lastName))
        {
            throw new ArgumentException("Фамилия не должна быть пустой.");
        }

        if (string.IsNullOrWhiteSpace(firstName))
        {
            throw new ArgumentException("Имя не должно быть пустым.");
        }

        if (string.IsNullOrWhiteSpace(phone))
        {
            throw new ArgumentException("Телефон не должен быть пустым.");
        }

        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
        {
            throw new ArgumentException("Некорректная почта.");
        }
    }

    private static void ValidateClientStatus(string status)
    {
        if (status is not ("Active" or "Blocked" or "Archived"))
        {
            throw new ArgumentException("Статус клиента должен быть Active, Blocked или Archived.");
        }
    }
}
