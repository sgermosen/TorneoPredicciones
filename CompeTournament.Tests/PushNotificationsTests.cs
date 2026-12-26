using System.Collections.Generic;
using System.Net.Http.Json;
using System.Threading.Tasks;
using CompeTournament.Backend.Data;
using CompeTournament.Backend.Helpers;
using CompeTournament.Mobile.Core.Services;
using CompeTournament.Shared.Auth;
using CompeTournament.Shared.Notifications;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace CompeTournament.Tests
{
    public class PushNotificationsTests : IClassFixture<ApiFactory>
    {
        private readonly ApiFactory _factory;

        public PushNotificationsTests(ApiFactory factory)
        {
            _factory = factory;
        }

        private sealed class RecordingPushSender : IPushSender
        {
            public List<string> Tokens { get; } = new List<string>();

            public Task SendAsync(IEnumerable<string> tokens, NotificationMessage message)
            {
                Tokens.AddRange(tokens);
                return Task.CompletedTask;
            }
        }

        [Fact]
        public async Task Notify_SendsPushToRegisteredDeviceToken()
        {
            var sender = new RecordingPushSender();
            var factory = _factory.WithWebHostBuilder(builder =>
                builder.ConfigureTestServices(services =>
                    services.AddSingleton<IPushSender>(sender)));

            var store = new InMemoryTokenStore();
            var api = new ApiClient(factory.CreateClient(), store);
            var token = await api.LoginAsync(new TokenRequest { Username = "jugador1@example.com", Password = "Torneo2026" });
            await store.SetTokensAsync(token.Token, token.RefreshToken);
            await api.RegisterDeviceAsync("push-token-xyz", "android");

            using var scope = factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var user = await db.Users.FirstAsync(u => u.Email == "jugador1@example.com");
            var notifier = scope.ServiceProvider.GetRequiredService<INotificationService>();

            await notifier.NotifyAsync(user.Id, new NotificationMessage(NotificationCategory.Bets, "Prueba push", "bets/ABC"));

            Assert.Contains("push-token-xyz", sender.Tokens);
        }

        [Fact]
        public async Task Notify_RespectsEachCategorySetting()
        {
            var sender = new RecordingPushSender();
            var factory = _factory.WithWebHostBuilder(builder =>
                builder.ConfigureTestServices(services => services.AddSingleton<IPushSender>(sender)));
            var client = await factory.ClientForAsync(TestApi.Player2);
            await client.PostAsJsonAsync("/api/devices", new { Token = "push-token-abc", Platform = "android" });
            var userId = await factory.UserIdAsync(TestApi.Player2);

            Task NotifyAsync(NotificationCategory category, string body) => factory.InScopeAsync(async services =>
            {
                await services.GetRequiredService<INotificationService>().NotifyAsync(userId, new NotificationMessage(category, body, "rewards"));
                return true;
            });

            await NotifyAsync(NotificationCategory.Promotions, "Novedad sin permiso");
            Assert.DoesNotContain(await client.GetAsync<NotificationDto[]>("/api/notifications"), n => n.Body == "Novedad sin permiso");

            await client.PutAsJsonAsync("/api/notifications/settings", new NotificationSettingDto { Category = NotificationCategory.Rewards, Push = false });
            await NotifyAsync(NotificationCategory.Rewards, "Misión cumplida");
            Assert.Empty(sender.Tokens);
            var saved = Assert.Single(await client.GetAsync<NotificationDto[]>("/api/notifications?category=Rewards"));
            Assert.Equal("rewards", saved.Link);

            await client.PutAsJsonAsync("/api/notifications/settings", new NotificationSettingDto { Category = NotificationCategory.Promotions, Push = true });
            await NotifyAsync(NotificationCategory.Promotions, "Novedad con permiso");
            Assert.Contains("push-token-abc", sender.Tokens);
        }
    }
}
