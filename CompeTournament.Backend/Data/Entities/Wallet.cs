namespace CompeTournament.Backend.Data.Entities
{
    using CompeTournament.Shared.Wallets;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    public class Wallet
    {
        public int Id { get; set; }

        [Required]
        public string ApplicationUserId { get; set; }

        [ForeignKey("ApplicationUserId")]
        public ApplicationUser ApplicationUser { get; set; }

        public WalletKind Kind { get; set; }

        public int ScopeId { get; set; }

        public long Balance { get; set; }

        [ConcurrencyCheck]
        public int Version { get; set; }

        public DateTime CreatedAt { get; set; }

        public ICollection<WalletEntry> Entries { get; set; }
    }
}
