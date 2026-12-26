namespace CompeTournament.Backend.Helpers
{
    using CompeTournament.Backend.Data;
    using CompeTournament.Backend.Realtime;
    using Microsoft.AspNetCore.SignalR;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    public class MatchScheduler : IMatchScheduler
    {
        private readonly ApplicationDbContext _context;
        private readonly IMatchClosingService _matchClosingService;
        private readonly IMatchResultsProvider _resultsProvider;
        private readonly IHubContext<TournamentHub> _hub;
        private readonly TimeProvider _clock;

        public MatchScheduler(
            ApplicationDbContext context,
            IMatchClosingService matchClosingService,
            IMatchResultsProvider resultsProvider,
            IHubContext<TournamentHub> hub,
            TimeProvider clock)
        {
            _context = context;
            _matchClosingService = matchClosingService;
            _resultsProvider = resultsProvider;
            _hub = hub;
            _clock = clock;
        }

        public async Task<int> LockDueMatchesAsync()
        {
            var now = _clock.GetUtcNow().UtcDateTime;
            var horizon = now.AddMinutes(MatchRules.MaxCutoffMinutes);
            var candidates = await _context.Matches
                .Include(m => m.Group)
                .Where(m => m.StatusId == MatchRules.Open && m.DateTime <= horizon)
                .ToListAsync();
            var due = candidates
                .Where(m => !m.AcceptsPredictions(m.Group.PredictionCutoffMinutes, now))
                .ToList();

            foreach (var match in due)
            {
                match.StatusId = MatchRules.Locked;
                await _hub.Clients.Group(TournamentHub.GroupName(match.GroupId)).SendAsync("MatchLocked", match.Id);
            }

            if (due.Count > 0)
            {
                await _context.SaveChangesAsync();
            }

            return due.Count;
        }

        public async Task<int> AutoCloseWithResultsAsync()
        {
            var locked = await _context.Matches
                .Where(m => m.StatusId == MatchRules.Locked)
                .Select(m => m.Id)
                .ToListAsync();

            var closed = 0;
            foreach (var matchId in locked)
            {
                var result = await _resultsProvider.TryGetResultAsync(matchId);
                if (result != null && await _matchClosingService.CloseMatchAsync(matchId, result.LocalPoints, result.VisitorPoints))
                {
                    closed++;
                }
            }

            return closed;
        }
    }
}
