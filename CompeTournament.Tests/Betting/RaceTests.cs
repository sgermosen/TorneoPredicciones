using System;
using System.Collections.Generic;
using System.Linq;
using CompeTournament.Backend.Betting.Pricing;
using CompeTournament.Backend.Betting.Settlement;
using CompeTournament.Shared.Betting;
using CompeTournament.Shared.Sportsbook;
using Xunit;

namespace CompeTournament.Tests.Betting
{
    public class RaceTests
    {
        private static readonly int[] NoRivals = Array.Empty<int>();

        [Fact]
        public void RaceWinner_PaysTheFirstAndVoidsScratchedRunners()
        {
            var results = Results((1, 1), (2, 2), (3, 3), (4, null));
            results[3].Status = EntrantStatus.Scratched;

            Assert.Equal(LegStatus.Won, RaceRules.Evaluate(MarketType.RaceWinner, 1, 1, NoRivals, results).Status);
            Assert.Equal(LegStatus.Lost, RaceRules.Evaluate(MarketType.RaceWinner, 2, 1, NoRivals, results).Status);
            Assert.Equal(LegStatus.Void, RaceRules.Evaluate(MarketType.RaceWinner, 4, 1, NoRivals, results).Status);
        }

        [Fact]
        public void TopFinish_SharesTheLastPlaceOnADeadHeat()
        {
            var results = Results((1, 1), (2, 2), (3, 3), (4, 3), (5, 5));

            Assert.Equal(LegStatus.Won, RaceRules.Evaluate(MarketType.TopFinish, 2, 3, NoRivals, results).Status);
            var shared = RaceRules.Evaluate(MarketType.TopFinish, 4, 3, NoRivals, results);
            Assert.Equal(LegStatus.DeadHeat, shared.Status);
            Assert.Equal(0.5m, shared.Share);
            Assert.Equal(LegStatus.Lost, RaceRules.Evaluate(MarketType.TopFinish, 5, 3, NoRivals, results).Status);
        }

        [Fact]
        public void Matchup_ComparesOnlyTheTwoRivals()
        {
            var results = Results((1, 8), (2, 5), (3, null));
            results[2].Status = EntrantStatus.DidNotFinish;

            Assert.Equal(LegStatus.Won, RaceRules.Evaluate(MarketType.Matchup, 2, 1, new[] { 1, 2 }, results).Status);
            Assert.Equal(LegStatus.Lost, RaceRules.Evaluate(MarketType.Matchup, 1, 1, new[] { 1, 2 }, results).Status);
            Assert.Equal(LegStatus.Won, RaceRules.Evaluate(MarketType.Matchup, 1, 1, new[] { 1, 3 }, results).Status);
            Assert.Equal(LegStatus.Lost, RaceRules.Evaluate(MarketType.Matchup, 3, 1, new[] { 1, 3 }, results).Status);

            results[2].Status = EntrantStatus.Scratched;
            Assert.Equal(LegStatus.Void, RaceRules.Evaluate(MarketType.Matchup, 1, 1, new[] { 1, 3 }, results).Status);
        }

        [Fact]
        public void WinPool_SharesTheNetPoolAmongWinners()
        {
            var dividends = PariMutuel.Dividends(1000, 20m, 0, new[] { new PoolWinner { Combination = "3", Weight = 1, Stake = 100 } });
            Assert.Equal(8m, dividends["3"]);
        }

        [Fact]
        public void ShowPool_SplitsTheProfitInEqualParts()
        {
            var winners = new[]
            {
                new PoolWinner { Combination = "1", Weight = 1, Stake = 100 },
                new PoolWinner { Combination = "2", Weight = 1, Stake = 200 },
                new PoolWinner { Combination = "3", Weight = 1, Stake = 300 }
            };

            var dividends = PariMutuel.Dividends(1200, 0m, 0, winners);

            Assert.Equal(3m, dividends["1"]);
            Assert.Equal(2m, dividends["2"]);
            Assert.Equal(1m + 200m / 300m, dividends["3"]);
            Assert.InRange(winners.Sum(w => w.Stake * dividends[w.Combination]), 1199.99m, 1200.01m);
        }

        [Fact]
        public void Pool_NeverPaysLessThanTheStake()
        {
            var dividends = PariMutuel.Dividends(1000, 20m, 0, new[] { new PoolWinner { Combination = "1", Weight = 1, Stake = 950 } });
            Assert.Equal(1m, dividends["1"]);
        }

        [Fact]
        public void Pool_WithoutWinners_PaysNobody()
        {
            Assert.Empty(PariMutuel.Dividends(1000, 20m, 500, Array.Empty<PoolWinner>()));
        }

        [Fact]
        public void Harville_ProbabilitiesAddUp()
        {
            var win = RaceModel.WinProbabilities(new[] { 1.2, 0.8, 0.5, 0.1, -0.4, -1.0 });

            Assert.InRange(win.Sum(), 0.999999, 1.000001);
            Assert.InRange(RaceModel.TopFinish(win, 2).Sum(), 1.999999, 2.000001);
            Assert.InRange(RaceModel.TopFinish(win, 3).Sum(), 2.999999, 3.000001);
            Assert.InRange(RaceModel.TopFinish(win, 4).Sum(), 3.999, 4.001);

            var exactas = 0.0;
            for (var first = 0; first < win.Length; first++)
            {
                for (var second = 0; second < win.Length; second++)
                {
                    exactas += first == second ? 0 : RaceModel.Exact(win, first, second);
                }
            }

            Assert.InRange(exactas, 0.999999, 1.000001);
        }

        [Fact]
        public void SampleOrder_FollowsTheWinProbabilities()
        {
            var win = new[] { 0.5, 0.3, 0.2 };
            var random = new Random(11);
            var firsts = Enumerable.Range(0, 20000).Select(_ => RaceModel.SampleOrder(win, random)[0]).ToList();

            Assert.InRange(firsts.Count(f => f == 0) / 20000.0, 0.48, 0.52);
            Assert.InRange(firsts.Count(f => f == 2) / 20000.0, 0.18, 0.22);
        }

        private static List<EntrantResult> Results(params (int Id, int? Position)[] order)
        {
            return order.Select(o => new EntrantResult { EntrantId = o.Id, Position = o.Position }).ToList();
        }
    }
}
