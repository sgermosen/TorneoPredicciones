namespace CompeTournament.Backend.Betting.Events
{
    using System.Threading.Tasks;

    public interface IEventSettlementHandler
    {
        int Order { get; }

        Task SettleAsync(int eventId);
    }
}
