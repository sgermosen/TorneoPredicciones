namespace CompeTournament.Shared.Bets
{
    public class BetQuery
    {
        public bool? Open { get; set; }

        public int? GroupId { get; set; }

        public int? ContestEntryId { get; set; }

        public int Page { get; set; } = 1;

        public int PageSize { get; set; } = 20;
    }
}
