using System.ComponentModel.DataAnnotations;

namespace QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.DTOs
{
    /// <summary>
    /// Parameter filter dan penomoran halaman untuk daftar penyerahan jasa ke Finance (MDF-API-1.0 §7).
    /// </summary>
    public class MedicalFeeHandoffListQuery
    {
        /// <summary>Filter berdasarkan kode periode (contoh: '2026-10').</summary>
        public string? PeriodCode { get; set; }

        /// <summary>Filter berdasarkan status: Created, Acknowledged, Failed, Withdrawn.</summary>
        public string? Status { get; set; }

        /// <summary>Filter jenis penerima: Doctor atau Workforce.</summary>
        public string? PayeeType { get; set; }

        /// <summary>Kata kunci pencarian (PayeeReferenceId, PeriodCode, atau HandoffKey).</summary>
        public string? Search { get; set; }

        /// <summary>Batas awal tanggal penyerahan dibuat.</summary>
        public DateTime? DateFrom { get; set; }

        /// <summary>Batas akhir tanggal penyerahan dibuat.</summary>
        public DateTime? DateTo { get; set; }

        /// <summary>Nomor halaman (1-based, default: 1).</summary>
        public int PageNumber { get; set; } = 1;

        /// <summary>Ukuran per halaman (default: 20, max: 100).</summary>
        public int PageSize { get; set; } = 20;

        /// <summary>Kolom pengurutan (default: CreateDateTime).</summary>
        public string? SortBy { get; set; } = "CreateDateTime";

        /// <summary>Arah pengurutan: 'asc' atau 'desc' (default: desc).</summary>
        public string? SortDirection { get; set; } = "desc";
    }

    /// <summary>
    /// Ringkasan baris penyerahan hasil jasa medis untuk tampilan tabel (MDF-INTEGRATION-1.0 §7.1).
    /// </summary>
    public class MedicalFeeHandoffItemDto
    {
        public Guid Id { get; set; }
        public Guid ServiceFeeId { get; set; }
        public string FeeNumber { get; set; } = string.Empty;
        public Guid HandoffKey { get; set; }
        public string PayeeType { get; set; } = string.Empty;
        public Guid PayeeReferenceId { get; set; }
        public string PayeeName { get; set; } = string.Empty;
        public string PeriodCode { get; set; } = string.Empty;
        public decimal GrossAmount { get; set; }
        public string Status { get; set; } = string.Empty;
        public Guid CorrelationId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? AcknowledgedAt { get; set; }
        public string? FailureReason { get; set; }

        /// <summary>Waktu penarikan; terisi hanya bila Status = Withdrawn (MDF-API-1.2, MDF-DES-025).</summary>
        public DateTime? WithdrawnAt { get; set; }

        /// <summary>Alasan penarikan yang ditulis petugas saat "Alihkan Jasa Pegawai ke Payroll".</summary>
        public string? WithdrawReason { get; set; }

        public Guid RowVersion { get; set; }
    }

    /// <summary>
    /// Detail lengkap satu baris penyerahan ke Finance beserta jejak audit dan rujukan periode.
    /// </summary>
    public class MedicalFeeHandoffDetailDto
    {
        public Guid Id { get; set; }
        public Guid ServiceFeeId { get; set; }
        public string FeeNumber { get; set; } = string.Empty;
        public Guid HandoffKey { get; set; }
        public string PayeeType { get; set; } = string.Empty;
        public Guid PayeeReferenceId { get; set; }
        public string PayeeName { get; set; } = string.Empty;
        public Guid PeriodId { get; set; }
        public string PeriodCode { get; set; } = string.Empty;
        public decimal GrossAmount { get; set; }
        public string Status { get; set; } = string.Empty;
        public Guid CorrelationId { get; set; }
        public Guid? CausationId { get; set; }
        public DateTime? AcknowledgedAt { get; set; }
        public string? FailureReason { get; set; }

        /// <summary>Waktu penarikan; terisi hanya bila Status = Withdrawn (MDF-API-1.2, MDF-DES-025).</summary>
        public DateTime? WithdrawnAt { get; set; }

        /// <summary>Alasan penarikan yang ditulis petugas saat "Alihkan Jasa Pegawai ke Payroll".</summary>
        public string? WithdrawReason { get; set; }

        public Guid RowVersion { get; set; }
        public DateTime CreateDateTime { get; set; }
        public Guid CreateBy { get; set; }
        public DateTime? LastUpdateDateTime { get; set; }
        public Guid? LastUpdateBy { get; set; }

        // Ringkasan hasil jasa terkait
        public decimal ServiceFeeFinalAmount { get; set; }
        public string ServiceFeeStatus { get; set; } = string.Empty;
        public int DetailCount { get; set; }
    }

    /// <summary>
    /// Permintaan konfirmasi penerimaan dari Finance AP (MDF-VAL-1.0 §7.8, T-75).
    /// HandoffKey wajib disertakan dan cocok dengan data tersimpan.
    /// </summary>
    public class AcknowledgeHandoffRequest
    {
        [Required(ErrorMessage = "Kunci penyerahan (HandoffKey) wajib diisi.")]
        public Guid HandoffKey { get; set; }

        /// <summary>Token kontrol konkurensi optimistik.</summary>
        public Guid? ExpectedRowVersion { get; set; }
    }

    /// <summary>
    /// Permintaan penolakan dari Finance AP (MDF-VAL-1.0 §7.9, T-77).
    /// Wajib menyertakan alasan penolakan minimal 10 karakter.
    /// </summary>
    public class FailHandoffRequest
    {
        [Required(ErrorMessage = "Alasan penolakan (FailureReason) wajib diisi.")]
        [MinLength(10, ErrorMessage = "Alasan penolakan (FailureReason) wajib diisi minimal 10 karakter (MDF-VAL-1.0 §7.9, T-77).")]
        [MaxLength(500, ErrorMessage = "Alasan penolakan tidak boleh melebihi 500 karakter.")]
        public string FailureReason { get; set; } = string.Empty;

        /// <summary>Token kontrol konkurensi optimistik.</summary>
        public Guid? ExpectedRowVersion { get; set; }
    }

    /// <summary>
    /// Permintaan pengiriman ulang penyerahan yang berstatus Failed (MDF-STATE-1.0 §5, T-76).
    /// </summary>
    public class ResendHandoffRequest
    {
        /// <summary>Token kontrol konkurensi optimistik.</summary>
        public Guid? ExpectedRowVersion { get; set; }
    }

    /// <summary>
    /// Permintaan "Alihkan Jasa Pegawai ke Payroll" (MDF-API-1.2 employee-reroute, MDF-DES-025).
    /// Jalankan dulu dengan DryRun = true untuk melihat hasilnya, lalu ulangi dengan DryRun = false.
    /// </summary>
    public class EmployeeRerouteRequest
    {
        /// <summary>true = hanya menilai dan menampilkan hasil, tidak menyimpan apa pun dan tidak menulis audit.</summary>
        [Required]
        public bool? DryRun { get; set; }

        /// <summary>Alasan penarikan, 10–500 karakter; disimpan sebagai WithdrawReason setiap penyerahan yang ditarik (MDF-VAL-1.2 9.5).</summary>
        public string? Reason { get; set; }
    }

    /// <summary>Hasil "Alihkan Jasa Pegawai ke Payroll". Pada mode uji, angka dan baris menunjukkan apa yang AKAN terjadi.</summary>
    public class EmployeeRerouteResponse
    {
        public bool DryRun { get; set; }

        /// <summary>
        /// Jumlah baris yang dinilai dan dilaporkan: penyerahan Created/Failed, ditambah penyerahan lama yang sudah
        /// diterima Finance (Acknowledged) milik pegawai, yang selalu "Dilewati".
        /// </summary>
        public int EvaluatedCount { get; set; }

        /// <summary>Jumlah yang ditarik (atau akan ditarik pada mode uji) = ToPayrollCount + HeldCount.</summary>
        public int WithdrawnCount { get; set; }
        public int ToPayrollCount { get; set; }
        public int HeldCount { get; set; }

        /// <summary>Milik bukan pegawai; tetap diserahkan ke Finance.</summary>
        public int NonEmployeeCount { get; set; }

        /// <summary>Dilewati karena sudah menjadi utang Finance atau berubah di tengah proses.</summary>
        public int SkippedCount { get; set; }

        public List<EmployeeRerouteItemResponse> Items { get; set; } = new();
    }

    /// <summary>Satu baris hasil pengalihan. Nama penerima hanya ditampilkan sebagai inisial.</summary>
    public class EmployeeRerouteItemResponse
    {
        public Guid HandoffId { get; set; }
        public string FeeNumber { get; set; } = string.Empty;
        public string PeriodCode { get; set; } = string.Empty;

        /// <summary>Jenis penerima beserta inisial, misalnya "Dokter S.W.".</summary>
        public string PayeeLabel { get; set; } = string.Empty;

        /// <summary>Jalur hasil penilaian: FINANCE_AP, PAYROLL, atau HELD.</summary>
        public string Route { get; set; } = string.Empty;

        /// <summary>Alasan jalur, atau alasan baris dilewati.</summary>
        public string Reason { get; set; } = string.Empty;

        /// <summary>Ditarik, Tetap ke Finance, atau Dilewati (EmployeeRerouteOutcomes).</summary>
        public string Outcome { get; set; } = string.Empty;
    }

    /// <summary>Nilai Outcome pada hasil pengalihan (MDF-API-1.2).</summary>
    public static class EmployeeRerouteOutcomes
    {
        public const string Withdrawn = "Ditarik";
        public const string StaysWithFinance = "Tetap ke Finance";
        public const string Skipped = "Dilewati";
    }

    /// <summary>
    /// Opsi metadata filter untuk tampilan frontend penyerahan ke Finance.
    /// </summary>
    public class HandoffFilterOptionItem
    {
        public string Key { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
    }

    public class MedicalFeeHandoffMetadataResponse
    {
        public List<HandoffFilterOptionItem> Statuses { get; set; } = new();
        public List<HandoffFilterOptionItem> PayeeTypes { get; set; } = new();
        public List<string> PeriodCodes { get; set; } = new();
    }
}
