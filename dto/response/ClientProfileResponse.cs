namespace rut_fitness_club.net.dto.response;

public record ClientProfileResponse
{
    public ClientResponse Client { get; init; } = new();
    public BandResponse? ActiveBand { get; init; }
    public AccessContractResponse? CurrentContract { get; init; }
    public VisitSessionResponse? OpenVisit { get; init; }
    public IEnumerable<TrainingBookingResponse> ActiveTrainingBookings { get; init; } = [];
}
