namespace CompeTournament.Backend.Jobs
{
    using CompeTournament.Backend.Helpers;
    using System.Threading;
    using System.Threading.Tasks;

    public class MatchesJob : IJob
    {
        private readonly IMatchScheduler _scheduler;

        public MatchesJob(IMatchScheduler scheduler)
        {
            _scheduler = scheduler;
        }

        public async Task RunAsync(CancellationToken cancellationToken)
        {
            await _scheduler.LockDueMatchesAsync();
            await _scheduler.AutoCloseWithResultsAsync();
        }
    }
}
