namespace CompeTournament.Backend.Plays
{
    using CompeTournament.Backend.Data;
    using CompeTournament.Backend.Data.Entities;
    using CompeTournament.Shared.Plays;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    public class PlayRecorder : IPlayRecorder
    {
        private readonly ApplicationDbContext _context;
        private readonly IEnumerable<IPlayListener> _listeners;
        private readonly TimeProvider _clock;

        public PlayRecorder(ApplicationDbContext context, IEnumerable<IPlayListener> listeners, TimeProvider clock)
        {
            _context = context;
            _listeners = listeners;
            _clock = clock;
        }

        public async Task OpenAsync(Play play)
        {
            play.PlacedAt = _clock.GetUtcNow().UtcDateTime;
            if (play.SportEventId != null && !play.IsVirtual)
            {
                play.IsVirtual = await _context.SportEvents.AnyAsync(e => e.Id == play.SportEventId && e.Competition.IsVirtual);
            }

            _context.Plays.Add(play);
            await _context.SaveChangesAsync();

            foreach (var listener in _listeners)
            {
                await listener.PlacedAsync(play);
            }
        }

        public async Task CloseAsync(string userId, string reference, PlayOutcome outcome, long returned)
        {
            var play = _context.Plays.Local.FirstOrDefault(p => p.Reference == reference && p.ApplicationUserId == userId)
                ?? await _context.Plays.FirstOrDefaultAsync(p => p.Reference == reference && p.ApplicationUserId == userId);
            if (play == null || (play.Outcome == outcome && play.Returned == returned))
            {
                return;
            }

            play.Outcome = outcome;
            play.Returned = returned;
            play.ClosedAt = _clock.GetUtcNow().UtcDateTime;
            play.Revision++;
            await _context.SaveChangesAsync();

            foreach (var listener in _listeners)
            {
                await listener.ClosedAsync(play);
            }
        }
    }
}
