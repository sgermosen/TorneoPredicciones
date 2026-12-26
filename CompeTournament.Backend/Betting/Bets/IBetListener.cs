namespace CompeTournament.Backend.Betting.Bets
{
    using CompeTournament.Backend.Data.Entities;
    using System.Threading.Tasks;

    public interface IBetListener
    {
        Task PlacedAsync(Bet bet);

        Task ClosedAsync(Bet bet);
    }
}
