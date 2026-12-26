using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CompeTournament.Backend.Data;
using CompeTournament.Backend.Data.Entities;
using CompeTournament.Backend.Jobs;
using CompeTournament.Shared.Sportsbook;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace CompeTournament.Tests
{
    public class JobsTests : IClassFixture<ApiFactory>
    {
        private readonly WebApplicationFactory<Backend.Program> _factory;
        private readonly CountingJob.Counter _counter = new();

        public JobsTests(ApiFactory factory)
        {
            _factory = factory.WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
            {
                services.AddSingleton(_counter);
                services.AddJob<CountingJob>("conteo", TimeSpan.Zero);
                services.AddJob<FailingJob>("falla", TimeSpan.Zero);
            }));
        }

        [Fact]
        public async Task Job_waits_for_its_interval_even_on_another_server()
        {
            var job = new JobEntry("espera", typeof(CountingJob), TimeSpan.FromMinutes(1));

            Assert.True(await Server().RunAsync(job));
            Assert.False(await Server().RunAsync(job));
            Assert.Equal(1, _counter.Value);
        }

        [Fact]
        public async Task Only_one_server_takes_a_turn()
        {
            var job = new JobEntry("turno", typeof(CountingJob), TimeSpan.FromMinutes(1));
            var ran = await Task.WhenAll(Enumerable.Range(0, 6).Select(_ => Task.Run(() => Server().RunAsync(job))));

            Assert.Equal(1, ran.Count(r => r));
            Assert.Equal(1, _counter.Value);
        }

        [Fact]
        public async Task Failed_job_keeps_its_error_and_runs_again()
        {
            var job = new JobEntry("falla", typeof(FailingJob), TimeSpan.Zero);
            Assert.False(await Server().RunAsync(job));
            Assert.False(await Server().RunAsync(job));

            var state = await _factory.InScopeAsync(services =>
                services.GetRequiredService<ApplicationDbContext>().JobStates.AsNoTracking().SingleAsync(j => j.Name == "falla"));
            Assert.Equal(2, state.Runs);
            Assert.Equal(2, state.Failures);
            Assert.Equal(FailingJob.Error, state.LastError);
        }

        [Fact]
        public async Task Settlement_job_finishes_what_was_left_pending()
        {
            var id = await _factory.MatchAsync();
            await _factory.EventsAsync(e => e.FinishAsync(id, new EventResultRequest { HomeScore = 2, AwayScore = 1 }));
            await _factory.InScopeAsync(services => services.GetRequiredService<ApplicationDbContext>().SportEvents
                .Where(e => e.Id == id)
                .ExecuteUpdateAsync(e => e.SetProperty(x => x.SettledAt, (DateTime?)null)));

            var job = _factory.Services.GetServices<JobEntry>().Single(j => j.Type == typeof(SettlementJob));
            Assert.True(await Server().RunAsync(job));
            Assert.NotNull((await _factory.EventAsync(id)).SettledAt);
        }

        private JobExecutor Server() =>
            new(_factory.Services.GetRequiredService<IServiceScopeFactory>(), TimeProvider.System, NullLogger<JobExecutor>.Instance);

        private sealed class CountingJob : IJob
        {
            private readonly Counter _counter;

            public CountingJob(Counter counter)
            {
                _counter = counter;
            }

            public Task RunAsync(CancellationToken cancellationToken)
            {
                _counter.Add();
                return Task.CompletedTask;
            }

            public sealed class Counter
            {
                private int _value;

                public int Value => _value;

                public void Add() => Interlocked.Increment(ref _value);
            }
        }

        private sealed class FailingJob : IJob
        {
            public const string Error = "No respondió el proveedor";

            public Task RunAsync(CancellationToken cancellationToken) => throw new InvalidOperationException(Error);
        }
    }
}
