namespace CompeTournament.Backend.Betting.Pricing
{
    using CompeTournament.Shared.Betting;
    using System;

    public class ScoreGrid
    {
        private const double Negligible = 1e-12;

        private readonly double[,] _cells;
        private readonly int _homeBase;
        private readonly int _awayBase;

        private ScoreGrid(double[,] cells, int homeBase, int awayBase)
        {
            _cells = cells;
            _homeBase = homeBase;
            _awayBase = awayBase;
        }

        public static ScoreGrid Create(double[] home, double[] away, bool allowsDraw, int homeBase = 0, int awayBase = 0, double lowScoreCorrelation = 0)
        {
            var cells = new double[home.Length + 1, away.Length + 1];
            for (var h = 0; h < home.Length; h++)
            {
                for (var a = 0; a < away.Length; a++)
                {
                    cells[h, a] = home[h] * away[a];
                }
            }

            if (lowScoreCorrelation != 0)
            {
                CorrelateLowScores(cells, home, away, lowScoreCorrelation);
            }

            if (!allowsDraw)
            {
                BreakTies(cells, home, away, awayBase - homeBase);
            }

            return new ScoreGrid(cells, homeBase, awayBase);
        }

        public static ScoreGrid BestOf(int sets, double homeWinsSet, int homeWon = 0, int awayWon = 0)
        {
            var target = sets / 2 + 1;
            var cells = new double[target + 1, target + 1];
            Play(cells, target, homeWinsSet, homeWon, awayWon, 1);
            return new ScoreGrid(cells, 0, 0);
        }

        public double Probability(Func<int, int, bool> condition)
        {
            return Sum((h, a) => condition(h, a) ? 1.0 : 0.0);
        }

        public decimal FairOdds(Func<int, int, LegOutcome> evaluate)
        {
            var won = 0.0;
            var lost = 0.0;

            for (var h = 0; h < _cells.GetLength(0); h++)
            {
                for (var a = 0; a < _cells.GetLength(1); a++)
                {
                    var probability = _cells[h, a];
                    if (probability < Negligible)
                    {
                        continue;
                    }

                    switch (evaluate(h + _homeBase, a + _awayBase).Status)
                    {
                        case LegStatus.Won:
                            won += probability;
                            break;
                        case LegStatus.Lost:
                            lost += probability;
                            break;
                        case LegStatus.HalfWon:
                            won += probability / 2;
                            break;
                        case LegStatus.HalfLost:
                            lost += probability / 2;
                            break;
                    }
                }
            }

            if (won <= Negligible)
            {
                return decimal.MaxValue;
            }

            return (decimal)Math.Min(1 + lost / won, 1e9);
        }

        private double Sum(Func<int, int, double> weight)
        {
            var total = 0.0;
            for (var h = 0; h < _cells.GetLength(0); h++)
            {
                for (var a = 0; a < _cells.GetLength(1); a++)
                {
                    if (_cells[h, a] >= Negligible)
                    {
                        total += _cells[h, a] * weight(h + _homeBase, a + _awayBase);
                    }
                }
            }

            return total;
        }

        private static void Play(double[,] cells, int target, double homeWinsSet, int home, int away, double probability)
        {
            if (home >= target || away >= target)
            {
                cells[Math.Min(home, target), Math.Min(away, target)] += probability;
                return;
            }

            Play(cells, target, homeWinsSet, home + 1, away, probability * homeWinsSet);
            Play(cells, target, homeWinsSet, home, away + 1, probability * (1 - homeWinsSet));
        }

        private static void CorrelateLowScores(double[,] cells, double[] home, double[] away, double rho)
        {
            if (home.Length < 2 || away.Length < 2)
            {
                return;
            }

            var homeMean = home[1] / home[0];
            var awayMean = away[1] / away[0];
            var before = cells[0, 0] + cells[0, 1] + cells[1, 0] + cells[1, 1];

            cells[0, 0] *= 1 - homeMean * awayMean * rho;
            cells[0, 1] *= 1 + homeMean * rho;
            cells[1, 0] *= 1 + awayMean * rho;
            cells[1, 1] *= 1 - rho;

            var scale = before / (cells[0, 0] + cells[0, 1] + cells[1, 0] + cells[1, 1]);
            for (var h = 0; h < 2; h++)
            {
                for (var a = 0; a < 2; a++)
                {
                    cells[h, a] *= scale;
                }
            }
        }

        private static void BreakTies(double[,] cells, double[] home, double[] away, int offset)
        {
            for (var a = 0; a < away.Length; a++)
            {
                var h = a + offset;
                if (h < 0 || h >= home.Length)
                {
                    continue;
                }

                var tied = cells[h, a];
                cells[h, a] = 0;
                cells[h + 1, a] += tied / 2;
                cells[h, a + 1] += tied / 2;
            }
        }
    }
}
