namespace CompeTournament.Backend.Home
{
    using CompeTournament.Backend.Betting.Bets;
    using CompeTournament.Backend.Helpers;
    using CompeTournament.Backend.Models;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Linq;
    using System.Threading.Tasks;

    public class TicketService : ITicketService
    {
        private readonly IBetAccessService _access;
        private readonly TimeZoneInfo _timeZone;
        private readonly TimeProvider _clock;

        public TicketService(IBetAccessService access, TimeZoneInfo timeZone, TimeProvider clock)
        {
            _access = access;
            _timeZone = timeZone;
            _clock = clock;
        }

        public async Task<TicketViewModel> FindAsync(string code)
        {
            var bet = await _access.VisibleTo(null).Where(b => b.Code == code).WithDetails().AsNoTracking().AsSplitQuery().FirstOrDefaultAsync();
            return bet == null ? null : TicketWriter.Write(bet.ToDto(), _clock.GetUtcNow().UtcDateTime, _timeZone);
        }
    }
}
