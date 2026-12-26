namespace CompeTournament.Backend.Betting
{
    using CompeTournament.Backend.Betting.Bets;
    using CompeTournament.Backend.Betting.Catalog;
    using CompeTournament.Backend.Betting.Events;
    using CompeTournament.Backend.Betting.Pricing;
    using CompeTournament.Backend.Betting.Settlement;
    using CompeTournament.Backend.Plays;
    using CompeTournament.Backend.Realtime;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;

    public static class BettingModule
    {
        public static IServiceCollection AddBetting(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<BettingOptions>(configuration.GetSection("Betting"));
            services.AddSingleton<BuilderPricer>();
            services.AddSingleton<LegGrader>();
            services.AddScoped<ISlipBuilder, SlipBuilder>();
            services.AddScoped<BetService>();
            services.AddScoped<IBetService>(s => s.GetRequiredService<BetService>());
            services.AddScoped<IOpenPlays>(s => s.GetRequiredService<BetService>());
            services.AddScoped<IBetAccessService, BetAccessService>();
            services.AddScoped<IBuilderService, BuilderService>();
            services.AddScoped<IEventSettlementHandler, BetSettlementHandler>();
            services.AddScoped<IEventLiveHandler, BetLiveHandler>();
            services.AddSingleton<PricingEngine>();
            services.AddSingleton<MarketFactory>();
            services.AddSingleton<MarketGrader>();
            services.AddSingleton<HouseRules>();
            services.AddTransient<CatalogSeeder>();
            services.AddScoped<IEventFactory, EventFactory>();
            services.AddScoped<IEventAccessService, EventAccessService>();
            services.AddScoped<ISportsbookReader, SportsbookReader>();
            services.AddScoped<IEventInsightsService, EventInsightsService>();
            services.AddScoped<ICalibrationReader, CalibrationReader>();
            services.AddScoped<IFavoriteService, FavoriteService>();
            services.AddScoped<IEventService, EventService>();
            services.AddSingleton<ISportsbookNotifier, SportsbookNotifier>();
            return services;
        }
    }
}
