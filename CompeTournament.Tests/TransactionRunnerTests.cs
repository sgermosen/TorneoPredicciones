using System;
using System.Threading.Tasks;
using CompeTournament.Backend.Data;
using CompeTournament.Backend.Data.Entities;
using CompeTournament.Backend.Helpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace CompeTournament.Tests
{
    public class TransactionRunnerTests : IClassFixture<ApiFactory>
    {
        private readonly ApiFactory _factory;

        public TransactionRunnerTests(ApiFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task A_conflict_is_tried_again()
        {
            var attempts = 0;

            var result = await RunAsync(_ =>
            {
                attempts++;
                return attempts < 6
                    ? throw new DbUpdateConcurrencyException("Otra persona cambió el dato.")
                    : Task.FromResult(ServiceResult.Ok());
            });

            Assert.True(result.Succeeded);
            Assert.Equal(6, attempts);
        }

        [Fact]
        public async Task A_failed_attempt_leaves_nothing_behind()
        {
            var attempts = 0;

            await RunAsync(async context =>
            {
                context.UserTypes.Add(new UserType { Name = "Prueba de conflicto" });
                await context.SaveChangesAsync();
                attempts++;
                return attempts == 1
                    ? throw new DbUpdateConcurrencyException("Otra persona cambió el dato.")
                    : ServiceResult.Ok();
            });

            Assert.Equal(1, await CountAsync("Prueba de conflicto"));
        }

        [Fact]
        public async Task A_rejected_operation_is_not_saved()
        {
            var result = await RunAsync(async context =>
            {
                context.UserTypes.Add(new UserType { Name = "Prueba de rechazo" });
                await context.SaveChangesAsync();
                return ServiceResult.Fail(ServiceError.Invalid, "No.");
            });

            Assert.False(result.Succeeded);
            Assert.Equal(0, await CountAsync("Prueba de rechazo"));
        }

        [Fact]
        public async Task Other_errors_are_not_repeated()
        {
            var attempts = 0;

            await Assert.ThrowsAsync<InvalidOperationException>(() => RunAsync(_ =>
            {
                attempts++;
                throw new InvalidOperationException();
            }));

            Assert.Equal(1, attempts);
        }

        private Task<ServiceResult> RunAsync(Func<ApplicationDbContext, Task<ServiceResult>> operation) =>
            _factory.InScopeAsync(services =>
            {
                var context = services.GetRequiredService<ApplicationDbContext>();
                return services.GetRequiredService<ITransactionRunner>().RunAsync(() => operation(context));
            });

        private Task<int> CountAsync(string name) =>
            _factory.InScopeAsync(services =>
                services.GetRequiredService<ApplicationDbContext>().UserTypes.CountAsync(t => t.Name == name));
    }
}
