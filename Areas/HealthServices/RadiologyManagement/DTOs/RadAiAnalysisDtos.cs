namespace QuilvianSystemBackend.Areas.HealthServices.RadiologyManagement.DTOs
{
    public class RadAiAnalysisRequest
    {
        /// <summary>
        /// Gambar pesanan yang dianalisis (dari Unggah Gambar). Kosong = seluruh gambar aktif pesanan,
        /// selama jumlahnya tidak melebihi batas <c>AiSettings:MaxRadiologyImages</c> (bawaan 4).
        /// Nama berkas tidak pernah dikirim ke penyedia AI.
        /// </summary>
        public List<Guid>? ImageIds { get; set; }

        /// <summary>
        /// Informasi klinis tanpa identitas pasien, maksimal 2.000 huruf. Kosong = indikasi klinis
        /// pesanan. Ditolak (<c>RAD_AI_IDENTITY_DETECTED</c>) bila memuat nama, No. RM, NIK, telepon,
        /// atau tanggal lahir pasien.
        /// </summary>
        public string? ClinicalInfo { get; set; }
    }

    public class RadAiAnalysisResponse
    {
        public Guid RadOrderId { get; set; }

        /// <summary>Model penyedia yang menjawab.</summary>
        public string Model { get; set; } = string.Empty;

        public DateTime AnalyzedAt { get; set; }

        /// <summary>Hasil per gambar, urut sesuai gambar yang dikirim.</summary>
        public List<RadAiImageFindingResponse> Images { get; set; } = new();

        /// <summary>
        /// Gabungan seluruh hasil, siap ditempel ke Hasil Pemeriksaan. Ini <b>draf</b>: tidak
        /// disimpan oleh endpoint ini dan wajib ditinjau dokter sebelum Simpan.
        /// </summary>
        public string DraftText { get; set; } = string.Empty;

        /// <summary>Peringatan yang wajib tampil di layar bersama hasil AI.</summary>
        public string Disclaimer { get; set; } = string.Empty;
    }

    public class RadAiImageFindingResponse
    {
        public Guid ImageId { get; set; }

        /// <summary>Nama berkas di sisi kita — hanya untuk layar, tidak dikirim ke AI.</summary>
        public string FileName { get; set; } = string.Empty;

        /// <summary>Jenis pemeriksaan/proyeksi menurut AI.</summary>
        public string? Examination { get; set; }

        /// <summary>Temuan yang terlihat pada gambar.</summary>
        public string Findings { get; set; } = string.Empty;

        /// <summary>Kesan/kesimpulan sementara.</summary>
        public string? Impression { get; set; }
    }
}
