using System.ComponentModel.DataAnnotations;

namespace QuilvianSystemBackend.Areas.HealthServices.PharmacyManagement.DTOs
{
    /// <summary>
    /// Satu instruksi peracikan terstruktur yang dikirim klien: hanya Id master dan urutan.
    /// Snapshot LatinCode/nama selalu diambil backend dari master, tidak pernah dari klien.
    /// </summary>
    public class PrescriptionCompoundInstructionRequest
    {
        [Required]
        public Guid CompoundingInstructionId { get; set; }

        [Range(1, 100)]
        public int Sequence { get; set; }
    }

    public class PrescriptionCompoundInstructionResponse
    {
        public Guid Id { get; set; }
        public Guid CompoundingInstructionId { get; set; }
        public string? LatinCodeSnapshot { get; set; }
        public string InstructionNameSnapshot { get; set; } = string.Empty;
        public string? DescriptionSnapshot { get; set; }
        public int Sequence { get; set; }

        /// <summary>Status master saat ini (informasi saja; snapshot tidak ikut berubah).</summary>
        public bool IsMasterActive { get; set; }
    }
}
