using System.Text;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.FileProviders;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Services;

namespace QuilvianSystemBackend.Tests.HumanResource;

// PLAN-REPAIR-027 M1: unggah bukti/lampiran workflow pada sistem berkas nyata. Dulu File.Move dijalankan selagi berkas
// sementara (FileShare.None) masih terbuka, sehingga di Windows setiap unggahan gagal 500 "being used by another process".
public sealed class WorkflowFileStorageServiceTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "qv-wfstorage-" + Guid.NewGuid().ToString("N"));

    public WorkflowFileStorageServiceTests() => Directory.CreateDirectory(_root);

    public void Dispose()
    {
        try { Directory.Delete(_root, recursive: true); } catch (IOException) { } catch (UnauthorizedAccessException) { }
    }

    private WorkflowFileStorageService Layanan() =>
        new(new LingkunganWebUji { WebRootPath = _root, ContentRootPath = _root }, new ConfigurationBuilder().AddInMemoryCollection().Build());

    private static FormFile Berkas(string nama, string isi)
    {
        var bytes = Encoding.UTF8.GetBytes(isi);
        return new FormFile(new MemoryStream(bytes), 0, bytes.Length, "file", nama)
        {
            Headers = new HeaderDictionary(),
            ContentType = "application/pdf",
        };
    }

    [Fact]
    public async Task Unggahan_tersimpan_utuh_tanpa_berkas_sementara_tersisa()
    {
        var hasil = await Layanan().SaveAsync(Guid.NewGuid(), Berkas("surat-keterangan.pdf", "%PDF-1.4 bukti koreksi presensi"));

        Assert.True(hasil.Success, hasil.Message);
        var path = Path.Combine(_root, hasil.Data!.RelativePath.Replace('/', Path.DirectorySeparatorChar));
        Assert.True(File.Exists(path), $"Berkas tidak ditemukan: {path}");
        Assert.Equal("%PDF-1.4 bukti koreksi presensi", await File.ReadAllTextAsync(path));
        Assert.Equal(Encoding.UTF8.GetByteCount("%PDF-1.4 bukti koreksi presensi"), hasil.Data.FileSizeBytes);
        Assert.Empty(Directory.GetFiles(_root, "*.tmp", SearchOption.AllDirectories));

        // Unggahan kedua pada instance workflow yang sama juga berhasil (folder sudah ada).
        var kedua = await Layanan().SaveAsync(Guid.NewGuid(), Berkas("foto.pdf", "kedua"));
        Assert.True(kedua.Success, kedua.Message);
    }

    private sealed class LingkunganWebUji : IWebHostEnvironment
    {
        public string WebRootPath { get; set; } = string.Empty;
        public IFileProvider WebRootFileProvider { get; set; } = new NullFileProvider();
        public string ApplicationName { get; set; } = "Uji";
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
        public string ContentRootPath { get; set; } = string.Empty;
        public string EnvironmentName { get; set; } = "Development";
    }
}
