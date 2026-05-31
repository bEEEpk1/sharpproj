using rut_fitness_club.net.dto.response;
using rut_fitness_club.net.model;

namespace rut_fitness_club.net.dto;

/// <summary>
/// Реализация маппинга доменных моделей в DTO ответов API.
/// </summary>
public class Mapper : IMapper
{
    public ClientResponse Map(Client client) => new()
    {
        Id = client.Id,
        LastName = client.LastName,
        FirstName = client.FirstName,
        BirthDate = client.BirthDate,
        Gender = client.Gender,
        Phone = client.Phone,
        Email = client.Email,
        JoinedAtUtc = client.JoinedAtUtc,
        Status = client.Status
    };

    public CoachResponse Map(Coach coach) => new()
    {
        Id = coach.Id,
        LastName = coach.LastName,
        FirstName = coach.FirstName,
        Specialization = coach.Specialization,
        Phone = coach.Phone,
        Email = coach.Email,
        JoinedAtUtc = coach.JoinedAtUtc,
        Status = coach.Status
    };

    public BandResponse Map(Band band) => new()
    {
        Id = band.Id,
        RfidUid = band.RfidUid,
        Status = band.Status,
        HolderType = band.HolderType,
        ClientId = band.ClientId,
        CoachId = band.CoachId,
        HolderName = band.HolderName,
        CreatedAtUtc = band.CreatedAtUtc,
        IssuedAtUtc = band.IssuedAtUtc
    };

    public SubscriptionPlanResponse Map(SubscriptionPlan plan) => new()
    {
        Id = plan.Id,
        Name = plan.Name,
        PlanType = plan.PlanType,
        Price = plan.Price,
        DurationDays = plan.DurationDays,
        VisitLimit = plan.VisitLimit,
        AllowsGroupTraining = plan.AllowsGroupTraining,
        Description = plan.Description
    };

    public AccessContractResponse Map(AccessContract contract) => new()
    {
        Id = contract.Id,
        HolderType = contract.HolderType,
        ClientId = contract.ClientId,
        CoachId = contract.CoachId,
        HolderName = contract.HolderName,
        PlanId = contract.PlanId,
        PlanName = contract.PlanName,
        StartDateUtc = contract.StartDateUtc,
        EndDateUtc = contract.EndDateUtc,
        Status = contract.Status,
        RemainingVisits = contract.RemainingVisits,
        PriceSnapshot = contract.PriceSnapshot,
        CreatedAtUtc = contract.CreatedAtUtc,
        FreeFreezeUsed = contract.FreeFreezeUsed,
        FrozenFromUtc = contract.FrozenFromUtc,
        FrozenUntilUtc = contract.FrozenUntilUtc,
        FrozenDaysTotal = contract.FrozenDaysTotal
    };

    public PaymentTransactionResponse Map(PaymentTransaction transaction) => new()
    {
        Id = transaction.Id,
        ContractId = transaction.ContractId,
        ClientId = transaction.ClientId,
        ClientName = transaction.ClientName,
        CreatedAtUtc = transaction.CreatedAtUtc,
        Type = transaction.Type,
        Amount = transaction.Amount,
        Status = transaction.Status
    };

    public TrainingSessionResponse Map(TrainingSession session) => new()
    {
        Id = session.Id,
        CoachId = session.CoachId,
        CoachName = session.CoachName,
        Name = session.Name,
        TrainingType = session.TrainingType,
        StartsAtUtc = session.StartsAtUtc,
        DurationMinutes = session.DurationMinutes,
        Capacity = session.Capacity,
        AvailableSlots = session.AvailableSlots,
        Status = session.Status
    };

    public TrainingBookingResponse Map(TrainingBooking booking) => new()
    {
        Id = booking.Id,
        ClientId = booking.ClientId,
        ClientName = booking.ClientName,
        TrainingSessionId = booking.TrainingSessionId,
        TrainingSessionName = booking.TrainingSessionName,
        ContractId = booking.ContractId,
        BookedAtUtc = booking.BookedAtUtc,
        Status = booking.Status
    };

    public VisitSessionResponse Map(VisitSession visit) => new()
    {
        Id = visit.Id,
        HolderType = visit.HolderType,
        ClientId = visit.ClientId,
        CoachId = visit.CoachId,
        HolderName = visit.HolderName,
        BandId = visit.BandId,
        RfidUid = visit.RfidUid,
        ContractId = visit.ContractId,
        CheckInAtUtc = visit.CheckInAtUtc,
        CheckOutAtUtc = visit.CheckOutAtUtc,
        DurationMinutes = visit.DurationMinutes,
        Status = visit.Status
    };
}
