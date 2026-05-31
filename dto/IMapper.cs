using rut_fitness_club.net.dto.response;
using rut_fitness_club.net.model;

namespace rut_fitness_club.net.dto;

/// <summary>
/// Контракт маппера доменных моделей в DTO ответов API.
/// </summary>
public interface IMapper
{
    ClientResponse Map(Client client);
    CoachResponse Map(Coach coach);
    BandResponse Map(Band band);
    SubscriptionPlanResponse Map(SubscriptionPlan plan);
    AccessContractResponse Map(AccessContract contract);
    PaymentTransactionResponse Map(PaymentTransaction transaction);
    TrainingSessionResponse Map(TrainingSession session);
    TrainingBookingResponse Map(TrainingBooking booking);
    VisitSessionResponse Map(VisitSession visit);
}
