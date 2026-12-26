namespace CompeTournament.Backend.Realtime
{
    using CompeTournament.Backend.Betting.Catalog;
    using Microsoft.AspNetCore.Authentication.JwtBearer;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.SignalR;
    using System;
    using System.Threading.Tasks;

    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class SportsbookHub : Hub
    {
        public const string Lobby = "lobby";

        private readonly IEventAccessService _access;

        public SportsbookHub(IEventAccessService access)
        {
            _access = access;
        }

        public static string EventGroup(int eventId) => $"event-{eventId}";

        public static string UserGroup(string userId) => $"user-{userId}";

        public override async Task OnConnectedAsync()
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, Lobby);
            await Groups.AddToGroupAsync(Context.ConnectionId, UserGroup(Context.UserIdentifier));
            await base.OnConnectedAsync();
        }

        public async Task JoinEvent(int eventId)
        {
            if (!await _access.CanViewAsync(eventId, Context.UserIdentifier))
            {
                throw new HubException("No perteneces al grupo de este evento.");
            }

            await Groups.AddToGroupAsync(Context.ConnectionId, EventGroup(eventId));
        }

        public Task LeaveEvent(int eventId) => Groups.RemoveFromGroupAsync(Context.ConnectionId, EventGroup(eventId));
    }
}
