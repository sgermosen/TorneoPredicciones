namespace CompeTournament.Backend.Betting.Catalog
{
    using CompeTournament.Backend.Betting.Pricing;
    using CompeTournament.Backend.Data;
    using CompeTournament.Backend.Data.Entities;
    using CompeTournament.Shared.Sportsbook;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class EventFactory : IEventFactory
    {
        private readonly ApplicationDbContext _context;
        private readonly MarketFactory _markets;
        private readonly PricingEngine _pricing;
        private readonly TimeProvider _clock;

        public EventFactory(ApplicationDbContext context, MarketFactory markets, PricingEngine pricing, TimeProvider clock)
        {
            _context = context;
            _markets = markets;
            _pricing = pricing;
            _clock = clock;
        }

        public SportEvent CreateMatch(MatchDraft draft)
        {
            var sportEvent = Start(draft, EventFormat.HeadToHead);
            sportEvent.Home = draft.Home;
            sportEvent.Away = draft.Away;
            sportEvent.Name = draft.Name ?? MatchName(draft);
            return Open(sportEvent);
        }

        public SportEvent CreateRace(RaceDraft draft)
        {
            var sportEvent = Start(draft, EventFormat.Field);
            sportEvent.Distance = draft.Distance;
            sportEvent.Surface = draft.Surface;
            sportEvent.Conditions = draft.Conditions;
            sportEvent.Entrants = draft.Runners
                .Select(r => new EventEntrant
                {
                    Competitor = r.Competitor,
                    Number = r.Number,
                    Detail = r.Detail,
                    Jockey = r.Jockey,
                    Trainer = r.Trainer,
                    Weight = r.Weight,
                    Gate = r.Gate,
                    Equipment = r.Equipment,
                    Interest = r.Interest,
                    Excluded = r.Excluded
                })
                .ToList();
            return Open(sportEvent);
        }

        private SportEvent Start(EventDraft draft, EventFormat format)
        {
            return new SportEvent
            {
                Competition = draft.Competition,
                GroupId = draft.Competition.GroupId,
                Name = draft.Name,
                Format = format,
                Status = EventStatus.Scheduled,
                StartsAt = draft.StartsAt,
                Venue = draft.Venue,
                Round = draft.Round,
                Provider = draft.Provider,
                ExternalId = draft.ExternalId,
                CreatedBy = draft.CreatedBy,
                CreatedAt = Now(),
                Entrants = new List<EventEntrant>()
            };
        }

        private SportEvent Open(SportEvent sportEvent)
        {
            var profile = SportProfiles.Get(sportEvent.Competition.Sport.Code);
            sportEvent.Markets = _markets.Create(sportEvent, profile, PricingEngine.StateOf(sportEvent));

            foreach (var selection in _pricing.Price(sportEvent, profile))
            {
                selection.History = new List<OddsChange> { new OddsChange { Odds = selection.Odds, ChangedAt = Now() } };
            }

            sportEvent.SearchText = EventSearch.Describe(sportEvent);
            _context.SportEvents.Add(sportEvent);
            return sportEvent;
        }

        private static string MatchName(MatchDraft draft)
        {
            return SportProfiles.Get(draft.Competition.Sport.Code).HomeFirst
                ? $"{draft.Home.Name} vs {draft.Away.Name}"
                : $"{draft.Away.Name} vs {draft.Home.Name}";
        }

        private DateTime Now() => _clock.GetUtcNow().UtcDateTime;
    }
}
