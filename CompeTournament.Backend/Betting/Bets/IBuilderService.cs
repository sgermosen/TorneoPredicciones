namespace CompeTournament.Backend.Betting.Bets
{
    using CompeTournament.Backend.Helpers;
    using CompeTournament.Shared.Bets;
    using System.Threading.Tasks;

    public interface IBuilderService
    {
        Task<ServiceResult<BuilderQuoteDto>> CreateAsync(int eventId, BuilderRequest request);
    }
}
