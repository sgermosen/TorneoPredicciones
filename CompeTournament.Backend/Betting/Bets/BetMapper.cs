namespace CompeTournament.Backend.Betting.Bets
{
    using CompeTournament.Backend.Betting.Catalog;
    using CompeTournament.Backend.Data.Entities;
    using CompeTournament.Shared.Betting;
    using CompeTournament.Shared.Bets;
    using CompeTournament.Shared.Sportsbook;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Linq;

    public static class BetMapper
    {
        public static string KindName(Bet bet)
        {
            var count = bet.Legs.Count;
            switch (bet.Kind)
            {
                case BetKind.Teaser:
                    return $"Teaser de {count} ({bet.TeaserPoints:0.#} puntos)";
                case BetKind.Conditional:
                    return $"Condicional de {count}";
                case BetKind.Reverse:
                    return $"Reversa de {count}";
                default:
                    return SystemBets.Describe(count, BetResolver.ParseFolds(bet.Folds).ToList());
            }
        }

        public static IQueryable<Bet> WithDetails(this IQueryable<Bet> bets)
        {
            return bets
                .Include(b => b.Wallet)
                .Include(b => b.ApplicationUser)
                .Include(b => b.CopiedFromBet)
                .Include(b => b.Legs).ThenInclude(l => l.Selection).ThenInclude(s => s.Market)
                .Include(b => b.Legs).ThenInclude(l => l.SportEvent).ThenInclude(e => e.Competition).ThenInclude(c => c.Sport);
        }

        public static BetDto ToDto(this Bet bet, DateTime? canCancelUntil = null)
        {
            return new BetDto
            {
                Id = bet.Id,
                Code = bet.Code,
                UserId = bet.ApplicationUserId,
                UserName = bet.ApplicationUser?.FullName,
                Kind = bet.Kind,
                KindName = KindName(bet),
                Status = bet.Status,
                Wallet = bet.Wallet.Kind,
                GroupId = bet.GroupId,
                ContestEntryId = bet.ContestEntryId,
                Lines = bet.Lines,
                Stake = bet.Stake,
                Odds = bet.Odds,
                PotentialPayout = bet.PotentialPayout,
                Payout = bet.Payout,
                CashedOut = bet.CashedOut,
                ActiveShare = bet.ActiveShare,
                BoostPercent = bet.BoostPercent,
                Voucher = bet.VoucherKind,
                TeaserPoints = bet.TeaserPoints,
                IsLive = bet.IsLive,
                IsShared = bet.IsShared,
                CopiedFrom = bet.CopiedFromBet?.Code,
                AutoCashOutAt = bet.AutoCashOutAt,
                PlacedAt = bet.PlacedAt,
                SettledAt = bet.SettledAt,
                CanCancelUntil = canCancelUntil,
                Legs = bet.Legs.OrderBy(l => l.Order).Select(ToDto).ToList()
            };
        }

        private static BetLegDto ToDto(BetLeg leg)
        {
            var isOpen = leg.Status == LegStatus.Open;
            return new BetLegDto
            {
                SelectionId = leg.SelectionId,
                EventId = leg.SportEventId,
                SportCode = leg.SportEvent.Competition.Sport.Code,
                EventName = leg.EventName,
                MarketName = leg.MarketName,
                SelectionName = leg.SelectionName,
                Line = leg.Line,
                Odds = leg.Odds,
                CurrentOdds = isOpen ? leg.Selection?.Odds : null,
                WinChance = isOpen ? leg.Selection?.Probability : null,
                IsBanker = leg.IsBanker,
                Status = leg.Status,
                Note = Note(leg),
                StartsAt = leg.SportEvent.StartsAt,
                EventStatus = leg.SportEvent.Status,
                Clock = leg.SportEvent.Clock,
                HomeScore = leg.SportEvent.HomeScore,
                AwayScore = leg.SportEvent.AwayScore,
                HomeFirst = SportProfiles.Get(leg.SportEvent.Competition.Sport.Code).HomeFirst
            };
        }

        private static string Note(BetLeg leg)
        {
            if (leg.EarlyPaid)
            {
                return "Pagada antes de tiempo por ventaja";
            }

            if (leg.Deduction > 0)
            {
                return $"Descuento de {leg.Deduction} % en la ganancia por retiros";
            }

            return leg.ListedStarters != null && leg.SportEvent.Status == EventStatus.Scheduled ? "Solo si lanzan los abridores anunciados" : null;
        }
    }
}
