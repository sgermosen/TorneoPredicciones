namespace CompeTournament.Backend.Jobs
{
    using CompeTournament.Backend.Data;
    using CompeTournament.Backend.Data.Entities;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;

    public class JobExecutor : IJobExecutor
    {
        private const int MaxErrorLength = 500;

        private static readonly TimeSpan Lease = TimeSpan.FromMinutes(5);
        private static readonly TimeSpan Tolerance = TimeSpan.FromMilliseconds(500);

        private readonly IServiceScopeFactory _scopes;
        private readonly TimeProvider _clock;
        private readonly ILogger<JobExecutor> _logger;
        private readonly string _owner = $"{Environment.MachineName}:{Guid.NewGuid():N}";

        public JobExecutor(IServiceScopeFactory scopes, TimeProvider clock, ILogger<JobExecutor> logger)
        {
            _scopes = scopes;
            _clock = clock;
            _logger = logger;
        }

        public async Task<bool> RunAsync(JobEntry job, CancellationToken cancellationToken = default)
        {
            var startedAt = Now();
            if (!await AcquireAsync(job, startedAt))
            {
                return false;
            }

            string error = null;
            try
            {
                using var scope = _scopes.CreateScope();
                await ((IJob)scope.ServiceProvider.GetRequiredService(job.Type)).RunAsync(cancellationToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Falló la tarea {Job}.", job.Name);
                error = ex.Message.Length > MaxErrorLength ? ex.Message[..MaxErrorLength] : ex.Message;
            }

            await ReleaseAsync(job, startedAt, error);
            return error == null;
        }

        private async Task<bool> AcquireAsync(JobEntry job, DateTime now)
        {
            using var scope = _scopes.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            if (!await context.JobStates.AnyAsync(j => j.Name == job.Name))
            {
                try
                {
                    context.JobStates.Add(new JobState { Name = job.Name, Owner = _owner, LeasedUntil = now + Lease, StartedAt = now });
                    await context.SaveChangesAsync();
                    return true;
                }
                catch (DbUpdateException)
                {
                    context.ChangeTracker.Clear();
                }
            }

            var until = now + Lease;
            var taken = await context.JobStates
                .Where(j => j.Name == job.Name && j.LeasedUntil <= now)
                .ExecuteUpdateAsync(j => j
                    .SetProperty(x => x.Owner, _owner)
                    .SetProperty(x => x.LeasedUntil, until)
                    .SetProperty(x => x.StartedAt, now));
            return taken == 1;
        }

        private async Task ReleaseAsync(JobEntry job, DateTime startedAt, string error)
        {
            using var scope = _scopes.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var finishedAt = Now();
            var next = startedAt + job.Interval - Tolerance;
            var failures = error == null ? 0 : 1;
            await context.JobStates
                .Where(j => j.Name == job.Name && j.Owner == _owner)
                .ExecuteUpdateAsync(j => j
                    .SetProperty(x => x.LeasedUntil, next)
                    .SetProperty(x => x.FinishedAt, finishedAt)
                    .SetProperty(x => x.LastError, error)
                    .SetProperty(x => x.Runs, x => x.Runs + 1)
                    .SetProperty(x => x.Failures, x => x.Failures + failures));
        }

        private DateTime Now() => _clock.GetUtcNow().UtcDateTime;
    }
}
