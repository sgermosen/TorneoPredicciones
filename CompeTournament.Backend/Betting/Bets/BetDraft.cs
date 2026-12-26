namespace CompeTournament.Backend.Betting.Bets
{
    using CompeTournament.Backend.Betting.Catalog;
    using CompeTournament.Backend.Data.Entities;
    using CompeTournament.Shared.Bets;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class BetDraft
    {
        public SlipRequest Request { get; set; }

        public string UserId { get; set; }

        public DateTime Now { get; set; }

        public Bet Bet { get; set; }

        public List<BetDraftLeg> Legs { get; set; } = new List<BetDraftLeg>();

        public GroupBettingRules Rules { get; set; }

        public Voucher Voucher { get; set; }

        public decimal WinChance { get; set; }

        public long MinStake { get; set; }

        public long MaxStake { get; set; }

        public long Balance { get; set; }

        public List<SlipProblemDto> Problems { get; } = new List<SlipProblemDto>();

        public bool IsFree => Voucher?.Kind == VoucherKind.FreeBet;

        public void Reject(string code, string message, int? selectionId = null)
        {
            if (!Problems.Any(p => p.Code == code && p.SelectionId == selectionId))
            {
                Problems.Add(new SlipProblemDto { Code = code, Message = message, SelectionId = selectionId });
            }
        }
    }

    public class BetDraftLeg
    {
        public SlipLegRequest Request { get; set; }

        public Selection Selection { get; set; }

        public Market Market => Selection.Market;

        public SportEvent SportEvent => Selection.Market.SportEvent;

        public SportProfile Profile { get; set; }

        public decimal Odds { get; set; }

        public decimal? Line { get; set; }

        public decimal Probability { get; set; }

        public bool IsAvailable { get; set; }
    }
}
