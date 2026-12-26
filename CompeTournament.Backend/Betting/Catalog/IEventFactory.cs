namespace CompeTournament.Backend.Betting.Catalog
{
    using CompeTournament.Backend.Data.Entities;

    public interface IEventFactory
    {
        SportEvent CreateMatch(MatchDraft draft);

        SportEvent CreateRace(RaceDraft draft);
    }
}
