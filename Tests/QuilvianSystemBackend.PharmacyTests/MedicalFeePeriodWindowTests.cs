using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Services;
using Xunit;

namespace QuilvianSystemBackend.Tests.Pharmacy
{
    /// <summary>
    /// DEC-10 / INT-SAFE-002: periode jasa medis = hari kalender WIB, berujung eksklusif (UAT-010).
    /// </summary>
    public class MedicalFeePeriodWindowTests
    {
        [Fact]
        public void January_StartsAt1700UtcPreviousDay_AndEndsExclusiveAtFebruaryFirstWib()
        {
            var (start, endExclusive) = MedicalFeePeriodWindow.ToUtcRange(new DateOnly(2027, 1, 1), new DateOnly(2027, 1, 31));

            Assert.Equal(new DateTimeOffset(2026, 12, 31, 17, 0, 0, TimeSpan.Zero), start);
            Assert.Equal(new DateTimeOffset(2027, 1, 31, 17, 0, 0, TimeSpan.Zero), endExclusive);
            Assert.Equal(TimeSpan.Zero, start.Offset);
            Assert.Equal(TimeSpan.Zero, endExclusive.Offset);
        }

        [Theory]
        [InlineData(2027, 1, 31, 16, 59, 59, true)]   // 31 Jan 23:59:59 WIB -> masih Januari
        [InlineData(2027, 1, 31, 17, 0, 0, false)]    // 1 Feb 00:00:00 WIB -> sudah Februari
        [InlineData(2027, 1, 31, 20, 0, 0, false)]    // 1 Feb 03:00 WIB -> Februari (dulu salah masuk Januari)
        [InlineData(2026, 12, 31, 17, 0, 0, true)]    // 1 Jan 00:00:00 WIB -> awal Januari (inklusif)
        [InlineData(2026, 12, 31, 16, 59, 59, false)] // 31 Des 23:59:59 WIB -> Desember
        public void InvoiceFinalizedAround31JanToFeb1_FallsInTheCorrectWibMonth(int y, int mo, int d, int h, int mi, int s, bool inJanuary)
        {
            var (start, endExclusive) = MedicalFeePeriodWindow.ToUtcRange(new DateOnly(2027, 1, 1), new DateOnly(2027, 1, 31));
            var invoiceDate = new DateTimeOffset(y, mo, d, h, mi, s, TimeSpan.Zero);

            Assert.Equal(inJanuary, invoiceDate >= start && invoiceDate < endExclusive);
        }

        [Fact]
        public void AdjacentPeriods_ShareTheBoundary_WithoutGapOrOverlap()
        {
            var jan = MedicalFeePeriodWindow.ToUtcRange(new DateOnly(2027, 1, 1), new DateOnly(2027, 1, 31));
            var feb = MedicalFeePeriodWindow.ToUtcRange(new DateOnly(2027, 2, 1), new DateOnly(2027, 2, 28));

            Assert.Equal(jan.EndExclusive, feb.StartInclusive);
        }
    }
}
