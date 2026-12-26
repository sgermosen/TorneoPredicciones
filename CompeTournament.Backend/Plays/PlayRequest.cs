namespace CompeTournament.Backend.Plays
{
    using CompeTournament.Shared.Plays;
    using CompeTournament.Shared.Wallets;
    using System;
    using System.Collections.Generic;

    public class PlayRequest
    {
        public string UserId { get; set; }

        public PlayProduct Product { get; set; }

        public WalletKind Wallet { get; set; } = WalletKind.Personal;

        public int ScopeId { get; set; }

        public long Stake { get; set; }

        public IReadOnlyCollection<int> EventIds { get; set; } = Array.Empty<int>();

        public IReadOnlyCollection<string> Sports { get; set; } = Array.Empty<string>();
    }
}
