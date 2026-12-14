using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Enums;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Models;
using QuilvianSystemBackend.Helpers.QuilvianSystemBackend.Helpers;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Services.Logging;
using System.Security.Claims;

namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Services
{
    /// <summary>
    /// Setelan batas waktu pelaporan kritis per disiplin — berapa menit sesudah rilis tiap tingkat
    /// eskalasi jatuh tempo, dan siapa penerimanya (<c>LAB-DEC-327</c>, <c>LAB-DEC-329</c>,
    /// <c>LAB-DEC-335</c>; <c>r53</c> 48.3).
    ///
    /// <b>Setiap perubahan adalah versi baru yang diajukan, bukan suntingan.</b> Versi baru belum
    /// dipakai sampai disetujui pemegang <c>LabCriticalBound : Approve</c> yang bukan pengusulnya dan
    /// saat berlakunya tiba (<c>AC-410</c>). Kejadian kritis menyalin tingkat dari versi yang
    /// berlaku <i>saat rilis</i> (<see cref="GetInForceAsync"/>, <c>AC-413</c>), sehingga persetujuan
    /// sesudahnya tidak mengubah jam kejadian yang sudah terbuka.
    ///
    /// <b>Satu versi berlaku per disiplin pada setiap saat.</b> Saat sebuah versi disetujui, setiap
    /// versi disetujui lain disiplin itu yang masih berlaku atau terjadwal sesudah waktu berlaku
    /// versi baru diakhiri pada waktu tersebut — termasuk versi terjadwal yang belum sempat berlaku.
    /// Keputusan terakhir yang menentukan mulai saat berlakunya.
    /// </summary>
    public class LabCriticalSlaService
    {
        private const string LogCategory = "HealthServices.LaboratoryManagement";

        public const int MaxLevels = 5;
        public const int MinDelayMinutes = 1;
        public const int MaxDelayMinutes = 1440;
        private const int MaxTextLength = 500;

        private readonly ApplicationDbContext _dbContext;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly LoggerService _loggerService;

        public LabCriticalSlaService(
            ApplicationDbContext dbContext,
            IHttpContextAccessor httpContextAccessor,
            LoggerService loggerService)
        {
            _dbContext = dbContext;
            _httpContextAccessor = httpContextAccessor;
            _loggerService = loggerService;
        }

        // =================================================================
        // Baca
        // =================================================================

        public LabCriticalSlaFilterMetadataResponse GetFilterMetadata() =>
            LabFilterMetadataFactory.LabCriticalSla();

        /// <summary>Per disiplin: versi berlaku, versi terjadwal, dan pengajuan terbuka.</summary>
        public async Task<LabCriticalSlaSummaryResponse> GetSummaryAsync(CancellationToken cancellationToken = default)
        {
            var now = DateTime.UtcNow;

            var rows = await WithLevels(_dbContext.LabCriticalSlaVersions.AsNoTracking())
                .Where(x => !x.IsDelete &&
                            (x.RequestStatus == LabBoundChangeStatus.Submitted ||
                             (x.RequestStatus == LabBoundChangeStatus.Approved &&
                              (x.EffectiveUntil == null || x.EffectiveUntil > now))))
                .ToListAsync(cancellationToken);

            var names = await LoadUserNamesAsync(rows, cancellationToken);

            return new LabCriticalSlaSummaryResponse
            {
                Disciplines = Enum.GetValues<LabDiscipline>()
                    .Select(discipline =>
                    {
                        var milik = rows.Where(x => x.Discipline == discipline).ToList();

                        var berlaku = milik
                            .Where(x => IsInForce(x, now))
                            .OrderByDescending(x => x.VersionNumber)
                            .FirstOrDefault();

                        var terjadwal = milik
                            .Where(x => IsScheduled(x, now))
                            .OrderBy(x => LabSafetyProposalRules.EffectiveAt(x.EffectiveFrom, x.DecidedAt!.Value))
                            .ThenByDescending(x => x.VersionNumber)
                            .FirstOrDefault();

                        var terbuka = milik.FirstOrDefault(x => x.RequestStatus == LabBoundChangeStatus.Submitted);

                        return new LabCriticalSlaDisciplineSummaryResponse
                        {
                            Discipline = discipline.ToString(),
                            DisciplineLabel = LabFilterMetadataFactory.LabelDisiplin(discipline),
                            InForce = berlaku == null ? null : Map(berlaku, now, names),
                            Scheduled = terjadwal == null ? null : Map(terjadwal, now, names),
                            OpenProposal = terbuka == null ? null : Map(terbuka, now, names)
                        };
                    })
                    .ToList()
            };
        }

        public async Task<PagedResult<LabCriticalSlaVersionResponse>> GetListAsync(
            LabCriticalSlaPagedQuery query,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(query);

            var pageNumber = query.PageNumber < 1 ? 1 : query.PageNumber;
            var pageSize = query.PageSize is < 1 or > 100 ? 25 : query.PageSize;

            var source = _dbContext.LabCriticalSlaVersions
                .AsNoTracking()
                .Where(x => !x.IsDelete);

            if (query.Discipline.HasValue)
                source = source.Where(x => x.Discipline == query.Discipline.Value);

            if (query.RequestStatus.HasValue)
                source = source.Where(x => x.RequestStatus == query.RequestStatus.Value);

            var totalData = await source.CountAsync(cancellationToken);

            var items = await WithLevels(source)
                .OrderBy(x => x.Discipline)
                .ThenByDescending(x => x.VersionNumber)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            var now = DateTime.UtcNow;
            var names = await LoadUserNamesAsync(items, cancellationToken);

            return new PagedResult<LabCriticalSlaVersionResponse>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalData = totalData,
                TotalPage = (int)Math.Ceiling(totalData / (double)pageSize),
                Items = [.. items.Select(x => Map(x, now, names))]
            };
        }

        /// <summary>
        /// Pilihan penerima eskalasi untuk formulir pengajuan (<c>r54</c> bagian 49, <c>LAB-DEC-339</c>).
        /// Penyaringnya sama dengan <see cref="ResolveRecipientNamesAsync"/>, sehingga penerima yang
        /// dipilih dari sini selalu lolos pemeriksaan keberadaan saat pengajuan, dan <c>name</c>-nya
        /// sama dengan nama yang akan disalin.
        /// </summary>
        public async Task<PagedResult<LabCriticalSlaRecipientOptionResponse>> GetRecipientOptionsAsync(
            LabCriticalSlaRecipientOptionQuery query,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(query);

            if (query.Kind is not (LabCriticalSlaRecipientKind.Position or LabCriticalSlaRecipientKind.User))
                throw new LabCriticalBoundValidationException("Pilih jenis penerima.");

            var pageNumber = query.PageNumber < 1 ? 1 : query.PageNumber;
            var pageSize = query.PageSize is < 1 or > 100 ? 25 : query.PageSize;
            var term = string.IsNullOrWhiteSpace(query.Search) ? null : query.Search.Trim().ToLower();

            int totalData;
            List<LabCriticalSlaRecipientOptionResponse> items;

            if (query.Kind == LabCriticalSlaRecipientKind.Position)
            {
                var source = _dbContext.MstPositions
                    .AsNoTracking()
                    .Where(p =>
                        p.IsActive && !p.IsDelete &&
                        p.Department != null && p.Department.IsActive && !p.Department.IsDelete);

                if (term != null)
                    source = source.Where(p =>
                        p.PositionName.ToLower().Contains(term) ||
                        p.Department!.DepartmentName.ToLower().Contains(term));

                totalData = await source.CountAsync(cancellationToken);

                var rows = await source
                    .OrderBy(p => p.Department!.DepartmentName)
                    .ThenBy(p => p.PositionName)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .Select(p => new { p.Id, p.DepartmentId, p.PositionName, p.Department!.DepartmentName })
                    .ToListAsync(cancellationToken);

                items = [.. rows.Select(p => new LabCriticalSlaRecipientOptionResponse
                {
                    Kind = nameof(LabCriticalSlaRecipientKind.Position),
                    DepartmentId = p.DepartmentId,
                    PositionId = p.Id,
                    Name = Truncate($"{p.DepartmentName} — {p.PositionName}"),
                    DepartmentName = p.DepartmentName,
                    PositionName = p.PositionName
                })];
            }
            else
            {
                var source = _dbContext.Users
                    .AsNoTracking()
                    .Where(u => u.IsActive);

                if (term != null)
                    source = source.Where(u =>
                        (u.DisplayName != null && u.DisplayName.ToLower().Contains(term)) ||
                        (u.UserName != null && u.UserName.ToLower().Contains(term)) ||
                        (u.Email != null && u.Email.ToLower().Contains(term)));

                totalData = await source.CountAsync(cancellationToken);

                var rows = await source
                    .OrderBy(u => u.DisplayName == null || u.DisplayName == "" ? u.UserName : u.DisplayName)
                    .ThenBy(u => u.Id)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .Select(u => new { u.Id, u.DisplayName, u.UserName })
                    .ToListAsync(cancellationToken);

                items = [.. rows.Select(u => new LabCriticalSlaRecipientOptionResponse
                {
                    Kind = nameof(LabCriticalSlaRecipientKind.User),
                    UserId = u.Id,
                    Name = Truncate(string.IsNullOrWhiteSpace(u.DisplayName) ? u.UserName ?? u.Id.ToString() : u.DisplayName),
                    UserName = u.UserName
                })];
            }

            return new PagedResult<LabCriticalSlaRecipientOptionResponse>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalData = totalData,
                TotalPage = (int)Math.Ceiling(totalData / (double)pageSize),
                Items = items
            };
        }

        public async Task<LabCriticalSlaVersionResponse> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            var entity = await WithLevels(_dbContext.LabCriticalSlaVersions.AsNoTracking())
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete, cancellationToken);

            if (entity == null)
                throw new KeyNotFoundException("Versi setelan batas waktu tidak ditemukan.");

            var names = await LoadUserNamesAsync([entity], cancellationToken);

            return Map(entity, DateTime.UtcNow, names);
        }

        /// <summary>
        /// Versi setelan yang berlaku untuk <paramref name="discipline"/> pada waktu
        /// <paramref name="at"/>, beserta tingkat dan penerimanya; <c>null</c> = tanpa batas waktu
        /// (<c>INV-91</c>). Dipakai pembuka kejadian kritis dengan <c>at</c> = saat rilis.
        /// </summary>
        public async Task<LabCriticalSlaVersion?> GetInForceAsync(
            LabDiscipline discipline,
            DateTime at,
            CancellationToken cancellationToken = default)
        {
            var utc = AppDateTimeHelper.ToUtc(at);

            // Waktu berlaku = max(EffectiveFrom, DecidedAt) ≤ t, dipecah menjadi dua syarat
            // supaya dapat diterjemahkan ke SQL.
            return await WithLevels(_dbContext.LabCriticalSlaVersions.AsNoTracking())
                .Where(x => !x.IsDelete &&
                            x.Discipline == discipline &&
                            x.RequestStatus == LabBoundChangeStatus.Approved &&
                            x.ChangeKind != LabSafetyChangeKind.Retire &&
                            x.DecidedAt != null && x.DecidedAt <= utc &&
                            (x.EffectiveFrom == null || x.EffectiveFrom <= utc) &&
                            (x.EffectiveUntil == null || x.EffectiveUntil > utc))
                .OrderByDescending(x => x.VersionNumber)
                .FirstOrDefaultAsync(cancellationToken);
        }

        // =================================================================
        // Mengajukan
        // =================================================================

        public async Task<LabCriticalSlaVersionResponse> ProposeAsync(
            ProposeLabCriticalSlaVersionRequest request,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            var actorUserId = RequireActor();

            if (!Enum.IsDefined(request.Discipline))
                throw new LabCriticalBoundValidationException("Disiplin tidak dikenal.");

            // VAL-31
            var reason = request.ProposalReason?.Trim();

            if (string.IsNullOrEmpty(reason))
                throw new LabCriticalBoundValidationException(
                    "Jelaskan alasan perubahan setelan batas waktu ini.");

            if (reason.Length > MaxTextLength)
                throw new LabCriticalBoundValidationException(
                    "Alasan pengajuan paling banyak 500 karakter.");

            var now = DateTime.UtcNow;

            // VAL-190
            var effectiveFrom = LabSafetyProposalRules.NormalizeEffectiveFrom(request.EffectiveFrom, now);

            // VAL-198 — seluruh pelanggaran dikumpulkan supaya pengusul memperbaikinya sekali jalan.
            var levels = request.Levels ?? new List<LabCriticalSlaLevelRequest>();
            var rincian = new List<string>();
            var namaPenerima = new Dictionary<LabCriticalSlaRecipientRequest, string>(ReferenceEqualityComparer.Instance);

            if (request.Retire)
            {
                if (levels.Count > 0)
                    rincian.Add("pengajuan penghapusan setelan tidak membawa tingkat");
            }
            else
            {
                ValidateLevelShape(levels, rincian);

                if (rincian.Count == 0)
                    namaPenerima = await ResolveRecipientNamesAsync(levels, rincian, cancellationToken);
            }

            if (rincian.Count > 0)
                throw new LabCriticalBoundValidationException(
                    $"Setelan batas waktu tidak sah: {string.Join("; ", rincian)}.");

            // VAL-199. Dua pengajuan menunggu untuk satu disiplin akan membuat urutan berlakunya
            // bergantung pada urutan persetujuan. Index unik tersaring menjadi penjaga terakhir.
            var adaPengajuanTerbuka = await _dbContext.LabCriticalSlaVersions
                .AsNoTracking()
                .AnyAsync(x =>
                    !x.IsDelete &&
                    x.Discipline == request.Discipline &&
                    x.RequestStatus == LabBoundChangeStatus.Submitted,
                    cancellationToken);

            if (adaPengajuanTerbuka)
                throw new LabCriticalBoundConflictException(
                    "Masih ada pengajuan yang belum diputuskan untuk data ini.");

            // Versi disetujui terbaru yang masih berlaku atau terjadwal — yang diganti atau
            // dipensiunkan pengajuan ini.
            var digantikan = await _dbContext.LabCriticalSlaVersions
                .AsNoTracking()
                .Where(x =>
                    !x.IsDelete &&
                    x.Discipline == request.Discipline &&
                    x.RequestStatus == LabBoundChangeStatus.Approved &&
                    x.ChangeKind != LabSafetyChangeKind.Retire &&
                    (x.EffectiveUntil == null || x.EffectiveUntil > now))
                .OrderByDescending(x => x.VersionNumber)
                .Select(x => new { x.Id })
                .FirstOrDefaultAsync(cancellationToken);

            if (request.Retire && digantikan == null)
                throw new LabCriticalBoundValidationException(
                    "Setelan batas waktu tidak sah: disiplin ini belum punya setelan yang dapat dihapus.");

            var changeKind = request.Retire
                ? LabSafetyChangeKind.Retire
                : digantikan == null ? LabSafetyChangeKind.Add : LabSafetyChangeKind.Replace;

            var versionNumber = (await _dbContext.LabCriticalSlaVersions
                .Where(x => !x.IsDelete && x.Discipline == request.Discipline)
                .MaxAsync(x => (int?)x.VersionNumber, cancellationToken) ?? 0) + 1;

            var entity = new LabCriticalSlaVersion
            {
                Discipline = request.Discipline,
                VersionNumber = versionNumber,
                RequestStatus = LabBoundChangeStatus.Submitted,
                ChangeKind = changeKind,
                SupersedesVersionId = changeKind == LabSafetyChangeKind.Add ? null : digantikan!.Id,
                ProposalReason = reason,
                ProposedByUserId = actorUserId,
                ProposedAt = now,
                EffectiveFrom = effectiveFrom,
                CreateDateTime = now,
                CreateBy = actorUserId
            };

            foreach (var level in levels.OrderBy(x => x.LevelNumber))
            {
                var levelEntity = new LabCriticalSlaLevel
                {
                    SlaVersionId = entity.Id,
                    LevelNumber = level.LevelNumber,
                    DelayMinutes = level.DelayMinutes,
                    CreateDateTime = now,
                    CreateBy = actorUserId
                };

                foreach (var recipient in level.Recipients)
                {
                    var jabatan = recipient.Kind == LabCriticalSlaRecipientKind.Position;

                    levelEntity.Recipients.Add(new LabCriticalSlaRecipient
                    {
                        SlaLevelId = levelEntity.Id,
                        RecipientKind = recipient.Kind,
                        DepartmentId = jabatan ? recipient.DepartmentId : null,
                        PositionId = jabatan ? recipient.PositionId : null,
                        UserId = jabatan ? null : recipient.UserId,
                        NameSnapshot = namaPenerima[recipient],
                        CreateDateTime = now,
                        CreateBy = actorUserId
                    });
                }

                entity.Levels.Add(levelEntity);
            }

            _dbContext.LabCriticalSlaVersions.Add(entity);

            try
            {
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException exception) when (IsUniqueViolation(exception))
            {
                // Dua pengusul serentak untuk disiplin yang sama: index unik pengajuan terbuka
                // atau nomor versi menolak yang kalah.
                throw new LabCriticalBoundConflictException(
                    "Masih ada pengajuan yang belum diputuskan untuk data ini.");
            }

            var jumlahPenerima = entity.Levels.Sum(x => x.Recipients.Count);

            // Isi penting ditaruh di teks pesan: payload log tidak selalu tersimpan.
            await _loggerService.InfoAsync(
                LogCategory,
                "LabCriticalSla.Propose",
                $"Mengajukan setelan batas waktu kritis {entity.Id} ({entity.Discipline} versi {entity.VersionNumber}, {entity.ChangeKind}); " +
                $"{entity.Levels.Count} tingkat, {jumlahPenerima} penerima; berlaku mulai {(effectiveFrom.HasValue ? effectiveFrom.Value.ToString("O") : "saat disetujui")}. Pengusul {actorUserId}.",
                new
                {
                    entity.Id,
                    entity.Discipline,
                    entity.VersionNumber,
                    entity.ChangeKind,
                    entity.SupersedesVersionId,
                    entity.EffectiveFrom,
                    LevelCount = entity.Levels.Count,
                    RecipientCount = jumlahPenerima,
                    ProposedByUserId = actorUserId
                });

            return await GetByIdAsync(entity.Id, cancellationToken);
        }

        // =================================================================
        // Memutuskan
        // =================================================================

        public async Task<LabCriticalSlaVersionResponse> ApproveAsync(
            Guid id,
            DecideLabSafetyProposalRequest request,
            CancellationToken cancellationToken = default)
        {
            var actorUserId = RequireActor();
            var entity = await LoadDecidableAsync(id, actorUserId, cancellationToken);
            var note = NormalizeNote(request?.DecisionNote);
            var now = DateTime.UtcNow;

            var effectiveAt = LabSafetyProposalRules.EffectiveAt(entity.EffectiveFrom, now);

            // Satu versi berlaku per disiplin: setiap versi disetujui yang masih berlaku atau
            // terjadwal sesudah effectiveAt diakhiri tepat di sana. Versi lama tetap dipakai
            // sampai effectiveAt (AC-413); versi terjadwal yang belum sempat berlaku batal
            // dengan sendirinya karena berakhir sebelum mulai.
            var diakhiri = await _dbContext.LabCriticalSlaVersions
                .Where(x =>
                    !x.IsDelete &&
                    x.Discipline == entity.Discipline &&
                    x.Id != entity.Id &&
                    x.RequestStatus == LabBoundChangeStatus.Approved &&
                    (x.EffectiveUntil == null || x.EffectiveUntil > effectiveAt))
                .ToListAsync(cancellationToken);

            foreach (var lama in diakhiri)
            {
                lama.EffectiveUntil = effectiveAt;
                lama.UpdateDateTime = now;
                lama.UpdateBy = actorUserId;
                lama.Version++;
            }

            entity.RequestStatus = LabBoundChangeStatus.Approved;
            entity.DecidedByUserId = actorUserId;
            entity.DecidedAt = now;
            entity.DecisionNote = note;
            entity.UpdateDateTime = now;
            entity.UpdateBy = actorUserId;
            entity.Version++;

            await SaveDecisionAsync(cancellationToken);

            var terjadwal = effectiveAt > now;

            await _loggerService.InfoAsync(
                LogCategory,
                "LabCriticalSla.Approve",
                $"Menyetujui setelan batas waktu kritis {entity.Id} ({entity.Discipline} versi {entity.VersionNumber}, {entity.ChangeKind}); " +
                $"{(terjadwal ? "terjadwal berlaku" : "berlaku seketika")} {effectiveAt:O}; {diakhiri.Count} versi lain diakhiri. " +
                $"Pengusul {entity.ProposedByUserId}, penyetuju {actorUserId}.",
                new
                {
                    entity.Id,
                    entity.Discipline,
                    entity.VersionNumber,
                    entity.ProposedByUserId,
                    DecidedByUserId = actorUserId,
                    EffectiveAt = effectiveAt,
                    IsScheduled = terjadwal,
                    EndedVersionIds = diakhiri.Select(x => x.Id).ToList()
                });

            return await GetByIdAsync(entity.Id, cancellationToken);
        }

        public async Task<LabCriticalSlaVersionResponse> RejectAsync(
            Guid id,
            DecideLabSafetyProposalRequest request,
            CancellationToken cancellationToken = default)
        {
            var actorUserId = RequireActor();
            var entity = await LoadDecidableAsync(id, actorUserId, cancellationToken);
            var note = NormalizeNote(request?.DecisionNote);
            var now = DateTime.UtcNow;

            // Penolakan tidak menyentuh versi lain; yang berlaku tetap yang lama.
            entity.RequestStatus = LabBoundChangeStatus.Rejected;
            entity.DecidedByUserId = actorUserId;
            entity.DecidedAt = now;
            entity.DecisionNote = note;
            entity.UpdateDateTime = now;
            entity.UpdateBy = actorUserId;
            entity.Version++;

            await SaveDecisionAsync(cancellationToken);

            await _loggerService.InfoAsync(
                LogCategory,
                "LabCriticalSla.Reject",
                $"Menolak setelan batas waktu kritis {entity.Id} ({entity.Discipline} versi {entity.VersionNumber}). " +
                $"Pengusul {entity.ProposedByUserId}, penolak {actorUserId}.",
                new { entity.Id, entity.Discipline, entity.ProposedByUserId, DecidedByUserId = actorUserId });

            return await GetByIdAsync(entity.Id, cancellationToken);
        }

        public async Task<LabCriticalSlaVersionResponse> WithdrawAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            var actorUserId = RequireActor();

            var entity = await _dbContext.LabCriticalSlaVersions
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete, cancellationToken);

            if (entity == null)
                throw new KeyNotFoundException("Versi setelan batas waktu tidak ditemukan.");

            // VAL-34 lebih dulu: yang sudah diputuskan tidak dapat ditarik siapa pun.
            if (entity.RequestStatus != LabBoundChangeStatus.Submitted)
                throw new LabCriticalBoundConflictException("Pengajuan ini sudah diputuskan.");

            // VAL-35
            if (entity.ProposedByUserId != actorUserId)
                throw new LabCriticalBoundForbiddenException(
                    "Hanya pengaju yang boleh menarik pengajuannya.");

            var now = DateTime.UtcNow;

            // DecidedByUserId sengaja kosong: menarik bukan keputusan pihak berwenang (pola
            // LabCriticalBoundApprovalService.WithdrawAsync).
            entity.RequestStatus = LabBoundChangeStatus.Withdrawn;
            entity.DecidedAt = now;
            entity.UpdateDateTime = now;
            entity.UpdateBy = actorUserId;
            entity.Version++;

            await SaveDecisionAsync(cancellationToken);

            await _loggerService.InfoAsync(
                LogCategory,
                "LabCriticalSla.Withdraw",
                $"Menarik pengajuan setelan batas waktu kritis {entity.Id} ({entity.Discipline} versi {entity.VersionNumber}). Pengusul {actorUserId}.",
                new { entity.Id, entity.Discipline, ActorUserId = actorUserId });

            return await GetByIdAsync(entity.Id, cancellationToken);
        }

        // =================================================================
        // Validasi isi (VAL-198)
        // =================================================================

        private static void ValidateLevelShape(List<LabCriticalSlaLevelRequest> levels, List<string> rincian)
        {
            if (levels.Count == 0)
            {
                rincian.Add("minimal satu tingkat");
                return;
            }

            if (levels.Count > MaxLevels)
            {
                rincian.Add($"paling banyak {MaxLevels} tingkat");
                return;
            }

            if (levels.Any(x => x == null))
            {
                rincian.Add("ada tingkat yang kosong");
                return;
            }

            var nomor = levels.Select(x => x.LevelNumber).OrderBy(x => x).ToList();

            if (!nomor.SequenceEqual(Enumerable.Range(1, levels.Count)))
                rincian.Add("nomor tingkat harus berurutan mulai 1 tanpa loncat atau ganda");

            foreach (var level in levels.OrderBy(x => x.LevelNumber))
            {
                var n = level.LevelNumber;

                if (level.DelayMinutes < MinDelayMinutes || level.DelayMinutes > MaxDelayMinutes)
                    rincian.Add($"tingkat {n}: menit harus {MinDelayMinutes} sampai {MaxDelayMinutes}");

                var penerima = level.Recipients ?? new List<LabCriticalSlaRecipientRequest>();

                if (penerima.Count == 0)
                {
                    rincian.Add($"tingkat {n}: belum ada penerima");
                    continue;
                }

                var kunci = new HashSet<(LabCriticalSlaRecipientKind, Guid?, Guid?, Guid?)>();

                foreach (var r in penerima)
                {
                    if (r == null)
                    {
                        rincian.Add($"tingkat {n}: ada penerima yang kosong");
                        continue;
                    }

                    switch (r.Kind)
                    {
                        case LabCriticalSlaRecipientKind.Position:
                            if (!HasValue(r.DepartmentId) || !HasValue(r.PositionId) || r.UserId.HasValue)
                            {
                                rincian.Add($"tingkat {n}: penerima jabatan berisi departemen dan jabatan saja");
                                continue;
                            }
                            break;

                        case LabCriticalSlaRecipientKind.User:
                            if (!HasValue(r.UserId) || r.DepartmentId.HasValue || r.PositionId.HasValue)
                            {
                                rincian.Add($"tingkat {n}: penerima pengguna berisi pengguna saja");
                                continue;
                            }
                            break;

                        default:
                            rincian.Add($"tingkat {n}: jenis penerima tidak dikenal");
                            continue;
                    }

                    if (!kunci.Add((r.Kind, r.DepartmentId, r.PositionId, r.UserId)))
                        rincian.Add($"tingkat {n}: penerima ganda");
                }
            }
        }

        /// <summary>
        /// Memastikan jabatan (aktif, milik departemen yang disebut, departemennya aktif — pola Role
        /// Access) dan pengguna (aktif) benar-benar ada, lalu menyalin namanya.
        /// </summary>
        private async Task<Dictionary<LabCriticalSlaRecipientRequest, string>> ResolveRecipientNamesAsync(
            List<LabCriticalSlaLevelRequest> levels,
            List<string> rincian,
            CancellationToken cancellationToken)
        {
            var hasil = new Dictionary<LabCriticalSlaRecipientRequest, string>(ReferenceEqualityComparer.Instance);
            var semua = levels.SelectMany(l => l.Recipients.Select(r => (Level: l.LevelNumber, Recipient: r))).ToList();

            var positionIds = semua
                .Where(x => x.Recipient.Kind == LabCriticalSlaRecipientKind.Position)
                .Select(x => x.Recipient.PositionId!.Value)
                .Distinct()
                .ToList();

            var userIds = semua
                .Where(x => x.Recipient.Kind == LabCriticalSlaRecipientKind.User)
                .Select(x => x.Recipient.UserId!.Value)
                .Distinct()
                .ToList();

            var jabatan = positionIds.Count == 0
                ? new()
                : await _dbContext.MstPositions
                    .AsNoTracking()
                    .Where(p =>
                        positionIds.Contains(p.Id) &&
                        p.IsActive && !p.IsDelete &&
                        p.Department != null && p.Department.IsActive && !p.Department.IsDelete)
                    .Select(p => new { p.Id, p.DepartmentId, p.PositionName, p.Department!.DepartmentName })
                    .ToDictionaryAsync(p => p.Id, cancellationToken);

            var pengguna = userIds.Count == 0
                ? new()
                : await _dbContext.Users
                    .AsNoTracking()
                    .Where(u => userIds.Contains(u.Id) && u.IsActive)
                    .Select(u => new { u.Id, u.DisplayName, u.UserName })
                    .ToDictionaryAsync(u => u.Id, cancellationToken);

            foreach (var (level, r) in semua)
            {
                if (r.Kind == LabCriticalSlaRecipientKind.Position)
                {
                    if (jabatan.TryGetValue(r.PositionId!.Value, out var p) && p.DepartmentId == r.DepartmentId)
                        hasil[r] = Truncate($"{p.DepartmentName} — {p.PositionName}");
                    else
                        rincian.Add($"tingkat {level}: jabatan tidak ditemukan, nonaktif, atau bukan milik departemen itu");
                }
                else
                {
                    if (pengguna.TryGetValue(r.UserId!.Value, out var u))
                        hasil[r] = Truncate(string.IsNullOrWhiteSpace(u.DisplayName) ? u.UserName ?? u.Id.ToString() : u.DisplayName);
                    else
                        rincian.Add($"tingkat {level}: pengguna tidak ditemukan atau nonaktif");
                }
            }

            return hasil;
        }

        // =================================================================
        // Keberlakuan
        // =================================================================

        private static bool IsInForce(LabCriticalSlaVersion x, DateTime t) =>
            LabSafetyProposalRules.IsInForce(x.RequestStatus, x.ChangeKind, x.EffectiveFrom, x.DecidedAt, x.EffectiveUntil, t);

        /// <summary>Disetujui, belum tiba saatnya, dan belum dibatalkan versi yang lebih baru.</summary>
        private static bool IsScheduled(LabCriticalSlaVersion x, DateTime t) =>
            LabSafetyProposalRules.IsScheduled(x.RequestStatus, x.EffectiveFrom, x.DecidedAt, x.EffectiveUntil, t);

        // =================================================================
        // Pembantu
        // =================================================================

        private static IQueryable<LabCriticalSlaVersion> WithLevels(IQueryable<LabCriticalSlaVersion> source) =>
            source
                .Include(x => x.Levels.Where(l => !l.IsDelete))
                .ThenInclude(l => l.Recipients.Where(r => !r.IsDelete));

        private async Task<LabCriticalSlaVersion> LoadDecidableAsync(
            Guid id,
            Guid actorUserId,
            CancellationToken cancellationToken)
        {
            var entity = await _dbContext.LabCriticalSlaVersions
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete, cancellationToken);

            if (entity == null)
                throw new KeyNotFoundException("Versi setelan batas waktu tidak ditemukan.");

            // VAL-34 lalu VAL-33 — urutan sama dengan batas kritis PK: yang sudah diputuskan
            // menjawab 409 tanpa memandang siapa yang bertanya.
            if (entity.RequestStatus != LabBoundChangeStatus.Submitted)
                throw new LabCriticalBoundConflictException("Pengajuan ini sudah diputuskan.");

            LabSafetyProposalRules.EnsureNotProposer(entity.ProposedByUserId, actorUserId);

            return entity;
        }

        private async Task SaveDecisionAsync(CancellationToken cancellationToken)
        {
            try
            {
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                // Dua pemutus serentak, atau versi lain disiplin ini baru saja diakhiri keputusan
                // lain: yang kalah membaca ulang.
                throw new LabCriticalBoundConflictException(
                    "Pengajuan ini baru saja diputuskan petugas lain. Muat ulang lalu periksa keputusannya.");
            }
        }

        private async Task<Dictionary<Guid, string>> LoadUserNamesAsync(
            IEnumerable<LabCriticalSlaVersion> rows,
            CancellationToken cancellationToken)
        {
            var ids = rows
                .SelectMany(x => new[] { (Guid?)x.ProposedByUserId, x.DecidedByUserId })
                .Where(x => x.HasValue)
                .Select(x => x!.Value)
                .Distinct()
                .ToList();

            if (ids.Count == 0) return new();

            var users = await _dbContext.Users
                .AsNoTracking()
                .Where(x => ids.Contains(x.Id))
                .Select(x => new { x.Id, x.DisplayName, x.UserName })
                .ToListAsync(cancellationToken);

            return users.ToDictionary(
                x => x.Id,
                x => string.IsNullOrWhiteSpace(x.DisplayName) ? x.UserName ?? string.Empty : x.DisplayName);
        }

        private static LabCriticalSlaVersionResponse Map(
            LabCriticalSlaVersion x,
            DateTime now,
            IReadOnlyDictionary<Guid, string> names)
        {
            DateTime? effectiveAt = x.RequestStatus == LabBoundChangeStatus.Approved && x.DecidedAt.HasValue
                ? LabSafetyProposalRules.EffectiveAt(x.EffectiveFrom, x.DecidedAt.Value)
                : null;

            var kumulatif = 0;

            return new LabCriticalSlaVersionResponse
            {
                Id = x.Id,
                Discipline = x.Discipline.ToString(),
                DisciplineLabel = LabFilterMetadataFactory.LabelDisiplin(x.Discipline),
                VersionNumber = x.VersionNumber,
                ChangeKind = x.ChangeKind.ToString(),
                RequestStatus = x.RequestStatus.ToString(),
                SupersedesVersionId = x.SupersedesVersionId,
                EffectiveFrom = x.EffectiveFrom,
                EffectiveAt = effectiveAt,
                EffectiveUntil = x.EffectiveUntil,
                IsInForce = IsInForce(x, now),
                IsScheduled = IsScheduled(x, now),
                ProposalReason = x.ProposalReason,
                ProposedByUserId = x.ProposedByUserId,
                ProposedByName = names.TryGetValue(x.ProposedByUserId, out var pengusul) ? pengusul : string.Empty,
                ProposedAt = x.ProposedAt,
                DecidedByName = x.DecidedByUserId.HasValue && names.TryGetValue(x.DecidedByUserId.Value, out var pemutus)
                    ? pemutus
                    : null,
                DecidedAt = x.DecidedAt,
                DecisionNote = x.DecisionNote,
                Levels = x.Levels
                    .OrderBy(l => l.LevelNumber)
                    .Select(l => new LabCriticalSlaLevelResponse
                    {
                        LevelNumber = l.LevelNumber,
                        DelayMinutes = l.DelayMinutes,
                        CumulativeMinutes = kumulatif += l.DelayMinutes,
                        Recipients = l.Recipients
                            .OrderBy(r => r.RecipientKind)
                            .ThenBy(r => r.NameSnapshot)
                            .Select(r => new LabCriticalSlaRecipientResponse
                            {
                                Kind = r.RecipientKind.ToString(),
                                DepartmentId = r.DepartmentId,
                                PositionId = r.PositionId,
                                UserId = r.UserId,
                                Name = r.NameSnapshot
                            })
                            .ToList()
                    })
                    .ToList()
            };
        }

        private static string? NormalizeNote(string? value)
        {
            if (string.IsNullOrWhiteSpace(value)) return null;

            var trimmed = value.Trim();

            if (trimmed.Length > MaxTextLength)
                throw new LabCriticalBoundValidationException(
                    "Catatan keputusan paling banyak 500 karakter.");

            return trimmed;
        }

        private static bool HasValue(Guid? value) => value.HasValue && value.Value != Guid.Empty;

        private static string Truncate(string value) =>
            value.Length > 200 ? value[..200] : value;

        private static bool IsUniqueViolation(DbUpdateException exception) =>
            exception.InnerException?.GetType().Name == "PostgresException" &&
            exception.InnerException.Message.Contains("duplicate key value", StringComparison.OrdinalIgnoreCase);

        private Guid RequireActor()
        {
            var user = _httpContextAccessor.HttpContext?.User;
            var value = user?.FindFirstValue(ClaimTypes.NameIdentifier) ??
                        user?.FindFirstValue("user_id");

            // Tanpa identitas, pembanding "pengusul versus pemutus" kehilangan artinya.
            if (!Guid.TryParse(value, out var userId) || userId == Guid.Empty)
                throw new LabCriticalBoundForbiddenException(
                    "Identitas pengguna tidak dikenali, sehingga tindakan ini tidak dapat dipertanggungjawabkan.");

            return userId;
        }
    }
}
