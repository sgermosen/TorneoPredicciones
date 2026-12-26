namespace CompeTournament.Backend.Helpers
{
    using CompeTournament.Shared.Tournaments;
    using System.Threading.Tasks;

    public interface IPredictionService
    {
        Task<ServiceResult<PredictionDto>> SaveAsync(string userId, PredictionRequest request);
    }
}
