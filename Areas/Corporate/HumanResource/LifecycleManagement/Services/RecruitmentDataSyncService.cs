using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.CredentialingManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.CompetencyAndCredential.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.OccupationalHealthManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.RecruitmentManagement.Enums;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.RecruitmentManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.Models;
using QuilvianSystemBackend.Enums.HumanResource;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Shared.HumanResource.Helpers;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services
{
    /// <summary>Bahan sinkronisasi satu pegawai hasil rekrutmen.</summary>
    public sealed class RecruitmentDataSyncContext
    {
        public Guid WorkforceProfileId { get; init; }
        public Guid? EmployeeId { get; init; }
        public HrdCandidate Candidate { get; init; } = null!;
        public HrdCandidateScreening? Screening { get; init; }
        public HrdPreEmploymentMedicalCheck? Mcu { get; init; }
        public string? ApplicationNumber { get; init; }
        public string? PositionName { get; init; }
        public bool IsClinical { get; init; }
        public DateOnly JoinDate { get; init; }
        public string? StrNumberOverride { get; init; }
        public IReadOnlyCollection<HrdOnboardingCaseItem> CaseItems { get; init; } = Array.Empty<HrdOnboardingCaseItem>();
        public Guid ActorUserId { get; init; }
    }

    public sealed class RecruitmentDataSyncPlan
    {
        public bool RequiresStrNumber { get; init; }
        public string? StrNumber { get; init; }
        public List<string> Items { get; init; } = new();
    }

    public interface IRecruitmentDataSyncService
    {
        /// <summary>Daftar data rekrutmen yang akan disalin (untuk ringkasan dialog), tanpa menulis apa pun.</summary>
        Task<RecruitmentDataSyncPlan> BuildPlanAsync(RecruitmentDataSyncContext context, CancellationToken cancellationToken = default);

        /// <summary>Daftar data rekrutmen yang sudah tersalin ke profil (penanda sumber).</summary>
        Task<List<string>> DescribeSyncedAsync(Guid workforceProfileId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Salin STR, dokumen pelamar, hasil MCU, alamat, dan bukti orientasi ke profil tenaga kerja. Idempoten (penanda
        /// sumber di keterangan). Entitas ditambahkan ke DbContext; penyimpanan dilakukan pemanggil.
        /// </summary>
        Task<List<string>> SyncAsync(RecruitmentDataSyncContext context, CancellationToken cancellationToken = default);

        /// <summary>Salin bukti satu butir orientasi yang diselesaikan sesudah hari pertama.</summary>
        Task<bool> SyncOnboardingEvidenceAsync(Guid workforceProfileId, HrdOnboardingCaseItem item, Guid actorUserId, CancellationToken cancellationToken = default);

        /// <summary>Hapus-lunak semua data hasil sinkronisasi (dipakai saat kehadiran hari pertama dibatalkan).</summary>
        Task<int> RemoveSyncedAsync(Guid workforceProfileId, Guid actorUserId, CancellationToken cancellationToken = default);
    }

    /// <summary>
    /// PLANNING_PEGAWAI_OTOMATIS_DARI_ONBOARDING bagian 5.3 B2–B11: data yang sudah dikumpulkan saat rekrutmen tidak diketik
    /// ulang. Berkas disalin dari penyimpanan lamaran (<c>HrAttachmentStorage</c>) ke folder pegawai
    /// (<c>/uploads/human-resource/workforce/{profil}/…</c>), karena berkas lamaran mengikuti masa retensi pelamar.
    /// </summary>
    public class RecruitmentDataSyncService : IRecruitmentDataSyncService
    {
        private const string CandidateDocumentCategory = "recruitment-candidate-document";
        private const string McuCertificateCategory = "recruitment-mcu-certificate";
        private const string HealthRecordCodePrefix = "HLT-RSMMC-";
        private static readonly string[] SyncMarkers = { "[REC:", "[MCU:", "[ADDR:", "[ONB:" };

        private readonly ApplicationDbContext _dbContext;
        private readonly HrAttachmentStorage _attachmentStorage;
        private readonly IWebHostEnvironment _environment;
        private readonly IConfiguration _configuration;

        public RecruitmentDataSyncService(
            ApplicationDbContext dbContext,
            HrAttachmentStorage attachmentStorage,
            IWebHostEnvironment environment,
            IConfiguration configuration)
        {
            _dbContext = dbContext;
            _attachmentStorage = attachmentStorage;
            _environment = environment;
            _configuration = configuration;
        }

        public Task<RecruitmentDataSyncPlan> BuildPlanAsync(RecruitmentDataSyncContext context, CancellationToken cancellationToken = default)
        {
            var docs = ActiveDocuments(context.Candidate);
            var items = new List<string>();
            var strDoc = docs.FirstOrDefault(d => d.DocumentType == DocumentType.StrCertificate);
            var strNumber = ResolveStrNumber(context, strDoc);
            var requiresStrNumber = context.IsClinical && strDoc != null && string.IsNullOrWhiteSpace(strNumber);

            if (strDoc != null)
            {
                var lifetime = !(strDoc.ValidUntil ?? context.Screening?.StrExpiryDate).HasValue;
                items.Add(lifetime ? "STR (seumur hidup)" : $"STR (berlaku s.d. {(strDoc.ValidUntil ?? context.Screening!.StrExpiryDate)!.Value:dd-MM-yyyy})");
            }
            foreach (var d in docs.Where(d => d.DocumentType != DocumentType.StrCertificate))
            {
                items.Add(DocumentLabel(d));
            }
            if (context.Mcu != null && (context.Mcu.ClearanceResult == McuClearanceResult.Fit || context.Mcu.ClearanceResult == McuClearanceResult.FitWithRestrictions))
            {
                items.Add(context.Mcu.ClearanceResult == McuClearanceResult.Fit ? "MCU Pra-Kerja (Laik)" : "MCU Pra-Kerja (Laik dengan batasan)");
            }
            if (!string.IsNullOrWhiteSpace(context.Candidate.Address))
            {
                items.Add("Alamat domisili");
            }
            var evidenceCount = context.CaseItems.Count(i => !i.IsDelete && !string.IsNullOrWhiteSpace(i.EvidenceStoragePath));
            if (evidenceCount > 0)
            {
                items.Add($"Bukti orientasi ({evidenceCount} berkas)");
            }

            return Task.FromResult(new RecruitmentDataSyncPlan
            {
                RequiresStrNumber = requiresStrNumber,
                StrNumber = strNumber,
                Items = items
            });
        }

        public async Task<List<string>> DescribeSyncedAsync(Guid workforceProfileId, CancellationToken cancellationToken = default)
        {
            var result = new List<string>();
            var licenses = await _dbContext.Set<WfpCredentialLicense>().AsNoTracking()
                .Where(x => x.WorkforceProfileId == workforceProfileId && !x.IsDelete && x.Description != null && x.Description.Contains("[REC:"))
                .Select(x => new { x.LicenseType, x.IsLifetimeStr, x.ExpiredDate })
                .ToListAsync(cancellationToken);
            result.AddRange(licenses.Select(l => l.IsLifetimeStr ? $"{l.LicenseType} (seumur hidup)" : $"{l.LicenseType} (berlaku s.d. {l.ExpiredDate:dd-MM-yyyy})"));

            var documents = await _dbContext.Set<WfpDocument>().AsNoTracking()
                .Where(x => x.WorkforceProfileId == workforceProfileId && !x.IsDelete && x.Description != null && (x.Description.Contains("[REC:") || x.Description.Contains("[ONB:")))
                .Select(x => new { x.DocumentName, IsOnboarding = x.Description!.Contains("[ONB:") })
                .ToListAsync(cancellationToken);
            result.AddRange(documents.Where(d => !d.IsOnboarding).Select(d => d.DocumentName));
            var onboardingCount = documents.Count(d => d.IsOnboarding);
            if (onboardingCount > 0) result.Add($"Bukti orientasi ({onboardingCount} berkas)");

            var certificates = await _dbContext.Set<WfpCertification>().AsNoTracking()
                .Where(x => x.WorkforceProfileId == workforceProfileId && !x.IsDelete && x.Description != null && x.Description.Contains("[REC:"))
                .Select(x => x.CertificationName)
                .ToListAsync(cancellationToken);
            result.AddRange(certificates);

            if (await _dbContext.Set<WfpHealthRecord>().AsNoTracking().AnyAsync(x => x.WorkforceProfileId == workforceProfileId && !x.IsDelete && x.Description != null && x.Description.Contains("[MCU:"), cancellationToken))
                result.Add("MCU Pra-Kerja");
            if (await _dbContext.Set<WfpAddress>().AsNoTracking().AnyAsync(x => x.WorkforceProfileId == workforceProfileId && !x.IsDelete && x.Description != null && x.Description.Contains("[ADDR:"), cancellationToken))
                result.Add("Alamat domisili");
            return result;
        }

        public async Task<List<string>> SyncAsync(RecruitmentDataSyncContext context, CancellationToken cancellationToken = default)
        {
            var synced = new List<string>();
            var profileId = context.WorkforceProfileId;
            var docs = ActiveDocuments(context.Candidate);
            var now = DateTime.UtcNow;
            var sourceNote = string.IsNullOrWhiteSpace(context.ApplicationNumber)
                ? "Disalin dari dokumen lamaran"
                : $"Disalin dari dokumen lamaran {context.ApplicationNumber}";

            foreach (var doc in docs)
            {
                var marker = $"[REC:{doc.Id:N}]";
                if (await HasMarkerAsync(profileId, marker, cancellationToken))
                {
                    continue;
                }

                var sourcePath = ResolveAttachmentPath(doc.FilePath, CandidateDocumentCategory);

                if (doc.DocumentType == DocumentType.StrCertificate)
                {
                    var number = ResolveStrNumber(context, doc);
                    if (string.IsNullOrWhiteSpace(number))
                    {
                        // Jabatan non-klinis dengan STR tanpa nomor: tetap diarsipkan sebagai dokumen lisensi.
                        await AddDocumentAsync(profileId, doc, "License", "Surat Tanda Registrasi (STR)", sourcePath, marker, sourceNote, context.ActorUserId, cancellationToken);
                        synced.Add("STR (arsip, tanpa nomor)");
                        continue;
                    }
                    if (await _dbContext.Set<WfpCredentialLicense>().AnyAsync(x => x.WorkforceProfileId == profileId && !x.IsDelete && x.IsActive && !x.IsRevoked && x.LicenseType == "STR" && x.LicenseNumber == number.Trim(), cancellationToken))
                    {
                        continue;
                    }
                    var expiry = doc.ValidUntil ?? context.Screening?.StrExpiryDate;
                    var isLifetime = !expiry.HasValue;
                    var expiredDate = isLifetime
                        ? DateTime.SpecifyKind(new DateTime(2099, 12, 31, 23, 59, 59), DateTimeKind.Utc)
                        : DateTime.SpecifyKind(expiry!.Value.ToDateTime(TimeOnly.MinValue), DateTimeKind.Utc);
                    var issueDate = doc.ValidFrom.HasValue
                        ? DateTime.SpecifyKind(doc.ValidFrom.Value.ToDateTime(TimeOnly.MinValue), DateTimeKind.Utc)
                        : DateTime.SpecifyKind((doc.VerifiedAt ?? doc.CreateDateTime).Date, DateTimeKind.Utc);
                    var copied = await CopyFileAsync(sourcePath, profileId, "credentials", cancellationToken);
                    var issueNote = doc.ValidFrom.HasValue ? string.Empty : " Tanggal terbit belum tercatat di lamaran; diisi tanggal unggah — mohon diperbarui.";
                    _dbContext.Set<WfpCredentialLicense>().Add(new WfpCredentialLicense
                    {
                        Id = Guid.NewGuid(),
                        WorkforceProfileId = profileId,
                        LicenseTypeId = await ResolveLicenseTypeIdAsync("STR", context.PositionName, cancellationToken),
                        LicenseType = "STR",
                        LicenseNumber = number.Trim(),
                        Issuer = "Konsil Kesehatan Indonesia",
                        IssueDate = issueDate,
                        ExpiredDate = expiredDate,
                        IsLifetimeStr = isLifetime,
                        IsPsvVerified = false,
                        ExpiryRadarStatus = RadarStatus((expiredDate.Date - now.Date).Days, isLifetime),
                        VerificationStatus = CredentialVerificationStatus.PendingVerification,
                        IsPrimary = false,
                        IsVerified = false,
                        VerificationNotes = $"Berkas STR diperiksa saat seleksi administrasi{(context.Screening != null ? $" ({context.Screening.ScreeningDate:dd-MM-yyyy})" : string.Empty)}. Verifikasi sumber primer (PSV) dilakukan di modul Kredensial.{issueNote}",
                        BlocksSchedulingWhenInvalid = true,
                        BlocksClinicalServiceWhenInvalid = true,
                        FilePath = copied?.PublicPath,
                        FileContentType = copied?.ContentType,
                        Description = $"{sourceNote}. {marker}",
                        IsActive = true,
                        CreateBy = context.ActorUserId,
                        CreateDateTime = now
                    });
                    synced.Add(isLifetime ? "STR (seumur hidup)" : "STR");
                    continue;
                }

                if (doc.DocumentType == DocumentType.CompetencyCertificate && doc.ValidFrom.HasValue)
                {
                    var copied = await CopyFileAsync(sourcePath, profileId, "certifications", cancellationToken);
                    _dbContext.Set<WfpCertification>().Add(new WfpCertification
                    {
                        Id = Guid.NewGuid(),
                        WorkforceProfileId = profileId,
                        CertificationType = "Kompetensi",
                        CertificationName = string.IsNullOrWhiteSpace(doc.DocumentTitle) ? "Sertifikat Kompetensi" : doc.DocumentTitle.Trim(),
                        CertificateNumber = doc.DocumentNumber?.Trim(),
                        IssueDate = DateTime.SpecifyKind(doc.ValidFrom.Value.ToDateTime(TimeOnly.MinValue), DateTimeKind.Utc),
                        ExpiredDate = doc.ValidUntil.HasValue ? DateTime.SpecifyKind(doc.ValidUntil.Value.ToDateTime(TimeOnly.MinValue), DateTimeKind.Utc) : null,
                        IsLifetime = !doc.ValidUntil.HasValue,
                        FilePath = copied?.PublicPath,
                        FileContentType = copied?.ContentType,
                        IsVerified = false,
                        VerificationStatus = "Pending",
                        BlocksSchedulingWhenInvalid = false,
                        BlocksClinicalServiceWhenInvalid = false,
                        IsActive = true,
                        Description = $"{sourceNote}. {marker}",
                        CreateBy = context.ActorUserId,
                        CreateDateTime = now
                    });
                    synced.Add(string.IsNullOrWhiteSpace(doc.DocumentTitle) ? "Sertifikat Kompetensi" : doc.DocumentTitle.Trim());
                    continue;
                }

                var (type, name) = MapDocument(doc);
                await AddDocumentAsync(profileId, doc, type, name, sourcePath, marker, sourceNote, context.ActorUserId, cancellationToken);
                synced.Add(name);
            }

            // B8 — hasil MCU pra-kerja → rekam kesehatan kerja
            if (context.Mcu != null && (context.Mcu.ClearanceResult == McuClearanceResult.Fit || context.Mcu.ClearanceResult == McuClearanceResult.FitWithRestrictions))
            {
                var marker = $"[MCU:{context.Mcu.Id:N}]";
                if (!await _dbContext.Set<WfpHealthRecord>().AnyAsync(x => x.WorkforceProfileId == profileId && !x.IsDelete && x.Description != null && x.Description.Contains(marker), cancellationToken))
                {
                    var copied = await CopyFileAsync(ResolveAttachmentPath(context.Mcu.CertificateFilePath, McuCertificateCategory), profileId, "health-records", cancellationToken);
                    var restricted = context.Mcu.ClearanceResult == McuClearanceResult.FitWithRestrictions;
                    _dbContext.Set<WfpHealthRecord>().Add(new WfpHealthRecord
                    {
                        Id = Guid.NewGuid(),
                        WorkforceProfileId = profileId,
                        EmployeeId = context.EmployeeId,
                        RecordCode = await NextHealthRecordCodeAsync(cancellationToken),
                        RecordType = "FitnessToWork",
                        RecordDate = DateTime.SpecifyKind((context.Mcu.CheckDate ?? context.Mcu.ReferralDate), DateTimeKind.Utc),
                        ProviderName = context.Mcu.ClinicOrFacility,
                        AdministrativeResultStatus = restricted ? "Laik dengan batasan" : "Laik kerja",
                        AdministrativeSummary = $"MCU pra-kerja {context.Mcu.ReferralNumber}" + (string.IsNullOrWhiteSpace(context.Mcu.ExaminingDoctorName) ? string.Empty : $", dokter pemeriksa {context.Mcu.ExaminingDoctorName}"),
                        ClinicalSummaryRestricted = context.Mcu.DoctorNotes,
                        AccessClassification = "Restricted",
                        IsSensitive = true,
                        IsFitToWork = true,
                        WorkRestrictionRequired = restricted,
                        FilePath = copied?.PublicPath,
                        FileContentType = copied?.ContentType,
                        IsVerified = true,
                        VerifiedByUserId = context.ActorUserId,
                        VerifiedAt = now,
                        IsActive = true,
                        Description = $"Disalin dari hasil MCU pra-kerja rekrutmen. {marker}",
                        CreateBy = context.ActorUserId,
                        CreateDateTime = now
                    });
                    synced.Add(restricted ? "MCU Pra-Kerja (Laik dengan batasan)" : "MCU Pra-Kerja (Laik)");
                }
            }

            // B10 — alamat domisili
            if (!string.IsNullOrWhiteSpace(context.Candidate.Address))
            {
                var marker = $"[ADDR:{context.Candidate.Id:N}]";
                if (!await _dbContext.Set<WfpAddress>().AnyAsync(x => x.WorkforceProfileId == profileId && !x.IsDelete && x.Description != null && x.Description.Contains(marker), cancellationToken))
                {
                    var hasPrimary = await _dbContext.Set<WfpAddress>().AnyAsync(x => x.WorkforceProfileId == profileId && !x.IsDelete && x.IsActive && x.IsPrimary, cancellationToken);
                    _dbContext.Set<WfpAddress>().Add(new WfpAddress
                    {
                        Id = Guid.NewGuid(),
                        WorkforceProfileId = profileId,
                        AddressType = "Domicile",
                        AddressLine = context.Candidate.Address.Trim(),
                        IsPrimary = !hasPrimary,
                        EffectiveStartDate = DateTime.SpecifyKind(context.JoinDate.ToDateTime(TimeOnly.MinValue), DateTimeKind.Utc),
                        IsVerified = false,
                        IsActive = true,
                        Description = $"Disalin dari data pelamar. {marker}",
                        CreateBy = context.ActorUserId,
                        CreateDateTime = now
                    });
                    synced.Add("Alamat domisili");
                }
            }

            // B11 — bukti butir orientasi yang sudah diunggah
            foreach (var item in context.CaseItems.Where(i => !i.IsDelete && !string.IsNullOrWhiteSpace(i.EvidenceStoragePath)))
            {
                if (await SyncOnboardingEvidenceAsync(profileId, item, context.ActorUserId, cancellationToken))
                {
                    synced.Add($"Bukti orientasi: {item.ItemName}");
                }
            }

            return synced;
        }

        public async Task<bool> SyncOnboardingEvidenceAsync(Guid workforceProfileId, HrdOnboardingCaseItem item, Guid actorUserId, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(item.EvidenceStoragePath))
            {
                return false;
            }
            var marker = $"[ONB:{item.Id:N}]";
            if (await HasMarkerAsync(workforceProfileId, marker, cancellationToken))
            {
                return false;
            }
            var physical = ResolveContentRootPath(item.EvidenceStoragePath);
            var copied = await CopyFileAsync(physical, workforceProfileId, "documents", cancellationToken);
            if (copied == null)
            {
                return false;
            }
            var now = DateTime.UtcNow;
            _dbContext.Set<WfpDocument>().Add(new WfpDocument
            {
                Id = Guid.NewGuid(),
                WorkforceProfileId = workforceProfileId,
                DocumentType = "Employment",
                DocumentName = Truncate($"Bukti orientasi: {item.ItemName}", 200),
                IssueDate = item.CompletedAt.HasValue ? DateTime.SpecifyKind(item.CompletedAt.Value, DateTimeKind.Utc) : now,
                FilePath = copied.PublicPath,
                FileContentType = copied.ContentType,
                OriginalFileName = item.EvidenceFileName,
                StoredFileName = copied.StoredFileName,
                FileSizeBytes = copied.SizeBytes,
                FileChecksum = copied.Checksum,
                IsConfidential = false,
                IsVerified = true,
                VerifiedAt = item.CompletedAt ?? now,
                VerifiedByUserId = item.CompletedByUserId ?? actorUserId,
                VerificationNote = "Diterima saat butir orientasi onboarding diselesaikan.",
                Description = $"Disalin dari bukti butir onboarding. {marker}",
                IsActive = true,
                CreateBy = actorUserId,
                CreateDateTime = now
            });
            return true;
        }

        public async Task<int> RemoveSyncedAsync(Guid workforceProfileId, Guid actorUserId, CancellationToken cancellationToken = default)
        {
            var now = DateTime.UtcNow;
            var count = 0;
            bool IsSynced(string? description) => description != null && SyncMarkers.Any(description.Contains);

            foreach (var x in (await _dbContext.Set<WfpDocument>().Where(x => x.WorkforceProfileId == workforceProfileId && !x.IsDelete && x.Description != null).ToListAsync(cancellationToken)).Where(x => IsSynced(x.Description)))
            { x.IsDelete = true; x.IsActive = false; x.DeleteBy = actorUserId; x.DeleteDateTime = now; count++; }
            foreach (var x in (await _dbContext.Set<WfpCredentialLicense>().Where(x => x.WorkforceProfileId == workforceProfileId && !x.IsDelete && x.Description != null).ToListAsync(cancellationToken)).Where(x => IsSynced(x.Description)))
            { x.IsDelete = true; x.IsActive = false; x.DeleteBy = actorUserId; x.DeleteDateTime = now; count++; }
            foreach (var x in (await _dbContext.Set<WfpCertification>().Where(x => x.WorkforceProfileId == workforceProfileId && !x.IsDelete && x.Description != null).ToListAsync(cancellationToken)).Where(x => IsSynced(x.Description)))
            { x.IsDelete = true; x.IsActive = false; x.DeleteBy = actorUserId; x.DeleteDateTime = now; count++; }
            foreach (var x in (await _dbContext.Set<WfpHealthRecord>().Where(x => x.WorkforceProfileId == workforceProfileId && !x.IsDelete && x.Description != null).ToListAsync(cancellationToken)).Where(x => IsSynced(x.Description)))
            { x.IsDelete = true; x.IsActive = false; x.DeleteBy = actorUserId; x.DeleteDateTime = now; count++; }
            foreach (var x in (await _dbContext.Set<WfpAddress>().Where(x => x.WorkforceProfileId == workforceProfileId && !x.IsDelete && x.Description != null).ToListAsync(cancellationToken)).Where(x => IsSynced(x.Description)))
            { x.IsDelete = true; x.IsActive = false; x.DeleteBy = actorUserId; x.DeleteDateTime = now; count++; }
            return count;
        }

        // ------------------------------------------------------------------ helper

        private static List<HrdCandidateDocument> ActiveDocuments(HrdCandidate candidate) =>
            (candidate.Documents ?? new List<HrdCandidateDocument>())
                .Where(d => !d.IsDelete)
                .OrderBy(d => d.DocumentType)
                .ThenByDescending(d => d.CreateDateTime)
                .GroupBy(d => d.DocumentType == DocumentType.Other ? d.Id.ToString() : d.DocumentType.ToString())
                .Select(g => g.First())
                .ToList();

        private static string? ResolveStrNumber(RecruitmentDataSyncContext context, HrdCandidateDocument? strDoc)
        {
            if (strDoc != null && !string.IsNullOrWhiteSpace(strDoc.DocumentNumber)) return strDoc.DocumentNumber.Trim();
            if (!string.IsNullOrWhiteSpace(context.Screening?.StrNumber)) return context.Screening!.StrNumber!.Trim();
            return string.IsNullOrWhiteSpace(context.StrNumberOverride) ? null : context.StrNumberOverride.Trim();
        }

        private static string DocumentLabel(HrdCandidateDocument doc) => MapDocument(doc).Name;

        private static (string Type, string Name) MapDocument(HrdCandidateDocument doc) => doc.DocumentType switch
        {
            DocumentType.IdentityCard => ("Identity", "Kartu Tanda Penduduk (KTP)"),
            DocumentType.CurriculumVitae => ("Employment", "Daftar Riwayat Hidup (CV)"),
            DocumentType.DiplomaCertificate => ("Education", "Ijazah Pendidikan Terakhir"),
            DocumentType.Transcript => ("Education", "Transkrip Nilai"),
            DocumentType.SipCertificate => ("License", "SIP (arsip dari lamaran)"),
            DocumentType.CompetencyCertificate => ("Certification", string.IsNullOrWhiteSpace(doc.DocumentTitle) ? "Sertifikat Kompetensi" : doc.DocumentTitle.Trim()),
            DocumentType.HealthCertificate => ("Medical", "Surat Keterangan Sehat"),
            DocumentType.StrCertificate => ("License", "Surat Tanda Registrasi (STR)"),
            _ => ("Other", string.IsNullOrWhiteSpace(doc.DocumentTitle) ? "Dokumen Lamaran Lainnya" : doc.DocumentTitle.Trim())
        };

        private async Task AddDocumentAsync(Guid profileId, HrdCandidateDocument doc, string type, string name, string? sourcePath, string marker, string sourceNote, Guid actorUserId, CancellationToken cancellationToken)
        {
            var copied = await CopyFileAsync(sourcePath, profileId, "documents", cancellationToken);
            var isConfidential = doc.DocumentType == DocumentType.IdentityCard || doc.DocumentType == DocumentType.HealthCertificate;
            _dbContext.Set<WfpDocument>().Add(new WfpDocument
            {
                Id = Guid.NewGuid(),
                WorkforceProfileId = profileId,
                DocumentType = type,
                DocumentName = Truncate(name, 200),
                DocumentNumber = doc.DocumentType == DocumentType.IdentityCard ? doc.Candidate?.NationalIdNumber ?? doc.DocumentNumber : doc.DocumentNumber,
                IssueDate = doc.ValidFrom.HasValue ? DateTime.SpecifyKind(doc.ValidFrom.Value.ToDateTime(TimeOnly.MinValue), DateTimeKind.Utc) : null,
                ExpiredDate = doc.ValidUntil.HasValue ? DateTime.SpecifyKind(doc.ValidUntil.Value.ToDateTime(TimeOnly.MinValue), DateTimeKind.Utc) : null,
                FilePath = copied?.PublicPath,
                FileContentType = copied?.ContentType ?? doc.MimeType,
                OriginalFileName = copied == null ? null : $"{name}{Path.GetExtension(copied.StoredFileName)}",
                StoredFileName = copied?.StoredFileName,
                FileSizeBytes = copied?.SizeBytes,
                FileChecksum = copied?.Checksum,
                IsConfidential = isConfidential,
                IsVerified = doc.IsVerified,
                VerifiedAt = doc.IsVerified ? doc.VerifiedAt ?? DateTime.UtcNow : null,
                VerificationNote = doc.IsVerified ? "Diperiksa saat seleksi administrasi rekrutmen." : null,
                Description = $"{sourceNote}. {marker}",
                IsActive = true,
                CreateBy = actorUserId,
                CreateDateTime = DateTime.UtcNow
            });
        }

        private async Task<bool> HasMarkerAsync(Guid profileId, string marker, CancellationToken cancellationToken)
        {
            return await _dbContext.Set<WfpDocument>().AnyAsync(x => x.WorkforceProfileId == profileId && !x.IsDelete && x.Description != null && x.Description.Contains(marker), cancellationToken)
                || await _dbContext.Set<WfpCredentialLicense>().AnyAsync(x => x.WorkforceProfileId == profileId && !x.IsDelete && x.Description != null && x.Description.Contains(marker), cancellationToken)
                || await _dbContext.Set<WfpCertification>().AnyAsync(x => x.WorkforceProfileId == profileId && !x.IsDelete && x.Description != null && x.Description.Contains(marker), cancellationToken);
        }

        private async Task<Guid?> ResolveLicenseTypeIdAsync(string prefix, string? positionName, CancellationToken cancellationToken)
        {
            var types = await _dbContext.Set<MstLicenseType>().AsNoTracking()
                .Where(t => !t.IsDelete && t.LicenseTypeName.StartsWith(prefix))
                .Select(t => new { t.Id, t.LicenseTypeName })
                .ToListAsync(cancellationToken);
            if (types.Count == 0 || string.IsNullOrWhiteSpace(positionName)) return null;

            var position = positionName.Trim();
            var keyword = position.Contains("Perawat", StringComparison.OrdinalIgnoreCase) || position.Contains("Ners", StringComparison.OrdinalIgnoreCase) ? "Keperawatan"
                : position.Contains("Bidan", StringComparison.OrdinalIgnoreCase) ? "Kebidanan"
                : position.Contains("Apoteker", StringComparison.OrdinalIgnoreCase) ? "Apoteker"
                : position.Contains("Spesialis", StringComparison.OrdinalIgnoreCase) ? "Dokter Spesialis"
                : position.Contains("Dokter", StringComparison.OrdinalIgnoreCase) ? "Dokter Umum"
                : position.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? position;
            return types.FirstOrDefault(t => t.LicenseTypeName.Contains(keyword, StringComparison.OrdinalIgnoreCase))?.Id;
        }

        private static string RadarStatus(int daysRemaining, bool isLifetime)
        {
            if (isLifetime) return "Normal";
            if (daysRemaining <= 0) return "ExpiredH0";
            if (daysRemaining <= 7) return "H7";
            if (daysRemaining <= 30) return "H30";
            if (daysRemaining <= 60) return "H60";
            if (daysRemaining <= 90) return "H90";
            return "Normal";
        }

        private async Task<string> NextHealthRecordCodeAsync(CancellationToken cancellationToken)
        {
            var codes = await _dbContext.Set<WfpHealthRecord>().AsNoTracking()
                .Where(x => x.RecordCode.StartsWith(HealthRecordCodePrefix))
                .Select(x => x.RecordCode)
                .ToListAsync(cancellationToken);
            var used = codes.Select(c => c.Replace(HealthRecordCodePrefix, string.Empty))
                .Where(c => int.TryParse(c, out _)).Select(int.Parse).ToHashSet();
            var next = 1;
            while (used.Contains(next)) next++;
            return $"{HealthRecordCodePrefix}{next:D5}";
        }

        private string? ResolveAttachmentPath(string? key, string category)
        {
            if (string.IsNullOrWhiteSpace(key)) return null;
            if (HrAttachmentStorage.CategoryOf(key) != null)
            {
                try { return _attachmentStorage.Open(key, category).PhysicalPath; }
                catch (KeyNotFoundException) { return null; }
            }
            // Berkas lama yang tersimpan di folder unggahan publik.
            return ResolveUploadPath(key);
        }

        private string? ResolveContentRootPath(string relative)
        {
            var root = Path.GetFullPath(_environment.ContentRootPath ?? AppContext.BaseDirectory);
            var full = Path.GetFullPath(Path.Combine(root, relative.Replace('/', Path.DirectorySeparatorChar)));
            return full.StartsWith(root, StringComparison.OrdinalIgnoreCase) && File.Exists(full) ? full : null;
        }

        private string? ResolveUploadPath(string publicPath)
        {
            var normalized = publicPath.Replace("\\", "/");
            var requestPath = PublicRequestPath();
            if (normalized.StartsWith(requestPath, StringComparison.OrdinalIgnoreCase)) normalized = normalized[requestPath.Length..];
            var root = UploadRootPath();
            var full = Path.GetFullPath(Path.Combine(root, normalized.TrimStart('/').Replace('/', Path.DirectorySeparatorChar)));
            return full.StartsWith(root, StringComparison.OrdinalIgnoreCase) && File.Exists(full) ? full : null;
        }

        private string UploadRootPath()
        {
            var configured = _configuration["FileStorage:UploadRootPath"];
            var path = string.IsNullOrWhiteSpace(configured) ? Path.Combine(_environment.ContentRootPath, "uploads") : configured.Trim();
            if (!Path.IsPathRooted(path)) path = Path.Combine(_environment.ContentRootPath, path);
            path = Path.GetFullPath(path);
            Directory.CreateDirectory(path);
            return path;
        }

        private string PublicRequestPath()
        {
            var value = (_configuration["FileStorage:PublicRequestPath"] ?? "/uploads").Replace("\\", "/").Trim();
            if (!value.StartsWith('/')) value = "/" + value;
            return value.TrimEnd('/');
        }

        private sealed record CopiedFile(string PublicPath, string ContentType, string StoredFileName, long SizeBytes, string Checksum);

        private async Task<CopiedFile?> CopyFileAsync(string? sourcePhysicalPath, Guid profileId, string folder, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(sourcePhysicalPath) || !File.Exists(sourcePhysicalPath)) return null;
            var extension = Path.GetExtension(sourcePhysicalPath).ToLowerInvariant();
            var storedFileName = $"{Guid.NewGuid():N}{extension}";
            var relativeDirectory = Path.Combine("human-resource", "workforce", profileId.ToString(), folder);
            var directory = Path.Combine(UploadRootPath(), relativeDirectory);
            Directory.CreateDirectory(directory);
            var destination = Path.Combine(directory, storedFileName);

            await using (var input = new FileStream(sourcePhysicalPath, FileMode.Open, FileAccess.Read, FileShare.Read))
            await using (var output = new FileStream(destination, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                await input.CopyToAsync(output, cancellationToken);
            }

            string checksum;
            await using (var stream = new FileStream(destination, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                using var sha256 = SHA256.Create();
                checksum = Convert.ToHexString(await sha256.ComputeHashAsync(stream, cancellationToken)).ToLowerInvariant();
            }

            var contentType = extension switch
            {
                ".pdf" => "application/pdf",
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".webp" => "image/webp",
                _ => "application/octet-stream"
            };
            var publicPath = $"{PublicRequestPath()}/{relativeDirectory.Replace(Path.DirectorySeparatorChar, '/')}/{storedFileName}";
            return new CopiedFile(publicPath, contentType, storedFileName, new FileInfo(destination).Length, checksum);
        }

        private static string Truncate(string value, int max) => value.Length <= max ? value : value[..max];
    }
}
