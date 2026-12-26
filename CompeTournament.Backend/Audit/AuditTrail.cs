namespace CompeTournament.Backend.Audit
{
    using CompeTournament.Backend.Data;
    using CompeTournament.Backend.Data.Entities;
    using CompeTournament.Backend.Extensions;
    using CompeTournament.Backend.Helpers;
    using Microsoft.AspNetCore.Http;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Globalization;
    using System.Linq;
    using System.Security.Cryptography;
    using System.Text;
    using System.Text.Encodings.Web;
    using System.Text.Json;
    using System.Threading.Tasks;

    public class AuditTrail : IAuditTrail
    {
        private const int MaxDetail = 2000;

        private static readonly string Start = new string('0', 64);

        private static readonly JsonSerializerOptions Json = new JsonSerializerOptions
        {
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        private readonly ApplicationDbContext _context;
        private readonly ITransactionRunner _transactions;
        private readonly ICurrentUserFactory _currentUser;
        private readonly IHttpContextAccessor _http;
        private readonly TimeProvider _clock;

        public AuditTrail(
            ApplicationDbContext context,
            ITransactionRunner transactions,
            ICurrentUserFactory currentUser,
            IHttpContextAccessor http,
            TimeProvider clock)
        {
            _context = context;
            _transactions = transactions;
            _currentUser = currentUser;
            _http = http;
            _clock = clock;
        }

        public Task RecordAsync(string action, string entity, object entityId, object detail = null)
        {
            var text = detail == null ? null : JsonSerializer.Serialize(detail, Json);
            return _transactions.RunAsync(async () =>
            {
                var previous = await _context.AuditEvents.OrderByDescending(a => a.Id).Select(a => a.Hash).FirstOrDefaultAsync();
                var now = _clock.GetUtcNow().UtcDateTime;
                var record = new AuditEvent
                {
                    OccurredAt = new DateTime(now.Ticks - now.Ticks % TimeSpan.TicksPerMillisecond, DateTimeKind.Utc),
                    ApplicationUserId = _currentUser.Get.UserId,
                    Action = action,
                    Entity = entity,
                    EntityId = Convert.ToString(entityId, CultureInfo.InvariantCulture),
                    Detail = text != null && text.Length > MaxDetail ? text[..MaxDetail] : text,
                    IpAddress = _http.HttpContext?.Connection.RemoteIpAddress?.ToString(),
                    PreviousHash = previous ?? Start
                };
                record.Hash = HashOf(record);
                _context.AuditEvents.Add(record);
                await _context.SaveChangesAsync();
                return ServiceResult.Ok();
            });
        }

        public async Task<long?> FindBrokenAsync()
        {
            var previous = Start;
            await foreach (var record in _context.AuditEvents.AsNoTracking().OrderBy(a => a.Id).AsAsyncEnumerable())
            {
                if (record.PreviousHash != previous || record.Hash != HashOf(record))
                {
                    return record.Id;
                }

                previous = record.Hash;
            }

            return null;
        }

        private static string HashOf(AuditEvent record)
        {
            var content = string.Join(
                "\n",
                record.PreviousHash,
                record.OccurredAt.ToString("O", CultureInfo.InvariantCulture),
                record.ApplicationUserId,
                record.Action,
                record.Entity,
                record.EntityId,
                record.Detail,
                record.IpAddress);
            return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(content)));
        }
    }
}
