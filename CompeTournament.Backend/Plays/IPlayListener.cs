namespace CompeTournament.Backend.Plays
{
    using CompeTournament.Backend.Data.Entities;
    using System.Threading.Tasks;

    public interface IPlayListener
    {
        Task PlacedAsync(Play play);

        Task ClosedAsync(Play play);
    }
}
