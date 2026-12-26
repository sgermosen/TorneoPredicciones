namespace CompeTournament.Backend.Betting
{
    using CompeTournament.Backend.Betting.Catalog;
    using CompeTournament.Backend.Betting.Events;
    using CompeTournament.Backend.Betting.Pricing;
    using CompeTournament.Backend.Betting.Settlement;
    using CompeTournament.Backend.Realtime;
    using Microsoft.Extensions.DependencyInjection;

    public static class BettingModule
    {
        public static IServiceCollection AddBetting(this IServiceCollection services)
        {
            services.AddSingleton<PricingEngine>();
            services.AddSingleton<MarketFactory>();
            services.AddSingleton<MarketGrader>();
            services.AddTransient<CatalogSeeder>();
            services.AddScoped<IEventFactory, EventFactory>();
            services.AddScoped<IEventAccessService, EventAccessService>();
            services.AddScoped<IEventService, EventService>();
            services.AddSingleton<ISportsbookNotifier, SportsbookNotifier>();
            return services;
        }
    }
}
