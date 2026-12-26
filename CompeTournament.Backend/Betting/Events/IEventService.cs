namespace CompeTournament.Backend.Betting.Events
{
    using CompeTournament.Backend.Data.Entities;
    using CompeTournament.Backend.Helpers;
    using CompeTournament.Shared.Sportsbook;
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public interface IEventService
    {
        Task<SportEvent> LoadAsync(int eventId);

        Task<ServiceResult> UpdateLiveAsync(int eventId, LiveScoreRequest update);

        Task<ServiceResult> FinishAsync(int eventId, EventResultRequest result);

        Task<ServiceResult> SettleSpecialAsync(int marketId, List<int> winningSelectionIds);

        Task<ServiceResult> VoidAsync(int eventId, string reason);

        Task<ServiceResult> VoidMarketAsync(int marketId, string reason);

        Task<ServiceResult> PostponeAsync(int eventId, DateTime? startsAt);

        Task<ServiceResult> SuspendAsync(int eventId, int? marketId, bool suspended, string reason);

        Task<ServiceResult> SetOddsAsync(int selectionId, decimal odds);

        Task<ServiceResult> ScratchAsync(int eventId, int entrantId, bool runsAnyway = false);

        Task RepriceAsync(int eventId, IReadOnlyDictionary<int, long> houseResults = null);

        Task<int> SettlePendingAsync();
    }
}
