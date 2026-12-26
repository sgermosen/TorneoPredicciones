namespace CompeTournament.Backend.Betting.Bets
{
    using CompeTournament.Backend.Betting.Settlement;
    using CompeTournament.Backend.Data.Entities;
    using CompeTournament.Shared.Betting;
    using CompeTournament.Shared.Bets;
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;

    public class BetResolution
    {
        public static readonly BetResolution Pending = new BetResolution { Status = BetStatus.Open };

        public BetStatus Status { get; set; }

        public long Payout { get; set; }

        public bool IsFinal => Status != BetStatus.Open;
    }

    public static class BetResolver
    {
        public const int InsuranceMinLegs = 4;

        public static BetResolution Resolve(Bet bet)
        {
            var legs = bet.Legs.OrderBy(l => l.Order).ToList();
            var units = Units(bet, legs, false);
            if (units == null)
            {
                return BetResolution.Pending;
            }

            var stake = bet.StakePerLine * bet.ActiveShare;
            var total = stake * bet.Lines;
            var payout = BetCalculator.Payout(stake, units.Value);

            if (payout > total && bet.BoostPercent > 0)
            {
                payout = (long)Math.Floor(total + (payout - total) * (1 + bet.BoostPercent / 100m));
            }

            if (payout == 0 && bet.VoucherKind == VoucherKind.Insurance && CountLost(legs) == 1)
            {
                payout = Math.Min((long)total, bet.VoucherValue);
            }

            var allVoid = legs.All(l => l.Status == LegStatus.Void);
            if (bet.VoucherKind == VoucherKind.FreeBet)
            {
                payout = allVoid ? 0 : Math.Max(0, payout - bet.Stake);
                return Close(allVoid ? BetStatus.Void : payout > 0 ? BetStatus.Won : BetStatus.Lost, payout, bet.MaxPayout);
            }

            var status = allVoid ? BetStatus.Void
                : payout == 0 ? BetStatus.Lost
                : payout > total ? BetStatus.Won
                : payout == (long)Math.Floor(total) ? BetStatus.Void
                : BetStatus.Partial;
            return Close(status, payout, bet.MaxPayout);
        }

        public static decimal BestUnits(Bet bet) => Units(bet, bet.Legs.OrderBy(l => l.Order).ToList(), true) ?? 0m;

        public static decimal? CashOutUnits(Bet bet, IReadOnlyDictionary<int, decimal> probabilities)
        {
            decimal Weight(BetLeg leg) => leg.Status == LegStatus.Open ? probabilities[leg.SelectionId] : 1m;

            switch (bet.Kind)
            {
                case BetKind.Conditional:
                case BetKind.Reverse:
                    return null;
                case BetKind.Teaser:
                    return TeaserUnits(bet, true) * bet.Legs.Aggregate(1m, (product, leg) => product * Weight(leg));
                default:
                    return BetCalculator.TotalMultiplier(
                        bet.Legs.Where(l => !l.IsBanker).Select(l => Multiplier(l) * Weight(l)).ToList(),
                        bet.Legs.Where(l => l.IsBanker).Select(l => Multiplier(l) * Weight(l)).ToList(),
                        ParseFolds(bet.Folds));
            }
        }

        public static IReadOnlyList<int> ParseFolds(string folds) =>
            folds.Split(',').Select(f => int.Parse(f, CultureInfo.InvariantCulture)).ToList();

        private static decimal? Units(Bet bet, List<BetLeg> legs, bool openWins)
        {
            switch (bet.Kind)
            {
                case BetKind.Conditional:
                    return BetCalculator.ConditionalReturn(Chain(legs, openWins), bet.ContinueOnTie);
                case BetKind.Reverse:
                    return ReverseUnits(bet, legs, openWins);
                case BetKind.Teaser:
                    return !openWins && !IsDecided(bet, legs) ? null : TeaserUnits(bet, openWins);
                default:
                    if (!openWins && !IsDecided(bet, legs))
                    {
                        return null;
                    }

                    return LineUnits(bet, legs);
            }
        }

        private static bool IsDecided(Bet bet, List<BetLeg> legs)
        {
            if (legs.All(l => l.Status != LegStatus.Open))
            {
                return true;
            }

            if (bet.VoucherKind == VoucherKind.Insurance && CountLost(legs) == 1)
            {
                return false;
            }

            return bet.Kind == BetKind.Teaser
                ? legs.Any(l => l.Status == LegStatus.Lost)
                : LineUnits(bet, legs) == 0;
        }

        private static decimal LineUnits(Bet bet, List<BetLeg> legs)
        {
            return BetCalculator.TotalMultiplier(
                legs.Where(l => !l.IsBanker).Select(Multiplier).ToList(),
                legs.Where(l => l.IsBanker).Select(Multiplier).ToList(),
                ParseFolds(bet.Folds));
        }

        private static decimal TeaserUnits(Bet bet, bool openWins)
        {
            if (bet.Legs.Any(l => l.Status == LegStatus.Lost))
            {
                return 0m;
            }

            var alive = bet.Legs.Count(l => l.Status == LegStatus.Won || (openWins && l.Status == LegStatus.Open));
            return TeaserTable.Odds(bet.TeaserPoints, alive) ?? 1m;
        }

        private static decimal? ReverseUnits(Bet bet, List<BetLeg> legs, bool openWins)
        {
            var total = 0m;
            foreach (var first in legs)
            {
                foreach (var second in legs.Where(l => l != first))
                {
                    var units = BetCalculator.ConditionalReturn(Chain(new List<BetLeg> { first, second }, openWins), bet.ContinueOnTie);
                    if (units == null)
                    {
                        return null;
                    }

                    total += units.Value;
                }
            }

            return total;
        }

        private static List<(LegOutcome Outcome, decimal Odds)> Chain(List<BetLeg> legs, bool openWins) =>
            legs.Select(l => (openWins && l.Status == LegStatus.Open ? LegOutcome.Won : new LegOutcome(l.Status, l.Share), EffectiveOdds(l))).ToList();

        private static decimal Multiplier(BetLeg leg) => new LegOutcome(leg.Status, leg.Share).Multiplier(EffectiveOdds(leg));

        private static decimal EffectiveOdds(BetLeg leg) => leg.Deduction > 0 ? Scratches.Reduce(leg.Odds, leg.Deduction) : leg.Odds;

        private static int CountLost(IEnumerable<BetLeg> legs) => legs.Count(l => l.Status == LegStatus.Lost);

        private static BetResolution Close(BetStatus status, long payout, long maxPayout) =>
            new BetResolution { Status = status, Payout = Math.Min(payout, maxPayout) };
    }
}
