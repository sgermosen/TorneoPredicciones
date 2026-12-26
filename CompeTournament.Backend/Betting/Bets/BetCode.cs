namespace CompeTournament.Backend.Betting.Bets
{
    using System.Linq;
    using System.Security.Cryptography;

    public static class BetCode
    {
        private const string Alphabet = "23456789ABCDEFGHJKMNPQRSTUVWXYZ";
        private const int Size = 8;

        public static string New() => Split(RandomNumberGenerator.GetString(Alphabet, Size));

        public static string Read(string text)
        {
            var code = string.Concat((text ?? string.Empty).ToUpperInvariant().Where(c => !char.IsWhiteSpace(c) && c != '-'));
            return code.Length == Size && code.All(Alphabet.Contains) ? Split(code) : null;
        }

        private static string Split(string code) => $"{code[..4]}-{code[4..]}";
    }
}
