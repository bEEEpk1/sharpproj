using rut_fitness_club.net.dto.request;
using rut_fitness_club.net.model;

namespace rut_fitness_club.net.interfaces;

public interface IVisitService
{
    Task<IReadOnlyList<VisitSession>> GetAllAsync();
    Task<VisitSession?> GetByIdAsync(Guid id);
    Task<VisitSession> CheckInAsync(RfidRequest request);
    Task<VisitSession> CheckOutAsync(RfidRequest request);
}
