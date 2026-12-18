using System.Security.Cryptography;
using Microsoft.AspNetCore.DataProtection;

namespace QuilvianSystemBackend.Shared.HumanResource.Helpers
{
    /// <summary>Tujuan enkripsi. Teks yang dilindungi untuk satu tujuan tidak dapat dibuka dengan tujuan lain.</summary>
    public static class SensitiveTextPurposes
    {
        public const string ClinicalRecord = "HR.OccupationalHealth.Clinical.v1";
        public const string Whistleblower = "HR.EmployeeRelation.Whistleblower.v1";
    }

    /// <summary>Pelindung teks rahasia modul SDM: catatan klinis K3RS dan isi laporan whistleblower.</summary>
    public interface ISensitiveTextProtector
    {
        /// <summary>
        /// Enkripsi teks. Kosong menjadi <c>null</c>. Bila enkripsi gagal, galat diteruskan sehingga data TIDAK tersimpan
        /// sebagai teks biasa.
        /// </summary>
        /// <param name="maxStoredLength">Panjang kolom tujuan; teks yang hasilnya lebih panjang ditolak dengan pesan jelas.</param>
        string? Protect(string purpose, string? plainText, int maxStoredLength = int.MaxValue);

        /// <summary>Buka teks. Teks lama yang tersimpan tanpa enkripsi dikembalikan apa adanya.</summary>
        string? Unprotect(string purpose, string? storedText);
    }

    /// <summary>
    /// Pelindung teks memakai ASP.NET Core Data Protection yang sudah dipasang aplikasi (PLAN-REPAIR-051 M1).
    /// </summary>
    /// <remarks>
    /// Menggantikan <c>AesClinicalEncryptionHelper</c>: kunci 31 byte di kode membuat AES selalu gagal dan catatan klinis
    /// tersimpan sebagai teks biasa. Kunci kini dikelola aplikasi di folder <c>DataProtection:KeysPath</c>; folder itu wajib
    /// ikut cadangan, karena tanpa kuncinya catatan lama tidak dapat dibuka.
    /// </remarks>
    public sealed class SensitiveTextProtector : ISensitiveTextProtector
    {
        public const string StoredPrefix = "DP1:";
        public const string UnreadableText = "[Data terenkripsi ini tidak dapat dibuka. Hubungi admin TI.]";

        private readonly IDataProtectionProvider _provider;

        public SensitiveTextProtector(IDataProtectionProvider provider)
        {
            _provider = provider ?? throw new ArgumentNullException(nameof(provider));
        }

        public string? Protect(string purpose, string? plainText, int maxStoredLength = int.MaxValue)
        {
            if (string.IsNullOrWhiteSpace(plainText))
            {
                return null;
            }

            var stored = StoredPrefix + _provider.CreateProtector(purpose).Protect(plainText.Trim());
            if (stored.Length > maxStoredLength)
            {
                throw new InvalidOperationException("Catatan rahasia terlalu panjang untuk disimpan. Ringkas isinya lalu simpan kembali.");
            }

            return stored;
        }

        public string? Unprotect(string purpose, string? storedText)
        {
            if (string.IsNullOrEmpty(storedText) || !storedText.StartsWith(StoredPrefix, StringComparison.Ordinal))
            {
                return storedText;
            }

            try
            {
                return _provider.CreateProtector(purpose).Unprotect(storedText[StoredPrefix.Length..]);
            }
            catch (CryptographicException)
            {
                return UnreadableText;
            }
        }
    }

    /// <summary>Pintasan untuk catatan klinis K3RS; kolom tujuannya 4.000 karakter.</summary>
    public static class ClinicalTextProtectorExtensions
    {
        public const int ClinicalColumnLength = 4000;

        public static string? ProtectClinical(this ISensitiveTextProtector protector, string? plainText) =>
            protector.Protect(SensitiveTextPurposes.ClinicalRecord, plainText, ClinicalColumnLength);

        public static string? UnprotectClinical(this ISensitiveTextProtector protector, string? storedText) =>
            protector.Unprotect(SensitiveTextPurposes.ClinicalRecord, storedText);
    }
}
