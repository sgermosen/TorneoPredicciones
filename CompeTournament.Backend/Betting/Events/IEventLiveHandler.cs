namespace CompeTournament.Backend.Betting.Events
{
    using System.Threading.Tasks;

    public interface IEventLiveHandler
    {
        Task LiveAsync(int eventId);
    }
}
