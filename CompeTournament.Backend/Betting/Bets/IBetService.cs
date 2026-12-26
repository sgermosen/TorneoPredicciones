namespace CompeTournament.Backend.Betting.Bets
{
    using CompeTournament.Backend.Data.Entities;
    using CompeTournament.Backend.Helpers;
    using CompeTournament.Shared.Bets;
    using System;
    using System.Threading.Tasks;

    public interface IBetService
    {
        Task<SlipQuoteDto> QuoteAsync(string userId, SlipRequest request);

        Task<ServiceResult<Bet>> PlaceAsync(string userId, SlipRequest request);

        Task<ServiceResult> CancelAsync(string userId, string code);

        Task<ServiceResult<CashOutQuoteDto>> CashOutValueAsync(string userId, string code);

        Task<ServiceResult<Bet>> CashOutAsync(string userId, string code, CashOutRequest request);

        Task<ServiceResult> SetAutoCashOutAsync(string userId, string code, long? value);

        Task<ServiceResult<SlipRequest>> CopyAsync(string userId, string code);

        Task<Bet> LoadAsync(int betId);

        DateTime? CanCancelUntil(Bet bet);

        Task SettleAsync(int betId);

        Task RunAutoCashOutAsync(int eventId);
    }
}
