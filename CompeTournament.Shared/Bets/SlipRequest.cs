namespace CompeTournament.Shared.Bets
{
    using CompeTournament.Shared.Wallets;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class SlipRequest
    {
        [StringLength(64)]
        public string RequestId { get; set; }

        public BetKind Kind { get; set; }

        public WalletKind Wallet { get; set; } = WalletKind.Personal;

        public int ScopeId { get; set; }

        [Range(0, 1000000000)]
        public long Stake { get; set; }

        [Required]
        [MinLength(1, ErrorMessage = "Agrega al menos una jugada.")]
        [MaxLength(20, ErrorMessage = "Puedes combinar hasta 20 jugadas.")]
        public List<SlipLegRequest> Legs { get; set; } = new List<SlipLegRequest>();

        public List<int> Folds { get; set; } = new List<int>();

        public decimal TeaserPoints { get; set; }

        public bool ContinueOnTie { get; set; }

        public OddsPolicy OddsPolicy { get; set; } = OddsPolicy.Better;

        public int? VoucherId { get; set; }

        public bool IsShared { get; set; }

        [StringLength(12)]
        public string CopiedFrom { get; set; }
    }

    public class SlipLegRequest
    {
        public int SelectionId { get; set; }

        public decimal Odds { get; set; }

        public bool IsBanker { get; set; }

        public bool OnlyListedStarters { get; set; }
    }
}
