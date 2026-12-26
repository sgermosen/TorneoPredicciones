using System.Linq;
using System.Threading.Tasks;
using CompeTournament.Backend.Audit;
using CompeTournament.Backend.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace CompeTournament.Tests
{
    public class AuditTests : IClassFixture<ApiFactory>
    {
        private readonly ApiFactory _factory;

        public AuditTests(ApiFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Chain_detects_an_edited_record()
        {
            await Task.WhenAll(Enumerable.Range(1, 8).Select(i => Task.Run(() => RecordAsync(i))));
            Assert.Null(await FindBrokenAsync());

            var edited = await _factory.InScopeAsync(async services =>
            {
                var context = services.GetRequiredService<ApplicationDbContext>();
                var record = await context.AuditEvents.OrderBy(a => a.Id).Skip(3).FirstAsync();
                Assert.Contains("motivo", record.Detail);
                await context.AuditEvents.Where(a => a.Id == record.Id)
                    .ExecuteUpdateAsync(a => a.SetProperty(x => x.Detail, "{\"motivo\":\"otro\"}"));
                return record.Id;
            });
            Assert.Equal(edited, await FindBrokenAsync());
        }

        private Task<bool> RecordAsync(int selectionId) => _factory.InScopeAsync(async services =>
        {
            await services.GetRequiredService<IAuditTrail>().RecordAsync(
                AuditActions.OddsChanged, "Selection", selectionId, new { antes = 1.8m, despues = 1.9m, motivo = "Ajuste de línea" });
            return true;
        });

        private Task<long?> FindBrokenAsync() =>
            _factory.InScopeAsync(services => services.GetRequiredService<IAuditTrail>().FindBrokenAsync());
    }
}
