using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using QuilvianSystemBackend.Areas.Administrator.MasterData.Models;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Constants;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.MasterData.Models;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Sourcing.Models;
using QuilvianSystemBackend.Models;

namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Models
{
    /// <summary>
    /// SPK atau kontrak dari satu paket <c>ORDERED</c> (PBJ-DEC-111, 115, 122, 128): nilai, tanggal, penanda tangan, status, dan jejak persetujuan. Satu kontrak hidup per paket (selain <c>REJECTED</c>). Contoh: SPK-000004 untuk PKT-000012, Rp 41.250.000, 1 Mei–31 Mei 2027.
    /// </summary>
    /// <remarks>BE-PBJ-KP-003; kamus data <c>kontrak-pelaksanaan</c> bagian 3–4.</remarks>
    [Table("PrcContract", Schema = "public")]
    public class PrcContract : IdentityModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>Nomor KTR-…/SPK-…, dialokasikan saat pengajuan pertama.</summary>
        [MaxLength(20)]
        public string? ContractNumber { get; set; }

        /// <summary><c>SPK</c>/<c>CONTRACT</c>, salinan dari aturan saat dibuat.</summary>
        [Required]
        [MaxLength(20)]
        public string ContractType { get; set; } = string.Empty;

        /// <summary>Aturan SPK/Kontrak yang dipakai.</summary>
        public Guid? ContractTypeRuleId { get; set; }

        public MstProcurementContractTypeRule? ContractTypeRule { get; set; }

        /// <summary>Paket <c>ORDERED</c>.</summary>
        public Guid PackageId { get; set; }

        public PrcPackage? Package { get; set; }

        /// <summary>Penetapan <c>APPROVED</c> paket itu.</summary>
        public Guid AwardId { get; set; }

        public PrcPackageAward? Award { get; set; }

        /// <summary>= vendor penetapan.</summary>
        public Guid SupplierId { get; set; }

        public MstSupplier? Supplier { get; set; }

        /// <summary>Salinan nomor PO BLM dari paket.</summary>
        [Required]
        [MaxLength(50)]
        public string PurchaseOrderNumber { get; set; } = string.Empty;

        /// <summary><c>SERVICE</c> = jalur jasa; lainnya jalur barang (PBJ-DEC-024).</summary>
        [Required]
        [MaxLength(30)]
        public string ProcurementTypeCode { get; set; } = string.Empty;

        public int FiscalYear { get; set; }

        /// <summary>Nomor dokumen fisik; wajib saat diajukan.</summary>
        [MaxLength(100)]
        public string? DocumentNumber { get; set; }

        /// <summary>Wajib saat diajukan.</summary>
        public DateOnly? SignedDate { get; set; }

        public DateOnly StartDate { get; set; }

        public DateOnly EndDate { get; set; }

        /// <summary>SENSITIF. = nilai penetapan (PBJ-DEC-115), termasuk PPN.</summary>
        public decimal OriginalValue { get; set; }

        /// <summary>SENSITIF. = Σ nilai barang kontrak sesudah addendum.</summary>
        public decimal CurrentValue { get; set; }

        [MaxLength(150)]
        public string? HospitalSignatoryName { get; set; }

        [MaxLength(150)]
        public string? HospitalSignatoryPosition { get; set; }

        [MaxLength(150)]
        public string? VendorSignatoryName { get; set; }

        [MaxLength(150)]
        public string? VendorSignatoryPosition { get; set; }

        /// <summary>Ringkasan ketentuan (PBJ-DEC-128).</summary>
        [MaxLength(2000)]
        public string? TermsSummary { get; set; }

        [Required]
        [MaxLength(40)]
        public string Status { get; set; } = ProcurementStatuses.Contract.Draft;

        /// <summary>Instance <c>Wfl</c> persetujuan kontrak.</summary>
        public Guid? WorkflowInstanceId { get; set; }

        public int SubmissionCount { get; set; }

        public DateTimeOffset? SubmittedAt { get; set; }

        public DateTimeOffset? ApprovedAt { get; set; }

        /// <summary>Pengecualian penyelesaian dengan NCR kritis terbuka (PBJ-DEC-120).</summary>
        public Guid? CompletionWorkflowInstanceId { get; set; }

        [MaxLength(500)]
        public string? CompletionReason { get; set; }

        public DateTimeOffset? CompletedAt { get; set; }

        public Guid? TerminationWorkflowInstanceId { get; set; }

        [MaxLength(500)]
        public string? TerminationReason { get; set; }

        public DateTimeOffset? TerminatedAt { get; set; }

        /// <summary>Pencatat kontrak; pemeriksa wajib orang lain (PBJ-DEC-122).</summary>
        public Guid RecordedByUserId { get; set; }

        public Guid RowVersion { get; set; } = Guid.NewGuid();

        public List<PrcContractUnit> Units { get; set; } = new();

        public List<PrcContractItem> Items { get; set; } = new();

        public List<PrcContractStage> Stages { get; set; } = new();

        public List<PrcContractTerm> Terms { get; set; } = new();
    }
}
