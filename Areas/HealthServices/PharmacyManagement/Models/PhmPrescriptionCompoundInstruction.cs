using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;
using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.HealthServices.PharmacyManagement.Models
{
    /// <summary>
    /// Penghubung racikan resep (PhmPrescriptionCompound) dengan Master Instruksi Peracikan
    /// (MstCompoundingInstruction) — keputusan pemilik 06 (2026-12-01): Many-to-Many, dengan snapshot
    /// historis dan urutan.
    ///
    /// <list type="bullet">
    /// <item>Snapshot (LatinCode, nama) diambil backend dari master saat instruksi pertama kali dipasang,
    /// dan TIDAK diperbarui ketika master berubah atau dinonaktifkan. Resep lama tetap terbaca persis
    /// seperti saat ditulis.</item>
    /// <item>Sequence = urutan tampil (1, 2, 3, ...). Keunikan Sequence di antara baris aktif satu racikan
    /// dijaga service, bukan index unik: PostgreSQL memeriksa index unik per baris, sehingga menukar
    /// urutan dua baris dalam satu SaveChanges akan bertabrakan sementara.</item>
    /// <item>Satu instruksi master hanya sekali per racikan di antara baris aktif (index unik bersaring).
    /// Melepas instruksi = soft delete; memasangnya kembali membuat baris baru dengan snapshot baru.</item>
    /// </list>
    /// Catatan peracikan bebas tetap di kolom teks PhmPrescriptionCompound.CompoundingInstruction.
    /// </summary>
    [Table("PhmPrescriptionCompoundInstruction", Schema = "public")]
    public class PhmPrescriptionCompoundInstruction : IdentityModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid PrescriptionCompoundId { get; set; }

        public Guid CompoundingInstructionId { get; set; }

        [MaxLength(30)]
        public string? LatinCodeSnapshot { get; set; }

        [Required]
        [MaxLength(150)]
        public string InstructionNameSnapshot { get; set; } = string.Empty;

        /// <summary>Deskripsi master saat pemasangan (FIN-21). Nullable; data lama tetap valid.</summary>
        [MaxLength(500)]
        public string? DescriptionSnapshot { get; set; }

        public int Sequence { get; set; }

        public PhmPrescriptionCompound? PrescriptionCompound { get; set; }

        public MstCompoundingInstruction? CompoundingInstruction { get; set; }
    }
}
