namespace CompeTournament.Backend.Betting.Catalog
{
    using CompeTournament.Backend.Betting.Pricing;
    using CompeTournament.Backend.Data.Entities;
    using CompeTournament.Shared.Sportsbook;
    using System;
    using System.Linq;

    public static class SportsbookMapper
    {
        public static EventSummaryDto ToSummaryDto(this SportEvent sportEvent)
        {
            var dto = new EventSummaryDto();
            Fill(dto, sportEvent);
            dto.MainMarkets = sportEvent.Markets?
                .Where(m => m.IsMain && m.Status != MarketStatus.Void)
                .OrderBy(m => m.Order)
                .Select(m => m.ToDto())
                .ToList();
            return dto;
        }

        public static EventDetailDto ToDetailDto(this SportEvent sportEvent)
        {
            var dto = new EventDetailDto
            {
                Venue = sportEvent.Venue,
                Distance = sportEvent.Distance,
                Surface = sportEvent.Surface,
                Conditions = sportEvent.Conditions,
                HalfHomeScore = sportEvent.HalfHomeScore,
                HalfAwayScore = sportEvent.HalfAwayScore,
                FirstHomeScore = sportEvent.FirstHomeScore,
                FirstAwayScore = sportEvent.FirstAwayScore,
                Entrants = sportEvent.Entrants.OrderBy(e => e.Position ?? int.MaxValue).ThenBy(e => e.Number).Select(e => new EntrantDto
                {
                    Id = e.Id,
                    Number = e.Number,
                    Name = e.Competitor.Name,
                    Detail = e.Detail,
                    Jockey = e.Jockey,
                    Trainer = e.Trainer,
                    Weight = e.Weight,
                    Gate = e.Gate,
                    Equipment = e.Equipment,
                    Interest = e.Interest ?? e.Number.ToString(),
                    Excluded = e.Excluded,
                    Color = e.Competitor.Color,
                    Status = e.Status,
                    Position = e.Position
                }).ToList(),
                Markets = sportEvent.Markets
                    .Where(m => m.Type != MarketType.Builder)
                    .OrderByDescending(m => m.IsMain)
                    .ThenBy(m => m.Order)
                    .ThenBy(m => m.Line)
                    .Select(m => m.ToDto())
                    .ToList()
            };
            Fill(dto, sportEvent);
            return dto;
        }

        public static MarketDto ToDto(this Market market)
        {
            var priced = market.Selections.Where(s => s.Active && s.Odds > 0).Select(s => s.Odds).ToList();
            return new MarketDto
            {
                Id = market.Id,
                Type = market.Type,
                Period = market.Period,
                Name = market.Name,
                Line = market.Line,
                Status = market.Status,
                SuspendReason = market.SuspendReason,
                IsMain = market.IsMain,
                Overround = priced.Count > 0 ? Math.Round(MarketMargin.Overround(priced), 4) : 0,
                Selections = market.Selections.OrderBy(s => s.Order).Select(s => new SelectionDto
                {
                    Id = s.Id,
                    Code = s.Code,
                    Name = s.Name,
                    Line = s.Line,
                    Odds = s.Odds,
                    PreviousOdds = s.PreviousOdds,
                    Probability = s.Probability,
                    Active = s.Active,
                    Result = s.Result,
                    EntrantId = s.EntrantId
                }).ToList()
            };
        }

        private static void Fill(EventSummaryDto dto, SportEvent sportEvent)
        {
            dto.Id = sportEvent.Id;
            dto.SportCode = sportEvent.Competition.Sport.Code;
            dto.CompetitionId = sportEvent.CompetitionId;
            dto.Competition = sportEvent.Competition.Name;
            dto.GroupId = sportEvent.GroupId;
            dto.Name = sportEvent.Name;
            dto.Format = sportEvent.Format;
            dto.Status = sportEvent.Status;
            dto.StartsAt = sportEvent.StartsAt;
            dto.Round = sportEvent.Round;
            dto.Home = ToDto(sportEvent.Home);
            dto.Away = ToDto(sportEvent.Away);
            dto.HomeScore = sportEvent.HomeScore;
            dto.AwayScore = sportEvent.AwayScore;
            dto.Clock = sportEvent.Clock;
            dto.Progress = sportEvent.Progress;
            dto.Suspended = sportEvent.Suspended;
            dto.SuspendReason = sportEvent.SuspendReason;
            dto.IsVirtual = sportEvent.Competition.IsVirtual;
            dto.HomeFirst = SportProfiles.Get(sportEvent.Competition.Sport.Code).HomeFirst;
            dto.EntrantsCount = sportEvent.Entrants?.Count ?? 0;
            dto.MarketsCount = sportEvent.Markets?.Count(m => m.Type != MarketType.Builder) ?? 0;
        }

        private static CompetitorDto ToDto(Competitor competitor)
        {
            return competitor == null ? null : new CompetitorDto
            {
                Id = competitor.Id,
                Name = competitor.Name,
                ShortName = competitor.ShortName,
                Color = competitor.Color
            };
        }
    }
}
