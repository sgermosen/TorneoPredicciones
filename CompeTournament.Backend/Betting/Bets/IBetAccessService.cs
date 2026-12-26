namespace CompeTournament.Backend.Betting.Bets
{
    using CompeTournament.Backend.Data.Entities;
    using System.Linq;
    using System.Threading.Tasks;

    public interface IBetAccessService
    {
        IQueryable<Bet> VisibleTo(string userId);

        Task<bool> CanViewAsync(int betId, string userId);
    }
}
