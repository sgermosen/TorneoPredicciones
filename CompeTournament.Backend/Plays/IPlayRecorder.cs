namespace CompeTournament.Backend.Plays
{
    using CompeTournament.Backend.Data.Entities;
    using CompeTournament.Shared.Plays;
    using System.Threading.Tasks;

    public interface IPlayRecorder
    {
        Task OpenAsync(Play play);

        Task CloseAsync(string userId, string reference, PlayOutcome outcome, long returned);
    }
}
