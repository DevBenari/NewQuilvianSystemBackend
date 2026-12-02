using System.Security.Cryptography;

namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Services
{
    /// <summary>
    /// Arsip berkas PDF versi dokumen hasil pasien di penyimpanan <b>privat</b>
    /// (<c>FileStorage:PrivateRootPath</c>; 34.10 no. 6; <c>BE-LAB-106</c>).
    ///
    /// <para>
    /// Pola <c>RadOrderImageService.TryResolvePrivateRoot</c> (<c>CAP-P34-11</c>) disalin, bukan
    /// diangkat — layanan bersama adalah <c>LAB-COORD-019</c>. Folder privat yang berada di dalam folder
    /// publik ditolak, supaya berkas hasil pasien tidak pernah terlayani tanpa login.
    /// </para>
    ///
    /// <para>
    /// Jalur yang disimpan selalu <b>relatif</b>: <c>lab-patient-results/{yyyy}/{MM}/{guid}.pdf</c> — tanpa
    /// nama pasien, tanpa nomor order. Membaca menolak jalur yang keluar dari folder privat.
    /// </para>
    /// </summary>
    public sealed class LabPatientResultFileStore
    {
        private const string FolderName = "lab-patient-results";

        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _environment;

        public LabPatientResultFileStore(IConfiguration configuration, IWebHostEnvironment environment)
        {
            _configuration = configuration;
            _environment = environment;
        }

        /// <summary>
        /// Menulis satu berkas baru. <see cref="InvalidOperationException"/> bila penyimpanan privat tidak
        /// dikonfigurasi atau salah konfigurasi. Pemanggil wajib <see cref="Delete"/> bila commit gagal.
        /// </summary>
        public async Task<LabPatientResultStoredFile> SaveAsync(
            byte[] content,
            DateTime issuedAtUtc,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(content);

            var root = ResolvePrivateRoot();
            var relative = string.Join('/', FolderName, issuedAtUtc.ToString("yyyy"), issuedAtUtc.ToString("MM"), $"{Guid.NewGuid():N}.pdf");
            var physical = Physical(root, relative);

            Directory.CreateDirectory(Path.GetDirectoryName(physical)!);

            // CreateNew: jalur ber-GUID baru tidak pernah menimpa arsip yang ada.
            await using (var stream = new FileStream(physical, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                await stream.WriteAsync(content, cancellationToken);
            }

            return new LabPatientResultStoredFile(
                relative,
                Convert.ToHexString(SHA256.HashData(content)).ToLowerInvariant(),
                content.LongLength);
        }

        /// <summary>Isi berkas arsip. <see cref="FileNotFoundException"/> bila berkas hilang.</summary>
        public async Task<byte[]> ReadAsync(string relativePath, CancellationToken cancellationToken = default)
        {
            var physical = Physical(ResolvePrivateRoot(), relativePath);

            if (!File.Exists(physical))
            {
                throw new FileNotFoundException("Berkas dokumen hasil tidak ditemukan di penyimpanan.");
            }

            return await File.ReadAllBytesAsync(physical, cancellationToken);
        }

        /// <summary>Menghapus berkas yang gagal tercatat. Kegagalan hapus tidak dilempar.</summary>
        public void Delete(string relativePath)
        {
            try
            {
                var physical = Physical(ResolvePrivateRoot(), relativePath);
                if (File.Exists(physical)) File.Delete(physical);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException)
            {
                // Berkas yatim tanpa baris versi tidak pernah dilayani; kegagalan hapus tidak boleh
                // menutupi galat aslinya.
            }
        }

        private static string Physical(string root, string relativePath)
        {
            var physical = Path.GetFullPath(Path.Combine(root, relativePath.Replace('/', Path.DirectorySeparatorChar)));

            if (!physical.StartsWith(root, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Jalur berkas dokumen hasil tidak sah.");
            }

            return physical;
        }

        private string ResolvePrivateRoot()
        {
            var configured = _configuration["FileStorage:PrivateRootPath"];

            if (string.IsNullOrWhiteSpace(configured))
            {
                throw new InvalidOperationException(
                    "Penyimpanan dokumen hasil belum dikonfigurasi (FileStorage:PrivateRootPath).");
            }

            var privateRoot = AbsoluteWithSeparator(configured);

            var publicCandidates = new List<string>
            {
                AbsoluteWithSeparator(string.IsNullOrWhiteSpace(_environment.WebRootPath)
                    ? Path.Combine(_environment.ContentRootPath, "wwwroot")
                    : _environment.WebRootPath)
            };

            var publicRoot = _configuration["FileStorage:UploadRootPath"];
            if (!string.IsNullOrWhiteSpace(publicRoot)) publicCandidates.Add(AbsoluteWithSeparator(publicRoot));

            if (publicCandidates.Any(p => privateRoot.StartsWith(p, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException(
                    "Penyimpanan dokumen hasil salah konfigurasi: folder privat berada di dalam folder publik.");
            }

            return privateRoot;
        }

        private string AbsoluteWithSeparator(string path)
        {
            var full = Path.GetFullPath(Path.IsPathRooted(path) ? path : Path.Combine(_environment.ContentRootPath, path));
            return full.EndsWith(Path.DirectorySeparatorChar) ? full : full + Path.DirectorySeparatorChar;
        }
    }

    /// <summary>Hasil simpan arsip: jalur relatif, SHA-256 (heksadesimal huruf kecil), ukuran.</summary>
    public sealed record LabPatientResultStoredFile(string RelativePath, string Sha256, long SizeBytes);
}
