using rut_fitness_club.net.model;

namespace rut_fitness_club.net.interfaces;

public interface IReceiptService
{
    ReceiptFile BuildContractReceipt(AccessContract contract);
}
