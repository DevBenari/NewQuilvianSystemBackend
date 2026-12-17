using System.Globalization;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.AccountingIntegration.Services;

namespace QuilvianSystemBackend.Areas.Corporate.AssetManagement.Valuation.Services;

public static class AssetValuationErrorCodes
{
    public const string ParameterAmount = "AST-VAL-NLI-001";
    public const string EffectivePeriod = "AST-VAL-NLI-002";
    public const string DuplicatePeriod = "AST-VAL-NLI-003";
    public const string PolicyRange = "AST-VAL-NLI-004";
    public const string GroupNotDepreciable = "AST-VAL-NLI-005";
    public const string ParameterMissing = "AST-VAL-NLI-008";
    public const string RunFuturePeriod = "AST-VAL-NLI-010";
    public const string RunAlreadyProcessed = "AST-VAL-NLI-011";
    public const string RunSequence = "AST-VAL-NLI-012";
    public const string RunPreviewErrors = "AST-VAL-NLI-013";
    public const string RunCostCenterUnclear = "AST-VAL-NLI-014";
    public const string RunGroupWithoutPolicy = "AST-VAL-NLI-015";
    public const string RunGroupWithoutAccount = "AST-VAL-NLI-016";
    public const string AccountCode = "AST-VAL-NLI-017";
    public const string CostCenterInactive = "AST-VAL-NLI-018";
    public const string RunLifeExhausted = "AST-VAL-NLI-019";
    public const string ValueChangeNoBook = "AST-VAL-NLI-020";
    public const string ValueChangeOpen = "AST-VAL-NLI-021";
    public const string ValueChangeEvidence = "AST-VAL-NLI-022";
    public const string ValueChangeAmount = "AST-VAL-NLI-023";
    public const string ImpairmentLimit = "AST-VAL-NLI-024";
    public const string EstimateRange = "AST-VAL-NLI-025";
    public const string SelfApproval = "AST-VAL-NLI-026";
    public const string ValueChangeStatus = "AST-VAL-NLI-027";
    public const string Concurrent = "AST-VAL-NLI-028";
    public const string OpeningBalanceExhausted = "AST-VAL-NLI-040";
    public const string RetryNotFailed = "AST-VAL-NLI-050";
    public const string ResendNotProcessed = "AST-VAL-NLI-051";
    public const string OpeningAccumulation = "AST-VAL-REG-064";
    public const string Field = "AST-NLI-FIELD";
    public const string NotFound = "AST-NLI-NOT-FOUND";
    public const string EventCode = "AST-NLI-EVENT-CODE";
    public const string NotRequester = "AST-NLI-NOT-REQUESTER";
}

public static class AssetValuationMessages
{
    public const string ParameterAmount = "Batas wajib angka rupiah 0 atau lebih.";
    public const string EffectivePeriodFormat = "Parameter baru berlaku mulai {0}.";
    public const string PolicyEffectivePeriodFormat = "Kebijakan baru berlaku mulai {0}.";
    public const string DuplicateParameterFormat = "Sudah ada parameter yang akan berlaku pada {0}. Ubah bulan depan atau hubungi administrator.";
    public const string DuplicatePolicyFormat = "Sudah ada kebijakan kelompok ini yang akan berlaku pada {0}. Ubah bulan depan atau hubungi administrator.";
    public const string PolicyRange = "Umur manfaat 1–600 bulan dan nilai residu 0–100%.";
    public const string GroupNotDepreciable = "Kelompok ini tidak disusutkan.";
    public const string ParameterMissing = "Parameter nilai belum ditetapkan Akuntansi; aset belum dapat disetujui.";
    public const string OpeningBalanceExhausted = "Umur sudah habis tetapi nilai buku masih tersisa; periksa akumulasi.";
    public const string OpeningAccumulation = "Akumulasi penyusutan melebihi nilai yang dapat disusutkan.";
    public const string GroupNotFound = "Kelompok aset tidak ditemukan atau sudah dihapus.";
    public const string GroupRequired = "Kelompok aset wajib dipilih.";
    public const string EventCodeFormat = "Kode kejadian {0} tidak dikenal modul aset.";
    public const string AccountRequired = "Kode akun kontrol harga perolehan dan akumulasi penyusutan wajib diisi.";
    public const string AccountLengthFormat = "Kode akun paling panjang {0} karakter.";
    public const string AccountCodeFormat = "Kode akun {0} tidak ada di daftar akun Akuntansi, tidak aktif, atau bukan akun yang dapat diposting.";
    public const string AccountUnknownFormat = "Akun {0} tidak lagi ada atau aktif di daftar akun Akuntansi.";
    public const string AccountNotControlFormat = "Akun {0} belum ditandai akun kontrol di Akuntansi.";
    public const string GroupWithoutAccountFormat = "Saldo kelompok {0} tidak akan dikirim untuk rekonsiliasi.";
    public const string UnitNotFound = "Unit tidak ditemukan atau tidak aktif.";
    public const string CostCenterRequired = "Pusat biaya wajib dipilih.";
    public const string CostCenterNotFound = "Pusat biaya tidak ditemukan.";
    public const string CostCenterInactive = "Pusat biaya ini tidak aktif.";
    public const string MappingNotFound = "Unit ini belum punya pemetaan pusat biaya.";
    public const string MappedCostCenterInactiveFormat = "Pusat biaya pemetaan {0} tidak aktif lagi.";
    public const string NoActiveCostCenter = "Unit ini belum punya pusat biaya aktif.";
    public const string ManyActiveCostCentersFormat = "Unit ini punya {0} pusat biaya aktif; tetapkan salah satu.";
    public const string Concurrent = "Data ini baru saja diubah orang lain. Muat ulang lalu coba lagi.";
    public const string RunFuturePeriodFormat = "Penyusutan {0} belum dapat diproses.";
    public const string RunAlreadyProcessedFormat = "Penyusutan {0} sudah diproses pada {1} oleh {2}.";
    public const string RunSequenceFormat = "Proses penyusutan {0} terlebih dahulu.";
    public const string RunBeforeFirstFormat = "Penyusutan pertama adalah {0}, bulan berlakunya parameter nilai pertama.";
    public const string RunPreviewErrorsFormat = "Masih ada {0} galat pada pratinjau. Selesaikan sebelum memproses.";
    public const string RunCostCenterUnclearFormat = "Unit {0} belum jelas pusat biayanya. Petakan di Parameter Nilai.";
    public const string RunUnplacedFormat = "{0} aset belum ditempatkan pada akhir {1} sehingga pusat biayanya tidak dapat ditentukan: {2}.";
    public const string RunGroupWithoutPolicyFormat = "Kelompok {0} belum punya umur manfaat.";
    public const string RunLifeExhaustedFormat = "{0} aset sudah habis umurnya pada {1} tetapi nilai bukunya masih di atas residu, sehingga tidak disusutkan: {2}. Ajukan perubahan estimasi umur untuk aset itu.";
    public const string RunPeriodFormat = "Periode wajib berformat YYYY-MM.";
    public const string RunNotFound = "Proses penyusutan tidak ditemukan.";
    public const string ValueChangeNoBook = "Aset ini tidak punya nilai buku yang dapat diubah.";
    public const string ValueChangeOpen = "Aset ini masih punya pengajuan perubahan nilai yang belum diputuskan.";
    public const string ValueChangeEvidence = "Lampirkan bukti; perbaikan besar wajib mencantumkan nomor faktur.";
    public const string ValueChangeAmount = "Nilai harus lebih dari Rp 0.";
    public const string ImpairmentLimitFormat = "Penurunan nilai melebihi nilai buku yang tersisa ({0}).";
    public const string EstimateLifeFormat = "Umur baru harus lebih panjang dari {0} bulan yang sudah disusutkan.";
    public const string EstimateResidualFormat = "Nilai residu baru tidak boleh melebihi nilai buku ({0}).";
    public const string SelfApproval = "Anda tidak dapat menyetujui pengajuan Anda sendiri.";
    public const string ValueChangeStatusFormat = "Pengajuan ini sudah {0}.";
    public const string NotRequester = "Hanya pengaju yang dapat membatalkan pengajuan ini.";
    public const string ValueChangeNotFound = "Pengajuan perubahan nilai tidak ditemukan.";
    public const string BookNotFound = "Buku nilai aset tidak ditemukan.";
    public const string AsOfPeriodFutureFormat = "Periode paling akhir yang dapat dilihat adalah {0}.";
    public const string ValueChangeAssetRequired = "Aset wajib dipilih.";
    public const string ValueChangeTypeRequired = "Jenis perubahan nilai wajib dipilih.";
    public const string ValueChangeReasonFormat = "Alasan wajib diisi, paling panjang {0} karakter.";
    public const string InvoiceNumberLengthFormat = "Nomor faktur paling panjang {0} karakter.";
    public const string AmountDecimals = "Nilai rupiah paling banyak dua angka desimal.";
    public const string AdditionalLifeRange = "Tambahan umur paling sedikit 1 bulan.";
    public const string EstimateRequired = "Isi umur manfaat baru atau nilai residu baru.";
    public const string ResidualNegative = "Nilai residu tidak boleh negatif.";
    public const string NotDepreciable = "Aset ini tidak disusutkan sehingga umur dan nilai residunya tidak dapat diubah.";
    public const string CorrectionSame = "Harga koreksi sama dengan biaya tercatat.";
    public const string CorrectionBelowFormat = "Harga koreksi lebih kecil dari akumulasi penyusutan, penurunan nilai, dan residu yang sudah tercatat ({0}).";
    public const string RowVersionRequired = "Versi data wajib dikirim. Muat ulang lalu coba lagi.";
    public const string DecisionRequired = "Pilih setujui atau tolak.";
    public const string DecisionReasonFormat = "Alasan wajib diisi, paling panjang {0} karakter.";
    public const string DecisionReasonLengthFormat = "Alasan paling panjang {0} karakter.";
    public const string RetryNotFailed = "Hanya kiriman yang gagal yang dapat dicoba ulang.";
    public const string OutboxNotFound = "Kiriman ke Akuntansi tidak ditemukan.";
    public const string ResendNotProcessedFormat = "Penyusutan {0} belum diproses.";
    public const string NoSubledgerAccount = "Belum ada kelompok aset yang punya akun kontrol, sehingga tidak ada saldo yang dapat dikirim.";
    public const string ImpairmentWithoutAccountFormat = "Akumulasi penurunan nilai kelompok {0} tidak akan dikirim untuk rekonsiliasi karena akun kontrol penurunan nilainya belum ditetapkan.";
    public const string AccountNoLongerUsedFormat = "Akun {0} pernah dikirim untuk periode ini tetapi tidak lagi dipakai kelompok mana pun; saldonya tidak dikirim ulang.";
}

public static class AssetValuationLabels
{
    public static string ValueChangeType(Enums.ValueChangeType type) => type switch
    {
        Enums.ValueChangeType.PerbaikanBesar => "Perbaikan Besar",
        Enums.ValueChangeType.KoreksiHargaPerolehan => "Koreksi Harga Perolehan",
        Enums.ValueChangeType.PenurunanNilai => "Penurunan Nilai",
        Enums.ValueChangeType.PerubahanEstimasi => "Perubahan Estimasi",
        _ => type.ToString()
    };

    public static string ValueChangeStatus(Enums.ValueChangeStatus status) => status switch
    {
        Enums.ValueChangeStatus.Diajukan => "Diajukan",
        Enums.ValueChangeStatus.Disetujui => "Disetujui",
        Enums.ValueChangeStatus.Ditolak => "Ditolak",
        Enums.ValueChangeStatus.Dibatalkan => "Dibatalkan",
        _ => status.ToString()
    };

    public static string BookStatus(Enums.AssetBookStatus status) => status switch
    {
        Enums.AssetBookStatus.Aktif => "Aktif",
        Enums.AssetBookStatus.Dihentikan => "Dihentikan",
        _ => status.ToString()
    };

    public static string ValueEntryType(Enums.ValueEntryType type) => type switch
    {
        Enums.ValueEntryType.Perolehan => "Perolehan",
        Enums.ValueEntryType.SaldoAwal => "Saldo Awal",
        Enums.ValueEntryType.Penyusutan => "Penyusutan",
        Enums.ValueEntryType.PenyesuaianPenyusutan => "Penyesuaian Penyusutan",
        Enums.ValueEntryType.PerbaikanBesar => "Perbaikan Besar",
        Enums.ValueEntryType.KoreksiHargaPerolehan => "Koreksi Harga Perolehan",
        Enums.ValueEntryType.PenurunanNilai => "Penurunan Nilai",
        Enums.ValueEntryType.PerubahanEstimasi => "Perubahan Estimasi",
        Enums.ValueEntryType.Penghapusan => "Penghapusan",
        Enums.ValueEntryType.Pemulihan => "Pemulihan",
        _ => type.ToString()
    };

    public static string OutboxStatus(Enums.AccountingOutboxStatus status) => status switch
    {
        Enums.AccountingOutboxStatus.Pending => "Menunggu Kirim",
        Enums.AccountingOutboxStatus.Held => "Ditahan",
        Enums.AccountingOutboxStatus.Acknowledged => "Diterima Akuntansi",
        Enums.AccountingOutboxStatus.Failed => "Gagal",
        _ => status.ToString()
    };

    public static string AccountingEventType(string? code) => code switch
    {
        AssetAccountingEventCodes.Depreciation => "Penyusutan",
        AssetAccountingEventCodes.Impairment => "Penurunan Nilai",
        AssetAccountingEventCodes.GrantAcquisition => "Perolehan Hibah",
        AssetAccountingEventCodes.Disposal => "Penghapusan",
        AssetAccountingEventCodes.Restoration => "Pemulihan",
        AssetAccountingEventCodes.SubledgerBalance => "Saldo Subledger",
        _ => code ?? string.Empty
    };

    public static string SourceDocumentType(string? type) => type switch
    {
        AssetDepreciationRunService.RunDocumentType => "Proses Penyusutan",
        AssetValueChangeService.DocumentType => "Perubahan Nilai",
        AssetBookService.AssetDocumentType => "Aset",
        AssetSubledgerSnapshotService.DocumentType => "Saldo Subledger",
        _ => type ?? string.Empty
    };
}

public static class AssetValuationPeriod
{
    private static readonly CultureInfo Indonesian = CultureInfo.GetCultureInfo("id-ID");

    public static DateOnly Of(DateOnly date) => new(date.Year, date.Month, 1);

    public static DateOnly Current() => Of(FinanceBusinessDate.Today());

    public static DateOnly Next(DateOnly period) => Of(period).AddMonths(1);

    public static DateOnly OfInstant(DateTime instant) => Of(FinanceBusinessDate.ToDateOnly(instant));

    public static int MonthsBetween(DateOnly fromPeriod, DateOnly toPeriod) =>
        (toPeriod.Year - fromPeriod.Year) * 12 + toPeriod.Month - fromPeriod.Month;

    public static string Format(DateOnly period) => period.ToString("MMMM yyyy", Indonesian);

    public static bool IsFirstOfMonth(DateOnly date) => date.Day == 1;
}

public static class AssetValuationMoney
{
    public static bool HasAtMostTwoDecimals(decimal value) => decimal.Round(value, 2) == value;

    public static decimal Round(decimal value) => decimal.Round(value, 2, MidpointRounding.AwayFromZero);

    public static string Format(decimal value) =>
        "Rp " + value.ToString(decimal.Truncate(value) == value ? "N0" : "N2", CultureInfo.GetCultureInfo("id-ID"));
}
