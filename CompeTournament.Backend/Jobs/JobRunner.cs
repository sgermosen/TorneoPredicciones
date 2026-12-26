namespace CompeTournament.Backend.Jobs
{
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Hosting;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;

    public class JobRunner : BackgroundService
    {
        private readonly IEnumerable<JobEntry> _jobs;
        private readonly IJobExecutor _executor;
        private readonly IConfiguration _configuration;
        private readonly ILogger<JobRunner> _logger;

        public JobRunner(IEnumerable<JobEntry> jobs, IJobExecutor executor, IConfiguration configuration, ILogger<JobRunner> logger)
        {
            _jobs = jobs;
            _executor = executor;
            _configuration = configuration;
            _logger = logger;
        }

        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            return _configuration.GetValue("Scheduler:Enabled", true)
                ? Task.WhenAll(_jobs.Select(job => RepeatAsync(job, stoppingToken)))
                : Task.CompletedTask;
        }

        private async Task RepeatAsync(JobEntry job, CancellationToken stoppingToken)
        {
            await Task.Yield();
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await _executor.RunAsync(job, stoppingToken);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    _logger.LogError(ex, "No se pudo registrar la tarea {Job}.", job.Name);
                }

                await Task.Delay(job.Interval, stoppingToken);
            }
        }
    }
}
