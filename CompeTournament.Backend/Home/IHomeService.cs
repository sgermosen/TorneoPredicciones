namespace CompeTournament.Backend.Home
{
    using CompeTournament.Shared.Home;
    using System.Threading.Tasks;

    public interface IHomeService
    {
        Task<HomeDto> GetAsync(string userId);
    }
}
