namespace CompeTournament.Backend.Betting.Catalog
{
    using CompeTournament.Backend.Data.Entities;
    using System.Linq;
    using System.Threading.Tasks;

    public interface IEventAccessService
    {
        IQueryable<SportEvent> VisibleTo(string userId);

        Task<bool> CanViewAsync(int eventId, string userId);

        Task<bool> CanManageAsync(int eventId, string userId, bool isAdmin);
    }
}
