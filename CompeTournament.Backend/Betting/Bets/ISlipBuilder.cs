namespace CompeTournament.Backend.Betting.Bets
{
    using CompeTournament.Shared.Bets;
    using System.Threading.Tasks;

    public interface ISlipBuilder
    {
        Task<BetDraft> BuildAsync(string userId, SlipRequest request);

        Task<int> LiveDelayAsync(SlipRequest request);
    }
}
