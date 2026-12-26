namespace CompeTournament.Backend.Data.Configurations
{
    using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
    using System;

    public class UtcDateTimeConverter : ValueConverter<DateTime, DateTime>
    {
        public UtcDateTimeConverter()
            : base(value => ToUtc(value), value => DateTime.SpecifyKind(value, DateTimeKind.Utc))
        {
        }

        private static DateTime ToUtc(DateTime value) =>
            value.Kind == DateTimeKind.Local ? value.ToUniversalTime() : DateTime.SpecifyKind(value, DateTimeKind.Utc);
    }
}
