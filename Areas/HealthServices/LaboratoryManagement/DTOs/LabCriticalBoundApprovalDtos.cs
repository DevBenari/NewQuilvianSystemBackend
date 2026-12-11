using System.ComponentModel.DataAnnotations;

namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.DTOs
{
    /// <summary>
    /// Pengajuan perubahan batas kritis.
    ///
    /// Nilai usulan boleh sebagian: pengaju yang hanya hendak menaikkan batas kritis atas cukup
    /// mengisi ruas itu saja. Ruas yang dikosongkan berarti "biarkan seperti yang berlaku",
    /// bukan "kosongkan nilainya".
    /// </summary>
    public class SubmitCriticalBoundChangeRequest
    {
        public decimal? ProposedCriticalLow { get; set; }

        public decimal? ProposedCriticalHigh { get; set; }

        /// <summary>
        /// Usulan daftar pilihan yang dianggap kritis, ditulis sebagai kode yang dipisah koma —
        /// misalnya <c>P3,P4</c>. Hanya bermakna untuk batas berbentuk pilihan. Kosong berarti
        /// daftar pilihan kritis tidak diusulkan berubah; untuk mengusulkan tidak ada satu pun
        /// pilihan kritis, kirim tanda hubung tunggal <c>-</c>.
        /// </summary>
        [MaxLength(500)]
        public string? ProposedCriticalOptionCodes { get; set; }

        /// <summary>
        /// Alasan pengajuan. Wajib (<c>VAL-31</c>).
        ///
        /// Sengaja <b>tanpa</b> <c>[Required]</c>. Dengan atribut itu, ASP.NET Core menolaknya
        /// lebih dulu lewat validasi model dan menerbitkan <c>400</c> berisi pesan bawaan
        /// framework — padahal <c>LAB-VAL-v1</c> r3 menetapkan <c>422</c> beserta kalimat
        /// "Jelaskan alasan perubahan batas kritis ini." Pemeriksaannya karena itu dilakukan di
        /// service, supaya kode status dan pesannya benar-benar sesuai kontrak.
        /// </summary>
        [MaxLength(1000)]
        public string RequestReason { get; set; } = string.Empty;

        /// <summary>
        /// Berlaku mulai (<c>LAB-DEC-335</c>). Kosong berarti berlaku saat disetujui. Boleh di masa
        /// depan; tidak boleh lebih awal dari saat diajukan dikurangi satu menit (<c>VAL-190</c>,
        /// <c>422</c>). Nilai tanpa zona waktu dibaca sebagai WIB.
        ///
        /// Saat disetujui, nilai berlaku pada yang lebih akhir antara tanggal ini dan saat
        /// keputusan. Bila jatuh di masa depan, batas kritis <b>belum</b> berubah sampai tanggal
        /// itu: rincian batas nilai menampilkannya sebagai <c>Scheduled</c>, dan hasil yang
        /// disimpan sebelum tanggal itu tetap dinilai dengan nilai lama.
        /// </summary>
        public DateTime? EffectiveFrom { get; set; }
    }

    /// <summary>Keputusan atas sebuah pengajuan: menyetujui atau menolak.</summary>
    public class DecideCriticalBoundChangeRequest
    {
        [MaxLength(1000)]
        public string? DecisionNote { get; set; }
    }

    public class LabBoundChangeRequestResponse
    {
        public Guid Id { get; set; }

        public Guid ValueBoundId { get; set; }

        public string ProcedureName { get; set; } = string.Empty;

        /// <summary>Status pengajuan: <c>Submitted</c>, <c>Approved</c>, <c>Rejected</c>, atau <c>Withdrawn</c>.</summary>
        public string RequestStatus { get; set; } = string.Empty;

        /// <summary>Batas kritis bawah yang berlaku saat ini, untuk dibandingkan dengan usulannya.</summary>
        public decimal? CurrentCriticalLow { get; set; }

        public decimal? CurrentCriticalHigh { get; set; }

        public decimal? ProposedCriticalLow { get; set; }

        public decimal? ProposedCriticalHigh { get; set; }

        public string? ProposedCriticalOptionCodes { get; set; }

        public string RequestReason { get; set; } = string.Empty;

        public Guid RequestedByUserId { get; set; }

        public DateTime RequestedAt { get; set; }

        public Guid? DecidedByUserId { get; set; }

        public DateTime? DecidedAt { get; set; }

        public string? DecisionNote { get; set; }

        /// <summary>Berlaku mulai yang diminta pengaju; kosong berarti saat disetujui (<c>LAB-DEC-335</c>).</summary>
        public DateTime? EffectiveFrom { get; set; }

        /// <summary>
        /// Saat nilai yang disetujui mulai berlaku: yang lebih akhir antara <c>effectiveFrom</c>
        /// dan saat keputusan. Hanya terisi untuk pengajuan <c>Approved</c>.
        /// </summary>
        public DateTime? EffectiveAt { get; set; }

        /// <summary>
        /// Saat nilai disalin ke kolom batas nilai. Kosong selama persetujuan masih terjadwal, dan
        /// kosong pula pada persetujuan sebelum <c>S5</c> (yang selalu diterapkan seketika).
        /// </summary>
        public DateTime? AppliedAt { get; set; }

        /// <summary>Disetujui tetapi baru berlaku pada tanggal mendatang; batas kritis belum berubah.</summary>
        public bool IsScheduled { get; set; }
    }
}
