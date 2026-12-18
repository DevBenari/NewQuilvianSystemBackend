namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Services;

/// <summary>
/// Satu pelanggaran aturan isian Jumlah atau Harga Perkiraan. Service pemanggil mengubahnya menjadi exception
/// area-nya sendiri, sehingga jawaban tetap 422 dengan <c>errors.code</c> dan <c>errors.lineNo</c>.
/// </summary>
/// <param name="Code">Kode aturan, misalnya <c>PBJ-VAL-013</c>.</param>
/// <param name="Message">Pesan bagi pengguna, sudah memuat nomor baris bila ada.</param>
/// <param name="LineNo">Nomor baris; <c>null</c> untuk total dokumen.</param>
public sealed record LineValueViolation(string Code, string Message, int? LineNo);

/// <summary>
/// Aturan isian Jumlah dan Harga Perkiraan pada baris Pengadaan (<c>PBJ-DEC-154</c>, <c>PBJ-PP-VAL</c> 1.5
/// bagian 1.1): desimal Jumlah mengikuti satuan (<c>PBJ-VAL-003</c>), paling banyak 4 desimal
/// (<c>PBJ-VAL-013</c>), Harga dalam Rupiah penuh (<c>PBJ-VAL-014</c>), dan setiap nilai muat di kolom
/// penyimpanan (<c>PBJ-VAL-015</c>). Tidak ada batas bisnis; server tidak pernah membulatkan angka yang diisi.
/// </summary>
/// <remarks>
/// <para>
/// Contoh: MRI 1 unit × Rp 25.000.000.000 diterima. Kapas 0,1250 kg dihitung 3 desimal (nol di belakang
/// dibuang) dan diterima; 0,12345 kg ditolak <c>PBJ-VAL-013</c>. Kursi roda 1,5 unit ditolak
/// <c>PBJ-VAL-003</c> karena satuan unit tidak boleh pecahan. Harga Rp 12.500,50 ditolak <c>PBJ-VAL-014</c>.
/// </para>
/// <para>
/// Urutan pemanggilan per baris mengikuti kontrak: <see cref="CheckQuantity"/> sesudah pemeriksaan Jumlah
/// positif (<c>PBJ-VAL-002</c>), <see cref="CheckUnitPrice"/> sesudah pemeriksaan Harga tidak negatif
/// (<c>PBJ-VAL-004</c>), lalu <see cref="CheckLineAmount"/>. Sesudah semua baris lolos, total dokumen
/// diperiksa dengan <see cref="CheckDocumentTotal"/>.
/// </para>
/// </remarks>
public static class ProcurementLineValueRules
{
    /// <summary>Kapasitas <c>numeric(18,4)</c>: 14 digit bulat dan 4 desimal.</summary>
    public const decimal MaxQuantity = 99_999_999_999_999.9999m;

    /// <summary>Kapasitas <c>numeric(18,2)</c> untuk harga Rupiah penuh: 16 digit tanpa sen.</summary>
    public const decimal MaxUnitPrice = 9_999_999_999_999_999m;

    /// <summary>Kapasitas <c>numeric(18,2)</c> untuk nilai baris dan total dokumen.</summary>
    public const decimal MaxAmount = 9_999_999_999_999_999.99m;

    public const string FractionCode = "PBJ-VAL-003";
    public const string QuantityScaleCode = "PBJ-VAL-013";
    public const string WholeRupiahCode = "PBJ-VAL-014";
    public const string CapacityCode = "PBJ-VAL-015";

    private const int MaxQuantityDecimals = 4;

    // 10^0 .. 10^-4. Sisa bagi decimal bersifat pasti (tanpa pembulatan) dan tidak meluap untuk nilai sebesar apa pun.
    private static readonly decimal[] DecimalSteps = { 1m, 0.1m, 0.01m, 0.001m, 0.0001m };

    /// <summary>
    /// <c>PBJ-VAL-003</c> lalu <c>PBJ-VAL-013</c>: pecahan hanya untuk satuan yang membolehkan, dan paling banyak
    /// 4 desimal. Dipanggil sesudah Jumlah dipastikan positif (atau tidak negatif pada cek stok).
    /// </summary>
    public static LineValueViolation? CheckQuantity(int lineNo, decimal quantity, bool isDecimalAllowed, string measurementName)
    {
        var decimals = CountDecimals(quantity);
        if (decimals > 0 && !isDecimalAllowed)
            return new LineValueViolation(FractionCode, $"Baris {lineNo}: satuan {measurementName} tidak boleh pecahan.", lineNo);
        if (decimals > MaxQuantityDecimals)
            return new LineValueViolation(QuantityScaleCode, $"Baris {lineNo}: jumlah paling banyak 4 angka di belakang koma.", lineNo);
        return null;
    }

    /// <summary><c>PBJ-VAL-014</c>: Harga Perkiraan dalam Rupiah penuh, tanpa sen.</summary>
    public static LineValueViolation? CheckUnitPrice(int lineNo, decimal unitPrice) =>
        CountDecimals(unitPrice) > 0
            ? new LineValueViolation(WholeRupiahCode, $"Baris {lineNo}: harga perkiraan harus dalam Rupiah penuh, tanpa sen.", lineNo)
            : null;

    /// <summary><c>PBJ-VAL-015</c> untuk Jumlah saja. Dipakai cek stok, yang tidak punya harga.</summary>
    public static LineValueViolation? CheckQuantityCapacity(int lineNo, decimal quantity) =>
        Math.Abs(quantity) > MaxQuantity
            ? new LineValueViolation(
                CapacityCode,
                $"Baris {lineNo}: jumlah melebihi batas yang dapat disimpan (paling besar 99.999.999.999.999,9999).",
                lineNo)
            : null;

    /// <summary>
    /// <c>PBJ-VAL-015</c> berurutan untuk Jumlah, Harga, lalu nilai baris. Nilai baris dihitung tanpa luapan:
    /// bila Harga &gt; batas ÷ Jumlah, baris ditolak tanpa mengalikan; bila lolos, hasil
    /// <c>Math.Round(q × p, 2, AwayFromZero)</c> dibandingkan lagi dengan batas karena pembulatan dapat
    /// menaikkan nilai tepat di ambang.
    /// </summary>
    /// <param name="amount">Nilai baris bila lolos; 0 bila ditolak.</param>
    public static LineValueViolation? CheckLineAmount(int lineNo, decimal quantity, decimal unitPrice, out decimal amount)
    {
        amount = 0;
        var violation = CheckQuantityCapacity(lineNo, quantity);
        if (violation != null) return violation;
        if (Math.Abs(unitPrice) > MaxUnitPrice)
            return new LineValueViolation(
                CapacityCode,
                $"Baris {lineNo}: harga perkiraan melebihi batas yang dapat disimpan (paling besar Rp 9.999.999.999.999.999).",
                lineNo);

        if (quantity == 0 || unitPrice == 0) return null;
        // Jumlah ≤ 1 tidak dapat membuat nilai baris melebihi Harga, dan pembagian dengan Jumlah sangat kecil
        // justru dapat meluap. Karena itu pembagian hanya dipakai bila Jumlah > 1.
        var tooLarge = Math.Abs(quantity) > 1 && Math.Abs(unitPrice) > MaxAmount / Math.Abs(quantity);
        if (!tooLarge)
        {
            amount = Math.Round(quantity * unitPrice, 2, MidpointRounding.AwayFromZero);
            tooLarge = Math.Abs(amount) > MaxAmount;
        }

        if (!tooLarge) return null;
        amount = 0;
        return new LineValueViolation(
            CapacityCode,
            $"Baris {lineNo}: nilai baris (jumlah × harga) melebihi batas yang dapat disimpan. Pecah menjadi beberapa baris atau dokumen.",
            lineNo);
    }

    /// <summary><c>PBJ-VAL-015</c> untuk total dokumen, dijumlahkan dari nilai baris yang sudah lolos.</summary>
    public static LineValueViolation? CheckDocumentTotal(decimal total) =>
        Math.Abs(total) > MaxAmount
            ? new LineValueViolation(
                CapacityCode,
                "Total dokumen melebihi batas yang dapat disimpan (paling besar Rp 9.999.999.999.999.999,99). Pecah menjadi beberapa dokumen.",
                null)
            : null;

    /// <summary>
    /// Banyaknya desimal setelah nol di belakang dibuang, dihitung tanpa membulatkan. Nilai di atas 4 dilaporkan
    /// sebagai 5 (cukup untuk membedakan "lebih dari 4"). Contoh: 0,1250 → 3; 2,0000 → 0; 0,12345 → 5.
    /// </summary>
    private static int CountDecimals(decimal value)
    {
        for (var places = 0; places < DecimalSteps.Length; places++)
        {
            if (value % DecimalSteps[places] == 0) return places;
        }

        return DecimalSteps.Length;
    }
}
