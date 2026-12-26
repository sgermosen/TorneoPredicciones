namespace CompeTournament.Backend.Security
{
    using System;
    using System.Xml.Linq;
    using Microsoft.AspNetCore.DataProtection.XmlEncryption;
    using Microsoft.Extensions.DependencyInjection;

    public class KeyDecryptor : IXmlDecryptor
    {
        private readonly KeyCipher _cipher;

        public KeyDecryptor(IServiceProvider services)
        {
            _cipher = services.GetRequiredService<KeyCipher>();
        }

        public XElement Decrypt(XElement encryptedElement) => XElement.Parse(_cipher.Decrypt(encryptedElement.Value));
    }
}
