namespace CompeTournament.Backend.Jobs
{
    using CompeTournament.Backend.Betting.Events;
    using System.Threading;
    using System.Threading.Tasks;

    public class SettlementJob : IJob
    {
        private readonly IEventService _events;

        public SettlementJob(IEventService events)
        {
            _events = events;
        }

        public Task RunAsync(CancellationToken cancellationToken) => _events.SettlePendingAsync();
    }
}
