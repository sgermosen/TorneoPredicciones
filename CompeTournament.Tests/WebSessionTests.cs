using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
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

        private HttpClient Browser() => _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        private async Task<HttpClient> SignInAsync()
        {
            var browser = Browser();
            var login = await browser.GetStringAsync("/Accounts/Login");
            var response = await browser.PostAsync("/Accounts/Login", new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["Username"] = TestApi.Player1,
                ["Password"] = "Torneo2026",
                ["__RequestVerificationToken"] = Find(login, "name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"")
            }));

            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            return browser;
        }

        private static string Find(string page, string pattern) => Regex.Match(page, pattern).Groups[1].Value;
    }
}
