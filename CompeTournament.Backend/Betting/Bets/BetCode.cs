namespace CompeTournament.Backend.Betting.Bets
{
    using System.Security.Cryptography;

    public static class BetCode
    {
        private const string Alphabet = "23456789ABCDEFGHJKMNPQRSTUVWXYZ";

        public static string New()
        {
            var code = RandomNumberGenerator.GetString(Alphabet, 8);
            return $"{code[..4]}-{code[4..]}";
        }
    }
}
