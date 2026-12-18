using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Enums;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.RecruitmentManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.Models;
using QuilvianSystemBackend.Enums;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services
{
    public sealed record OnboardingEmployeeMasterResult(
        bool Success,
        int StatusCode,
        string? ErrorMessage,
        Guid? EmployeeId,
        string? EmployeeCode,
        bool Created,
        IReadOnlyList<string> SyncedItems)
    {
        public static OnboardingEmployeeMasterResult Fail(int statusCode, string message) =>
            new(false, statusCode, message, null, null, false, Array.Empty<string>());
    }

    public interface IOnboardingEmployeeMasterService
    {
        /// <summary>Ringkasan data master pegawai yang sudah/akan dibuat dari kasus onboarding (baca-saja).</summary>
        Task<OnboardingEmployeeMasterPreviewDto?> BuildPreviewAsync(HrdOnboardingCase onboardingCase, CancellationToken cancellationToken = default);

        /// <summary>
        /// Buat (atau aktifkan kembali untuk rehire) data master pegawai dari data rekrutmen, tautkan akun login, aktifkan
        /// profil, lalu salin STR/dokumen/MCU/alamat/bukti orientasi. Entitas ditambahkan ke DbContext; pemanggil yang menyimpan.
        /// </summary>
        Task<OnboardingEmployeeMasterResult> EnsureEmployeeForCaseAsync(
            HrdOnboardingCase onboardingCase,
            DateOnly joinDate,
            Guid actorUserId,
            string? strNumber,
            CancellationToken cancellationToken = default);

        /// <summary>Kehadiran hari pertama dibatalkan: data pegawai yang dibuat langkah ini dihapus-lunak (rehire: dinonaktifkan).</summary>
        Task RevertForCancelledAttendanceAsync(HrdOnboardingCase onboardingCase, Guid actorUserId, CancellationToken cancellationToken = default);

        /// <summary>Bukti butir orientasi yang diselesaikan sesudah hari pertama ikut disalin ke dokumen pegawai.</summary>
        Task SyncEvidenceAfterCompletionAsync(HrdOnboardingCase onboardingCase, HrdOnboardingCaseItem item, Guid actorUserId, CancellationToken cancellationToken = default);
    }

    /// <summary>
    /// PLANNING_PEGAWAI_OTOMATIS_DARI_ONBOARDING: pegawai hasil rekrutmen menjadi data master pegawai (<c>MstEmployee</c>)
    /// pada hari pertama hadir, tanpa daftar ulang di Master Data › Tambah Pegawai.
    /// </summary>
    /// <remarks>
    /// Contoh: Rani (Perawat IGD, PKWTT) hadir 11 Des 2026. Saat SDM menekan Catat Hadir Hari Pertama, data pegawai Rani
    /// terbentuk dengan NIK/nama/tanggal lahir dari lamaran, jabatan dari permintaan rekrutmen, jenis kepegawaian dari kontrak,
    /// status Masa Percobaan, dan TMT 11 Des 2026 — sehingga namanya langsung muncul di SK, Resign, dan menu lain.
    /// </remarks>
    public class OnboardingEmployeeMasterService : IOnboardingEmployeeMasterService
    {
        private const string HospitalCode = "RSMMC";
        private const string StatusActiveCode = "ACTIVE";
        private const string StatusProbationCode = "PROBATION";
        private const string DefaultEmployeeTypeCode = "LEGACY_EMPLOYEE";

        private readonly ApplicationDbContext _dbContext;
        private readonly IRecruitmentDataSyncService _syncService;

        public OnboardingEmployeeMasterService(ApplicationDbContext dbContext, IRecruitmentDataSyncService syncService)
        {
            _dbContext = dbContext;
            _syncService = syncService;
        }

        private sealed class CaseContext
        {
            public HrdCandidate Candidate { get; init; } = null!;
            public HrdJobOffer Offer { get; init; } = null!;
            public HrdCandidateScreening? Screening { get; init; }
            public HrdPreEmploymentMedicalCheck? Mcu { get; init; }
            public WfpContractHistory? Contract { get; init; }
            public MstContractType? ContractType { get; init; }
            public MstPosition? Position { get; init; }
            public string? UnitName { get; init; }
            public bool ProbationRunning { get; init; }
            public DateTime? ProbationEndDate { get; init; }
        }

        public async Task<OnboardingEmployeeMasterPreviewDto?> BuildPreviewAsync(HrdOnboardingCase onboardingCase, CancellationToken cancellationToken = default)
        {
            var ctx = await LoadContextAsync(onboardingCase, cancellationToken);
            if (ctx == null)
            {
                return null;
            }

            var employee = await _dbContext.Set<MstEmployee>().AsNoTracking()
                .FirstOrDefaultAsync(e => e.WorkforceProfileId == onboardingCase.WorkforceProfileId && !e.IsDelete, cancellationToken);
            var exists = employee != null && employee.IsActive;
            var loginUserName = await _dbContext.Users.AsNoTracking()
                .Where(u => u.WorkforceProfileId == onboardingCase.WorkforceProfileId)
                .Select(u => u.UserName)
                .FirstOrDefaultAsync(cancellationToken);

            var employmentTypeName = ctx.ContractType?.EmploymentTypeId is Guid etId
                ? await _dbContext.Set<MstEmploymentType>().AsNoTracking().Where(x => x.Id == etId).Select(x => x.EmploymentTypeName).FirstOrDefaultAsync(cancellationToken)
                : null;
            string? statusName;
            if (exists)
            {
                statusName = await _dbContext.Set<MstEmploymentStatus>().AsNoTracking().Where(x => x.Id == employee!.EmploymentStatusId).Select(x => x.EmploymentStatusName).FirstOrDefaultAsync(cancellationToken);
            }
            else
            {
                var code = ctx.ProbationRunning ? StatusProbationCode : StatusActiveCode;
                statusName = await _dbContext.Set<MstEmploymentStatus>().AsNoTracking().Where(x => x.EmploymentStatusCode == code && !x.IsDelete).Select(x => x.EmploymentStatusName).FirstOrDefaultAsync(cancellationToken);
            }

            var syncContext = BuildSyncContext(onboardingCase, ctx, employee?.Id, onboardingCase.FirstDayAttendedOn ?? DateOnly.FromDateTime(DateTime.Today), null, Guid.Empty);
            var plan = await _syncService.BuildPlanAsync(syncContext, cancellationToken);
            var synced = exists ? await _syncService.DescribeSyncedAsync(onboardingCase.WorkforceProfileId, cancellationToken) : new List<string>();

            return new OnboardingEmployeeMasterPreviewDto
            {
                Exists = exists,
                EmployeeId = exists ? employee!.Id : null,
                EmployeeCode = exists ? employee!.EmployeeCode : null,
                EmployeeNumber = exists ? employee!.EmployeeNumber : null,
                FullName = ctx.Candidate.FullName,
                MaskedIdentityNumber = MaskNik(ctx.Candidate.NationalIdNumber),
                PositionName = ctx.Position?.PositionName,
                OrganizationUnitName = ctx.UnitName,
                EmploymentTypeName = employmentTypeName,
                EmploymentStatusName = statusName,
                JoinDate = exists ? DateOnly.FromDateTime(employee!.JoinDate) : onboardingCase.FirstDayAttendedOn,
                LoginUserName = loginUserName,
                RequiresStrNumber = !exists && plan.RequiresStrNumber,
                StrNumber = plan.StrNumber,
                SyncItems = exists && synced.Count > 0 ? synced : plan.Items
            };
        }

        public async Task<OnboardingEmployeeMasterResult> EnsureEmployeeForCaseAsync(
            HrdOnboardingCase onboardingCase,
            DateOnly joinDate,
            Guid actorUserId,
            string? strNumber,
            CancellationToken cancellationToken = default)
        {
            var ctx = await LoadContextAsync(onboardingCase, cancellationToken);
            if (ctx == null)
            {
                return OnboardingEmployeeMasterResult.Fail(422, "Data pelamar, penawaran, atau serah terima untuk kasus ini tidak lengkap; data pegawai tidak dapat dibuat.");
            }

            strNumber = string.IsNullOrWhiteSpace(strNumber) ? null : strNumber.Trim();
            if (strNumber != null && (strNumber.Length > 50 || !Regex.IsMatch(strNumber, @"^[A-Za-z0-9./\- ]+$")))
            {
                return OnboardingEmployeeMasterResult.Fail(422, "Nomor STR hanya boleh berisi huruf, angka, titik, garis miring, atau tanda hubung (maks. 50 karakter).");
            }

            var plan = await _syncService.BuildPlanAsync(BuildSyncContext(onboardingCase, ctx, null, joinDate, strNumber, actorUserId), cancellationToken);
            var existing = await _dbContext.Set<MstEmployee>()
                .FirstOrDefaultAsync(e => e.WorkforceProfileId == onboardingCase.WorkforceProfileId && !e.IsDelete, cancellationToken);
            if (plan.RequiresStrNumber && (existing == null || !existing.IsActive))
            {
                return OnboardingEmployeeMasterResult.Fail(422, "Nomor STR wajib diisi untuk jabatan klinis karena dokumen STR pelamar belum bernomor.");
            }

            var nik = ctx.Candidate.NationalIdNumber.Trim();
            var nikOwner = await _dbContext.Set<MstEmployee>().AsNoTracking()
                .Where(e => e.IdentityNumber == nik && !e.IsDelete && e.WorkforceProfileId != onboardingCase.WorkforceProfileId)
                .Select(e => e.EmployeeCode)
                .FirstOrDefaultAsync(cancellationToken);
            if (nikOwner != null)
            {
                return OnboardingEmployeeMasterResult.Fail(409, $"NIK pegawai ini sudah dipakai data pegawai {nikOwner} pada profil lain. Satukan data tersebut terlebih dahulu sebelum menjadikan pegawai.");
            }

            var positionId = ctx.Position?.Id ?? onboardingCase.PositionId;
            var departmentId = ctx.Position?.DepartmentId ?? Guid.Empty;
            if (positionId == Guid.Empty || departmentId == Guid.Empty)
            {
                return OnboardingEmployeeMasterResult.Fail(422, "Jabatan atau departemen dari permintaan rekrutmen tidak ditemukan; data pegawai tidak dapat dibuat.");
            }

            var employmentTypeId = ctx.ContractType?.EmploymentTypeId;
            if (!employmentTypeId.HasValue)
            {
                return OnboardingEmployeeMasterResult.Fail(422, $"Jenis kontrak '{ctx.ContractType?.ContractTypeName ?? "-"}' belum dipetakan ke jenis kepegawaian di master. Lengkapi Master Data › Jenis Kontrak.");
            }

            var statusCode = ctx.ProbationRunning ? StatusProbationCode : StatusActiveCode;
            var employmentStatusId = await _dbContext.Set<MstEmploymentStatus>().AsNoTracking()
                .Where(x => x.EmploymentStatusCode == statusCode && !x.IsDelete)
                .Select(x => (Guid?)x.Id)
                .FirstOrDefaultAsync(cancellationToken);
            if (!employmentStatusId.HasValue)
            {
                return OnboardingEmployeeMasterResult.Fail(422, $"Status kepegawaian dengan kode {statusCode} belum ada di master.");
            }

            var (workforceTypeId, employeeCategoryId) = await ResolveTypeAndCategoryAsync(positionId, cancellationToken);
            if (workforceTypeId == Guid.Empty || employeeCategoryId == Guid.Empty)
            {
                return OnboardingEmployeeMasterResult.Fail(422, "Jenis tenaga kerja atau kategori pegawai belum tersedia di master.");
            }

            var now = DateTime.UtcNow;
            var joinDateTime = joinDate.ToDateTime(TimeOnly.MinValue);
            var created = false;
            MstEmployee employee;
            if (existing == null)
            {
                employee = new MstEmployee
                {
                    Id = Guid.NewGuid(),
                    WorkforceProfileId = onboardingCase.WorkforceProfileId,
                    EmployeeCode = await GenerateEmployeeCodeAsync(cancellationToken),
                    EmployeeNumber = await GenerateEmployeeNumberAsync(joinDateTime, cancellationToken),
                    CreateBy = actorUserId,
                    CreateDateTime = now,
                    IsDelete = false,
                    IsCancel = false
                };
                _dbContext.Set<MstEmployee>().Add(employee);
                created = true;
            }
            else
            {
                employee = existing;
                employee.UpdateBy = actorUserId;
                employee.UpdateDateTime = now;
            }

            if (created || !employee.IsActive)
            {
                // Pegawai baru, atau mantan pegawai yang kembali bekerja (rehire): seluruh data kepegawaian mengikuti rekrutmen ini.
                employee.FullName = ctx.Candidate.FullName.Trim();
                employee.Gender = MapGender(ctx.Candidate.Gender);
                employee.BirthPlace = string.IsNullOrWhiteSpace(ctx.Candidate.BirthPlace) ? employee.BirthPlace : ctx.Candidate.BirthPlace.Trim();
                employee.BirthDate = ctx.Candidate.BirthDate.ToDateTime(TimeOnly.MinValue);
                employee.IdentityType = "KTP";
                employee.IdentityNumber = nik;
                employee.Email = string.IsNullOrWhiteSpace(ctx.Candidate.Email) ? employee.Email : ctx.Candidate.Email.Trim().ToLowerInvariant();
                employee.PhoneNumber = DigitsOnly(ctx.Candidate.PhoneNumber) ?? employee.PhoneNumber;
                employee.WhatsAppNumber = DigitsOnly(ctx.Candidate.PhoneNumber) ?? employee.WhatsAppNumber;
                employee.Address = string.IsNullOrWhiteSpace(ctx.Candidate.Address) ? employee.Address : ctx.Candidate.Address.Trim();
                employee.PrimaryDepartmentId = departmentId;
                employee.PrimaryPositionId = positionId;
                employee.WorkforceTypeId = created ? workforceTypeId : (employee.WorkforceTypeId == Guid.Empty ? workforceTypeId : employee.WorkforceTypeId);
                employee.EmployeeCategoryId = created ? employeeCategoryId : (employee.EmployeeCategoryId == Guid.Empty ? employeeCategoryId : employee.EmployeeCategoryId);
                employee.EmploymentTypeId = employmentTypeId.Value;
                employee.EmploymentStatusId = employmentStatusId.Value;
                employee.ContractTypeId = ctx.Offer.ContractTypeId;
                employee.JoinDate = joinDateTime;
                employee.ProbationEndDate = ctx.ProbationEndDate;
                employee.ContractStartDate = ctx.Contract?.StartDate;
                employee.ContractEndDate = ctx.Contract?.EndDate;
                // PLAN-REPAIR-040: tanggal keluar masa kerja lama membuat payroll menghitung nol hari kerja bagi pegawai yang kembali.
                employee.ResignDate = null;
                employee.ResignReason = null;
                employee.IsActive = true;
            }

            // Akun login hasil serah terima ditautkan ke data pegawai.
            var users = await _dbContext.Users.Where(u => u.WorkforceProfileId == onboardingCase.WorkforceProfileId).ToListAsync(cancellationToken);
            foreach (var user in users.Where(u => !u.EmployeeId.HasValue || u.EmployeeId != employee.Id))
            {
                user.EmployeeId = employee.Id;
                user.UpdateDateTime = now;
            }

            // Profil aktif sejak hari pertama hadir; profil hasil rekrutmen bertipe Pegawai (keputusan 6 & 8).
            var profile = await _dbContext.MstWorkforceProfiles.FirstOrDefaultAsync(p => p.Id == onboardingCase.WorkforceProfileId, cancellationToken);
            if (profile != null)
            {
                profile.IsActive = true;
                if (profile.UserType == UserType.PermanentDoctor && !(ctx.Position?.PositionName ?? string.Empty).Contains("Dokter", StringComparison.OrdinalIgnoreCase))
                {
                    profile.UserType = UserType.Employee;
                }
                profile.PrimaryDepartmentId ??= departmentId;
                profile.PrimaryPositionId ??= positionId;
                profile.UpdateBy = actorUserId;
                profile.UpdateDateTime = now;
            }

            var synced = await _syncService.SyncAsync(BuildSyncContext(onboardingCase, ctx, employee.Id, joinDate, strNumber, actorUserId), cancellationToken);
            return new OnboardingEmployeeMasterResult(true, 200, null, employee.Id, employee.EmployeeCode, created, synced);
        }

        public async Task RevertForCancelledAttendanceAsync(HrdOnboardingCase onboardingCase, Guid actorUserId, CancellationToken cancellationToken = default)
        {
            var employee = await _dbContext.Set<MstEmployee>()
                .FirstOrDefaultAsync(e => e.WorkforceProfileId == onboardingCase.WorkforceProfileId && !e.IsDelete, cancellationToken);
            var now = DateTime.UtcNow;
            if (employee != null)
            {
                var createdByThisCase = employee.CreateDateTime >= onboardingCase.CreateDateTime;
                employee.IsActive = false;
                employee.UpdateBy = actorUserId;
                employee.UpdateDateTime = now;
                if (createdByThisCase)
                {
                    employee.IsDelete = true;
                    employee.DeleteBy = actorUserId;
                    employee.DeleteDateTime = now;
                    foreach (var user in await _dbContext.Users.Where(u => u.EmployeeId == employee.Id).ToListAsync(cancellationToken))
                    {
                        user.EmployeeId = null;
                        user.UpdateDateTime = now;
                    }
                }
            }

            var profile = await _dbContext.MstWorkforceProfiles.FirstOrDefaultAsync(p => p.Id == onboardingCase.WorkforceProfileId, cancellationToken);
            if (profile != null)
            {
                profile.IsActive = false;
                profile.UpdateBy = actorUserId;
                profile.UpdateDateTime = now;
            }

            await _syncService.RemoveSyncedAsync(onboardingCase.WorkforceProfileId, actorUserId, cancellationToken);
        }

        public async Task SyncEvidenceAfterCompletionAsync(HrdOnboardingCase onboardingCase, HrdOnboardingCaseItem item, Guid actorUserId, CancellationToken cancellationToken = default)
        {
            if (!onboardingCase.FirstDayAttendedOn.HasValue || string.IsNullOrWhiteSpace(item.EvidenceStoragePath))
            {
                return;
            }
            var hasEmployee = await _dbContext.Set<MstEmployee>().AsNoTracking()
                .AnyAsync(e => e.WorkforceProfileId == onboardingCase.WorkforceProfileId && !e.IsDelete && e.IsActive, cancellationToken);
            if (hasEmployee)
            {
                await _syncService.SyncOnboardingEvidenceAsync(onboardingCase.WorkforceProfileId, item, actorUserId, cancellationToken);
            }
        }

        /// <summary>
        /// Masa percobaan lulus → status kepegawaian Masa Percobaan menjadi Aktif Bekerja (keputusan 4). Dipanggil dari
        /// HrdProbationService (penilaian T15 disetujui) dan scheduler lulus otomatis; tidak menyimpan.
        /// </summary>
        public static async Task ApplyProbationPassedAsync(ApplicationDbContext dbContext, Guid workforceProfileId, Guid actorUserId, CancellationToken cancellationToken = default)
        {
            var statuses = await dbContext.Set<MstEmploymentStatus>().AsNoTracking()
                .Where(x => !x.IsDelete && (x.EmploymentStatusCode == StatusProbationCode || x.EmploymentStatusCode == StatusActiveCode))
                .Select(x => new { x.Id, x.EmploymentStatusCode })
                .ToListAsync(cancellationToken);
            var probationId = statuses.FirstOrDefault(s => s.EmploymentStatusCode == StatusProbationCode)?.Id;
            var activeId = statuses.FirstOrDefault(s => s.EmploymentStatusCode == StatusActiveCode)?.Id;
            if (!probationId.HasValue || !activeId.HasValue)
            {
                return;
            }
            var employee = await dbContext.Set<MstEmployee>()
                .FirstOrDefaultAsync(e => e.WorkforceProfileId == workforceProfileId && !e.IsDelete && e.EmploymentStatusId == probationId.Value, cancellationToken);
            if (employee != null)
            {
                employee.EmploymentStatusId = activeId.Value;
                employee.UpdateBy = actorUserId;
                employee.UpdateDateTime = DateTime.UtcNow;
            }
        }

        // ------------------------------------------------------------------ helper

        private async Task<CaseContext?> LoadContextAsync(HrdOnboardingCase onboardingCase, CancellationToken cancellationToken)
        {
            var handoff = await _dbContext.Set<HrdCandidateHiringHandoff>().AsNoTracking()
                .Include(h => h.Candidate!).ThenInclude(c => c.Documents)
                .Include(h => h.Offer!).ThenInclude(o => o.Application!)
                .FirstOrDefaultAsync(h => h.Id == onboardingCase.HiringHandoffId && !h.IsDelete, cancellationToken);
            if (handoff?.Candidate == null || handoff.Offer == null)
            {
                return null;
            }
            var offer = handoff.Offer;
            var screening = await _dbContext.Set<HrdCandidateScreening>().AsNoTracking()
                .FirstOrDefaultAsync(s => s.ApplicationId == offer.ApplicationId && !s.IsDelete, cancellationToken);
            var mcu = await _dbContext.Set<HrdPreEmploymentMedicalCheck>().AsNoTracking()
                .FirstOrDefaultAsync(m => m.OfferId == offer.Id && !m.IsDelete, cancellationToken);
            var contract = await _dbContext.Set<WfpContractHistory>().AsNoTracking()
                .Where(x => x.SourceDocumentId == offer.Id && !x.IsDelete)
                .OrderBy(x => x.CreateDateTime)
                .FirstOrDefaultAsync(cancellationToken);
            var contractType = offer.ContractTypeId.HasValue
                ? await _dbContext.Set<MstContractType>().AsNoTracking().FirstOrDefaultAsync(x => x.Id == offer.ContractTypeId.Value, cancellationToken)
                : null;
            var position = await _dbContext.Set<MstPosition>().AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == onboardingCase.PositionId && !p.IsDelete, cancellationToken);
            var unitName = await _dbContext.Set<MstOrganizationUnit>().AsNoTracking()
                .Where(u => u.Id == onboardingCase.OrganizationUnitId)
                .Select(u => u.UnitName)
                .FirstOrDefaultAsync(cancellationToken);

            var probation = contract == null
                ? null
                : await _dbContext.Set<HrdProbation>().AsNoTracking()
                    .Where(p => p.ContractHistoryId == contract.Id && !p.IsDelete)
                    .OrderByDescending(p => p.CreateDateTime)
                    .FirstOrDefaultAsync(cancellationToken);
            var probationRunning = probation != null
                ? probation.ProbationStatus == ProbationStatus.Running || probation.ProbationStatus == ProbationStatus.AwaitingDecision
                : contractType != null && contractType.IsProbationApplicable && !contractType.RequiresEndDate;

            return new CaseContext
            {
                Candidate = handoff.Candidate,
                Offer = offer,
                Screening = screening,
                Mcu = mcu,
                Contract = contract,
                ContractType = contractType,
                Position = position,
                UnitName = unitName,
                ProbationRunning = probationRunning,
                ProbationEndDate = probation != null ? probation.EndDate.ToDateTime(TimeOnly.MinValue) : contract?.ProbationEndDate
            };
        }

        private static RecruitmentDataSyncContext BuildSyncContext(HrdOnboardingCase onboardingCase, CaseContext ctx, Guid? employeeId, DateOnly joinDate, string? strNumber, Guid actorUserId) =>
            new()
            {
                WorkforceProfileId = onboardingCase.WorkforceProfileId,
                EmployeeId = employeeId,
                Candidate = ctx.Candidate,
                Screening = ctx.Screening,
                Mcu = ctx.Mcu,
                ApplicationNumber = ctx.Offer.Application?.ApplicationNumber,
                PositionName = ctx.Position?.PositionName,
                IsClinical = onboardingCase.IsClinical,
                JoinDate = joinDate,
                StrNumberOverride = strNumber,
                CaseItems = onboardingCase.Items?.ToList() ?? new List<HrdOnboardingCaseItem>(),
                ActorUserId = actorUserId
            };

        /// <summary>Ikuti jenis tenaga kerja & kategori yang paling banyak dipakai pegawai berjabatan sama; bila belum ada, kode LEGACY_EMPLOYEE.</summary>
        private async Task<(Guid WorkforceTypeId, Guid EmployeeCategoryId)> ResolveTypeAndCategoryAsync(Guid positionId, CancellationToken cancellationToken)
        {
            var common = await _dbContext.Set<MstEmployee>().AsNoTracking()
                .Where(e => !e.IsDelete && e.PrimaryPositionId == positionId)
                .GroupBy(e => new { e.WorkforceTypeId, e.EmployeeCategoryId })
                .OrderByDescending(g => g.Count())
                .Select(g => new { g.Key.WorkforceTypeId, g.Key.EmployeeCategoryId })
                .FirstOrDefaultAsync(cancellationToken);
            if (common != null && common.WorkforceTypeId != Guid.Empty && common.EmployeeCategoryId != Guid.Empty)
            {
                return (common.WorkforceTypeId, common.EmployeeCategoryId);
            }

            var workforceTypeId = await _dbContext.Set<MstWorkforceType>().AsNoTracking()
                .Where(x => !x.IsDelete)
                .OrderBy(x => x.WorkforceTypeCode == DefaultEmployeeTypeCode ? 0 : 1)
                .Select(x => x.Id)
                .FirstOrDefaultAsync(cancellationToken);
            var categoryId = await _dbContext.Set<MstEmployeeCategory>().AsNoTracking()
                .Where(x => !x.IsDelete)
                .OrderBy(x => x.EmployeeCategoryCode == DefaultEmployeeTypeCode ? 0 : 1)
                .Select(x => x.Id)
                .FirstOrDefaultAsync(cancellationToken);
            return (workforceTypeId, categoryId);
        }

        // Format sama dengan Master Data › Tambah Pegawai (EmployeeController.GenerateEmployeeCodeAsync/NumberAsync);
        // disalin agar EmployeeController tidak diubah (keputusan 11), disatukan kemudian.
        private async Task<string> GenerateEmployeeCodeAsync(CancellationToken cancellationToken)
        {
            const string prefix = $"EMP-{HospitalCode}-";
            var existingCount = await _dbContext.Set<MstEmployee>().IgnoreQueryFilters()
                .CountAsync(x => x.EmployeeCode.StartsWith(prefix), cancellationToken);
            var next = existingCount + 1;
            while (true)
            {
                var code = $"{prefix}{next:D5}";
                if (!await _dbContext.Set<MstEmployee>().IgnoreQueryFilters().AnyAsync(x => x.EmployeeCode == code, cancellationToken))
                {
                    return code;
                }
                next++;
            }
        }

        private async Task<string> GenerateEmployeeNumberAsync(DateTime joinDate, CancellationToken cancellationToken)
        {
            var prefix = $"{HospitalCode}-{joinDate.Date.ToString("yyyyMMdd", CultureInfo.InvariantCulture)}";
            var existingCount = await _dbContext.Set<MstEmployee>().IgnoreQueryFilters()
                .CountAsync(x => x.EmployeeNumber.StartsWith(prefix), cancellationToken);
            var next = existingCount + 1;
            while (true)
            {
                var number = $"{prefix}{next:D3}";
                if (!await _dbContext.Set<MstEmployee>().AnyAsync(x => x.EmployeeNumber == number, cancellationToken))
                {
                    return number;
                }
                next++;
            }
        }

        private static Gender MapGender(string? gender) => (gender ?? string.Empty).Trim().ToLowerInvariant() switch
        {
            "laki-laki" or "pria" or "l" or "male" => Gender.Male,
            "perempuan" or "wanita" or "p" or "female" => Gender.Female,
            _ => Gender.Unknown
        };

        private static string? DigitsOnly(string? value)
        {
            if (string.IsNullOrWhiteSpace(value)) return null;
            var digits = Regex.Replace(value, @"\D", "");
            return digits.Length == 0 ? null : digits;
        }

        private static string? MaskNik(string? nik)
        {
            if (string.IsNullOrWhiteSpace(nik) || nik.Length < 10) return nik;
            return $"{nik[..6]}••••••{nik[^4..]}";
        }
    }
}
