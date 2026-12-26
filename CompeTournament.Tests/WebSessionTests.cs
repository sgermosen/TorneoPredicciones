using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using CompeTournament.Shared.Notifications;
using CompeTournament.Shared.Wallets;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace CompeTournament.Tests
{
    public class WebSessionTests : IClassFixture<ApiFactory>
    {
        private readonly ApiFactory _factory;

        public WebSessionTests(ApiFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task The_browser_session_can_read_the_api()
        {
            var browser = await SignInAsync();

            var wallets = await browser.GetAsync<List<WalletDto>>("/api/wallet");

            Assert.Equal(WalletKind.Personal, wallets[0].Kind);
        }

        [Fact]
        public async Task A_signed_in_player_goes_straight_to_the_app()
        {
            var browser = await SignInAsync();

            var response = await browser.GetAsync("/");

            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            Assert.Equal("/app", response.Headers.Location!.ToString());
        }

        [Fact]
        public async Task Changes_from_the_browser_need_the_page_token()
        {
            var browser = await SignInAsync();
            var setting = new NotificationSettingDto { Category = NotificationCategory.Bets, Push = false };

            var forged = await browser.PutAsJsonAsync("/api/notifications/settings", setting);
            Assert.Equal(HttpStatusCode.BadRequest, forged.StatusCode);

            var page = await browser.GetStringAsync("/app");
            browser.DefaultRequestHeaders.Add("RequestVerificationToken", Find(page, "name=\"csrf-token\" content=\"([^\"]+)\""));
            var accepted = await browser.PutAsJsonAsync("/api/notifications/settings", setting);
            Assert.Equal(HttpStatusCode.NoContent, accepted.StatusCode);
        }

        [Fact]
        public async Task Mobile_requests_do_not_need_the_page_token()
        {
            var phone = await _factory.ClientForAsync(TestApi.Player1);

            var response = await phone.PutAsJsonAsync("/api/notifications/settings", new NotificationSettingDto { Category = NotificationCategory.Bets, Push = true });

            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        }

        [Fact]
        public async Task Without_a_session_the_api_answers_unauthorized_instead_of_redirecting()
        {
            var visitor = Browser();

            Assert.Equal(HttpStatusCode.Unauthorized, (await visitor.GetAsync("/api/wallet")).StatusCode);
            Assert.Equal(HttpStatusCode.Unauthorized, (await visitor.PostAsync("/hubs/sportsbook/negotiate?negotiateVersion=1", null)).StatusCode);

            var page = await visitor.GetAsync("/app/en-vivo");
            Assert.Equal(HttpStatusCode.Redirect, page.StatusCode);
            Assert.Contains("/Accounts/Login", page.Headers.Location!.ToString());
        }

        [Fact]
        public async Task The_browser_session_can_open_the_live_channel()
        {
            var browser = await SignInAsync();

            var response = await browser.PostAsync("/hubs/sportsbook/negotiate?negotiateVersion=1", null);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task Pages_only_allow_their_own_scripts()
        {
            var response = await Browser().GetAsync("/Accounts/Login");

            var policy = string.Join(" ", response.Headers.GetValues("Content-Security-Policy"));
            Assert.Contains("script-src 'self'", policy);
            Assert.DoesNotContain("unsafe", policy);
        }

        [Fact]
        public async Task The_app_can_be_installed_and_keeps_an_offline_page()
        {
            var visitor = Browser();
            var response = await visitor.GetAsync("/app.webmanifest");
            Assert.Equal("application/manifest+json", response.Content.Headers.ContentType!.MediaType);

            using var manifest = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            foreach (var icon in manifest.RootElement.GetProperty("icons").EnumerateArray())
            {
                var image = await visitor.GetAsync(icon.GetProperty("src").GetString());
                Assert.Equal("image/png", image.Content.Headers.ContentType!.MediaType);
            }

            var worker = await visitor.GetStringAsync("/sw.js");
            var files = Regex.Matches(worker, "'(/[^']+)'").Select(m => m.Groups[1].Value).ToList();
            Assert.Contains("/sin-conexion.html", files);
            foreach (var file in files)
            {
                Assert.Equal(HttpStatusCode.OK, (await visitor.GetAsync(file)).StatusCode);
            }
        }

        [Theory]
        [InlineData("/app", "home.js", "bet.js")]
        [InlineData("/app/jugadas/7KQ4-MX2D", "bet.js", "home.js")]
        public async Task The_app_page_announces_the_modules_it_needs(string path, string expected, string other)
        {
            var browser = await SignInAsync();

            var page = await browser.GetStringAsync(path);
            var modules = Regex.Matches(page, "rel=\"modulepreload\" href=\"([^\"]+)\"").Select(m => m.Groups[1].Value).ToList();

            Assert.Contains("/js/app/main.js", modules);
            Assert.Contains("/lib/preact/preact.js", modules);
            Assert.Contains($"/js/app/pages/{expected}", modules);
            Assert.DoesNotContain($"/js/app/pages/{other}", modules);
            Assert.Equal(modules.Distinct().Count(), modules.Count);
            foreach (var module in modules)
            {
                Assert.Equal(HttpStatusCode.OK, (await browser.GetAsync(module)).StatusCode);
            }
        }

        private HttpClient Browser() => _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        private Task<HttpClient> SignInAsync() => _factory.BrowserAsync(TestApi.Player1);

        private static string Find(string page, string pattern) => Regex.Match(page, pattern).Groups[1].Value;
    }
}
