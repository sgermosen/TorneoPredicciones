using System.Collections.Generic;
using System.Linq;
using CompeTournament.Backend.Betting.Bets;
using CompeTournament.Backend.Data.Entities;
using CompeTournament.Shared.Betting;
using CompeTournament.Shared.Bets;
using Xunit;

namespace CompeTournament.Tests.Betting
{
    public class BetResolverTests
    {
        [Fact]
        public void Combo_falls_with_the_first_lost_leg()
        {
            var bet = Combo(100, (2m, LegStatus.Lost), (3m, LegStatus.Open));
            var result = BetResolver.Resolve(bet);
            Assert.Equal(BetStatus.Lost, result.Status);
            Assert.Equal(0, result.Payout);
        }

        [Fact]
        public void Void_leg_leaves_the_combo_with_the_rest()
        {
            var result = BetResolver.Resolve(Combo(100, (2m, LegStatus.Won), (3m, LegStatus.Void), (1.5m, LegStatus.Won)));
            Assert.Equal(BetStatus.Won, result.Status);
            Assert.Equal(300, result.Payout);
        }

        [Fact]
        public void System_pays_the_lines_that_hit()
        {
            var bet = Combo(10, (2m, LegStatus.Won), (3m, LegStatus.Won), (4m, LegStatus.Lost));
            bet.Kind = BetKind.System;
            bet.Folds = "2";
            bet.Lines = 3;
            Assert.Equal(60, BetResolver.Resolve(bet).Payout);

            bet.Legs.First().Status = LegStatus.Lost;
            Assert.Equal(BetStatus.Lost, BetResolver.Resolve(bet).Status);
        }

        [Fact]
        public void System_waits_while_a_line_is_alive()
        {
            var bet = Combo(10, (2m, LegStatus.Won), (3m, LegStatus.Open), (4m, LegStatus.Lost));
            bet.Kind = BetKind.System;
            bet.Folds = "2";
            bet.Lines = 3;
            Assert.Equal(BetStatus.Open, BetResolver.Resolve(bet).Status);
        }

        [Theory]
        [InlineData(LegStatus.HalfWon, 145, BetStatus.Won)]
        [InlineData(LegStatus.HalfLost, 50, BetStatus.Partial)]
        [InlineData(LegStatus.Void, 100, BetStatus.Void)]
        public void Quarter_lines_split_the_stake(LegStatus leg, long payout, BetStatus status)
        {
            var result = BetResolver.Resolve(Combo(100, (1.9m, leg)));
            Assert.Equal(payout, result.Payout);
            Assert.Equal(status, result.Status);
        }

        [Fact]
        public void Teaser_drops_a_step_with_a_tie()
        {
            var bet = Combo(100, (1.9m, LegStatus.Won), (1.9m, LegStatus.Won), (1.9m, LegStatus.Void));
            bet.Kind = BetKind.Teaser;
            bet.TeaserPoints = 6;
            Assert.Equal(183, BetResolver.Resolve(bet).Payout);

            bet.Legs.First().Status = LegStatus.Void;
            Assert.Equal(BetStatus.Void, BetResolver.Resolve(bet).Status);
        }

        [Theory]
        [InlineData(LegStatus.Won, LegStatus.Won, false, 280)]
        [InlineData(LegStatus.Won, LegStatus.Lost, false, 90)]
        [InlineData(LegStatus.Lost, LegStatus.Won, false, 0)]
        [InlineData(LegStatus.Void, LegStatus.Won, false, 100)]
        [InlineData(LegStatus.Void, LegStatus.Won, true, 190)]
        public void Conditional_moves_on_only_when_the_first_wins(LegStatus first, LegStatus second, bool continueOnTie, long payout)
        {
            var bet = Combo(100, (1.9m, first), (1.9m, second));
            bet.Kind = BetKind.Conditional;
            bet.ContinueOnTie = continueOnTie;
            Assert.Equal(payout, BetResolver.Resolve(bet).Payout);
        }

        [Fact]
        public void Reverse_plays_both_orders()
        {
            var bet = Combo(100, (1.9m, LegStatus.Won), (1.9m, LegStatus.Lost));
            bet.Kind = BetKind.Reverse;
            bet.Lines = 2;
            var result = BetResolver.Resolve(bet);
            Assert.Equal(90, result.Payout);
            Assert.Equal(BetStatus.Partial, result.Status);
        }

        [Fact]
        public void Promotions_change_only_the_profit()
        {
            var boosted = Combo(100, (3m, LegStatus.Won));
            boosted.BoostPercent = 25;
            Assert.Equal(350, BetResolver.Resolve(boosted).Payout);

            var free = Combo(100, (3m, LegStatus.Won));
            free.VoucherKind = VoucherKind.FreeBet;
            Assert.Equal(200, BetResolver.Resolve(free).Payout);

            var insured = Combo(100, (2m, LegStatus.Won), (2m, LegStatus.Won), (2m, LegStatus.Won), (2m, LegStatus.Lost));
            insured.VoucherKind = VoucherKind.Insurance;
            insured.VoucherValue = 80;
            Assert.Equal(80, BetResolver.Resolve(insured).Payout);
            insured.Legs.First().Status = LegStatus.Lost;
            Assert.Equal(0, BetResolver.Resolve(insured).Payout);
        }

        [Fact]
        public void Payout_never_passes_the_limit()
        {
            var bet = Combo(100, (50m, LegStatus.Won), (50m, LegStatus.Won));
            bet.MaxPayout = 100000;
            Assert.Equal(100000, BetResolver.Resolve(bet).Payout);
        }

        [Fact]
        public void Scratched_rivals_reduce_the_profit()
        {
            var bet = Combo(100, (5m, LegStatus.Won));
            bet.Legs.First().Deduction = 25;
            Assert.Equal(400, BetResolver.Resolve(bet).Payout);
        }

        [Fact]
        public void Cash_out_follows_the_current_chance()
        {
            var bet = Combo(100, (3m, LegStatus.Open));
            Assert.Equal(2m, BetResolver.CashOutUnits(bet, Chances((0, 2m / 3m)))!.Value, 6);
            Assert.Equal(0.5m, BetResolver.CashOutUnits(bet, Chances((0, 1m / 6m)))!.Value, 6);
        }

        [Fact]
        public void Cash_out_counts_the_legs_already_decided()
        {
            var alive = Combo(100, (2m, LegStatus.Won), (4m, LegStatus.Open), (3m, LegStatus.Void));
            Assert.Equal(4m, BetResolver.CashOutUnits(alive, Chances((1, 0.5m))));

            var fallen = Combo(100, (2m, LegStatus.Lost), (4m, LegStatus.Open));
            Assert.Equal(0m, BetResolver.CashOutUnits(fallen, Chances((1, 0.5m))));
        }

        [Fact]
        public void Cash_out_of_a_system_adds_the_value_of_its_lines()
        {
            var bet = Combo(100, (2m, LegStatus.Won), (2m, LegStatus.Lost), (2m, LegStatus.Open));
            bet.Kind = BetKind.System;
            bet.Folds = "2";
            bet.Lines = 3;
            Assert.Equal(2m, BetResolver.CashOutUnits(bet, Chances((2, 0.5m))));
        }

        [Fact]
        public void Chained_bets_have_no_cash_out()
        {
            var bet = Combo(100, (2m, LegStatus.Won), (2m, LegStatus.Open));
            bet.Kind = BetKind.Conditional;
            Assert.Null(BetResolver.CashOutUnits(bet, Chances((1, 0.5m))));
        }

        private static Dictionary<int, decimal> Chances(params (int Selection, decimal Chance)[] chances) =>
            chances.ToDictionary(c => c.Selection, c => c.Chance);

        private static Bet Combo(long stake, params (decimal Odds, LegStatus Status)[] legs)
        {
            return new Bet
            {
                Kind = legs.Length == 1 ? BetKind.Single : BetKind.Combo,
                Folds = legs.Length.ToString(),
                Lines = 1,
                StakePerLine = stake,
                Stake = stake,
                ActiveShare = 1m,
                MaxPayout = long.MaxValue,
                Legs = new List<BetLeg>(legs.Select((l, i) => new BetLeg { Order = i, SelectionId = i, Odds = l.Odds, Status = l.Status, Share = 1m }))
            };
        }
    }
}
