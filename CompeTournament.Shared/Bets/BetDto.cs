namespace CompeTournament.Shared.Bets
{
    using CompeTournament.Shared.Betting;
    using CompeTournament.Shared.Sportsbook;
    using CompeTournament.Shared.Wallets;
    using System;
    using System.Collections.Generic;

    public class BetDto
    {
        public int Id { get; set; }

        public string Code { get; set; }

        public string UserId { get; set; }

        public string UserName { get; set; }

        public BetKind Kind { get; set; }

        public string KindName { get; set; }

        public BetStatus Status { get; set; }

        public WalletKind Wallet { get; set; }

        public int? GroupId { get; set; }

        public int? ContestEntryId { get; set; }

        public int Lines { get; set; }

        public long Stake { get; set; }

        public decimal Odds { get; set; }

        public long PotentialPayout { get; set; }

        public long Payout { get; set; }

        public long CashedOut { get; set; }

        public decimal ActiveShare { get; set; }

        public decimal BoostPercent { get; set; }

        public VoucherKind? Voucher { get; set; }

        public decimal TeaserPoints { get; set; }

        public bool IsLive { get; set; }

        public bool IsShared { get; set; }

        public string CopiedFrom { get; set; }

        public long? AutoCashOutAt { get; set; }

        public DateTime PlacedAt { get; set; }

        public DateTime? SettledAt { get; set; }

        public DateTime? CanCancelUntil { get; set; }

        public List<BetLegDto> Legs { get; set; } = new List<BetLegDto>();
    }

    public class BetLegDto
    {
        public int SelectionId { get; set; }

        public int EventId { get; set; }

        public string SportCode { get; set; }

        public string EventName { get; set; }

        public string MarketName { get; set; }

        public string SelectionName { get; set; }

        public decimal? Line { get; set; }

        public decimal Odds { get; set; }

        public decimal? CurrentOdds { get; set; }

        public decimal? WinChance { get; set; }

        public bool IsBanker { get; set; }

        public LegStatus Status { get; set; }

        public string Note { get; set; }

        public DateTime StartsAt { get; set; }

        public EventStatus EventStatus { get; set; }

        public string Clock { get; set; }

        public int? HomeScore { get; set; }

        public int? AwayScore { get; set; }

        public bool HomeFirst { get; set; }
    }
}
