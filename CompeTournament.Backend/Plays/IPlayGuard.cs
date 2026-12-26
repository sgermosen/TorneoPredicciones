namespace CompeTournament.Backend.Plays
{
    using System.Threading.Tasks;

    public interface IPlayGuard
    {
        Task<string> CheckAsync(PlayRequest request);
    }
}
