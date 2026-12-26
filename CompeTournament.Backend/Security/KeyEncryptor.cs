namespace CompeTournament.Backend.Security
{
    using System.Xml.Linq;
    using Microsoft.AspNetCore.DataProtection.XmlEncryption;

    public class KeyEncryptor : IXmlEncryptor
    {
        private readonly KeyCipher _cipher;

        public KeyEncryptor(KeyCipher cipher)
        {
            _cipher = cipher;
        }

        public EncryptedXmlInfo Encrypt(XElement plaintextElement)
        {
            var text = plaintextElement.ToString(SaveOptions.DisableFormatting);
            return new EncryptedXmlInfo(new XElement("encryptedKey", _cipher.Encrypt(text)), typeof(KeyDecryptor));
        }
    }
}
