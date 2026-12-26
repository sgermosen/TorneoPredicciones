namespace CompeTournament.Backend.Plays
{
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public class PlayGate : IPlayGate
    {
        private readonly IEnumerable<IPlayGuard> _guards;

        public PlayGate(IEnumerable<IPlayGuard> guards)
        {
            _guards = guards;
        }

        public async Task<string> CheckAsync(PlayRequest request)
        {
            foreach (var guard in _guards)
            {
                var reason = await guard.CheckAsync(request);
                if (reason != null)
                {
                    return reason;
                }
            }

            return null;
        }
    }
}
