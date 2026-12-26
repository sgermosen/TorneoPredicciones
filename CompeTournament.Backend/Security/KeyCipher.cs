namespace CompeTournament.Backend.Security
{
    using System;
    using System.Security.Cryptography;
    using System.Text;

    public class KeyCipher
    {
        private const int KeySize = 32;
        private const int NonceSize = 12;
        private const int TagSize = 16;

        private readonly byte[] _key;

        public KeyCipher(string secret)
        {
            _key = HKDF.DeriveKey(
                HashAlgorithmName.SHA256,
                Encoding.UTF8.GetBytes(secret),
                KeySize,
                info: Encoding.UTF8.GetBytes("session-keys"));
        }

        public string Encrypt(string text)
        {
            var plain = Encoding.UTF8.GetBytes(text);
            var result = new byte[NonceSize + TagSize + plain.Length];
            var nonce = result.AsSpan(0, NonceSize);
            RandomNumberGenerator.Fill(nonce);

            using var aes = new AesGcm(_key, TagSize);
            aes.Encrypt(nonce, plain, result.AsSpan(NonceSize + TagSize), result.AsSpan(NonceSize, TagSize));
            return Convert.ToBase64String(result);
        }

        public string Decrypt(string text)
        {
            var source = Convert.FromBase64String(text);
            var plain = new byte[source.Length - NonceSize - TagSize];

            using var aes = new AesGcm(_key, TagSize);
            aes.Decrypt(source.AsSpan(0, NonceSize), source.AsSpan(NonceSize + TagSize), source.AsSpan(NonceSize, TagSize), plain);
            return Encoding.UTF8.GetString(plain);
        }
    }
}
