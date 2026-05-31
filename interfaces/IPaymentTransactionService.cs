using rut_fitness_club.net.model;

namespace rut_fitness_club.net.interfaces;

public interface IPaymentTransactionService
{
    Task<IReadOnlyList<PaymentTransaction>> GetAllAsync();
    Task<PaymentTransaction?> GetByIdAsync(Guid id);
}
