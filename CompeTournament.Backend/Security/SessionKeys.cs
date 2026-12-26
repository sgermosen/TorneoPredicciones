namespace CompeTournament.Backend.Security
{
    using CompeTournament.Backend.Data;
    using Microsoft.AspNetCore.DataProtection;
    using Microsoft.AspNetCore.DataProtection.KeyManagement;
    using Microsoft.Extensions.DependencyInjection;

    public static class SessionKeys
    {
        public static void AddSessionKeys(this IServiceCollection services, string secret)
        {
            services.AddSingleton(new KeyCipher(secret));
            services.AddDataProtection()
                .SetApplicationName("CopaAmistosa")
                .PersistKeysToDbContext<ApplicationDbContext>();
            services.AddOptions<KeyManagementOptions>()
                .Configure<KeyCipher>((options, cipher) => options.XmlEncryptor = new KeyEncryptor(cipher));
        }
    }
}
