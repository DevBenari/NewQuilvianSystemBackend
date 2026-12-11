using Microsoft.AspNetCore.Http;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.MasterData.ChartOfAccount.Enums;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.MasterData.ChartOfAccount.Models;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Services;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.MasterData.ChartOfAccount.Services
{
    public partial class AccChartOfAccountService
    {
        public sealed class PerubahanJenisPajak
        {
            public Guid AccountId { get; set; }

            public string AccountCode { get; set; } = string.Empty;

            public AccountTaxType? TaxTypeBefore { get; set; }

            public AccountTaxType? TaxTypeAfter { get; set; }

            public bool Changed => TaxTypeBefore != TaxTypeAfter;
        }

        public PerubahanJenisPajak? PerubahanJenisPajakTerakhir { get; private set; }

        public static string NamaJenisPajak(AccountTaxType? nilai) => nilai switch
        {
            AccountTaxType.Pph21 => "PPh 21",
            AccountTaxType.Pph22 => "PPh 22",
            AccountTaxType.Pph23 => "PPh 23",
            AccountTaxType.Pph4Ayat2 => "PPh 4(2)",
            AccountTaxType.Pph26 => "PPh 26",
            AccountTaxType.Pph25Dan29 => "PPh 25/29 (Badan)",
            AccountTaxType.PpnMasukan => "PPN Masukan",
            AccountTaxType.PpnKeluaran => "PPN Keluaran",
            AccountTaxType.Lainnya => "Pajak Lainnya",
            null => "kosong",
            _ => ((int)nilai.Value).ToString(System.Globalization.CultureInfo.InvariantCulture)
        };

        private static AccountingServiceResult<T>? PeriksaIsianJenisPajak<T>(
            AccountType jenis,
            bool menerimaTransaksi,
            AccountTaxType? jenisPajak)
        {
            if (jenisPajak is null) return null;

            if (!Enum.IsDefined(jenisPajak.Value))
            {
                return AccountingServiceResult<T>.Fail(
                    StatusCodes.Status400BadRequest, "Jenis pajak tidak dikenal.");
            }

            if (jenis is not (AccountType.Asset or AccountType.Liability))
            {
                return AccountingServiceResult<T>.Fail(
                    StatusCodes.Status400BadRequest,
                    "Jenis pajak hanya untuk akun Aset dan Liabilitas.");
            }

            if (!menerimaTransaksi)
            {
                return AccountingServiceResult<T>.Fail(
                    StatusCodes.Status400BadRequest,
                    "Jenis pajak hanya untuk akun yang menerima transaksi.");
            }

            return null;
        }

        private static AccountingServiceResult<T>? PeriksaIndukBertandaPajak<T>(AccChartOfAccount? induk)
        {
            if (induk?.TaxType is null) return null;

            return AccountingServiceResult<T>.Fail(
                StatusCodes.Status409Conflict,
                $"Akun {induk.AccountCode} bertanda jenis pajak {NamaJenisPajak(induk.TaxType)}, sehingga tidak dapat diberi akun turunan. Kosongkan jenis pajaknya lebih dahulu.");
        }
    }
}
