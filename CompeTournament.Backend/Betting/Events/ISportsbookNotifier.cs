namespace CompeTournament.Backend.Betting.Events
{
    using CompeTournament.Backend.Data.Entities;
    using System.Threading.Tasks;

    public interface ISportsbookNotifier
    {
        Task EventChangedAsync(SportEvent sportEvent);

        Task WalletChangedAsync(string userId);

        Task SendToUserAsync(string userId, string method, object payload);
    }
}
