namespace CompeTournament.Backend.Jobs
{
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using System;

    public static class JobsModule
    {
        private const int MinSeconds = 5;

        public static IServiceCollection AddJobs(this IServiceCollection services, IConfiguration configuration)
        {
            var seconds = Math.Max(MinSeconds, configuration.GetValue("Scheduler:IntervalSeconds", 60));
            services.AddSingleton<IJobExecutor, JobExecutor>();
            services.AddHostedService<JobRunner>();
            services.AddJob<MatchesJob>("partidos", TimeSpan.FromSeconds(seconds));
            services.AddJob<SettlementJob>("liquidaciones", TimeSpan.FromSeconds(30));
            services.AddJob<FavoritesJob>("favoritos", TimeSpan.FromMinutes(1));
            return services;
        }

        public static IServiceCollection AddJob<TJob>(this IServiceCollection services, string name, TimeSpan interval)
            where TJob : class, IJob
        {
            services.AddScoped<TJob>();
            services.AddSingleton(new JobEntry(name, typeof(TJob), interval));
            return services;
        }
    }
}
