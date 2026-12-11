namespace QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Services;

/// <summary>
/// Konfigurasi intake otomatis penyerahan jasa tenaga medis (BE-FIN-150, FIN-DES-144), bagian
/// <c>Finance:MedicalServicePayableIntake</c>. DIBANGUN MATI: saklar hanya boleh dinyalakan di sebuah lingkungan
/// SESUDAH Medical Fee menjalankan pengalihan penyerahan lama (MDF-DES-026, BE-MDF-024) di lingkungan itu.
/// Tombol Ambil Penyerahan (POST /intake) tetap berjalan walau saklar mati.
/// </summary>
public sealed class FinanceMedicalServicePayableIntakeOptions
{
    public const string SectionName = "Finance:MedicalServicePayableIntake";

    /// <summary>Bila false, worker berhenti setelah satu baris log. Nilai bawaan: <c>false</c>.</summary>
    public bool Enabled { get; set; } = false;

    /// <summary>Jeda antar siklus dalam menit. Minimum 1. Nilai bawaan: 15 (02-backend-architecture.md X.6).</summary>
    public int IntervalMinutes { get; set; } = 15;

    /// <summary>Batas penyerahan per siklus (1..500). Nilai bawaan: 200, sama dengan bawaan tombol.</summary>
    public int MaxPerCycle { get; set; } = 200;

    /// <summary>
    /// Aktor yang dicatat pada utang, mutasi, kejadian, dan konfirmasi hasil worker. Kosong berarti
    /// <see cref="Guid.Empty"/> — pola penjadwal Finance lain. Disarankan diisi akun layanan khusus.
    /// </summary>
    public Guid? SystemActorUserId { get; set; }
}
