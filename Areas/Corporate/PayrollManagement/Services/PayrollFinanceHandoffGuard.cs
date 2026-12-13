using System.Text.Json;

namespace QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Services;

/// <summary>
/// Penahan Finance Handoff produksi (PAY-BE-FIX-007), dibuka bersyarat oleh PAY-BE-FIX-047.
///
/// Penahan dipasang saat iuran BPJS dihapus dari Payroll. Iuran sudah kembali (PAY-BE-FIX-043 s.d. 046) dan pemilik memutuskan membuka
/// penahan (K-16, 11 Desember 2026). Aturannya ditetapkan saat run dihitung dan disimpan pada snapshot kebijakan:
/// - <c>Payroll:Policy:BpjsContributionStartDate</c> sudah diisi: run tidak ditahan.
/// - Belum diisi: run ditahan, supaya gaji tidak terkirim tanpa iuran BPJS hanya karena konfigurasi terlewat.
///
/// Penahan bukan satu-satunya pagar: instruksi bayar tetap mensyaratkan run disahkan penuh (dasar PPh dan BPJS lengkap; pengesahan
/// bersyarat tidak cukup), terkunci, dan rekening payroll terverifikasi.
///
/// Run lama tidak terbuka dengan sendirinya: <c>financeHandoffHeld = true</c> dan dua kunci historis (<c>testingModeWithoutBpjs</c>,
/// <c>enableBpjsInPayroll = false</c>) tetap dibaca. Run yang belum disahkan terbuka setelah dihitung ulang; run yang sudah disahkan
/// tetap ditahan.
/// </summary>
public static class PayrollFinanceHandoffGuard
{
    /// <summary>Alasan pada snapshot run yang dihitung sebelum aturan kirim ke Finance dibuka.</summary>
    public const string HoldReasonPendingOwnerDecision = "PENDING_OWNER_DECISION";

    /// <summary>Alasan pada run yang dihitung saat tanggal mulai iuran BPJS belum diisi di konfigurasi.</summary>
    public const string HoldReasonBpjsStartNotConfigured = "BPJS_START_DATE_NOT_CONFIGURED";

    /// <summary>Pesan penolakan pada setiap jalur Finance Handoff produksi untuk run yang ditahan.</summary>
    public const string HeldMessage =
        "Payroll run ini ditahan dari Finance karena dihitung sebelum aturan kirim ke Finance dibuka, atau tanggal mulai potong iuran "
        + "BPJS belum diisi saat dihitung. Bila belum disahkan, kembalikan lalu hitung ulang. Run yang sudah disahkan tetap ditahan.";

    /// <summary>Alasan penahan untuk perhitungan baru; null = tidak ditahan.</summary>
    public static string? HoldReasonForNewCalculation(DateOnly? bpjsContributionStartDate) =>
        bpjsContributionStartDate is null ? HoldReasonBpjsStartNotConfigured : null;

    /// <summary>
    /// True bila snapshot kebijakan run menandai penahan Finance Handoff produksi, baik lewat kunci baru maupun kunci lama pada run
    /// historis. Snapshot kosong atau tidak dapat dibaca = tidak ditahan (perilaku sama dengan sebelumnya).
    /// </summary>
    public static bool IsHeld(string? policySnapshotJson)
    {
        if (string.IsNullOrWhiteSpace(policySnapshotJson)) return false;
        try
        {
            using var document = JsonDocument.Parse(policySnapshotJson);
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object) return false;

            if (root.TryGetProperty("financeHandoffHeld", out var held) && held.ValueKind == JsonValueKind.True) return true;

            // Kunci historis (run yang dihitung saat saklar BPJS nonaktif, 18-20 Nov 2026): tetap ditahan.
            if (root.TryGetProperty("testingModeWithoutBpjs", out var legacyTesting) && legacyTesting.ValueKind == JsonValueKind.True) return true;
            if (root.TryGetProperty("enableBpjsInPayroll", out var legacyEnable) && legacyEnable.ValueKind == JsonValueKind.False) return true;
            return false;
        }
        catch (JsonException)
        {
            return false;
        }
    }

    /// <summary>Alasan penahan untuk tampilan; null = tidak ditahan, termasuk run yang belum dihitung.</summary>
    public static string? ReasonOf(string? policySnapshotJson)
    {
        if (!IsHeld(policySnapshotJson)) return null;
        using var document = JsonDocument.Parse(policySnapshotJson!);
        return document.RootElement.TryGetProperty("financeHandoffHoldReason", out var reason) && reason.ValueKind == JsonValueKind.String
            ? reason.GetString()
            : HoldReasonPendingOwnerDecision;
    }
}
