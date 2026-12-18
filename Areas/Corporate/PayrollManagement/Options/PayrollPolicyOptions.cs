namespace QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Options;

/// <summary>
/// Parameter kebijakan Payroll yang BELUM disahkan pemilik proses, dibaca dari konfigurasi (<c>Payroll:Policy</c>) dan memiliki
/// versi. Nilai bawaan sengaja mempertahankan perilaku yang sudah berjalan sebelum modul ini dipisah dari HRD, sehingga tidak ada
/// perubahan perilaku uang yang terjadi diam-diam. Setiap butir bertanda NEEDS CONFIRMATION menunggu keputusan pemilik kebijakan.
/// Pola registrasi sama dengan <c>FinanceReceivablePayrollSyncOptions</c>.
/// </summary>
public sealed class PayrollPolicyOptions
{
    public const string SectionName = "Payroll:Policy";

    /// <summary>Versi kebijakan; disalin ke snapshot setiap payroll run yang dihitung agar hasilnya dapat ditelusuri.</summary>
    public string PolicyVersion { get; set; } = "PAYROLL-POLICY-2026.11-DRAFT";

    /// <summary>
    /// Bila true, gaji pokok boleh memakai kolom kompatibilitas pada profil payroll (PrlPayroll.BaseSalary) saat pegawai belum
    /// memiliki penetapan gaji yang disetujui. Bawaan false: gaji hanya dari penetapan gaji yang disetujui dan efektif.
    /// </summary>
    public bool AllowProfileSalaryFallback { get; set; } = false;

    /// <summary>
    /// NEEDS CONFIRMATION (PAY-BE-FIX-008). Bila true, Payroll hanya memakai penetapan gaji yang DISETUJUI (ApprovedAt dan ApprovedByUserId
    /// terisi): penetapan aktif yang belum disetujui tidak dibayarkan, tidak dianggap siap, dan menjadi penahan. Bila false (bawaan),
    /// berlaku keputusan "peniadaan approval" 19 November 2026: penetapan aktif, utama, dan efektif dianggap sah tanpa approval. Bawaan
    /// sengaja false: belum ada layar persetujuan penetapan gaji di HRD dan data lama belum disetujui, sehingga menyalakannya sekarang
    /// akan menahan seluruh penerima. Pemilik proses menyalakannya setelah layar persetujuan dan pengisian data lama siap; kode tidak
    /// mengubah nilai ini diam-diam.
    /// </summary>
    public bool RequireApprovedSalaryAssignment { get; set; } = false;

    /// <summary>NEEDS CONFIRMATION. Bila true, tunjangan tetap ikut diprorata dengan faktor yang sama seperti gaji pokok.</summary>
    public bool ProrateFixedAllowances { get; set; } = true;

    /// <summary>
    /// NEEDS CONFIRMATION. Bila true dan HRD tidak mengirim nominal potongan kehadiran, potongan cuti tanpa gaji/mangkir dihitung
    /// dari tarif harian = gaji pokok dibayarkan / jumlah hari dibayarkan pada periode (hari kalender).
    /// </summary>
    public bool UnpaidLeaveDeductionEnabled { get; set; } = true;

    /// <summary>
    /// TIDAK BERLAKU untuk Payroll Run sejak 24 Nov 2026: pemilik proses memutuskan pengaju dan pengesah run boleh orang yang sama bila
    /// Role Management memberinya izin PayrollRun:Submit dan PayrollRun:Approve, sehingga nilai ini tidak lagi dibaca oleh PayrollRunService
    /// (nilai true tidak menghalangi pengesahan). Properti dipertahankan agar konfigurasi lama tetap valid dan karena masih dipakai
    /// persetujuan Tunjangan Pegawai (PayrollWorkforceAllowanceService) serta tercatat pada snapshot kebijakan run. Bawaan false.
    /// </summary>
    public bool RequireDifferentApprover { get; set; } = false;

    /// <summary>
    /// Saklar jalur perhitungan lama (modul "Modern": <c>PayrollRunModernController</c>). Payroll Run resmi adalah satu-satunya pemilik hasil
    /// gaji. Konsumen jalur lama di Frontend (layar HR payroll lama: siklus, wizard, persetujuan, handoff, variansi, pengaturan) tidak lagi
    /// memiliki route maupun menu yang dapat dijangkau (diperiksa statis pada kode Frontend), sehingga bawaannya false: seluruh aksi tulis
    /// jalur lama ditolak (HTTP 422), sedangkan pembacaan riwayat tetap berjalan dan tidak ada data historis yang dihapus. Setel true
    /// HANYA bila ada run lama yang masih berjalan di alur persetujuan lama dan perlu diselesaikan; riwayat database wajib diperiksa
    /// pemilik sebelum saklar dibiarkan mati. Terlepas dari saklar ini: kalkulasi PPh jalur lama SELALU ditolak (tarifnya tertanam
    /// atau berasal dari nilai bawaan yang belum diverifikasi), dan run yang sudah dihitung mesin resmi tidak pernah dapat diubah jalur
    /// lama (mencegah komponen ganda).
    /// </summary>
    public bool LegacyModernMutationsEnabled { get; set; } = false;

    /// <summary>
    /// NEEDS CONFIRMATION. Persentase maksimum potongan cicilan terhadap gaji bersih yang tersedia, dipakai HANYA bila master jenis
    /// potongan tidak menentukan persentase. Nilai bawaan 50 sama dengan perilaku sebelumnya; ubah setelah kebijakan disahkan.
    /// </summary>
    public decimal InstallmentDefaultMaxNetSalaryPercentage { get; set; } = 50m;

    /// <summary>Bila true, handoff pembayaran boleh mengirim sebagian penerima (yang rekeningnya valid) dan melewati sisanya.</summary>
    public bool AllowPartialFinanceHandoff { get; set; } = false;

    /// <summary>
    /// Jalur PAYROLL jasa tenaga medis pegawai (PRL-DEC-51, disetujui 3 Desember 2026). Bila true, perhitungan run mengambil otomatis jasa
    /// berjalur PAYROLL/HELD milik penerima run, dan klaim manual diizinkan. Bila false (pemutus darurat, PAY-DES-004), tidak ada yang
    /// diambil; jasa pegawai menunggu dan run memberi peringatan jumlahnya. Bawaan false: dinyalakan per lingkungan lewat konfigurasi
    /// Payroll:Policy:MedicalFeePayrollPathEnabled SESUDAH migration jalur Medical Fee diterapkan, Alihkan Jasa Pegawai ke Payroll dijalankan,
    /// dan komponen <see cref="MedicalFeeComponentCode"/> aktif serta kena pajak (urutan MDF-DES-026, PAY-BE-27).
    /// </summary>
    public bool MedicalFeePayrollPathEnabled { get; set; } = false;

    /// <summary>
    /// Kode komponen penggajian (Data Induk &gt; Komponen Penggajian) untuk jasa medis yang dibayar lewat slip. Wajib ada, aktif, bertipe
    /// Earning, dan kena pajak (IsTaxable) sebelum jalur PAYROLL dipakai; bila tidak, perhitungan run yang punya kandidat ditolak 422.
    /// </summary>
    public string MedicalFeeComponentCode { get; set; } = "MEDICAL_SERVICE_FEE";

    /// <summary>
    /// Kode komponen penggajian bertipe Deduction untuk koreksi PENGURANG jasa medis yang disetujui sesudah jasa diklaim Payroll (H3,
    /// keputusan K5). Wajib ada dan aktif sebelum koreksi pengurang dapat diterapkan; bila tidak, persetujuan koreksi ditolak 409. Baris
    /// bernilai positif sebagai potongan dan mengurangi bruto kena pajak (bukan potongan gaji bersih biasa).
    /// </summary>
    public string MedicalFeeCorrectionDeductionComponentCode { get; set; } = "MEDICAL_SERVICE_FEE_CORRECTION";

    /// <summary>
    /// NEEDS CONFIRMATION (aturan akses slip gaji). Kapan slip boleh diterbitkan ke penerima:
    /// <c>PaymentPaid</c> = setelah pembayaran terkonfirmasi lunas; <c>RunApproved</c> = sejak run disahkan.
    /// </summary>
    public string PayslipPublishTrigger { get; set; } = PayrollPayslipPublishTriggers.PaymentPaid;

    /// <summary>
    /// Masa peralihan tunjangan tetap (PRL-DEC-04, PGJ-C1). Bila true dan Struktur Gaji penetapan belum memuat baris tunjangan,
    /// mesin hitung memakai PrlPayroll.TotalAllowance beserta peringatan. Dimatikan setelah data struktur lengkap (DEC-PRL-015).
    /// </summary>
    public bool AllowProfileAllowanceFallback { get; set; } = true;

    /// <summary>Batas jumlah pegawai per permintaan simulasi penggajian (PRL-DEC-32, validasi SIM-02).</summary>
    public int SimulationMaxEmployees { get; set; } = 50;

    /// <summary>
    /// Tanggal mulai iuran BPJS dihitung otomatis pada Payroll Run (PAY-BE-FIX-045). Keputusan pemilik K-14: 2027-01-01, diisi di
    /// appsettings.json. Run yang akhir periodenya pada atau sesudah tanggal ini menghitung iuran dari kepesertaan (PrlBpjsMembership)
    /// dan tarif (PrlBpjsProgramRate). Null = belum aktif: kedua tabel BPJS tidak dibaca, dan run yang dihitung ditahan dari Finance
    /// Handoff (PAY-BE-FIX-047, lihat <c>PayrollFinanceHandoffGuard</c>). Kedua tabel wajib sudah dibuat selama nilai ini diisi.
    /// Sebelum run Januari 2027: isi tarif, catat kepesertaan seluruh penerima, dan periksa potongan manual bernama BPJS agar tidak
    /// terpotong dua kali.
    /// </summary>
    public DateOnly? BpjsContributionStartDate { get; set; }

    /// <summary>Iuran BPJS aktif bila tanggal mulai diisi dan akhir periode run tidak lebih awal dari tanggal itu.</summary>
    public bool IsBpjsContributionActive(DateTime periodEnd) =>
        BpjsContributionStartDate is { } start && DateOnly.FromDateTime(periodEnd) >= start;

    /// <summary>
    /// Saklar fitur BPJS di luar Payroll, dibaca lewat <c>IBpjsFeatureGate</c>: HRD Benefit (klaim COB berbasis SEP, nomor kepesertaan
    /// BPJS pada benefit) dan K3 (formulir klaim dan worker JKK), serta Frontend lewat <c>GET api/v1/system/features</c>.
    ///
    /// Sejak PAY-BE-FIX-007 saklar ini TIDAK memengaruhi Payroll; iuran BPJS pada Payroll Run diatur terpisah oleh
    /// <see cref="BpjsContributionStartDate"/> (PAY-BE-FIX-045). Nama properti dipertahankan hanya agar konfigurasi lingkungan yang ada
    /// tetap terbaca; nilai bawaan <c>false</c>. Keputusan lanjutan untuk alur BPJS di HRD Benefit dan K3 (hapus atau pertahankan)
    /// menunggu pemilik proses (NEEDS BUSINESS DECISION).
    /// Penahan Finance Handoff produksi TIDAK bergantung pada saklar ini lagi (lihat <c>PayrollFinanceHandoffGuard</c>).
    /// </summary>
    public bool EnableBpjsInPayroll { get; set; } = false;

    /// <summary>
    /// Saklar Tunjangan Shift otomatis dari kehadiran (Payroll:Policy:EnableShiftAllowanceInPayroll). Bawaan mati: Payroll Run tidak
    /// berubah sampai dinyalakan. Menyala: Payroll Run menghitung tunjangan dari kebijakan Tunjangan Shift (MstShiftAllowancePolicy)
    /// dan kehadiran harian yang sudah diserahkan HRD ke run (PrlPayrollAttendanceInput), lihat <c>PayrollShiftAllowanceProjector</c>.
    /// Hanya metode FixedPerShift dan PerHour yang dihitung; PercentageOfBaseSalary belum (NEEDS BUSINESS DECISION).
    /// </summary>
    public bool EnableShiftAllowanceInPayroll { get; set; } = false;
}

public static class PayrollPayslipPublishTriggers
{
    public const string PaymentPaid = "PaymentPaid";
    public const string RunApproved = "RunApproved";
}
