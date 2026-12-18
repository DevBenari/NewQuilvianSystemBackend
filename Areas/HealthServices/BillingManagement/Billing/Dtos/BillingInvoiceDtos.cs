using System.ComponentModel.DataAnnotations;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.DTOs;

namespace QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Dtos;

public sealed class BillingInvoiceQuery
{
    public Guid? EncounterId { get; set; }
    public string? Status { get; set; }
    public string? ServiceType { get; set; }
    public string? Search { get; set; }
    public string? Period { get; set; }
    public string? PeriodPreset { get; set; }
    public DateTime? VisitDateFrom { get; set; }
    public DateTime? VisitDateTo { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    [Range(1, int.MaxValue)] public int PageNumber { get; set; } = 1;
    [Range(1, 100)] public int PageSize { get; set; } = 25;
}

// Biaya lain-lain yang diinput kasir dari Menu Pembayaran.
//
// Kategori billing-nya TIDAK dikirim client: backend yang memilih kategori "Biaya Lain-Lain"
// supaya semua entri manual kasir mendarat di kategori yang sama, apa pun jenisnya. Yang dipilih
// kasir hanyalah jenisnya (barang habis pakai, pemeriksaan rujukan, dan seterusnya), dan jenis itu
// ikut ditulis ke deskripsi item supaya terbaca di tagihan maupun audit.
public static class BillingOtherChargeTypes
{
    public const string ConsumableGoods = "BARANG_HABIS_PAKAI";
    public const string ReferralExamination = "PEMERIKSAAN_RUJUKAN";
    public const string CompanionMeal = "MAKANAN_PENDAMPING";
    public const string ExtraBed = "EKSTRA_BED";

    // Kategori tarif tujuan seluruh entri biaya lain-lain kasir. Dicari berdasarkan kode lebih
    // dulu, lalu namanya, pada MstTariffCategory.
    public const string CategoryCode = "OTHER";
    public const string CategoryName = "Other";

    public static readonly IReadOnlyDictionary<string, string> Labels =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            [ConsumableGoods] = "Barang Habis Pakai",
            [ReferralExamination] = "Pemeriksaan Rujukan",
            [CompanionMeal] = "Makanan Pendamping",
            [ExtraBed] = "Ekstra Bed"
        };
}

public sealed class OtherChargeTypeOptionResponse
{
    public string Value { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
}

public sealed class AddOtherChargeRequest
{
    public Guid EncounterId { get; set; }
    [Required, MaxLength(30)] public string ChargeType { get; set; } = string.Empty;
    [Required, MaxLength(200)] public string Description { get; set; } = string.Empty;
    [Range(
        typeof(decimal),
        "0.0001",
        "99999999999999.9999",
        ParseLimitsInInvariantCulture = true,
        ConvertValueInInvariantCulture = true)]
    public decimal Quantity { get; set; }
    [Range(
        typeof(decimal),
        "0",
        "9999999999999999.99",
        ParseLimitsInInvariantCulture = true,
        ConvertValueInInvariantCulture = true)]
    public decimal UnitPrice { get; set; }
    // BE-BKC-091 / BIL-API-2.1: penanda layanan berjasa beserta pelaksananya. Seluruhnya opsional dengan bawaan
    // "tidak berjasa", sehingga pemanggil lama tidak berubah. Sengaja tanpa atribut MaxLength: isian yang salah
    // ditolak service dengan 422 sesuai BIL-VAL-161..166, bukan 400 dari model binding.
    public bool IsFeeBearing { get; set; }
    public string? PerformerType { get; set; }
    public Guid? PerformerReferenceId { get; set; }
    public string? PerformerRoleCode { get; set; }
    public Guid CorrelationId { get; set; }
    public Guid CausationId { get; set; }
}

// BKC-DEC-059: berbeda dari AddOtherChargeRequest - harga dan nama TIDAK dikirim client, keduanya
// diambil server dari MstTariff (NormalPrice, TariffName) supaya tidak bisa dimanipulasi. Client
// hanya memilih TariffId (sudah difilter FE lewat konteks unit layanan/klinik/kelas pasien pada
// ActiveEncounterOptionResponse) dan kuantitasnya.
public sealed class AddCatalogChargeRequest
{
    public Guid EncounterId { get; set; }
    public Guid TariffId { get; set; }
    [Range(
        typeof(decimal),
        "0.0001",
        "99999999999999.9999",
        ParseLimitsInInvariantCulture = true,
        ConvertValueInInvariantCulture = true)]
    public decimal Quantity { get; set; }
    // BE-BKC-091 / BIL-API-2.1: penanda layanan berjasa beserta pelaksananya. Seluruhnya opsional dengan bawaan
    // "tidak berjasa", sehingga pemanggil lama tidak berubah. Sengaja tanpa atribut MaxLength: isian yang salah
    // ditolak service dengan 422 sesuai BIL-VAL-161..166, bukan 400 dari model binding.
    public bool IsFeeBearing { get; set; }
    public string? PerformerType { get; set; }
    public Guid? PerformerReferenceId { get; set; }
    public string? PerformerRoleCode { get; set; }
    public Guid CorrelationId { get; set; }
    public Guid CausationId { get; set; }
}

// BKC-DEC-060: hasil advisory dari InsuranceCoverageService.ResolveTariffAsync (Clinical
// Management) - dipetakan secara sengaja SEBAGIAN, bukan seluruh InsuranceCoverageResult. Field
// internal seperti ApprovalInstruction/InsuranceCoverageRuleId/BillingInstruction TIDAK
// diteruskan ke sini karena bersifat operasional untuk approver, bukan konsumsi kasir pada layar
// entri. IsAdvisory selalu true - angka final tetap dari RegistrationBillingCoverageAdapter saat
// kalkulasi invoice sungguhan (BE-BKC-021), preview ini bisa berbeda (§ 16.2.A).
public sealed class CatalogChargeCoveragePreviewResponse
{
    public string CoverageStatus { get; set; } = string.Empty;
    public decimal CoveragePercent { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }
    public decimal CoveredAmount { get; set; }
    public decimal PatientPayAmount { get; set; }
    public bool IsNeedApproval { get; set; }
    public string? CoverageNote { get; set; }
    public bool IsAdvisory { get; set; } = true;
}

public sealed class UpsertChargeRequest
{
    public Guid EncounterId { get; set; }
    [Required, MaxLength(50)] public string SourceDomain { get; set; } = string.Empty;
    [Required, MaxLength(100)] public string SourceDetailId { get; set; } = string.Empty;
    [Range(1, long.MaxValue)] public long SourceVersion { get; set; }
    [Required, MaxLength(30)] public string SourceStatus { get; set; } = string.Empty;
    public DateTimeOffset OccurredAt { get; set; }
    public Guid CategoryId { get; set; }

    // BIL-AT-025: nullable karena hanya diisi saat SourceDomain="ADHOC_CATALOG" (lihat
    // BillingInvoiceService.AddCatalogChargeAsync). Domain producer lain (PROCEDURE, LABORATORY,
    // ADHOC, dst) tidak punya tarif induk sehingga tetap null - pemanggil lama tidak berubah.
    public Guid? TariffId { get; set; }

    [Required, MaxLength(250)] public string DescriptionSnapshot { get; set; } = string.Empty;
    [Range(
        typeof(decimal),
        "0.0001",
        "99999999999999.9999",
        ParseLimitsInInvariantCulture = true,
        ConvertValueInInvariantCulture = true)]
    public decimal Quantity { get; set; }
    [Range(
        typeof(decimal),
        "0",
        "9999999999999999.99",
        ParseLimitsInInvariantCulture = true,
        ConvertValueInInvariantCulture = true)]
    public decimal UnitPrice { get; set; }
    [Range(
        typeof(decimal),
        "0",
        "9999999999999999.99",
        ParseLimitsInInvariantCulture = true,
        ConvertValueInInvariantCulture = true)]
    public decimal DoctorShare { get; set; }
    // BE-BKC-091 / BIL-API-2.1: penanda layanan berjasa beserta pelaksananya. Seluruhnya opsional dengan bawaan
    // "tidak berjasa", sehingga pemanggil lama tidak berubah. Pada from-source hanya
    // diterima untuk SourceDomain ADHOC/ADHOC_CATALOG (BIL-VAL-166). Sengaja tanpa atribut MaxLength: isian yang salah
    // ditolak service dengan 422 sesuai BIL-VAL-161..166, bukan 400 dari model binding.
    public bool IsFeeBearing { get; set; }
    public string? PerformerType { get; set; }
    public Guid? PerformerReferenceId { get; set; }
    public string? PerformerRoleCode { get; set; }
    [Required, MaxLength(30)] public string ContractVersion { get; set; } = string.Empty;
    public Guid CorrelationId { get; set; }
    public Guid CausationId { get; set; }
}

public class InvoiceSummaryResponse
{
    public Guid Id { get; set; }
    public Guid EncounterId { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;

    // Identitas pasien ikut dibawa daftar invoice. Nomor rekam medis disertakan bersama namanya
    // karena nama pasien tidak unik - di daftar tagihan, salah orang berarti salah tagih.
    public string PatientName { get; set; } = string.Empty;
    public string MedicalRecordNumber { get; set; } = string.Empty;
    public string ServiceType { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public int CurrentCalculationVersion { get; set; }
    public decimal RunningGrossAmount { get; set; }
    public int ActiveItemCount { get; set; }
    public DateTime CreateDateTime { get; set; }
    public Guid RowVersion { get; set; }

    // Kolom daftar Running Invoice, ditambahkan additive - authoritative dari
    // RegPatientEncounter/RegPatientEncounterGuarantor/MstInsuranceProvider, bukan dihitung ulang
    // di frontend. Tanggal Kunjungan dari encounter, bukan CreateDateTime invoice - keduanya bisa
    // berbeda hari (invoice dibuat belakangan dari layanan yang sudah berjalan).
    public DateTime? VisitDate { get; set; }

    // Hanya diisi untuk kunjungan RAJAL (invoice.ServiceType == "RAJAL"); RANAP/IGD/OTC null.
    public string? PolyclinicName { get; set; }

    // "Umum" (Cash) / "Asuransi" (Insurance) / "Penjamin" (CompanyGuarantor) - dari PaymentType
    // penjamin PRIMARY encounter, bukan dari GuarantorName/InsuranceProviderId != null.
    public string PatientType { get; set; } = string.Empty;

    // Nama penanggung primary pada SAAT kunjungan (snapshot registrasi), null untuk Cash. Tidak
    // dibaca ulang dari profil pasien saat ini - invoice lama harus tetap menunjukkan penanggung
    // yang dipakai pada encounter itu, bukan profil pasien yang mungkin sudah berubah.
    public string? GuarantorName { get; set; }

    // Dari MstInsuranceProvider.ClaimMethod (Cashless/Reimbursement/GuaranteeLetter/Mixed) - null
    // untuk Cash dan CompanyGuarantor. Tidak pernah di-hardcode "Reimbursement".
    public string? ClaimMethod { get; set; }

    // CASH / INSURANCE / COMPANY_GUARANTOR - bentuk mesin dari PatientType, supaya frontend tidak
    // perlu parse label tampilan untuk logika kondisional.
    public string PrimaryPayerType { get; set; } = string.Empty;

    // Status pembayaran invoice: "BELUM_LUNAS", "SEBAGIAN", "LUNAS"
    public string PaymentStatus { get; set; } = "BELUM_LUNAS";
    public bool IsFullyPaid { get; set; }
    public decimal TotalPaidAmount { get; set; }
    public decimal OutstandingAmount { get; set; }

    // ---- Status penyelesaian tagihan (additive, backward-compatible). Authoritative dari Backend: dihitung dengan rumus
    // sisa tagihan kanonik (BillingInvoiceClosureService) dan handoff piutang. TERPISAH dari Status siklus hidup invoice
    // (OPEN/FINAL/CLOSED): CLOSED tidak otomatis berarti pasien membayar tunai.
    // Salah satu BillingInvoiceSettlementOutcomes (PATIENT_DUE, PATIENT_PARTIAL, PATIENT_PAID, AWAITING_COMPLETION, COVERED_BY_PAYER, COVERED_BY_BENEFIT, DEFERRED_TO_RECEIVABLE, MIXED, NO_OBLIGATION, SETTLED_BY_WRITE_OFF, NOT_CALCULATED); kosong bila Backend lama/tanpa hasil perhitungan.
    public string SettlementStatus { get; set; } = string.Empty;

    // Kewajiban pasien menurut versi kalkulasi yang berlaku (PatientAmount), sebelum dikurangi pembayaran.
    public decimal PatientPayableAmount { get; set; }

    // Coverage NON-TUNAI menurut handoff piutang yang tercatat. Bukan kas yang diterima. Keempatnya terpisah supaya
    // penjamin luar, Benefit RS internal, utang pegawai, dan piutang pasien tidak tercampur.
    public decimal PayerCoverageAmount { get; set; }
    public decimal InternalBenefitAmount { get; set; }
    public decimal EmployeeReceivableAmount { get; set; }
    public decimal PatientReceivableAmount { get; set; }

    // OK / SHOULD_BE_CLOSED / SHOULD_BE_FINAL: status tersimpan vs sisa tagihan kanonik (diagnostik baca-saja untuk data lama).
    public string ClosureDrift { get; set; } = "OK";
}

public sealed class InvoiceDetailResponse : InvoiceSummaryResponse
{
    public DateTimeOffset? InvoiceDate { get; set; }

    /// <summary>
    /// Tanggal bisnis finalisasi pertama (Asia/Jakarta). Invoice lama yang belum punya nilai tersimpan menurunkannya dari
    /// <see cref="InvoiceDate"/> dan menandai <see cref="InvoiceBusinessDateIsDerived"/> = true; tidak pernah dari tanggal kunjungan.
    /// </summary>
    public DateTime? InvoiceBusinessDate { get; set; }
    public bool InvoiceBusinessDateIsDerived { get; set; }
    public DateTimeOffset? ClosedAt { get; set; }
    public bool IsReplay { get; set; }
    public IReadOnlyList<InvoiceItemResponse> Items { get; set; } = [];
    public IReadOnlyList<DiscountResponse> Discounts { get; set; } = [];

    // GET {id} (GetDetailAsync) hanya mengisi versi kalkulasi yang sedang berlaku, jadi satu elemen. Jalur tulis
    // yang me-return InvoiceDetailResponse yang sama (from-source, void, catalog charge, other charge) tetap
    // membawa seluruh riwayat versi invoice. Pembaca wajib memilih versi lewat CurrentCalculationVersion,
    // bukan memakai posisi dalam daftar.
    public IReadOnlyList<CalculationResponse> CalculationVersions { get; set; } = [];
    // Hanya diisi oleh GetDetailAsync (layar Menu Pembayaran) - konteks pasien/kunjungan untuk
    // ditampilkan kasir, bukan bagian dari alur charge/void/recalculate lain yang me-return
    // InvoiceDetailResponse yang sama.
    public InvoicePatientSummaryResponse? Patient { get; set; }
}

public sealed class InvoicePatientSummaryResponse
{
    public Guid PatientId { get; set; }
    public string MedicalRecordNumber { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Gender { get; set; }
    public string? AgeText { get; set; }
    public string EncounterNumber { get; set; } = string.Empty;
    public DateTime EncounterDate { get; set; }
    public string EncounterType { get; set; } = string.Empty;
    public string PaymentType { get; set; } = string.Empty;
    public string? RoomName { get; set; }
    public string? ServiceUnitName { get; set; }
    public string? PatientClassName { get; set; }
    public string? GuarantorName { get; set; }
    public string? DoctorInChargeName { get; set; }
    public string? BedName { get; set; }
    public string? BedNumber { get; set; }
    public DateTime? AdmissionDateTime { get; set; }
    public string? PaymentTypeLabel { get; set; }

    // Status encounter authoritative dari backend
    public int EncounterStatus { get; set; }
    public string EncounterStatusName { get; set; } = string.Empty;
}

public sealed class InvoiceItemResponse
{
    public Guid Id { get; set; }
    public string SourceDomain { get; set; } = string.Empty;
    public string SourceDetailId { get; set; } = string.Empty;
    public long SourceVersion { get; set; }
    public string SourceContractVersion { get; set; } = string.Empty;
    public string SourceStatus { get; set; } = string.Empty;
    public DateTimeOffset SourceOccurredAt { get; set; }
    public Guid CategoryId { get; set; }

    // Kode dan nama kategori tarif dibawa bersama item supaya tagihan bisa dikelompokkan per
    // kategori di layar tanpa permintaan tambahan ke master data.
    public string CategoryCode { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;

    public string DescriptionSnapshot { get; set; } = string.Empty;

    // Enhancement (di luar roadmap, permintaan langsung pengguna): hanya terisi untuk item
    // berkategori Drug/Pharmacy/Consumable-Alkes (Category.IsPharmacy) - MeasurementName dari
    // MstDrug.DispenseUnitMeasurementId lewat Tariff.Drug.DispenseUnitMeasurement. Null untuk
    // kategori lain atau item tanpa TariffId (SourceDomain "ADHOC"/domain lama).
    public string? Unit { get; set; }

    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal DoctorShare { get; set; }
    public decimal GrossAmount { get; set; }
    // BE-BKC-091 / BIL-API-2.1: pelaksana layanan berjasa. PerformerDisplayName = MstDoctor.FullName atau
    // MstWorkforceProfile.DisplayName, dimuat sekali per detail invoice; null bila tidak berjasa atau rujukan
    // sudah dihapus. DoctorShareSharingRuleId sengaja tidak dibawa (rujukan internal Medical Fee).
    public bool IsFeeBearing { get; set; }
    public string? PerformerType { get; set; }
    public Guid? PerformerReferenceId { get; set; }
    public string? PerformerRoleCode { get; set; }
    public string? PerformerDisplayName { get; set; }
    // BE-BKC-092 / BIL-API-2.1: asal DoctorShare — MEDICAL_FEE, NO_RULE, UNAVAILABLE, atau NOT_APPLICABLE; null untuk
    // baris yang tercatat sebelum kolom ini ada. Persentase dan id aturan Medical Fee sengaja tidak dibawa.
    public string? DoctorShareResolution { get; set; }

    /// <summary>
    /// FIN Fase 4 / BIL-BE-02, BIL-FE-01: dasar harga yang dibekukan saat baris dibuat. null = baris lama atau tanpa tarif;
    /// layar menulis "tidak tersedia" dan TIDAK menghitung ulang dari master yang sekarang.
    /// </summary>
    public InvoiceItemPricingResponse? Pricing { get; set; }

    public string Status { get; set; } = string.Empty;
    public string? VoidReason { get; set; }
}

/// <summary>
/// FIN Fase 4 / BIL-BE-06: basis tiap jumlah invoice dan hasil pemeriksaan invarian (baca-saja). Tidak menghitung ulang.
/// </summary>
public sealed class InvoiceFinancialBasisResponse
{
    public Guid InvoiceId { get; set; }
    public string InvoiceStatus { get; set; } = string.Empty;
    public bool HasCalculation { get; set; }
    public int? CalculationVersionNo { get; set; }
    public bool IsConsistent { get; set; }
    public int ItemCount { get; set; }
    public int ItemsWithPricingSnapshot { get; set; }
    public int ItemsWithoutTariff { get; set; }
    public int ItemsWithNonTariffPrice { get; set; }
    public int ItemsComponentBased { get; set; }
    public List<InvoiceAmountBasis> Amounts { get; set; } = new();
    public List<InvoiceInvariantViolation> Violations { get; set; } = new();
}

/// <param name="Layer">REVENUE_GROSS, COVERED, UNRESOLVED, atau PATIENT_PAY (lapisan master plan 2.1; bukan kas diterima, bukan hak jasa).</param>
public sealed record InvoiceAmountBasis(string Field, decimal Amount, string Layer, string Basis);

public sealed record InvoiceInvariantViolation(string Code, string Message, string? Field, decimal? Difference);

public sealed class InvoiceItemPricingResponse
{
    /// <summary>TARIFF_NORMAL_PRICE atau NON_TARIFF_PRICE.</summary>
    public string Basis { get; set; } = string.Empty;

    /// <summary>LEGACY_PRICE atau COMPONENT_BASED (mode tarif saat itu).</summary>
    public string Mode { get; set; } = string.Empty;

    public string TariffCode { get; set; } = string.Empty;
    public DateTime? TariffEffectiveStart { get; set; }
    public DateTime? TariffEffectiveEnd { get; set; }
    public decimal? UnitCostAmount { get; set; }
    public decimal? ComponentTotal { get; set; }
    public decimal? TariffNormalPrice { get; set; }
    public decimal? DoctorServiceAmount { get; set; }
    public DateTimeOffset? PricingCalculatedAt { get; set; }
    public DateTimeOffset? CapturedAt { get; set; }
    public int SnapshotVersion { get; set; }

    /// <summary>false bila JSON snapshot berversi tak dikenal atau rusak; rincian komponen tidak ditebak.</summary>
    public bool IsReadable { get; set; }

    public IReadOnlyList<InvoiceItemPricingComponentResponse> Components { get; set; } = [];
}

public sealed class InvoiceItemPricingComponentResponse
{
    public string ComponentCode { get; set; } = string.Empty;
    public string ComponentName { get; set; } = string.Empty;
    public string ValueType { get; set; } = string.Empty;
    public decimal InputValue { get; set; }
    public decimal CalculatedAmount { get; set; }
}

public sealed class RecalculateInvoiceRequest
{
    public Guid ExpectedRowVersion { get; set; }
    [Required, MaxLength(500)] public string Reason { get; set; } = string.Empty;
}

public sealed class VoidInvoiceItemRequest
{
    public Guid ExpectedRowVersion { get; set; }
    [Range(1, long.MaxValue)] public long SourceVersion { get; set; }
    [Required, MaxLength(30)] public string SourceStatus { get; set; } = string.Empty;
    [Required, MaxLength(30)] public string ContractVersion { get; set; } = string.Empty;
    [Required, MaxLength(500)] public string Reason { get; set; } = string.Empty;
    public Guid CorrelationId { get; set; }
    public Guid CausationId { get; set; }
}

// Pilihan kunjungan aktif untuk layar Buat Invoice Manual. Tanpa ini penguji harus menyalin GUID
// encounter dari database - lihat catatan pada create-manual-invoice-view.
public sealed class ActiveEncounterOptionResponse
{
    public Guid Id { get; set; }
    public string EncounterNumber { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public string MedicalRecordNumber { get; set; } = string.Empty;
    public string EncounterType { get; set; } = string.Empty;
    public string EncounterStatus { get; set; } = string.Empty;
    public DateTime EncounterDate { get; set; }
    public bool HasInvoice { get; set; }

    // Konteks yang menentukan bagaimana tagihan diperlakukan, jadi harus terlihat sebelum invoice
    // dibuat: asal kunjungan dalam istilah billing (RAJAL/IGD/RANAP/...) dan siapa yang membayar.
    public string ServiceType { get; set; } = string.Empty;
    public string PaymentType { get; set; } = string.Empty;
    public string PaymentTypeLabel { get; set; } = string.Empty;
    public string? GuarantorName { get; set; }

    // BKC-DEC-061: konteks yang dipakai memfilter katalog tarif pada layar entri. Ditambahkan
    // secara aditif - consumer lama yang tidak membacanya tidak terpengaruh.
    public Guid ServiceUnitId { get; set; }
    public Guid? ClinicId { get; set; }
    public Guid? PatientClassId { get; set; }
}

// Rekap tagihan satu kunjungan, dikelompokkan per kategori biaya.
//
// Angkanya diambil dari kalkulasi pratinjau, bukan dari penjumlahan item mentah: diskon per item,
// pajak, biaya admin, dan room charge semuanya lahir dari mesin kalkulasi. Kalau direkap dari
// Quantity x UnitPrice saja, totalnya tidak akan pernah sama dengan "Harus Dibayar" yang dilihat
// kasir - dan rekap yang tidak menjumlah ke total adalah rekap yang menyesatkan.
public sealed class ChargeCategorySummaryResponse
{
    public Guid? CategoryId { get; set; }
    public string CategoryCode { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;

    // ITEM = kategori dari item invoice. ADMINISTRATION_FEE dan ROOM_CHARGE adalah komponen
    // hitungan, bukan item, sehingga tidak punya kategori master - keduanya dimunculkan sebagai
    // baris tersendiri supaya jumlah seluruh baris tetap rekonsiliasi dengan total invoice.
    public string Kind { get; set; } = ChargeSummaryKinds.Item;

    public int ItemCount { get; set; }
    public decimal GrossAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal NetAmount { get; set; }
}

public static class ChargeSummaryKinds
{
    public const string Item = "ITEM";
    public const string AdministrationFee = "ADMINISTRATION_FEE";
    public const string RoomCharge = "ROOM_CHARGE";
}

public sealed class ChargeSummaryTotalResponse
{
    public decimal GrossAmount { get; set; }
    public decimal AdministrationFeeAmount { get; set; }
    public decimal RoomChargeAmount { get; set; }
    public decimal ItemDiscount { get; set; }

    // Diskon promo total tidak menempel pada item manapun, jadi tidak muncul di baris kategori.
    public decimal PromoDiscount { get; set; }
    public decimal TotalDiscount { get; set; }
    public decimal TaxAmount { get; set; }

    public decimal PatientAmount { get; set; }
    public decimal PrimaryAmount { get; set; }
    public decimal ExcessAmount { get; set; }
    public decimal UnresolvedCoverageAmount { get; set; }
}

public sealed class EncounterChargeSummaryResponse
{
    public Guid EncounterId { get; set; }
    public Guid InvoiceId { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public string ServiceType { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public int CurrentCalculationVersion { get; set; }

    // Kode memperlakukan satu kunjungan = satu invoice, tetapi skema tidak memaksakannya. Nilai
    // di atas 1 berarti ada anomali data dan rekap ini hanya mewakili invoice terbaru.
    public int InvoiceCount { get; set; }

    public List<ChargeCategorySummaryResponse> Categories { get; set; } = [];
    public ChargeSummaryTotalResponse Totals { get; set; } = new();
}

public sealed class CalculationResponse
{
    public Guid Id { get; set; }
    public Guid InvoiceId { get; set; }
    public int VersionNo { get; set; }
    public decimal GrossAmount { get; set; }
    public decimal AdministrationFeeAmount { get; set; }
    public decimal RoomChargeAmount { get; set; }
    public decimal ItemDiscount { get; set; }
    public decimal TotalDiscount { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal PatientAmount { get; set; }
    public decimal PrimaryAmount { get; set; }
    public decimal ExcessAmount { get; set; }
    public decimal UnresolvedCoverageAmount { get; set; }
    public decimal RoundingAmount { get; set; }

    /// <summary>
    /// Total tagihan bruto sebelum coverage asuransi/penjamin (Gross + AdminFee + RoomCharge - ItemDiscount + Tax + Rounding).
    /// </summary>
    public decimal TotalInvoiceAmount { get; set; }

    /// <summary>
    /// Total pembayaran yang telah dialokasikan secara sah (net pembayaran sukses dikurangi pembalikan/reversal).
    /// </summary>
    public decimal PaidAmount { get; set; }

    /// <summary>
    /// Sisa tagihan pasien kanonik yang masih harus dibayar (authoritative outstanding).
    /// Formula: Math.Max(0m, PatientAmount - PaidAmount + AllocationExcess - WriteOffTotal - AdjustmentNet).
    /// </summary>
    public decimal RemainingAmount { get; set; }

    /// <summary>
    /// Nilai tagihan pasien sebelum penyesuaian pembulatan pembayaran.
    /// </summary>
    public decimal OriginalPayableAmount { get; set; }

    /// <summary>
    /// Selisih pembulatan pembayaran ke atas ke rupiah penuh (selalu nol atau positif; data lama dapat negatif).
    /// </summary>
    public decimal RoundingAdjustmentAmount { get; set; }

    /// <summary>
    /// Nominal efektif yang harus dibayar sesuai metode (mis. bilangan bulat untuk tunai).
    /// </summary>
    public decimal EffectivePayableAmount { get; set; }

    /// <summary>
    /// Status pembayaran finansial ("LUNAS", "SEBAGIAN", "BELUM_LUNAS").
    /// </summary>
    public string PaymentStatus { get; set; } = "BELUM_LUNAS";

    public bool IsLocked { get; set; }
    public DateTimeOffset CalculatedAt { get; set; }
    public string Reason { get; set; } = string.Empty;
    public Guid InvoiceRowVersion { get; set; }
    public CalculationBreakdownResponse Breakdown { get; set; } = new();
}

/// <summary>
/// Kontrak preview pembayaran dan pembulatan kasir (BE-07).
/// </summary>
public sealed class PaymentPreviewResponse
{
    public Guid InvoiceId { get; set; }
    public decimal OriginalPayableAmount { get; set; }
    public string PaymentMethodType { get; set; } = "CASH";
    public decimal RoundingAdjustmentAmount { get; set; }
    public decimal EffectivePayableAmount { get; set; }
    public decimal ActualPaidAmount { get; set; }
    public decimal NetAllocatedAmount { get; set; }
    public decimal OutstandingAmount { get; set; }
    public string PaymentStatus { get; set; } = "BELUM_LUNAS";
    public string InvoiceLifecycleStatus { get; set; } = "OPEN";
    public bool IsCashRoundingApplied { get; set; }
    public string Description { get; set; } = string.Empty;
}

public sealed class CalculationBreakdownResponse
{
    public string ContractVersion { get; set; } = BillingCalculationContract.Version;

    // BE-BKC-044/MPY-DES-017: Penanda jenis payer aktif pada breakdown tagihan ("CASH", "INSURANCE", "COMPANY_GUARANTOR").
    public string PayerKind { get; set; } = "CASH";

    public AdministrationFeeCalculationResponse AdministrationFee { get; set; } = new();
    public RoomChargeCalculationResponse RoomCharge { get; set; } = new();
    public IReadOnlyList<CalculationItemResponse> Items { get; set; } = [];
    public IReadOnlyList<DiscountCalculationResponse> Discounts { get; set; } = [];
    public IReadOnlyList<TaxCalculationResponse> Taxes { get; set; } = [];
    public CoverageCalculationResponse Coverage { get; set; } = new();
}

public sealed class AdministrationFeeCalculationResponse
{
    public DateOnly BusinessDate { get; set; }
    public Guid? PolicyId { get; set; }
    public string? PolicyCode { get; set; }
    public decimal PolicyAmount { get; set; }
    public decimal PriorAppliedAmount { get; set; }
    public decimal AppliedAmount { get; set; }
    public int ReplacementPriority { get; set; }
    public bool Coverable { get; set; }
    public bool ReplacesEarlierFee { get; set; }

    // Bug fix (di luar roadmap, laporan pengguna): hasil ATURAN sesungguhnya dari waterfall
    // coverage untuk komponen ini (bukan cuma Coverable di atas - itu hanya kelayakan tingkat
    // kategori) - dipakai split Subtotal/Pajak Mandiri-Asuransi eksak. Porsi Patient komponen ini
    // = AppliedAmount - PrimaryAmount - UnresolvedAmount.
    public decimal PrimaryAmount { get; set; }
    public decimal UnresolvedAmount { get; set; }

    // BE-BKC-025/BKC-DEC-073: porsi biaya administrasi yang tidak dapat dinilai penjaminnya
    // karena data pendaftaran bermasalah. Lihat CoverageCalculationResponse.DataAnomalyAmount.
    public decimal DataAnomalyAmount { get; set; }

    // BE-BKC-028/BKC-DES-021: porsi biaya administrasi yang tidak boleh ditagihkan ke pasien
    // menurut kontrak penjamin. Lihat CoverageCalculationResponse.NonBillableResidualAmount.
    public decimal NonBillableResidualAmount { get; set; }

    // BE-BKC-074 / BKC-DEC-113: Dukungan biaya administrasi persentase ber-cap dan alihan rajal ke ranap
    public string? CalculationType { get; set; }
    public decimal? Percentage { get; set; }
    public decimal? CapAmount { get; set; }
    public decimal? EligibleBaseAmount { get; set; }
    public decimal? RawCalculatedAmount { get; set; }
    public bool IsCapApplied { get; set; }
    public bool IsPackageGuaranteed { get; set; }
    public decimal ReferredOutpatientAdminCreditedAmount { get; set; }
    public decimal ReferredOutpatientAdminUnappliedCreditAmount { get; set; }
    public bool IsSupersededByInpatientAdmission { get; set; }
    public Guid? SupersededByInpatientInvoiceId { get; set; }
    public string? SupersededReasonCode { get; set; }
    public IReadOnlyList<ReferredAdminOriginResult> ReferredOutpatientAdminOrigins { get; set; } = [];
}

// BKC-DEC-043: occupancy timeline (InpBedPlacement) adalah source of truth; komponen ini
// dihitung ulang penuh setiap recalculate persis seperti AdministrationFee - bukan
// BilInvoiceItem, sehingga tidak lewat IBillingChargeSourceAdapter (BKC-DEC-039 memisahkan
// room charge dari kontrak charge-source generik). LeaveRule policy SELALU diperlakukan
// seperti INCLUDE_LEAVE karena belum ada model pencatatan cuti pasien di InPatientManagement -
// ini gap yang disengaja dicatat di sini, bukan ditebak diam-diam.
public sealed class RoomChargeCalculationResponse
{
    public Guid? PolicyId { get; set; }
    public string? PolicyCode { get; set; }
    public decimal AppliedAmount { get; set; }
    public bool LeaveRuleEnforced { get; set; }
    public IReadOnlyList<RoomChargeSegmentResponse> Segments { get; set; } = [];

    // Bug fix (di luar roadmap, laporan pengguna): sama seperti AdministrationFeeCalculationResponse
    // - hasil waterfall coverage sesungguhnya, bukan cuma kelayakan tingkat kategori.
    public decimal PrimaryAmount { get; set; }
    public decimal UnresolvedAmount { get; set; }

    // BE-BKC-025/BKC-DEC-073: porsi biaya kamar yang tidak dapat dinilai penjaminnya karena data
    // pendaftaran bermasalah. Lihat CoverageCalculationResponse.DataAnomalyAmount.
    public decimal DataAnomalyAmount { get; set; }

    // BE-BKC-028/BKC-DES-021: porsi biaya kamar yang tidak boleh ditagihkan ke pasien menurut
    // kontrak penjamin. Lihat CoverageCalculationResponse.NonBillableResidualAmount.
    public decimal NonBillableResidualAmount { get; set; }
}

public sealed class RoomChargeSegmentResponse
{
    public Guid PlacementId { get; set; }
    public Guid RoomId { get; set; }
    public Guid ServiceUnitId { get; set; }
    public Guid PatientClassId { get; set; }
    public DateTime StartDateTime { get; set; }
    public DateTime? EndDateTime { get; set; }
    public bool IsOngoing { get; set; }
    public int OccupiedMinutes { get; set; }
    public decimal ChargeUnits { get; set; }
    public Guid? TariffId { get; set; }
    public string? TariffCode { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal SegmentAmount { get; set; }
    public bool MissingTariff { get; set; }
}

public sealed class CalculationItemResponse
{
    public Guid InvoiceItemId { get; set; }
    public Guid CategoryId { get; set; }
    public string CategoryCode { get; set; } = string.Empty;
    public string SourceDomain { get; set; } = string.Empty;
    public long SourceVersion { get; set; }
    public decimal GrossAmount { get; set; }
    public decimal ItemDiscount { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal NetAmount { get; set; }
    public bool Coverable { get; set; }

    // Bug fix (di luar roadmap, permintaan pengguna): PPN di Indonesia hanya dikenakan atas
    // penyerahan barang (obat-obatan dan alat kesehatan/alkes) - jasa pelayanan kesehatan
    // dikecualikan (Pasal 4A UU PPN). IsPharmacy dipakai ApplyInvoiceTax untuk membatasi basis
    // pajak hanya ke item kategori Pharmacy/Drug/Consumable-Alkes.
    public bool IsPharmacy { get; set; }

    // Bug fix (di luar roadmap, laporan pengguna): hasil waterfall coverage SESUNGGUHNYA untuk
    // item ini, dipisah komponen ITEM (basis GrossAmount-ItemDiscount, pra-pajak) dan komponen
    // TAX-nya sendiri (basis TaxAmount) - keduanya dicocokkan rule SECARA TERPISAH di backend,
    // jadi bisa berakhir di bucket berbeda (mis. item-nya coverable tapi pajaknya sendiri tidak,
    // tergantung TaxComponentCoverable/AllocationRule). Porsi Patient masing-masing = basisnya -
    // Primary - Unresolved. Dipakai badge status per baris DAN split Subtotal/Pajak
    // Mandiri-Asuransi di Menu Pembayaran, menggantikan pendekatan proporsional/heuristik lama.
    public decimal ItemPrimaryAmount { get; set; }
    public decimal ItemUnresolvedAmount { get; set; }
    public decimal TaxPrimaryAmount { get; set; }
    public decimal TaxUnresolvedAmount { get; set; }

    // BE-BKC-025/BKC-DEC-073: porsi item/pajaknya yang tidak dapat dinilai penjaminnya karena data
    // pendaftaran bermasalah (BillingCoverageAnomaly). Sudah ikut masuk porsi pasien; lihat
    // CoverageCalculationResponse.DataAnomalyAmount untuk penjelasan lengkap.
    public decimal ItemDataAnomalyAmount { get; set; }
    public decimal TaxDataAnomalyAmount { get; set; }

    // BE-BKC-028/BKC-DES-021: porsi item/pajaknya yang tidak boleh ditagihkan ke pasien menurut
    // kontrak penjamin. Lihat CoverageCalculationResponse.NonBillableResidualAmount.
    public decimal ItemNonBillableResidualAmount { get; set; }
    public decimal TaxNonBillableResidualAmount { get; set; }

    // Alasan keputusan coverage untuk komponen ITEM ini (kode BillingCoverageReasonCodes):
    // MATCHED_COVERED, MATCHED_PARTIAL, EXPLICIT_NOT_COVERED, NO_MATCHING_RULE, PAYER_NOT_ELIGIBLE,
    // COVERAGE_UNRESOLVED; atau, bila item tidak ikut dinilai penjamin, CASH_ASSIGNED_MANUAL,
    // CASH_ASSIGNED_AUTO, CATEGORY_NOT_COVERABLE. Murni penjelasan: nominal tetap dibaca dari
    // Item*Amount di atas. Null untuk versi kalkulasi lama (snapshot sebelum field ini ada) dan
    // untuk payer yang tidak melaporkan alasan; konsumen MUST menganggapnya "tidak diketahui" dan
    // MUST NOT menurunkan status "Tunai" dari null.
    public string? CoverageReason { get; set; }
}

public sealed class TaxCalculationResponse
{
    public Guid InvoiceItemId { get; set; }
    public Guid TaxRuleId { get; set; }
    public string TaxRuleCode { get; set; } = string.Empty;
    public decimal BasisAmount { get; set; }
    public decimal Rate { get; set; }
    public string RoundingMode { get; set; } = string.Empty;
    public string AllocationRule { get; set; } = string.Empty;
    public decimal UnroundedAmount { get; set; }
    public decimal TaxAmount { get; set; }
}

public sealed class CoverageCalculationResponse
{
    public string ContractVersion { get; set; } = string.Empty;

    // BE-BKC-044/MPY-DES-017: Penanda jenis payer aktif pada breakdown tagihan ("CASH", "INSURANCE", "COMPANY_GUARANTOR").
    public string PayerKind { get; set; } = "CASH";

    public string PrimaryStatus { get; set; } = string.Empty;
    public string ExcessStatus { get; set; } = string.Empty;
    public decimal EligibleAmount { get; set; }
    public decimal PrimaryAmount { get; set; }
    public decimal ResidualAfterPrimary { get; set; }
    public decimal ExcessAmount { get; set; }
    public decimal ResidualAfterExcess { get; set; }
    public decimal UnresolvedAmount { get; set; }
    public decimal PatientAmount { get; set; }
    public IReadOnlyList<Guid> AppliedRuleIds { get; set; } = [];

    // BIL-VAL-033/BKC-DES-004: membedakan "penjamin menanggung Rp 0" dari "kami tidak punya
    // rinciannya". Sengaja tanpa nilai awal true: versi kalkulasi yang tersimpan sebelum rincian
    // per baris ada tidak memuat properti ini, sehingga deserialisasi snapshot lama menghasilkan
    // false dengan sendirinya. Consumer MUST memeriksa penanda ini sebelum memercayai angka per
    // baris; BillingCalculationContract.Version MUST NOT dipakai untuk itu.
    public bool IsPerItemAllocationAvailable { get; set; }

    // BE-BKC-025/BKC-DES-010/011: total rupiah yang tidak dapat dinilai penjaminnya karena data
    // pendaftaran bermasalah - sudah ikut masuk PatientAmount di atas, BUKAN bucket uang ketiga.
    // MUST NOT ditampilkan sebagai baris tersendiri di Ringkasan Pembayaran; ia peringatan, bukan
    // subtotal (BKC-DES-011).
    public decimal DataAnomalyAmount { get; set; }

    // BKC-DES-010: sengaja terpisah dari (DataAnomalyAmount > 0). Anomali dapat terjadi pada
    // tagihan yang seluruh komponennya bernilai nol (mis. invoice yang baru dibuka) - dalam
    // keadaan itu nominalnya nol tetapi masalah datanya nyata. Layar yang menguji nominal saja
    // akan melewatkan kasus itu.
    public bool HasDataAnomaly { get; set; }

    // Kode program, TIDAK diterjemahkan: PAYER_NOT_ELIGIBLE, POLICY_INACTIVE,
    // INSURANCE_PROVIDER_MISSING, ENCOUNTER_NOT_FOUND. Sejajar indeksnya dengan AnomalyMessages.
    public IReadOnlyList<string> AnomalyCodes { get; set; } = [];

    // Kalimat berbahasa Indonesia siap tampil sebagai peringatan kuning di atas Ringkasan
    // Pembayaran. Sejajar indeksnya dengan AnomalyCodes.
    public IReadOnlyList<string> AnomalyMessages { get; set; } = [];

    // BE-BKC-028/BKC-DES-021/022/BKC-DEC-080: total rupiah selisih yang menurut kontrak penjamin
    // TIDAK BOLEH ditagihkan ke pasien - sudah dikeluarkan dari PatientAmount di atas sejak
    // amendment sebelumnya (dulu lewat UnresolvedAmount), BUKAN bucket uang tambahan. Layar kasir
    // MUST tetap menampilkan satu baris "Selisih Tidak Ditagihkan (kontrak penjamin)" berisi
    // UnresolvedAmount + NonBillableResidualAmount gabungan - pemisahannya berguna di layar
    // Pengecualian Finansial (menunggu Finance mengajukan write-off), bukan di layar kasir.
    public decimal NonBillableResidualAmount { get; set; }

    // BKC-DES-021: disediakan terpisah dengan alasan yang berbeda dari HasDataAnomaly - bukan
    // karena nominalnya bisa nol saat masalahnya nyata, melainkan karena layar Pengecualian
    // Finansial perlu membedakan "tidak ada residual" dari "residual sudah habis ditulis-off".
    // Bernilai true selama versi kalkulasi terkini memuat residual, terlepas dari sudah atau
    // belum ditulis-off; sisa yang belum ditulis-off dibaca dari endpoint Pengecualian Finansial.
    public bool HasNonBillableResidual { get; set; }
}

public static class BillingCalculationContract
{
    public const string Version = "BIL-CALCULATION-0.9";
}

public sealed class PatientJourneyNoteResponse
{
    public string Source { get; set; } = string.Empty;
    public string Note { get; set; } = string.Empty;
    public DateTime? Timestamp { get; set; }
}

/// <summary>
/// Saringan antrean invoice "perlu diperiksa" — kontrak <c>integrasi-billing</c> <c>1.1.0</c> API 3.9
/// (<c>BE-RWI-155</c>).
/// </summary>
public sealed class InvoiceReviewQueueQuery
{
    [MaxLength(30)] public string? ServiceType { get; set; }
    [MaxLength(50)] public string? ReasonCode { get; set; }
    [Range(1, int.MaxValue)] public int PageNumber { get; set; } = 1;
    [Range(1, 100)] public int PageSize { get; set; } = 25;
}

/// <summary>Satu invoice pada antrean "perlu diperiksa".</summary>
public sealed class InvoiceReviewItemResponse
{
    public Guid InvoiceId { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public Guid EncounterId { get; set; }
    public string ServiceType { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public string MedicalRecordNumber { get; set; } = string.Empty;
    public string? ReviewReasonCode { get; set; }
    public DateTimeOffset? ReviewFlaggedAt { get; set; }
    public Guid RowVersion { get; set; }
}

/// <summary>Permintaan kasir menyatakan pemeriksaan invoice selesai.</summary>
public sealed class ResolveInvoiceReviewRequest
{
    /// <summary>Catatan penyelesaian, misalnya baris biaya kamar manual mana yang dibatalkan.</summary>
    [Required, MaxLength(500)] public string Note { get; set; } = string.Empty;

    /// <summary><c>RowVersion</c> invoice yang terbaca di layar.</summary>
    public Guid RowVersion { get; set; }
}
