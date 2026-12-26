namespace CompeTournament.Backend.Betting.Catalog
{
    using CompeTournament.Backend.Data.Entities;
    using CompeTournament.Shared;
    using CompeTournament.Shared.Sportsbook;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    public interface ISportsbookReader
    {
        Task<List<SportDto>> SportsAsync(string userId);

        Task<List<CompetitionDto>> CompetitionsAsync(string userId, string sport);

        Task<PagedResult<EventSummaryDto>> EventsAsync(string userId, EventQuery query);

        Task<EventDetailDto> EventAsync(string userId, int eventId);

        IQueryable<SportEvent> OpenTo(string userId);

        Task<List<EventSummaryDto>> SummariesAsync(IQueryable<SportEvent> events);
    }
}
