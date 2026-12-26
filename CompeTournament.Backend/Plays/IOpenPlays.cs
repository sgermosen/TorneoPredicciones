namespace CompeTournament.Backend.Plays
{
    using System.Threading.Tasks;

    public interface IOpenPlays
    {
        Task CancelAsync(string userId, string reason);
    }
}
