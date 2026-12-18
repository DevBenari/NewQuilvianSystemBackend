using QuilvianSystemBackend.Responses;
using Xunit;

namespace QuilvianSystemBackend.HumanResourceTests;

/// <summary>PLAN-REPAIR-039 T3: kode aturan internal tidak sampai ke pengguna, isi kalimat tidak berubah.</summary>
public sealed class UserMessageSanitizerTests
{
    [Theory]
    // Kode dalam kurung di akhir kalimat
    [InlineData("NIK sudah terdaftar (VR-REC-02).", "NIK sudah terdaftar.")]
    [InlineData("Kuota penuh (VR-REC-12, HRD-DEC-077).", "Kuota penuh.")]
    [InlineData("Alasan minimal 15 karakter (VR-ATT-18 / HRD-DEC-108).", "Alasan minimal 15 karakter.")]
    [InlineData("Alasan penolakan wajib minimal 15 karakter (PAY-B7, VR-PAY-16).", "Alasan penolakan wajib minimal 15 karakter.")]
    [InlineData("Pegawai lulus otomatis (HRD-DEC-085 butir 9).", "Pegawai lulus otomatis.")]
    [InlineData("Riwayat tidak dapat dihapus (HRD-DEC-048 / FIN-HRD-04-BE-010).", "Riwayat tidak dapat dihapus.")]
    // Awalan
    [InlineData("VR-ONB-35: Keputusan hanya untuk kontrak aktif.", "Keputusan hanya untuk kontrak aktif.")]
    [InlineData("VR-SCH-02 (B2): Pegawai Tono sedang cuti pada 14-12-2026.", "Pegawai Tono sedang cuti pada 14-12-2026.")]
    [InlineData("[VR-HRS-15] Ukuran berkas melebihi batas maksimal 5MB", "Ukuran berkas melebihi batas maksimal 5MB")]
    // Kode bercampur teks di dalam kurung: teksnya dipertahankan
    [InlineData("Saldo bawaan +3,0 hari (Kedaluwarsa 30 Juni 2027, HRD-DEC-110).", "Saldo bawaan +3,0 hari (Kedaluwarsa 30 Juni 2027).")]
    [InlineData("Dilarang menyetujui sendiri (VR-HRS-08 Anti-Self-Approval Enforced).", "Dilarang menyetujui sendiri (Anti-Self-Approval Enforced).")]
    [InlineData("Konversi otomatis (HRD-DEC-216: Incomplete diubah menjadi Absent)", "Konversi otomatis (Incomplete diubah menjadi Absent)")]
    // Di tengah kalimat
    [InlineData("SP 2 mensyaratkan SP 1 aktif sesuai aturan VR-EMP-08, kecuali pelanggaran berat.", "SP 2 mensyaratkan SP 1 aktif, kecuali pelanggaran berat.")]
    [InlineData("Uang muka melebihi 80% dari pagu (8.000.000 IDR) sesuai aturan VR-TRV-02 & HRD-DEC-189", "Uang muka melebihi 80% dari pagu (8.000.000 IDR)")]
    [InlineData("Pelanggaran Tata Kelola (VR-WF-02 / HRD-DEC-183): Pemohon dilarang menyetujui sendiri.", "Pelanggaran Tata Kelola: Pemohon dilarang menyetujui sendiri.")]
    public void Kode_Aturan_Dibuang_Dan_Kalimat_Tetap_Utuh(string asal, string harapan)
        => Assert.Equal(harapan, UserMessageSanitizer.Clean(asal));

    [Theory]
    [InlineData("Data berhasil disimpan.")]
    [InlineData("  Spasi  ganda dan ( kurung ) biasa tidak disentuh .")]
    [InlineData("Nomor OFR-20261214-0001 sudah dipakai oleh EMP-RSMMC-00064.")]
    [InlineData("Bed ICU-B3 penuh; pindahkan ke VIP-B12.")]
    [InlineData("Cuti LV-2026-000123 (SK-RSMMC-20261214-0001) tidak ditemukan.")]
    public void Pesan_Tanpa_Kode_Aturan_Tidak_Berubah(string pesan)
        => Assert.Equal(pesan, UserMessageSanitizer.Clean(pesan));

    [Fact]
    public void Pesan_Kosong_Dan_Pesan_Yang_Hanya_Kode_Tetap_Aman()
    {
        Assert.Equal(string.Empty, UserMessageSanitizer.Clean(null));
        Assert.Equal("VR-REC-02", UserMessageSanitizer.Clean("VR-REC-02"));
    }

    [Fact]
    public void ApiResponse_Membersihkan_Pesan_Gagal_Dan_Berhasil()
    {
        Assert.Equal("NIK sudah terdaftar.", ApiResponse<object>.Fail(409, "NIK sudah terdaftar (VR-REC-02).").Message);
        Assert.Equal("Penawaran dikirim.", ApiResponse<object>.Ok(null, "Penawaran dikirim (HRD-DEC-078).").Message);
    }
}
