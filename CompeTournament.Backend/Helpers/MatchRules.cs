namespace CompeTournament.Backend.Helpers
{
    using CompeTournament.Backend.Data.Entities;
    using System;

    public static class MatchRules
    {
        public const int Open = 1;
        public const int Locked = 2;
        public const int Finished = 3;
        public const int Cancelled = 4;

        public const int MaxCutoffMinutes = 1440;

        public static DateTime ClosesAt(this Match match, int cutoffMinutes) =>
            match.DateTime.AddMinutes(-cutoffMinutes);

        public static bool AcceptsPredictions(this Match match, int cutoffMinutes, DateTime now) =>
            match.StatusId == Open && now < match.ClosesAt(cutoffMinutes);
    }
}
