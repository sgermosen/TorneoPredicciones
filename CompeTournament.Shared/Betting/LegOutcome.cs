namespace CompeTournament.Shared.Betting
{
    using System.Text.Json.Serialization;

    [JsonConverter(typeof(JsonStringEnumConverter<LegStatus>))]
    public enum LegStatus
    {
        Open,
        Won,
        Lost,
        Void,
        HalfWon,
        HalfLost,
        DeadHeat
    }

    public readonly struct LegOutcome
    {
        public static readonly LegOutcome Open = new LegOutcome(LegStatus.Open, 1m);
        public static readonly LegOutcome Won = new LegOutcome(LegStatus.Won, 1m);
        public static readonly LegOutcome Lost = new LegOutcome(LegStatus.Lost, 1m);
        public static readonly LegOutcome Void = new LegOutcome(LegStatus.Void, 1m);
        public static readonly LegOutcome HalfWon = new LegOutcome(LegStatus.HalfWon, 1m);
        public static readonly LegOutcome HalfLost = new LegOutcome(LegStatus.HalfLost, 1m);

        public LegOutcome(LegStatus status, decimal share)
        {
            Status = status;
            Share = share;
        }

        public LegStatus Status { get; }

        public decimal Share { get; }

        public static LegOutcome DeadHeat(int places, int tied)
        {
            return places >= tied ? Won : new LegOutcome(LegStatus.DeadHeat, (decimal)places / tied);
        }

        public decimal Multiplier(decimal odds)
        {
            switch (Status)
            {
                case LegStatus.Won:
                case LegStatus.Open:
                    return odds;
                case LegStatus.Lost:
                    return 0m;
                case LegStatus.HalfWon:
                    return (odds + 1m) / 2m;
                case LegStatus.HalfLost:
                    return 0.5m;
                case LegStatus.DeadHeat:
                    return odds * Share;
                default:
                    return 1m;
            }
        }
    }
}
