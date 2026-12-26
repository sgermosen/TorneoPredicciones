namespace CompeTournament.Backend.Jobs
{
    using System.Threading;
    using System.Threading.Tasks;

    public interface IJobExecutor
    {
        Task<bool> RunAsync(JobEntry job, CancellationToken cancellationToken = default);
    }
}
