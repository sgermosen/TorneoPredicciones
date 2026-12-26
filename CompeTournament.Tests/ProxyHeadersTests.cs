using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using CompeTournament.Shared.Auth;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace CompeTournament.Tests
{
    public class ProxyHeadersTests : IClassFixture<ApiFactory>
    {
        private readonly ApiFactory _factory;

        public ProxyHeadersTests(ApiFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Made_up_addresses_do_not_get_around_the_login_limit()
        {
            var last = await TryPasswordsAsync(_factory, 11);

            Assert.Equal(HttpStatusCode.TooManyRequests, last);
        }

        [Fact]
        public async Task Behind_a_proxy_each_address_has_its_own_limit()
        {
            using var factory = _factory.WithWebHostBuilder(builder => builder.UseSetting("Proxy:Enabled", "true"));

            var last = await TryPasswordsAsync(factory, 11);

            Assert.Equal(HttpStatusCode.Unauthorized, last);
        }

        private static async Task<HttpStatusCode> TryPasswordsAsync(WebApplicationFactory<Backend.Program> factory, int times)
        {
            var client = factory.CreateClient();
            var status = HttpStatusCode.OK;
            foreach (var number in Enumerable.Range(1, times))
            {
                using var request = new HttpRequestMessage(HttpMethod.Post, "/api/auth/token")
                {
                    Content = JsonContent.Create(new TokenRequest { Username = "nadie@example.com", Password = "Equivocada1" })
                };
                request.Headers.Add("X-Forwarded-For", $"203.0.113.{number}");
                status = (await client.SendAsync(request)).StatusCode;
            }

            return status;
        }
    }
}
