namespace CompeTournament.Backend.Realtime
{
    using CompeTournament.Backend.Betting.Catalog;
    using CompeTournament.Backend.Betting.Events;
    using CompeTournament.Backend.Data.Entities;
    using Microsoft.AspNetCore.SignalR;
    using System.Threading.Tasks;

    public class SportsbookNotifier : ISportsbookNotifier
    {
        private readonly IHubContext<SportsbookHub> _hub;

        public SportsbookNotifier(IHubContext<SportsbookHub> hub)
        {
            _hub = hub;
        }

        public async Task EventChangedAsync(SportEvent sportEvent)
        {
            await _hub.Clients.Group(SportsbookHub.EventGroup(sportEvent.Id)).SendAsync("EventUpdated", sportEvent.ToDetailDto());
            if (sportEvent.GroupId == null)
            {
                await _hub.Clients.Group(SportsbookHub.Lobby).SendAsync("ScoreUpdated", sportEvent.ToSummaryDto());
            }
        }

        public Task WalletChangedAsync(string userId) => SendToUserAsync(userId, "WalletChanged", null);

        public Task SendToUserAsync(string userId, string method, object payload) =>
            _hub.Clients.Group(SportsbookHub.UserGroup(userId)).SendAsync(method, payload);
    }
}
