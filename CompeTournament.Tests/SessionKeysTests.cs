using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using CompeTournament.Backend.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace CompeTournament.Tests
{
    public class SessionKeysTests : IClassFixture<ApiFactory>
    {
        private readonly ApiFactory _factory;

        public SessionKeysTests(ApiFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Session_keys_are_stored_encrypted()
        {
            _factory.CreateClient().Dispose();

            var keys = await _factory.InScopeAsync(services =>
                services.GetRequiredService<ApplicationDbContext>().DataProtectionKeys.ToListAsync());

            Assert.NotEmpty(keys);
            Assert.All(keys, key =>
            {
                Assert.Contains("encryptedKey", key.Xml);
                Assert.DoesNotContain("masterKey", key.Xml);
            });
        }

        [Fact]
        public async Task A_session_survives_a_restart()
        {
            var cookie = await SessionCookieAsync();
            using var restarted = _factory.Restarted();

            Assert.Equal(HttpStatusCode.OK, await ReadProfileAsync(restarted, cookie));
        }

        [Fact]
        public async Task Changing_the_secret_closes_the_sessions_and_new_ones_work()
        {
            var cookie = await SessionCookieAsync();
            using var restarted = _factory.Restarted();
            using var changed = restarted.WithWebHostBuilder(builder =>
                builder.UseSetting("Tokens:Key", "another-integration-test-signing-key-long-enough-9876543210"));

            Assert.Equal(HttpStatusCode.Unauthorized, await ReadProfileAsync(changed, cookie));

            var browser = await changed.BrowserAsync(TestApi.Player2);
            Assert.Equal(HttpStatusCode.OK, (await browser.GetAsync("/api/auth/me")).StatusCode);
        }

        private async Task<string> SessionCookieAsync()
        {
            var browser = await _factory.BrowserAsync(TestApi.Player1);
            var response = await browser.GetAsync("/app");
            return Assert.Single(response.RequestMessage!.Headers.GetValues("Cookie"));
        }

        private static async Task<HttpStatusCode> ReadProfileAsync(WebApplicationFactory<Backend.Program> factory, string cookie)
        {
            var client = factory.CreateClient(new WebApplicationFactoryClientOptions { HandleCookies = false });
            using var request = new HttpRequestMessage(HttpMethod.Get, "/api/auth/me");
            request.Headers.Add("Cookie", cookie);
            return (await client.SendAsync(request)).StatusCode;
        }
    }
}
