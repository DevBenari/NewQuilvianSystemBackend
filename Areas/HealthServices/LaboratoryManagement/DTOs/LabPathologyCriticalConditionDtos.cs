using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Enums;

namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.DTOs
{
    /// <summary>Penyaring daftar kondisi kritis Patologi Anatomi (<c>r53</c> 48.5).</summary>
    public class LabPathologyCriticalConditionPagedQuery
    {
        public int PageNumber { get; set; } = 1;

        /// <summary>Bawaan 25; di luar 1..100 kembali ke 25.</summary>
        public int PageSize { get; set; } = 25;

        /// <summary>Kosong = seluruh status pengajuan.</summary>
        public LabBoundChangeStatus? RequestStatus { get; set; }

        /// <summary><c>true</c> = hanya kondisi yang disetujui dan berlaku saat ini.</summary>
        public bool? InForceOnly { get; set; }

        /// <summary>Potongan kode atau nama kondisi.</summary>
        public string? Search { get; set; }
    }

    /// <summary>
    /// Mengajukan kondisi kritis PA — baru (<c>POST</c>) atau pengganti baris berlaku (<c>PUT</c>).
    /// Kondisi belum dapat dipilih pada laporan PA sampai disetujui pemegang
    /// <c>LabCriticalBound : Approve</c> yang bukan pengusulnya dan saat berlakunya tiba
    /// (<c>LAB-DEC-335</c>).
    /// </summary>
    public class ProposeLabPathologyCriticalConditionRequest
    {
        /// <summary>
        /// Wajib, maks 30 karakter; disimpan huruf besar tanpa spasi tepi. Unik di antara kondisi yang
        /// berlaku, terjadwal, dan diajukan — kembar ditolak <c>409</c> (<c>VAL-200</c>).
        /// </summary>
        public string ConditionCode { get; set; } = string.Empty;

        /// <summary>Wajib, maks 200 karakter.</summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>Opsional, maks 500 karakter.</summary>
        public string? Description { get; set; }

        /// <summary>Wajib, maks 500 karakter (<c>VAL-31</c>).</summary>
        public string ProposalReason { get; set; } = string.Empty;

        /// <summary>
        /// Berlaku mulai. Kosong = saat disetujui. Lebih awal dari saat ini − 1 menit ditolak
        /// <c>422</c> (<c>VAL-190</c>). Tanpa zona waktu dibaca sebagai WIB.
        /// </summary>
        public DateTime? EffectiveFrom { get; set; }
    }

    public class LabPathologyCriticalConditionResponse
    {
        public Guid Id { get; set; }

        public string ConditionCode { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        /// <summary><c>Submitted</c>, <c>Approved</c>, <c>Rejected</c>, atau <c>Withdrawn</c>.</summary>
        public string RequestStatus { get; set; } = string.Empty;

        /// <summary><c>Add</c>, <c>Replace</c>, atau <c>Retire</c>.</summary>
        public string ChangeKind { get; set; } = string.Empty;

        /// <summary>Kondisi berlaku yang diganti atau dipensiunkan pengajuan ini.</summary>
        public Guid? SupersedesConditionId { get; set; }

        public DateTime? EffectiveFrom { get; set; }

        /// <summary>Hanya bila disetujui: <c>max(effectiveFrom, decidedAt)</c>.</summary>
        public DateTime? EffectiveAt { get; set; }

        /// <summary>Terisi saat pengganti atau pensiunnya disetujui.</summary>
        public DateTime? EffectiveUntil { get; set; }

        /// <summary>Kondisi ini dapat dipilih pada laporan PA saat ini.</summary>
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

    /// <summary>Satu kondisi yang <b>berlaku sekarang</b>, untuk dipilih pada formulir laporan PA.</summary>
    public class LabPathologyCriticalConditionOptionResponse
    {
        public Guid Id { get; set; }

        public string ConditionCode { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }
    }

    /// <summary>Bentuk layar kondisi kritis PA. Tidak menyentuh database.</summary>
    public class LabPathologyCriticalConditionFilterMetadataResponse
    {
        public List<LabEnumOptionResponse> RequestStatuses { get; set; } = new();

        public List<LabEnumOptionResponse> ChangeKinds { get; set; } = new();

        public int ConditionCodeMaxLength { get; set; } = 30;

        public int NameMaxLength { get; set; } = 200;

        public int DescriptionMaxLength { get; set; } = 500;

        public List<int> PageSizeOptions { get; set; } = new();

        public List<LabQueryParameterInfoResponse> QueryParameters { get; set; } = new();

        public bool SupportsServerSideFiltering { get; set; } = true;

        public bool SupportsServerSidePaging { get; set; } = true;

        /// <summary>Pengusul tidak boleh menyetujui atau menolak pengajuannya sendiri (<c>VAL-33</c>).</summary>
        public bool SelfApprovalForbidden { get; set; } = true;

        /// <summary>Hanya satu pengajuan belum diputuskan per kondisi berlaku (<c>VAL-199</c>).</summary>
        public bool SinglePendingRequestPerCondition { get; set; } = true;
    }

    /// <summary>Jumlah kondisi kritis PA menurut keadaannya saat ini.</summary>
    public class LabPathologyCriticalConditionSummaryResponse
    {
        /// <summary>Nol = laporan PA belum punya kondisi kritis yang dapat dipilih.</summary>
        public int InForceCount { get; set; }

        /// <summary>Disetujui, saat berlakunya belum tiba.</summary>
        public int ScheduledCount { get; set; }

        /// <summary>Pengajuan yang belum diputuskan.</summary>
        public int OpenProposalCount { get; set; }
    }
}
