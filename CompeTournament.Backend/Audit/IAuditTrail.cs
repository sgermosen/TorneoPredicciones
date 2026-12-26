namespace CompeTournament.Backend.Audit
{
    using System.Threading.Tasks;

    public interface IAuditTrail
    {
        Task RecordAsync(string action, string entity, object entityId, object detail = null);

        Task<long?> FindBrokenAsync();
    }
}
