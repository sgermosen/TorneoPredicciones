namespace CompeTournament.Backend.Home
{
    using CompeTournament.Backend.Models;
    using System.Threading.Tasks;

    public interface ILandingService
    {
        Task<LandingViewModel> GetAsync();
    }
}
