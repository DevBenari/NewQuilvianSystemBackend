using System.ComponentModel.DataAnnotations;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.LeaveManagement.DTOs
{
    /// <summary>
    /// Permintaan membuka periode hak cuti tahunan: membuat periode (bila belum ada), hak cuti, saldo, dan
    /// transaksi buku besar pembuka untuk setiap pegawai aktif yang memenuhi kebijakan hak cuti
    /// (<c>EntitlementMethod = AnnualGrant</c>, <c>PeriodBasis = CalendarYear</c>). Aman dijalankan ulang:
    /// pegawai yang sudah punya saldo pada periode itu dilewati.
    /// </summary>
    public class OpenLeaveEntitlementPeriodRequest
    {
        [Range(2000, 2100)]
        public int PeriodYear { get; set; }

        /// <summary>Batasi ke satu jenis cuti; kosong = semua jenis cuti yang punya kebijakan hak tahunan.</summary>
        public Guid? LeaveTypeId { get; set; }

        /// <summary>
        /// Tanggal penilaian masa kerja dan kebijakan. Kosong = hari ini bila berada di dalam tahun periode,
        /// selain itu 1 Januari tahun periode.
        /// </summary>
        public DateOnly? AsOfDate { get; set; }

        /// <summary>True = hanya menghitung (pratinjau), tidak menulis data.</summary>
        public bool IsDryRun { get; set; }

        [MaxLength(1000)]
        public string? Notes { get; set; }
    }

    public class OpenLeaveEntitlementPeriodResponse
    {
        public int PeriodYear { get; set; }
        public DateOnly AsOfDate { get; set; }
        public bool IsDryRun { get; set; }
        public int TotalGranted { get; set; }
        public decimal TotalGrantedDays { get; set; }
        public int TotalAlreadyGranted { get; set; }
        public int TotalSkipped { get; set; }
        public List<OpenLeaveEntitlementPeriodTypeResult> LeaveTypes { get; set; } = new();
    }

    public class OpenLeaveEntitlementPeriodTypeResult
    {
        public Guid LeaveTypeId { get; set; }
        public string LeaveTypeCode { get; set; } = string.Empty;
        public string LeaveTypeName { get; set; } = string.Empty;
        public Guid? LeaveEntitlementPeriodId { get; set; }
        public string? PeriodCode { get; set; }
        public bool IsPeriodCreated { get; set; }
        public int GrantedCount { get; set; }
        public decimal GrantedDays { get; set; }
        public int AlreadyGrantedCount { get; set; }
        public int SkippedCount { get; set; }
        public string? Message { get; set; }

        /// <summary>Paling banyak 100 baris pertama; jumlah lengkap ada di <see cref="SkippedCount"/>.</summary>
        public List<OpenLeaveEntitlementSkippedItem> SkippedItems { get; set; } = new();
    }

    public class OpenLeaveEntitlementSkippedItem
    {
        public Guid WorkforceProfileId { get; set; }
        public string? WorkforceDisplayName { get; set; }
        public string ReasonCode { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
    }
}
