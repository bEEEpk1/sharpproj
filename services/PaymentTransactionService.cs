using Microsoft.EntityFrameworkCore;
using rut_fitness_club.net.database;
using rut_fitness_club.net.interfaces;
using rut_fitness_club.net.model;

namespace rut_fitness_club.net.services;

/// <summary>
/// Сервис просмотра платежных операций.
/// </summary>
public class PaymentTransactionService(FitnessClubDbContext db) : IPaymentTransactionService
{
    public async Task<IReadOnlyList<PaymentTransaction>> GetAllAsync()
        => await db.PaymentTransactions.AsNoTracking().OrderByDescending(x => x.CreatedAtUtc).ToListAsync();

    public async Task<PaymentTransaction?> GetByIdAsync(Guid id)
        => await db.PaymentTransactions.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
}
