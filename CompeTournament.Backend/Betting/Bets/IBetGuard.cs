namespace CompeTournament.Backend.Betting.Bets
{
    using System.Threading.Tasks;

    public interface IBetGuard
    {
        Task CheckAsync(BetDraft draft);
    }
}
