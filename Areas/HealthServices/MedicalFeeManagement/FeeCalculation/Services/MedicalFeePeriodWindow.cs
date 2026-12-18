namespace QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Services
{
    /// <summary>
    /// Batas waktu satu periode jasa medis sebagai rentang instan UTC, dihitung dari hari kalender WIB (Asia/Jakarta) — DEC-10.
    /// Periode "2027-01" berarti 1 Jan 2027 00:00 WIB s.d. sebelum 1 Feb 2027 00:00 WIB (= 31 Jan 17:00 UTC), bukan tengah malam UTC.
    /// Rentang berujung eksklusif supaya tidak ada instan yang jatuh di dua periode atau di antara dua periode.
    /// </summary>
    public static class MedicalFeePeriodWindow
    {
        private static readonly TimeZoneInfo AsiaJakarta = ResolveZone();

        private static TimeZoneInfo ResolveZone()
        {
            try
            {
                return TimeZoneInfo.FindSystemTimeZoneById("Asia/Jakarta");
            }
            catch (TimeZoneNotFoundException)
            {
                return TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time");
            }
        }

        /// <summary>Tengah malam WIB tanggal <paramref name="localDate"/> sebagai instan UTC (offset 0, syarat Npgsql timestamptz).</summary>
        public static DateTimeOffset StartOfDayUtc(DateOnly localDate)
        {
            var local = localDate.ToDateTime(TimeOnly.MinValue, DateTimeKind.Unspecified);
            return new DateTimeOffset(TimeZoneInfo.ConvertTimeToUtc(local, AsiaJakarta), TimeSpan.Zero);
        }

        /// <summary>Rentang [awal, akhir) instan UTC untuk hari WIB <paramref name="periodStart"/> s.d. <paramref name="periodEnd"/> inklusif.</summary>
        public static (DateTimeOffset StartInclusive, DateTimeOffset EndExclusive) ToUtcRange(DateOnly periodStart, DateOnly periodEnd)
            => (StartOfDayUtc(periodStart), StartOfDayUtc(periodEnd.AddDays(1)));
    }
}
