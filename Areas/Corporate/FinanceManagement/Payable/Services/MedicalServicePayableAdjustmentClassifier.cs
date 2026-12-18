using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Dtos;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Models;

namespace QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Services;

/// <summary>
/// Klasifikasi pengecualian penyesuaian utang jasa medis (BE-FIN-ADJ-002, R-2, keputusan pemilik 18 Desember 2026).
/// Satu fungsi murni yang dipakai di TIGA titik supaya tidak ada tiga aturan yang berbeda:
/// (1) saat permohonan terbentuk (persetujuan koreksi Medical Fee), (2) saat daftar ditampilkan, (3) saat Finance menyetujui.
/// Kode adalah keadaan turunan dari saldo utang saat itu — bukan status persetujuan baru dan bukan kolom.
///
/// Aturan (hanya penyesuaian DEBIT, yaitu pengurangan utang; pemanggil menyaring REQUESTED):
/// <list type="number">
/// <item><c>PAYABLE_ALREADY_PAID</c>: sisa utang 0 dan sudah ada pembayaran (utang lunas).</item>
/// <item><c>REDUCTION_EXCEEDS_OUTSTANDING</c>: nilai pengurangan melebihi sisa utang (sebagian jasa sudah dibayar).</item>
/// <item><c>FULL_CANCELLATION_REQUIRED</c>: pengurangan sama dengan sisa utang dan utang belum pernah dibayar; satu-satunya
/// jalan sah adalah pembatalan penuh terkendali, yang belum tersedia (menunggu kontrak Accounting, DR-4).</item>
/// </list>
/// Pengurangan yang sama dengan sisa utang pada utang yang SUDAH pernah dibayar sebagian sah (utang menjadi lunas) dan bukan pengecualian.
/// Penyesuaian CREDIT (menambah utang) tidak pernah menjadi pengecualian. Utang CANCELLED tidak dinilai (ditolak terpisah).
/// </summary>
public static class MedicalServicePayableAdjustmentClassifier
{
    /// <summary>Kode pengecualian, atau null bila penyesuaian dapat diputuskan secara normal.</summary>
    public static string? Classify(
        string direction, decimal amount, string payableStatus, decimal outstandingAmount, decimal paidAmount)
    {
        if (direction != FinPayableAdjustmentDirections.Debit) return null;
        if (payableStatus == FinMedicalServicePayableStatuses.Cancelled) return null;

        if (outstandingAmount == 0m && paidAmount > 0m)
            return MedicalServicePayableAdjustmentExceptionCodes.PayableAlreadyPaid;
        if (amount > outstandingAmount)
            return MedicalServicePayableAdjustmentExceptionCodes.ReductionExceedsOutstanding;
        if (amount == outstandingAmount && paidAmount == 0m)
            return MedicalServicePayableAdjustmentExceptionCodes.FullCancellationRequired;
        return null;
    }

    /// <summary>Pesan untuk petugas; tidak memuat identitas penerima.</summary>
    public static string BuildMessage(string code, decimal amount, decimal outstandingAmount) => code switch
    {
        MedicalServicePayableAdjustmentExceptionCodes.PayableAlreadyPaid =>
            "Utang jasa medis ini sudah lunas dibayar sehingga tidak dapat dikurangi. Tidak diposting, tidak membuat saldo negatif, " +
            "dan tidak membuat piutang otomatis. Tolak permohonan ini; nilai jasa di Medical Fee sudah berubah, jadi selisihnya perlu ditindaklanjuti bersama Medical Fee (pembalikan koreksi belum tersedia).",
        MedicalServicePayableAdjustmentExceptionCodes.ReductionExceedsOutstanding =>
            $"Pengurangan Rp {amount:N0} melebihi sisa utang saat ini (Rp {outstandingAmount:N0}); sebagian jasa sudah dibayar. " +
            "Tidak diposting sebagian dan tidak membuat saldo negatif atau piutang otomatis. Tolak permohonan ini; nilai jasa di Medical Fee sudah berubah, jadi selisihnya perlu ditindaklanjuti bersama Medical Fee (pembalikan koreksi belum tersedia).",
        MedicalServicePayableAdjustmentExceptionCodes.FullCancellationRequired =>
            "Pengurangan ini menghabiskan seluruh utang yang belum pernah dibayar, sehingga yang dibutuhkan adalah pembatalan utang penuh. " +
            "Pembatalan utang jasa medis belum tersedia (menunggu kontrak pembalikan Accounting). Tolak permohonan ini; nilai jasa di Medical Fee sudah berubah, jadi selisihnya perlu ditindaklanjuti bersama Medical Fee (pembalikan koreksi belum tersedia).",
        _ => "Penyesuaian ini memerlukan penanganan khusus Finance."
    };
}
