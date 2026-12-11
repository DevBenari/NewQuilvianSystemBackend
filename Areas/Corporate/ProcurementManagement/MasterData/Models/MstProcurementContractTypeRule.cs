using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using QuilvianSystemBackend.Models;

namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.MasterData.Models
{
    /// <summary>
    /// Aturan jenis dokumen pengikat: SPK atau Kontrak (BE-PBJ-KP-001; PBJ-DEC-112; kamus data <c>kontrak-pelaksanaan</c>
    /// bagian 2). Contoh nilai awal: nilai kontrak sampai Rp 50.000.000 memakai SPK, di atasnya memakai Kontrak.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Rentang nilai.</b> Aturan berlaku bila <c>MinContractValue &lt; nilai ≤ MaxContractValue</c>; batas yang kosong
    /// berarti tanpa batas di sisi itu. Nilai termasuk PPN (PBJ-DEC-084). Contoh: nilai tepat Rp 50.000.000 jatuh ke aturan
    /// SPK contoh.
    /// </para>
    /// <para>
    /// <b>Metode.</b> <see cref="MethodId"/> kosong = berlaku untuk semua metode. Saat kontrak dibuat, aturan aktif bermetode
    /// sama dengan paket dipakai lebih dulu; bila tidak ada, aturan aktif tanpa metode. Rentang aturan aktif dengan metode
    /// yang sama tidak boleh tumpang tindih; aturan itu melibatkan beberapa baris sehingga dijaga service master.
    /// </para>
    /// <para>
    /// <b>Nilai contoh.</b> <see cref="IsSample"/> = true hanya untuk baris dari seeder; admin menggantinya dengan aturan SOP
    /// (PBJ-OQ-042) sebelum produksi. Kontrak menyalin jenis dokumennya saat dibuat, sehingga perubahan aturan tidak mengubah
    /// kontrak yang sudah ada.
    /// </para>
    /// </remarks>
    [Table("MstProcurementContractTypeRule", Schema = "public")]
    public class MstProcurementContractTypeRule : IdentityModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>Huruf besar, angka, garis bawah. Contoh: <c>SPK_CONTOH</c>.</summary>
        [Required]
        [MaxLength(30)]
        public string RuleCode { get; set; } = string.Empty;

        [Required]
        [MaxLength(150)]
        public string RuleName { get; set; } = string.Empty;

        /// <summary><c>SPK</c> atau <c>CONTRACT</c> (<c>ProcurementStatuses.ContractType</c>).</summary>
        [Required]
        [MaxLength(20)]
        public string ContractType { get; set; } = string.Empty;

        /// <summary>Metode pengadaan yang dicakup; kosong = semua metode.</summary>
        public Guid? MethodId { get; set; }

        [ForeignKey(nameof(MethodId))]
        public MstProcurementMethod? Method { get; set; }

        /// <summary>Batas bawah nilai kontrak (eksklusif), termasuk PPN. Kosong = tanpa batas bawah.</summary>
        public decimal? MinContractValue { get; set; }

        /// <summary>Batas atas nilai kontrak (inklusif), termasuk PPN. Kosong = tanpa batas atas.</summary>
        public decimal? MaxContractValue { get; set; }

        /// <summary>True hanya untuk nilai contoh dari seeder (pola PBJ-DEC-069).</summary>
        public bool IsSample { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
