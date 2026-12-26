using System;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;
using CompeTournament.Backend.Data;
using CompeTournament.Backend.Helpers;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace CompeTournament.Tests
{
    public static class TestApi
    {
        public const string Player1 = "jugador1@example.com";
        public const string Player2 = "jugador2@example.com";
        public const string Admin = "admin@example.com";

        public static async Task<HttpClient> ClientForAsync(this WebApplicationFactory<Backend.Program> factory, string email)
        {
            var token = await factory.InScopeAsync(async services =>
            {
                var user = await services.GetRequiredService<IUserHelper>().GetUserByEmailAsync(email);
                return await services.GetRequiredService<ITokenService>().CreateTokenAsync(user, 0);
            });

            var client = factory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.Token);
            return client;
        }

        public static async Task<T> InScopeAsync<T>(this WebApplicationFactory<Backend.Program> factory, Func<IServiceProvider, Task<T>> action)
        {
            using var scope = factory.Services.CreateScope();
            return await action(scope.ServiceProvider);
        }

        public static Task<string> CreatePlayerAsync(this WebApplicationFactory<Backend.Program> factory)
        {
            return factory.InScopeAsync(async services =>
            {
                var email = $"persona-{Guid.NewGuid():N}@example.com";
                var users = services.GetRequiredService<IUserHelper>();
                await users.AddUserAsync(new ApplicationUser { Name = "Persona", Lastname = "De Prueba", Email = email, UserName = email }, "Torneo2026");
                await users.AddUserToRoleAsync(await users.GetUserByEmailAsync(email), "User");
                return email;
            });
        }

        public static Task<string> UserIdAsync(this WebApplicationFactory<Backend.Program> factory, string email) =>
            factory.InScopeAsync(services =>
                Task.FromResult(services.GetRequiredService<ApplicationDbContext>().Users.Single(u => u.Email == email).Id));

        public static async Task<T> GetAsync<T>(this HttpClient client, string url)
        {
            var response = await client.GetAsync(url);
            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException($"GET {url} -> {(int)response.StatusCode} {await response.Content.ReadAsStringAsync()}");
            }

            return (await response.Content.ReadFromJsonAsync<T>())!;
        }
    }
}
