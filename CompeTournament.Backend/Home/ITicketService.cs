namespace CompeTournament.Backend.Home
{
    using CompeTournament.Backend.Models;
    using System.Threading.Tasks;

    public interface ITicketService
    {
        Task<TicketViewModel> FindAsync(string code);
    }
}
