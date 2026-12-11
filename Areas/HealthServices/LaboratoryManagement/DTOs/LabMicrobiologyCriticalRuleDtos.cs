using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Enums;

namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.DTOs
{
    /// <summary>Penyaring daftar aturan kritis.</summary>
    public class LabMicrobiologyCriticalRulePagedQuery
    {
        public int PageNumber { get; set; } = 1;

        public int PageSize { get; set; } = 20;

        /// <summary>
        /// Sejak <c>S5</c> berarti <i>berlaku saat ini</i> (<c>true</c>) atau tidak (<c>false</c>), sama dengan
        /// <see cref="InForceOnly"/>. Kolom aktif lama tidak lagi menentukan penilaian.
        /// </summary>
        public bool? IsActive { get; set; }

        /// <summary><c>true</c> = hanya aturan yang disetujui dan berlaku saat ini.</summary>
        public bool? InForceOnly { get; set; }

        /// <summary>Kosong = seluruh status pengajuan.</summary>
        public LabBoundChangeStatus? RequestStatus { get; set; }

        public Guid? LabOrganismId { get; set; }

        public Guid? LabAntibioticId { get; set; }
    }

    /// <summary>
    /// Mengajukan aturan kritis baru (<c>r53</c> 48.4). Aturan baru <b>belum menandai</b> apa pun sampai
    /// disetujui pemegang <c>LabCriticalBound : Approve</c> yang bukan pengusulnya dan saat berlakunya tiba.
    ///
    /// <b>Ketiga ruas penilainya boleh kosong, dan kosong berarti "apa saja".</b> Tetapi ketiganya
    /// <b>tidak boleh kosong bersamaan</b> (<c>VAL-106</c>). Antibiotik dan interpretasi yang sama-sama
    /// kosong berarti aturan <i>hanya kuman</i>: isolat kuman itu kritis begitu teridentifikasi, ada atau
    /// tanpa uji kepekaan (<c>LAB-DEC-336</c>).
    /// </summary>
    public class CreateLabMicrobiologyCriticalRuleRequest
    {
        public Guid? LabOrganismId { get; set; }

        public Guid? LabAntibioticId { get; set; }

        public LabSusceptibilityResult? SusceptibilityResult { get; set; }

        public string? RuleNote { get; set; }

        /// <summary>Wajib, maks 500 karakter (<c>VAL-31</c>).</summary>
        public string ProposalReason { get; set; } = string.Empty;

        /// <summary>
        /// Berlaku mulai. Kosong = saat disetujui. Lebih awal dari saat ini − 1 menit ditolak <c>422</c>
        /// (<c>VAL-190</c>). Tanpa zona waktu dibaca sebagai WIB.
        /// </summary>
        public DateTime? EffectiveFrom { get; set; }
    }

    /// <summary>
    /// Mengajukan <b>penggantian</b> aturan yang berlaku (<c>Replace</c>). Aturan lama tetap menandai sampai
    /// penggantinya disetujui dan berlaku.
    /// </summary>
    public class UpdateLabMicrobiologyCriticalRuleRequest
    {
        public Guid? LabOrganismId { get; set; }

        public Guid? LabAntibioticId { get; set; }

        public LabSusceptibilityResult? SusceptibilityResult { get; set; }

        public string? RuleNote { get; set; }

        /// <summary>
        /// Diabaikan sejak <c>S5</c>. Menghentikan aturan diajukan lewat <c>DELETE</c> (pensiun).
        /// </summary>
        public bool IsActive { get; set; } = true;

        /// <summary>Wajib, maks 500 karakter (<c>VAL-31</c>).</summary>
        public string ProposalReason { get; set; } = string.Empty;

        /// <summary>Berlaku mulai; aturan <c>VAL-190</c> sama dengan pengajuan aturan baru.</summary>
        public DateTime? EffectiveFrom { get; set; }
    }

    /// <summary>Satu baris aturan kritis beserta nama data induknya dan keadaan pengajuannya.</summary>
    public class LabMicrobiologyCriticalRuleResponse
    {
        public Guid Id { get; set; }

        public Guid? LabOrganismId { get; set; }

        /// <summary>Kosong berarti berlaku bagi <b>kuman apa saja</b>.</summary>
        public string? OrganismName { get; set; }

        public Guid? LabAntibioticId { get; set; }

        /// <summary>Kosong berarti berlaku bagi <b>antibiotik apa saja</b>.</summary>
        public string? AntibioticName { get; set; }

        public LabSusceptibilityResult? SusceptibilityResult { get; set; }

        public string? RuleNote { get; set; }

        /// <summary>Bunyi aturannya dalam satu kalimat yang dapat dibaca orang.</summary>
        public string RuleSummary { get; set; } = string.Empty;

        /// <summary>Sejak <c>S5</c> sama dengan <see cref="IsInForce"/>.</summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Antibiotik dan interpretasi kosong: aturan menandai <b>isolat</b>, bukan baris kepekaan
        /// (<c>LAB-DEC-336</c>).
        /// </summary>
        public bool IsOrganismOnly { get; set; }

        /// <summary><c>Submitted</c>, <c>Approved</c>, <c>Rejected</c>, atau <c>Withdrawn</c>.</summary>
        public string RequestStatus { get; set; } = string.Empty;

        /// <summary><c>Add</c>, <c>Replace</c>, atau <c>Retire</c>.</summary>
        public string ChangeKind { get; set; } = string.Empty;

        /// <summary>Aturan berlaku yang diganti atau dipensiunkan pengajuan ini.</summary>
        public Guid? SupersedesRuleId { get; set; }

        public DateTime? EffectiveFrom { get; set; }

        /// <summary>Hanya bila disetujui: <c>max(effectiveFrom, decidedAt)</c>.</summary>
        public DateTime? EffectiveAt { get; set; }

        public DateTime? EffectiveUntil { get; set; }

        /// <summary>Aturan ini dipakai menilai hasil yang disimpan saat ini.</summary>
        public bool IsInForce { get; set; }

        /// <summary>Disetujui, tetapi saat berlakunya belum tiba.</summary>
        public bool IsScheduled { get; set; }

        public string ProposalReason { get; set; } = string.Empty;

        /// <summary>Dipakai layar untuk menyembunyikan tombol setujui/tolak bagi pengusul (<c>VAL-33</c>).</summary>
        public Guid ProposedByUserId { get; set; }

        public string ProposedByName { get; set; } = string.Empty;

        public DateTime ProposedAt { get; set; }

        public string? DecidedByName { get; set; }

        public DateTime? DecidedAt { get; set; }

        public string? DecisionNote { get; set; }
    }
}
