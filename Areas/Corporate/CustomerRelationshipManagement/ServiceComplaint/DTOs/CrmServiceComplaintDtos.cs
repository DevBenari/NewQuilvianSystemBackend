using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.MasterData.Enums;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Enums;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.DTOs;

namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.DTOs;

// =====================================================================
// Permintaan
// =====================================================================

/// <summary>Catat pengaduan baru (kontrak <c>v4</c>, <c>VAL-33</c> s.d. <c>39</c>).</summary>
public sealed class CreateCrmComplaintRequest
{
    /// <summary>Waktu pengaduan diterima. Bawaan sekarang; paling lama 7 hari (kalender WIB) ke belakang dan tidak di masa depan (<c>VAL-37</c>). Target dihitung dari waktu ini.</summary>
    public DateTime? ReceivedAt { get; set; }

    public CrmComplaintIntakeChannel IntakeChannel { get; set; }

    public CrmComplaintReporterType ReporterType { get; set; }

    /// <summary>Wajib bila pelapor Pasien (<c>VAL-33</c>), boleh untuk Keluarga/pengunjung, dilarang untuk Anonim.</summary>
    public Guid? PatientId { get; set; }

    /// <summary>Wajib bila Keluarga/pengunjung (<c>VAL-34</c>), dilarang bila Anonim. Diabaikan untuk pelapor Pasien (kontak dibaca dari master pasien).</summary>
    public string? ReporterName { get; set; }

    /// <summary>Hubungan pelapor dengan pasien. Aturan sama dengan <see cref="ReporterName"/>.</summary>
    public string? ReporterRelationship { get; set; }

    /// <summary>Kontak pelapor. Aturan sama dengan <see cref="ReporterName"/>.</summary>
    public string? ReporterContact { get; set; }

    /// <summary>Waktu kejadian menurut pelapor; tidak di masa depan.</summary>
    public DateTime? IncidentAt { get; set; }

    public string? IncidentLocation { get; set; }

    /// <summary>Kata-kata pelapor, 10–4000 karakter (<c>VAL-35</c>).</summary>
    public string? Description { get; set; }

    /// <summary>Tautan unggahan; wajib bila saluran Media sosial (<c>VAL-36</c>).</summary>
    public string? SocialMediaUrl { get; set; }

    /// <summary>Kategori aktif (<c>VAL-38</c>).</summary>
    public Guid CategoryId { get; set; }

    /// <summary>Diabaikan dan menjadi Merah bila <see cref="IsSuspectedIncident"/>.</summary>
    public CrmComplaintLevel Level { get; set; }

    /// <summary>Pengaduan lanjutan: induk wajib berstatus Selesai (<c>VAL-39</c>, <c>CRM-DEC-075</c>).</summary>
    public Guid? ParentComplaintId { get; set; }

    /// <summary>Diduga IKP; memaksa tingkat Merah (<c>INV-CRM-08</c>).</summary>
    public bool IsSuspectedIncident { get; set; }

    /// <summary>Wajib 10–1000 karakter bila <see cref="IsSuspectedIncident"/> (<c>VAL-44</c>).</summary>
    public string? SuspectedIncidentReason { get; set; }
}

/// <summary>Dasar perintah ubah pengaduan: versi data yang terakhir dibaca (<c>VAL-17</c>).</summary>
public abstract class CrmComplaintCommandRequest
{
    /// <summary><c>RowVersion</c> dari detail yang terakhir dibaca. Berbeda → 409 (<c>VAL-17</c>).</summary>
    public Guid ExpectedRowVersion { get; set; }
}

/// <summary>Koreksi isi pengaduan (<c>G-04</c>). Seluruh isian dikirim ulang; yang berubah dicatat di riwayat beserta nilai lamanya.</summary>
public sealed class CorrectCrmComplaintContentRequest : CrmComplaintCommandRequest
{
    /// <summary>Uraian baru 10–4000 karakter (<c>VAL-35</c>). Uraian lama tersimpan di riwayat (<c>PreviousContent</c>).</summary>
    public string? Description { get; set; }

    /// <summary>Kategori. Kategori baru wajib aktif (<c>VAL-38</c>); kategori lama yang sudah nonaktif boleh dipertahankan.</summary>
    public Guid CategoryId { get; set; }

    /// <summary>Waktu kejadian menurut pelapor; tidak di masa depan. Kosong = dihapus.</summary>
    public DateTime? IncidentAt { get; set; }

    /// <summary>Lokasi kejadian, paling panjang 200 karakter. Kosong = dihapus.</summary>
    public string? IncidentLocation { get; set; }

    /// <summary>Alasan koreksi 10–1000 karakter (<c>VAL-44</c>).</summary>
    public string? Reason { get; set; }
}

/// <summary>Ubah tingkat (<c>CRM-DEC-059</c>). Target selesai dihitung ulang dari waktu diterima (<c>INV-CRM-07</c>).</summary>
public sealed class ChangeCrmComplaintLevelRequest : CrmComplaintCommandRequest
{
    public CrmComplaintLevel Level { get; set; }

    /// <summary>10–1000 karakter (<c>VAL-44</c>).</summary>
    public string? Reason { get; set; }
}

/// <summary>Teruskan pengaduan Diterima ke satu departemen aktif (<c>CRM-DEC-060</c>).</summary>
public sealed class ForwardCrmComplaintRequest : CrmComplaintCommandRequest
{
    public Guid DepartmentId { get; set; }
}

/// <summary>Alihkan pengaduan Diteruskan ke departemen lain sebelum unit menjawab (<c>G-04</c>, <c>VAL-43</c>).</summary>
public sealed class ReassignCrmComplaintRequest : CrmComplaintCommandRequest
{
    public Guid DepartmentId { get; set; }

    /// <summary>10–1000 karakter (<c>VAL-44</c>).</summary>
    public string? Reason { get; set; }
}

/// <summary>Kembalikan jawaban unit; pengaduan kembali Diteruskan ke unit yang sama.</summary>
public sealed class ReturnCrmComplaintResponseRequest : CrmComplaintCommandRequest
{
    /// <summary>10–1000 karakter (<c>VAL-44</c>); tampil bagi unit.</summary>
    public string? Reason { get; set; }
}

/// <summary>Catat tanggapan awal ke pelapor. Hanya sekali per pengaduan.</summary>
public sealed class RecordCrmInitialResponseRequest : CrmComplaintCommandRequest
{
    /// <summary>Waktu tanggapan awal. Bawaan sekarang; tidak sebelum waktu diterima dan tidak di masa depan.</summary>
    public DateTime? RespondedAt { get; set; }

    /// <summary>Cara dan isi tanggapan awal, wajib, paling panjang 500 karakter.</summary>
    public string? Note { get; set; }
}

/// <summary>Catat penyampaian hasil ke pelapor bernama (<c>CRM-DEC-060</c>, <c>INV-CRM-09</c>).</summary>
public sealed class RecordCrmResultConveyedRequest : CrmComplaintCommandRequest
{
    public CrmResultConveyMethod Method { get; set; }

    /// <summary>Waktu penyampaian. Bawaan sekarang; tidak sebelum waktu diterima dan tidak di masa depan.</summary>
    public DateTime? ConveyedAt { get; set; }

    /// <summary>Keterangan, paling panjang 1000 karakter.</summary>
    public string? Note { get; set; }
}

/// <summary>Tutup sebagai Selesai (<c>VAL-41</c>).</summary>
public sealed class CloseCrmComplaintRequest : CrmComplaintCommandRequest
{
    /// <summary>Wajib untuk pelapor anonim, paling panjang 500 karakter (<c>CRM-DEC-068</c>). Diabaikan untuk pelapor bernama.</summary>
    public string? AnonymousClosureNote { get; set; }
}

/// <summary>Tutup sebagai duplikat dari pengaduan lain (<c>G-04</c>).</summary>
public sealed class CloseCrmComplaintAsDuplicateRequest : CrmComplaintCommandRequest
{
    /// <summary>Pengaduan induk yang ada dan bukan dirinya sendiri.</summary>
    public Guid DuplicateOfComplaintId { get; set; }

    /// <summary>Keterangan opsional, paling panjang 1000 karakter.</summary>
    public string? Reason { get; set; }
}

/// <summary>Pasang atau lepas Diduga IKP (<c>CRM-DEC-061</c>, <c>074</c>). Memasang memaksa Merah (<c>INV-CRM-08</c>).</summary>
public sealed class SetCrmSuspectedIncidentRequest : CrmComplaintCommandRequest
{
    /// <summary><c>true</c> memasang, <c>false</c> melepas tanda.</summary>
    public bool IsSuspectedIncident { get; set; }

    /// <summary>10–1000 karakter (<c>VAL-44</c>); tidak ikut pemberitahuan maupun log.</summary>
    public string? Reason { get; set; }
}

/// <summary>Catat nomor laporan IKP dari Tim Mutu (<c>CRM-DEC-061</c>).</summary>
public sealed class RecordCrmIncidentReferenceRequest : CrmComplaintCommandRequest
{
    /// <summary>Nomor laporan IKP, 1–100 karakter.</summary>
    public string? IncidentReportReference { get; set; }
}

/// <summary>Pilihan tanda Terlambat pada filter daftar.</summary>
public enum CrmComplaintLateFilter
{
    InitialResponse = 1,
    Resolution = 2,
    Any = 3
}

/// <summary>Filter daftar dan ringkasan pengaduan.</summary>
public sealed class CrmComplaintListQuery
{
    public List<CrmComplaintStatus>? Status { get; set; }

    public List<CrmComplaintLevel>? Level { get; set; }

    public Guid? CategoryId { get; set; }

    /// <summary>Departemen penanggung jawab.</summary>
    public Guid? DepartmentId { get; set; }

    public CrmComplaintReporterType? ReporterType { get; set; }

    public bool? IsSuspectedIncident { get; set; }

    /// <summary>Hanya yang terlambat menurut jenisnya (dihitung saat diminta, tidak disimpan).</summary>
    public CrmComplaintLateFilter? IsLate { get; set; }

    /// <summary>Tanggal diterima (kalender WIB), termasuk.</summary>
    public DateOnly? ReceivedFrom { get; set; }

    /// <summary>Tanggal diterima (kalender WIB), termasuk.</summary>
    public DateOnly? ReceivedTo { get; set; }

    /// <summary>Nomor pengaduan, atau nama pasien/pelapor 3–100 karakter.</summary>
    public string? Search { get; set; }

    /// <summary>Hanya pengaduan yang punya (atau tidak punya) pengaduan lanjutan.</summary>
    public bool? HasFollowUpComplaint { get; set; }

    public int PageNumber { get; set; } = 1;

    /// <summary>1–100, bawaan 25.</summary>
    public int PageSize { get; set; } = 25;
}

// =====================================================================
// Respons
// =====================================================================

public sealed class CrmComplaintListItemResponse
{
    public Guid Id { get; set; }
    public string ComplaintNumber { get; set; } = string.Empty;
    public DateTime ReceivedAt { get; set; }
    public CrmComplaintReporterType ReporterType { get; set; }

    /// <summary>Nama pasien (pelapor Pasien), nama pelapor (Keluarga/pengunjung), atau "Anonim".</summary>
    public string ReporterDisplay { get; set; } = string.Empty;

    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public CrmComplaintLevel Level { get; set; }
    public string LevelName { get; set; } = string.Empty;
    public string LevelColorHex { get; set; } = string.Empty;
    public CrmComplaintStatus Status { get; set; }
    public Guid? DepartmentId { get; set; }
    public string? DepartmentName { get; set; }

    /// <summary>Kosong untuk pelapor anonim (<c>DSN-CRM-09</c>).</summary>
    public DateTime? InitialResponseDueAt { get; set; }

    public DateTime ResolutionDueAt { get; set; }

    /// <summary>Dihitung saat diminta: tenggat ada dan tanggapan awal belum tercatat sebelum tenggat.</summary>
    public bool IsInitialResponseLate { get; set; }

    /// <summary>Dihitung saat diminta: belum Selesai dan lewat target, atau Selesai sesudah target.</summary>
    public bool IsResolutionLate { get; set; }

    public bool IsSuspectedIncident { get; set; }
    public bool IncidentRecipientMissing { get; set; }
    public bool HasFollowUpComplaint { get; set; }
    public Guid RowVersion { get; set; }
}

/// <summary>
/// Baris daftar Diduga IKP dan eskalasi: seperti <see cref="CrmComplaintListItemResponse"/> tetapi <b>tanpa</b>
/// identitas pelapor, ditambah uraian, waktu kejadian, dan nomor laporan IKP (<c>CRM-DEC-061</c>).
/// </summary>
public sealed class CrmIncidentListItemResponse
{
    public Guid Id { get; set; }
    public string ComplaintNumber { get; set; } = string.Empty;
    public DateTime ReceivedAt { get; set; }
    public CrmComplaintReporterType ReporterType { get; set; }
    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public CrmComplaintLevel Level { get; set; }
    public string LevelName { get; set; } = string.Empty;
    public string LevelColorHex { get; set; } = string.Empty;
    public CrmComplaintStatus Status { get; set; }
    public Guid? DepartmentId { get; set; }
    public string? DepartmentName { get; set; }
    public DateTime? InitialResponseDueAt { get; set; }
    public DateTime ResolutionDueAt { get; set; }
    public bool IsInitialResponseLate { get; set; }
    public bool IsResolutionLate { get; set; }
    public bool IsSuspectedIncident { get; set; }
    public bool IncidentRecipientMissing { get; set; }
    public bool HasFollowUpComplaint { get; set; }

    /// <summary>Uraian pelapor, utuh.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Waktu kejadian menurut pelapor.</summary>
    public DateTime? IncidentAt { get; set; }

    public string? IncidentReportReference { get; set; }
    public Guid RowVersion { get; set; }
}

public sealed class CrmComplaintCountResponse<TKey>
{
    public TKey Key { get; set; } = default!;
    public string Label { get; set; } = string.Empty;
    public int Count { get; set; }
}

/// <summary>Angka per status, tingkat, dan Terlambat untuk filter yang sama dengan daftar.</summary>
public sealed class CrmComplaintSummaryResponse
{
    public int Total { get; set; }
    public List<CrmComplaintCountResponse<CrmComplaintStatus>> ByStatus { get; set; } = [];
    public List<CrmComplaintCountResponse<CrmComplaintLevel>> ByLevel { get; set; } = [];
    public int InitialResponseLateCount { get; set; }
    public int ResolutionLateCount { get; set; }

    /// <summary>Terlambat tanggapan awal atau penyelesaian (satu pengaduan dihitung sekali).</summary>
    public int AnyLateCount { get; set; }

    public int SuspectedIncidentCount { get; set; }
}

/// <summary>Pengaduan lain yang ditautkan (induk, lanjutan, atau duplikat dari).</summary>
public sealed class CrmComplaintLinkResponse
{
    public Guid Id { get; set; }
    public string ComplaintNumber { get; set; } = string.Empty;
    public CrmComplaintStatus Status { get; set; }
    public DateTime ReceivedAt { get; set; }
}

/// <summary>Satu baris linimasa pengaduan.</summary>
public sealed class CrmComplaintEventItemResponse
{
    public Guid Id { get; set; }
    public CrmComplaintEventType EventType { get; set; }
    public string EventLabel { get; set; } = string.Empty;
    public string? FromValue { get; set; }
    public string? ToValue { get; set; }
    public string? Reason { get; set; }

    /// <summary>Uraian sebelum koreksi isi (<c>G-04</c>); kosong untuk kejadian lain.</summary>
    public string? PreviousContent { get; set; }

    public int? RecipientCount { get; set; }

    /// <summary>Kosong = sistem.</summary>
    public string? ActorName { get; set; }

    public DateTime OccurredAt { get; set; }
}

/// <summary>Satu jawaban unit beserta hasil tinjauan CRM.</summary>
public sealed class CrmComplaintUnitAnswerResponse
{
    public Guid Id { get; set; }
    public Guid DepartmentId { get; set; }
    public string? DepartmentName { get; set; }
    public string Cause { get; set; } = string.Empty;
    public string ActionTaken { get; set; } = string.Empty;
    public string Resolution { get; set; } = string.Empty;
    public string? RespondedByName { get; set; }
    public DateTime RespondedAt { get; set; }
    public CrmComplaintResponseReview ReviewOutcome { get; set; }
    public string? ReturnReason { get; set; }
    public DateTime? ReviewedAt { get; set; }
}

/// <summary>
/// Detail pengaduan beserta riwayat, jawaban unit, induk, dan lanjutan. Tanpa isi klinis maupun nilai tagihan
/// (<c>AT-75</c>, <c>CRM-DEC-056</c>): data pasien hanya ringkasan tersamar.
/// </summary>
public sealed class CrmComplaintDetailResponse
{
    public Guid Id { get; set; }
    public string ComplaintNumber { get; set; } = string.Empty;
    public DateTime ReceivedAt { get; set; }
    public CrmComplaintIntakeChannel IntakeChannel { get; set; }
    public CrmComplaintReporterType ReporterType { get; set; }
    public string ReporterDisplay { get; set; } = string.Empty;

    /// <summary>Pasien pelapor atau pasien yang dimaksud keluarga (ringkasan tersamar).</summary>
    public CrmPatientSummaryResponse? PatientSummary { get; set; }

    public string? ReporterName { get; set; }
    public string? ReporterRelationship { get; set; }
    public string? ReporterContact { get; set; }
    public DateTime? IncidentAt { get; set; }
    public string? IncidentLocation { get; set; }
    public string Description { get; set; } = string.Empty;
    public string? SocialMediaUrl { get; set; }
    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public CrmComplaintLevel Level { get; set; }
    public string LevelName { get; set; } = string.Empty;
    public string LevelColorHex { get; set; } = string.Empty;
    public CrmComplaintStatus Status { get; set; }
    public CrmComplaintClosureType? ClosureType { get; set; }
    public Guid? DepartmentId { get; set; }
    public string? DepartmentName { get; set; }
    public DateTime? InitialResponseDueAt { get; set; }
    public DateTime? InitialResponseAt { get; set; }
    public string? InitialResponseNote { get; set; }
    public DateTime ResolutionDueAt { get; set; }
    public bool IsInitialResponseLate { get; set; }
    public bool IsResolutionLate { get; set; }
    public bool IsSuspectedIncident { get; set; }
    public bool IncidentRecipientMissing { get; set; }
    public string? IncidentReportReference { get; set; }
    public DateTime? ResultConveyedAt { get; set; }
    public CrmResultConveyMethod? ResultConveyedMethod { get; set; }
    public string? ResultConveyedNote { get; set; }
    public string? AnonymousClosureNote { get; set; }
    public DateTime? ClosedAt { get; set; }
    public string? ClosedByName { get; set; }
    public CrmComplaintLinkResponse? ParentComplaint { get; set; }
    public CrmComplaintLinkResponse? DuplicateOfComplaint { get; set; }
    public List<CrmComplaintLinkResponse> FollowUpComplaints { get; set; } = [];
    public bool HasFollowUpComplaint { get; set; }
    public List<CrmComplaintUnitAnswerResponse> UnitAnswers { get; set; } = [];
    public List<CrmComplaintEventItemResponse> Events { get; set; } = [];
    public Guid RowVersion { get; set; }
}

public sealed class CrmEnumOptionResponse<TValue>
{
    public TValue Value { get; set; } = default!;
    public string Label { get; set; } = string.Empty;
}

public sealed class CrmComplaintCategoryOptionResponse
{
    public Guid Id { get; set; }
    public string CategoryCode { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}

public sealed class CrmComplaintLevelOptionResponse
{
    public CrmComplaintLevel Value { get; set; }
    public string Label { get; set; } = string.Empty;
    public string ColorHex { get; set; } = string.Empty;
    public int ResolutionTargetValue { get; set; }
    public CrmTargetUnit ResolutionTargetUnit { get; set; }

    /// <summary>Contoh "3 hari kerja", "24 jam".</summary>
    public string ResolutionTargetLabel { get; set; } = string.Empty;
}

public sealed class CrmDepartmentOptionResponse
{
    public Guid Id { get; set; }
    public string DepartmentCode { get; set; } = string.Empty;
    public string DepartmentName { get; set; } = string.Empty;
}

/// <summary>Pilihan filter daftar pengaduan. Kategori termasuk yang nonaktif agar pengaduan lama tetap dapat disaring.</summary>
public sealed class CrmComplaintFilterMetadataResponse
{
    public List<CrmEnumOptionResponse<CrmComplaintStatus>> Statuses { get; set; } = [];
    public List<CrmComplaintLevelOptionResponse> Levels { get; set; } = [];
    public List<CrmComplaintCategoryOptionResponse> Categories { get; set; } = [];
    public List<CrmDepartmentOptionResponse> Departments { get; set; } = [];
    public List<CrmEnumOptionResponse<CrmComplaintReporterType>> ReporterTypes { get; set; } = [];
    public List<CrmEnumOptionResponse<CrmComplaintIntakeChannel>> IntakeChannels { get; set; } = [];
    public List<CrmEnumOptionResponse<CrmComplaintLateFilter>> LateFilters { get; set; } = [];
}

/// <summary>Pilihan formulir catat pengaduan: hanya kategori dan departemen aktif.</summary>
public sealed class CrmComplaintFormOptionsResponse
{
    public List<CrmComplaintCategoryOptionResponse> Categories { get; set; } = [];
    public List<CrmComplaintLevelOptionResponse> Levels { get; set; } = [];
    public List<CrmDepartmentOptionResponse> Departments { get; set; } = [];
    public List<CrmEnumOptionResponse<CrmComplaintReporterType>> ReporterTypes { get; set; } = [];
    public List<CrmEnumOptionResponse<CrmComplaintIntakeChannel>> IntakeChannels { get; set; } = [];

    /// <summary>Cara penyampaian hasil ke pelapor.</summary>
    public List<CrmEnumOptionResponse<CrmResultConveyMethod>> ResultConveyMethods { get; set; } = [];

    /// <summary>Batas tanggapan awal (jam) untuk pelapor bernama (<c>MstCrmSetting.InitialResponseHours</c>).</summary>
    public int InitialResponseHours { get; set; }

    /// <summary>Waktu diterima paling awal yang boleh diisi (<c>VAL-37</c>).</summary>
    public DateTime EarliestReceivedAt { get; set; }
}
