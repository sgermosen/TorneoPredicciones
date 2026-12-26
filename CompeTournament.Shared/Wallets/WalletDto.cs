namespace CompeTournament.Shared.Wallets
{
    public class WalletDto
    {
        public WalletKind Kind { get; set; }

        public int ScopeId { get; set; }

        public string Name { get; set; }

        public long Balance { get; set; }
    }
}
