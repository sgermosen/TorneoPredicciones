namespace CompeTournament.Backend.Plays
{
    using Microsoft.Extensions.DependencyInjection;

    public static class PlaysModule
    {
        public static IServiceCollection AddPlays(this IServiceCollection services)
        {
            services.AddScoped<IPlayGate, PlayGate>();
            services.AddScoped<IPlayRecorder, PlayRecorder>();
            return services;
        }
    }
}
