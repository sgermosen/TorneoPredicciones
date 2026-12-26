namespace CompeTournament.Backend.Plays
{
    using System.Threading.Tasks;

    public interface IPlayGate
    {
        Task<string> CheckAsync(PlayRequest request);
    }
}
