namespace CompeTournament.Shared.Tournaments
{
    using CompeTournament.Shared.Groups;

    public class LeaderboardEntryDto
    {
        public string UserId { get; set; }

        public string FullName { get; set; }

        public int Points { get; set; }

        public long Credits { get; set; }

        public long PrizePoints { get; set; }

        public GroupRole Role { get; set; }

        public bool IsAccepted { get; set; }

        public bool IsBlocked { get; set; }
    }
}
