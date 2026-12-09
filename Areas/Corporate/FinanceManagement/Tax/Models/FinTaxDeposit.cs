using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.MasterData.ChartOfAccount.Enums;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.MasterData.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;
using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Tax.Models;

/// <summary>
/// Register setoran pajak: satu baris = satu setoran ber-NTPN untuk satu jenis setoran dan satu
/// masa pajak (FIN-DES-151, FIN-DEC-295). Kontrak kolom: data-dictionary.md bagian Y.1.
/// </summary>
/// <remarks>
/// Setoran tidak pernah diubah atau dihapus (FIN-DES-153). Setoran keliru dibatalkan memakai kolom
/// batal <see cref="IdentityModel"/> (<c>IsCancel</c>, <c>CancelDateTime</c>, <c>CancelBy</c>)
/// ditambah <see cref="CancelReason"/>, lalu petugas mencatat setoran baru. Tidak ada kolom
/// <c>Status</c> tersendiri (02-backend-architecture.md Y.8). Status setor per jenis × masa
/// diturunkan saat dibaca (FIN-DES-156), tidak disimpan di sini.
/// </remarks>
[Table("FinTaxDeposit", Schema = "public")]
public sealed class FinTaxDeposit : IdentityModel
{
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Nomor setoran dari NumberSeriesAllocator kunci <c>FIN_TAX_DEPOSIT</c>, awalan <c>SPJ</c>,
    /// reset harian, empat digit (FIN-DES-155). Unik.
    /// </summary>
    [Required, MaxLength(30)] public string DepositNumber { get; set; } = string.Empty;

    /// <summary>
    /// Badan hukum pemilik kewajiban pajak. Diisi server dari badan hukum utama
    /// (AccountingLegalEntityGuard); tidak pernah diterima dari klien (FIN-DES-151).
    /// </summary>
    public Guid LegalEntityId { get; set; }
    public MstLegalEntity? LegalEntity { get; set; }

    /// <summary>Salah satu kode <see cref="FinTaxDepositTypes"/> (FIN-DES-152, FIN-VAL-331).</summary>
    [Required, MaxLength(10)] public string DepositTaxType { get; set; } = string.Empty;

    /// <summary>Tahun masa pajak, 2000–2100 (FIN-VAL-332).</summary>
    public int TaxPeriodYear { get; set; }

    /// <summary>Bulan masa pajak, 1–12 (FIN-VAL-332).</summary>
    public short TaxPeriodMonth { get; set; }

    /// <summary>
    /// Tanggal setor (WIB). Service menjaga: tidak mendahului hari pertama masa dan tidak melewati
    /// hari ini (FIN-VAL-333, FIN-VAL-334).
    /// </summary>
    public DateOnly DepositDate { get; set; }

    /// <summary>
    /// Nomor Transaksi Penerimaan Negara. Disimpan huruf besar tanpa spasi; service menjaga
    /// 16 karakter huruf/angka (FIN-VAL-335). Anti-ganda per badan hukum × jenis × masa di antara
    /// setoran aktif (FIN-DES-154, FIN-VAL-339).
    /// </summary>
    [Required, MaxLength(50)] public string Ntpn { get; set; } = string.Empty;

    /// <summary>Nominal setoran, &gt; 0, rupiah penuh tanpa sen (FIN-VAL-336).</summary>
    public decimal Amount { get; set; }

    /// <summary>Rekening bank asal pembayaran; harus aktif saat dicatat (FIN-VAL-337).</summary>
    public Guid SourceBankAccountId { get; set; }
    public MstBankAccount? SourceBankAccount { get; set; }

    /// <summary>Keterangan bebas, paling panjang 500 karakter (FIN-VAL-343).</summary>
    [MaxLength(500)] public string? Notes { get; set; }

    /// <summary>
    /// Alasan pembatalan, 10–500 karakter (FIN-VAL-340). Wajib terisi bila <c>IsCancel = true</c>
    /// (FIN-VAL-344, dijaga check constraint).
    /// </summary>
    [MaxLength(500)] public string? CancelReason { get; set; }

    /// <summary>Token konkurensi; diganti setiap perubahan. Pembatalan wajib membawa expectedRowVersion (FIN-VAL-342).</summary>
    public Guid RowVersion { get; set; } = Guid.NewGuid();
}

/// <summary>
/// Delapan jenis setoran pajak (FIN-DES-152, A-FIN-PJK-08) beserta label tampilan dan pemetaannya ke
/// jenis pajak antarmuka Accounting (<see cref="AccountTaxType"/>, Lampiran A ACC-XMOD-0.8).
/// </summary>
/// <remarks>
/// PPh 22 tidak berlaku (FIN-DEC-302) dan PPN Masukan tidak pernah disetor rumah sakit (FIN-DEC-306),
/// sehingga keduanya tidak menjadi jenis setoran. PPh 25 dan PPh 29 dipisah di register walaupun di
/// antarmuka keduanya satu jenis (<see cref="AccountTaxType.Pph25Dan29"/>).
/// Nilai kode harus sama persis dengan check constraint <c>CK_FinTaxDeposit_DepositTaxType</c>.
/// </remarks>
public static class FinTaxDepositTypes
{
    public const string Pph21 = "PPH21";
    public const string Pph23 = "PPH23";
    public const string Pph4Ayat2 = "PPH4_2";
    public const string Pph26 = "PPH26";
    public const string Pph25 = "PPH25";
    public const string Pph29 = "PPH29";
    public const string Ppn = "PPN";
    public const string Other = "OTHER";

    /// <summary>Urutan tampilan resmi; juga urutan pada check constraint.</summary>
    public static readonly IReadOnlyList<string> Ordered =
        [Pph21, Pph23, Pph4Ayat2, Pph26, Pph25, Pph29, Ppn, Other];

    public static readonly IReadOnlySet<string> All =
        new HashSet<string>(Ordered, StringComparer.Ordinal);

    private static readonly IReadOnlyDictionary<string, string> Labels =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [Pph21] = "PPh 21",
            [Pph23] = "PPh 23",
            [Pph4Ayat2] = "PPh 4(2)",
            [Pph26] = "PPh 26",
            [Pph25] = "PPh 25",
            [Pph29] = "PPh 29",
            [Ppn] = "PPN",
            [Other] = "Pajak Lainnya",
        };

    private static readonly IReadOnlyDictionary<string, AccountTaxType> InterfaceTaxTypes =
        new Dictionary<string, AccountTaxType>(StringComparer.Ordinal)
        {
            [Pph21] = AccountTaxType.Pph21,
            [Pph23] = AccountTaxType.Pph23,
            [Pph4Ayat2] = AccountTaxType.Pph4Ayat2,
            [Pph26] = AccountTaxType.Pph26,
            [Pph25] = AccountTaxType.Pph25Dan29,
            [Pph29] = AccountTaxType.Pph25Dan29,
            [Ppn] = AccountTaxType.PpnKeluaran,
            [Other] = AccountTaxType.Lainnya,
        };

    /// <summary>Kode dikenal persis (peka huruf besar; kode disimpan huruf besar).</summary>
    public static bool IsKnown(string? code) => code is not null && All.Contains(code);

    /// <summary>Label tampilan, mis. <c>PPH4_2</c> → "PPh 4(2)". Kode tak dikenal dikembalikan apa adanya.</summary>
    public static string GetLabel(string code) =>
        Labels.TryGetValue(code, out var label) ? label : code;

    /// <summary>
    /// Jenis pajak antarmuka Accounting untuk kode setoran (FIN-DES-152):
    /// PPH21→1, PPH23→3, PPH4_2→4, PPH26→5, PPH25/PPH29→6, PPN→8, OTHER→9.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">Kode tidak termasuk delapan jenis setoran.</exception>
    public static AccountTaxType ToInterfaceTaxType(string code) =>
        InterfaceTaxTypes.TryGetValue(code, out var taxType)
            ? taxType
            : throw new ArgumentOutOfRangeException(nameof(code), code, "Jenis setoran pajak tidak dikenal.");
}
