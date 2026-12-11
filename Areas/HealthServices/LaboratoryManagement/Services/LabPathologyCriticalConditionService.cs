using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Enums;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Services.Logging;

namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Services
{
    /// <summary>
    /// Daftar kondisi kritis Patologi Anatomi sebagai <b>pengajuan berversi</b> (<c>LAB-DEC-335</c>,
    /// <c>DR-LAB-003</c>; <c>r53</c> 48.5).
    ///
    /// Pola sama dengan aturan kritis Mikrobiologi: <c>POST</c> mengajukan kondisi baru (<c>Add</c>),
    /// <c>PUT</c> mengajukan penggantian (<c>Replace</c>), <c>DELETE</c> mengajukan pensiun
    /// (<c>Retire</c>). Hanya kondisi yang disetujui pemegang <c>LabCriticalBound : Approve</c> yang
    /// bukan pengusulnya dan yang saat berlakunya sudah tiba yang muncul di <c>/options</c> untuk
    /// formulir laporan PA. Baris yang diganti tetap ada, supaya laporan lama tetap merujuk versi
    /// yang berlaku saat disimpan.
    /// </summary>
    public class LabPathologyCriticalConditionService
    {
        private const string LogCategory = "HealthServices.LaboratoryManagement";
        private const string NamaSasaran = "kondisi kritis Patologi Anatomi";
        private const int CodeMaxLength = 30;
        private const int NameMaxLength = 200;
        private const int DescriptionMaxLength = 500;

        private readonly ApplicationDbContext _dbContext;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly LoggerService _loggerService;

        public LabPathologyCriticalConditionService(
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

        public static LabPathologyCriticalConditionFilterMetadataResponse GetFilterMetadata() =>
            LabFilterMetadataFactory.LabPathologyCriticalCondition();

        public async Task<LabPathologyCriticalConditionSummaryResponse> GetSummaryAsync(
            CancellationToken cancellationToken = default)
        {
            var now = DateTime.UtcNow;

            var rows = await _dbContext.LabPathologyCriticalConditions
                .AsNoTracking()
                .Where(x => !x.IsDelete &&
                            (x.RequestStatus == LabBoundChangeStatus.Submitted ||
                             (x.RequestStatus == LabBoundChangeStatus.Approved &&
                              (x.EffectiveUntil == null || x.EffectiveUntil > now))))
                .Select(x => new { x.RequestStatus, x.ChangeKind, x.EffectiveFrom, x.DecidedAt, x.EffectiveUntil })
                .ToListAsync(cancellationToken);

            return new LabPathologyCriticalConditionSummaryResponse
            {
                InForceCount = rows.Count(x => LabSafetyProposalRules.IsInForce(
                    x.RequestStatus, x.ChangeKind, x.EffectiveFrom, x.DecidedAt, x.EffectiveUntil, now)),
                // Pensiun terjadwal bukan kondisi yang akan dapat dipilih; yang dihitung kondisi baru/pengganti.
                ScheduledCount = rows.Count(x =>
                    x.ChangeKind != LabSafetyChangeKind.Retire &&
                    LabSafetyProposalRules.IsScheduled(x.RequestStatus, x.EffectiveFrom, x.DecidedAt, x.EffectiveUntil, now)),
                OpenProposalCount = rows.Count(x => x.RequestStatus == LabBoundChangeStatus.Submitted)
            };
        }

        public async Task<PagedResult<LabPathologyCriticalConditionResponse>> GetListAsync(
            LabPathologyCriticalConditionPagedQuery query,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(query);

            var pageNumber = query.PageNumber < 1 ? 1 : query.PageNumber;
            var pageSize = query.PageSize is < 1 or > 100 ? 25 : query.PageSize;
            var now = DateTime.UtcNow;

            var source = _dbContext.LabPathologyCriticalConditions
                .AsNoTracking()
                .Where(x => !x.IsDelete);

            if (query.InForceOnly == true)
                source = WhereInForce(source, now);

            if (query.RequestStatus.HasValue)
                source = source.Where(x => x.RequestStatus == query.RequestStatus.Value);

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var kata = query.Search.Trim().ToLower();
                source = source.Where(x =>
                    x.ConditionCode.ToLower().Contains(kata) ||
                    x.Name.ToLower().Contains(kata));
            }

            var totalData = await source.CountAsync(cancellationToken);

            var items = await source
                .OrderByDescending(x => x.ProposedAt)
                .ThenBy(x => x.ConditionCode)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            var names = await LabSafetyProposalRules.LoadUserNamesAsync(
                _dbContext, items.SelectMany(x => new[] { (Guid?)x.ProposedByUserId, x.DecidedByUserId }), cancellationToken);

            return new PagedResult<LabPathologyCriticalConditionResponse>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalData = totalData,
                TotalPage = (int)Math.Ceiling(totalData / (double)pageSize),
                Items = [.. items.Select(x => MapToResponse(x, now, names))]
            };
        }

        public async Task<LabPathologyCriticalConditionResponse> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            var entity = await _dbContext.LabPathologyCriticalConditions
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete, cancellationToken)
                ?? throw new KeyNotFoundException("Kondisi kritis tidak ditemukan.");

            var names = await LabSafetyProposalRules.LoadUserNamesAsync(
                _dbContext, [entity.ProposedByUserId, entity.DecidedByUserId], cancellationToken);

            return MapToResponse(entity, DateTime.UtcNow, names);
        }

        /// <summary>
        /// Kondisi yang <b>disetujui dan berlaku sekarang</b> — satu-satunya yang boleh dipilih pada
        /// laporan PA. Pengajuan, terjadwal, ditolak, ditarik, dan yang sudah diakhiri tidak ikut.
        /// </summary>
        public async Task<List<LabPathologyCriticalConditionOptionResponse>> GetOptionsAsync(
            CancellationToken cancellationToken = default)
        {
            var now = DateTime.UtcNow;

            return await WhereInForce(
                    _dbContext.LabPathologyCriticalConditions.AsNoTracking().Where(x => !x.IsDelete), now)
                .OrderBy(x => x.ConditionCode)
                .Select(x => new LabPathologyCriticalConditionOptionResponse
                {
                    Id = x.Id,
                    ConditionCode = x.ConditionCode,
                    Name = x.Name,
                    Description = x.Description
                })
                .ToListAsync(cancellationToken);
        }

        // =================================================================
        // Mengajukan
        // =================================================================

        /// <summary>Mengajukan kondisi baru (<c>Add</c>).</summary>
        public async Task<LabPathologyCriticalConditionResponse> CreateAsync(
            ProposeLabPathologyCriticalConditionRequest request,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            var actorUserId = LabSafetyProposalRules.RequireActor(_httpContextAccessor);
            var isi = ValidateContent(request);
            var reason = LabSafetyProposalRules.RequireReason(request.ProposalReason, NamaSasaran);
            var now = DateTime.UtcNow;
            var effectiveFrom = LabSafetyProposalRules.NormalizeEffectiveFrom(request.EffectiveFrom, now);

            await EnsureCodeUniqueAsync(isi.Code, [], now, cancellationToken);

            var entity = NewProposal(
                LabSafetyChangeKind.Add, null, isi.Code, isi.Name, isi.Description,
                reason, effectiveFrom, actorUserId, now);

            return await SaveProposalAsync(entity, cancellationToken);
        }

        /// <summary>Mengajukan penggantian kondisi berlaku <paramref name="id"/> (<c>Replace</c>).</summary>
        public async Task<LabPathologyCriticalConditionResponse> UpdateAsync(
            Guid id,
            ProposeLabPathologyCriticalConditionRequest request,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            var actorUserId = LabSafetyProposalRules.RequireActor(_httpContextAccessor);
            var target = await LoadReplaceableAsync(id, cancellationToken);
            var isi = ValidateContent(request);
            var reason = LabSafetyProposalRules.RequireReason(request.ProposalReason, NamaSasaran);
            var now = DateTime.UtcNow;
            var effectiveFrom = LabSafetyProposalRules.NormalizeEffectiveFrom(request.EffectiveFrom, now);

            var garis = await LoadLineageIdsAsync(target.Id, cancellationToken);
            await EnsureCodeUniqueAsync(isi.Code, garis, now, cancellationToken);

            var entity = NewProposal(
                LabSafetyChangeKind.Replace, target.Id, isi.Code, isi.Name, isi.Description,
                reason, effectiveFrom, actorUserId, now);

            return await SaveProposalAsync(entity, cancellationToken);
        }

        /// <summary>
        /// Mengajukan pensiun kondisi berlaku <paramref name="id"/> (<c>Retire</c>). Tidak menghapus apa
        /// pun; kondisi tetap dapat dipilih sampai pensiunnya disetujui dan berlaku.
        /// </summary>
        public async Task<LabPathologyCriticalConditionResponse> RetireAsync(
            Guid id,
            RetireLabSafetyProposalRequest? request,
            CancellationToken cancellationToken = default)
        {
            var actorUserId = LabSafetyProposalRules.RequireActor(_httpContextAccessor);
            var target = await LoadReplaceableAsync(id, cancellationToken);
            var reason = LabSafetyProposalRules.RequireReason(request?.ProposalReason, NamaSasaran);
            var now = DateTime.UtcNow;
            var effectiveFrom = LabSafetyProposalRules.NormalizeEffectiveFrom(request?.EffectiveFrom, now);

            // Baris pensiun menyalin isi kondisinya, supaya pemutus melihat apa yang dihentikan.
            var entity = NewProposal(
                LabSafetyChangeKind.Retire, target.Id, target.ConditionCode, target.Name, target.Description,
                reason, effectiveFrom, actorUserId, now);

            return await SaveProposalAsync(entity, cancellationToken);
        }

        // =================================================================
        // Memutuskan
        // =================================================================

        public async Task<LabPathologyCriticalConditionResponse> ApproveAsync(
            Guid id,
            DecideLabSafetyProposalRequest? request,
            CancellationToken cancellationToken = default)
        {
            var actorUserId = LabSafetyProposalRules.RequireActor(_httpContextAccessor);
            var entity = await LoadDecidableAsync(id, actorUserId, cancellationToken);
            var note = LabSafetyProposalRules.NormalizeDecisionNote(request?.DecisionNote);
            var now = DateTime.UtcNow;
            var effectiveAt = LabSafetyProposalRules.EffectiveAt(entity.EffectiveFrom, now);

            // Kondisi yang diganti/dipensiunkan — beserta pendahulunya yang masih berlaku sampai kondisi
            // itu sendiri mulai — berakhir tepat pada waktu berlaku keputusan ini.
            var diakhiri = 0;
            var berikut = entity.SupersedesConditionId;

            for (var i = 0; berikut.HasValue && i < LabSafetyProposalRules.MaxLineageDepth; i++)
            {
                var lama = await _dbContext.LabPathologyCriticalConditions
                    .FirstOrDefaultAsync(x => x.Id == berikut.Value && !x.IsDelete, cancellationToken);

                if (lama == null || (lama.EffectiveUntil.HasValue && lama.EffectiveUntil.Value <= effectiveAt))
                    break;

                lama.EffectiveUntil = effectiveAt;
                lama.UpdateDateTime = now;
                lama.UpdateBy = actorUserId;
                lama.Version++;
                diakhiri++;
                berikut = lama.SupersedesConditionId;
            }

            entity.RequestStatus = LabBoundChangeStatus.Approved;
            entity.DecidedByUserId = actorUserId;
            entity.DecidedAt = now;
            entity.DecisionNote = note;
            entity.UpdateDateTime = now;
            entity.UpdateBy = actorUserId;
            entity.Version++;

            await SaveDecisionAsync(cancellationToken);

            await _loggerService.AuditAsync(
                LogCategory,
                "LabPathologyCriticalCondition.Approve",
                $"Menyetujui kondisi kritis PA {entity.ConditionCode} {entity.Id} ({entity.ChangeKind}); " +
                $"{(effectiveAt > now ? "terjadwal berlaku" : "berlaku seketika")} {effectiveAt:O}; {diakhiri} kondisi lama diakhiri. " +
                $"Pengusul {entity.ProposedByUserId}, penyetuju {actorUserId}.",
                new { entity.Id, entity.ChangeKind, entity.SupersedesConditionId, EffectiveAt = effectiveAt });

            return await GetByIdAsync(entity.Id, cancellationToken);
        }

        public async Task<LabPathologyCriticalConditionResponse> RejectAsync(
            Guid id,
            DecideLabSafetyProposalRequest? request,
            CancellationToken cancellationToken = default)
        {
            var actorUserId = LabSafetyProposalRules.RequireActor(_httpContextAccessor);
            var entity = await LoadDecidableAsync(id, actorUserId, cancellationToken);
            var note = LabSafetyProposalRules.NormalizeDecisionNote(request?.DecisionNote);
            var now = DateTime.UtcNow;

            entity.RequestStatus = LabBoundChangeStatus.Rejected;
            entity.DecidedByUserId = actorUserId;
            entity.DecidedAt = now;
            entity.DecisionNote = note;
            entity.UpdateDateTime = now;
            entity.UpdateBy = actorUserId;
            entity.Version++;

            await SaveDecisionAsync(cancellationToken);

            await _loggerService.AuditAsync(
                LogCategory,
                "LabPathologyCriticalCondition.Reject",
                $"Menolak pengajuan kondisi kritis PA {entity.ConditionCode} {entity.Id} ({entity.ChangeKind}). " +
                $"Pengusul {entity.ProposedByUserId}, penolak {actorUserId}.",
                new { entity.Id, entity.ChangeKind });

            return await GetByIdAsync(entity.Id, cancellationToken);
        }

        public async Task<LabPathologyCriticalConditionResponse> WithdrawAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            var actorUserId = LabSafetyProposalRules.RequireActor(_httpContextAccessor);

            var entity = await _dbContext.LabPathologyCriticalConditions
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete, cancellationToken)
                ?? throw new KeyNotFoundException("Kondisi kritis tidak ditemukan.");

            // VAL-34 lalu VAL-35.
            if (entity.RequestStatus != LabBoundChangeStatus.Submitted)
                throw new LabCriticalBoundConflictException("Pengajuan ini sudah diputuskan.");

            if (entity.ProposedByUserId != actorUserId)
                throw new LabCriticalBoundForbiddenException("Hanya pengaju yang boleh menarik pengajuannya.");

            var now = DateTime.UtcNow;

            // DecidedByUserId sengaja kosong: menarik bukan keputusan pihak berwenang.
            entity.RequestStatus = LabBoundChangeStatus.Withdrawn;
            entity.DecidedAt = now;
            entity.UpdateDateTime = now;
            entity.UpdateBy = actorUserId;
            entity.Version++;

            await SaveDecisionAsync(cancellationToken);

            await _loggerService.AuditAsync(
                LogCategory,
                "LabPathologyCriticalCondition.Withdraw",
                $"Menarik pengajuan kondisi kritis PA {entity.ConditionCode} {entity.Id} ({entity.ChangeKind}). Pengusul {actorUserId}.",
                new { entity.Id, entity.ChangeKind });

            return await GetByIdAsync(entity.Id, cancellationToken);
        }

        // =================================================================
        // Penjaga
        // =================================================================

        private static (string Code, string Name, string? Description) ValidateContent(
            ProposeLabPathologyCriticalConditionRequest request)
        {
            var masalah = new List<string>();
            var code = (request.ConditionCode ?? string.Empty).Trim().ToUpperInvariant();
            var name = (request.Name ?? string.Empty).Trim();
            var description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();

            if (code.Length == 0)
                masalah.Add("kode kondisi wajib diisi");
            else if (code.Length > CodeMaxLength)
                masalah.Add($"kode kondisi paling banyak {CodeMaxLength} karakter");

            if (name.Length == 0)
                masalah.Add("nama kondisi wajib diisi");
            else if (name.Length > NameMaxLength)
                masalah.Add($"nama kondisi paling banyak {NameMaxLength} karakter");

            if (description != null && description.Length > DescriptionMaxLength)
                masalah.Add($"uraian paling banyak {DescriptionMaxLength} karakter");

            if (masalah.Count > 0)
                throw new LabCriticalBoundValidationException(
                    $"Kondisi kritis tidak sah: {string.Join("; ", masalah)}.");

            return (code, name, description);
        }

        /// <summary>
        /// Hanya baris terakhir sebuah rantai yang dapat diganti atau dipensiunkan: disetujui, bukan
        /// pensiun, dan belum diakhiri keputusan lain. Satu pengajuan menunggu per baris (<c>VAL-199</c>).
        /// </summary>
        private async Task<LabPathologyCriticalCondition> LoadReplaceableAsync(Guid id, CancellationToken cancellationToken)
        {
            var target = await _dbContext.LabPathologyCriticalConditions
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete, cancellationToken)
                ?? throw new KeyNotFoundException("Kondisi kritis tidak ditemukan.");

            if (target.RequestStatus != LabBoundChangeStatus.Approved ||
                target.ChangeKind == LabSafetyChangeKind.Retire ||
                target.EffectiveUntil.HasValue)
            {
                throw new LabCriticalBoundConflictException(
                    "Hanya kondisi yang disetujui dan masih berlaku yang dapat diganti atau dipensiunkan.");
            }

            var adaPengajuan = await _dbContext.LabPathologyCriticalConditions
                .AsNoTracking()
                .AnyAsync(x =>
                    !x.IsDelete &&
                    x.SupersedesConditionId == id &&
                    x.RequestStatus == LabBoundChangeStatus.Submitted,
                    cancellationToken);

            if (adaPengajuan)
                throw new LabCriticalBoundConflictException(
                    "Masih ada pengajuan yang belum diputuskan untuk data ini.");

            return target;
        }

        /// <summary>Id baris dan seluruh pendahulunya — dikecualikan dari pemeriksaan kode kembar penggantinya.</summary>
        private async Task<List<Guid>> LoadLineageIdsAsync(Guid id, CancellationToken cancellationToken)
        {
            var hasil = new List<Guid>();
            Guid? berikut = id;

            for (var i = 0; berikut.HasValue && i < LabSafetyProposalRules.MaxLineageDepth; i++)
            {
                hasil.Add(berikut.Value);
                var current = berikut.Value;
                berikut = await _dbContext.LabPathologyCriticalConditions
                    .AsNoTracking()
                    .Where(x => x.Id == current)
                    .Select(x => x.SupersedesConditionId)
                    .FirstOrDefaultAsync(cancellationToken);
            }

            return hasil;
        }

        /// <summary><c>VAL-200</c>: kode sudah dipakai kondisi yang berlaku, terjadwal, atau diajukan.</summary>
        private async Task EnsureCodeUniqueAsync(
            string code,
            List<Guid> kecuali,
            DateTime now,
            CancellationToken cancellationToken)
        {
            var kembar = await _dbContext.LabPathologyCriticalConditions
                .AsNoTracking()
                .AnyAsync(x =>
                    !x.IsDelete &&
                    !kecuali.Contains(x.Id) &&
                    x.ChangeKind != LabSafetyChangeKind.Retire &&
                    x.ConditionCode == code &&
                    (x.RequestStatus == LabBoundChangeStatus.Submitted ||
                     (x.RequestStatus == LabBoundChangeStatus.Approved &&
                      (x.EffectiveUntil == null || x.EffectiveUntil > now))),
                    cancellationToken);

            if (kembar)
                throw new LabCriticalBoundConflictException("Aturan atau kondisi yang sama sudah ada.");
        }

        private async Task<LabPathologyCriticalCondition> LoadDecidableAsync(
            Guid id,
            Guid actorUserId,
            CancellationToken cancellationToken)
        {
            var entity = await _dbContext.LabPathologyCriticalConditions
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete, cancellationToken)
                ?? throw new KeyNotFoundException("Kondisi kritis tidak ditemukan.");

            // VAL-34 lalu VAL-33.
            if (entity.RequestStatus != LabBoundChangeStatus.Submitted)
                throw new LabCriticalBoundConflictException("Pengajuan ini sudah diputuskan.");

            LabSafetyProposalRules.EnsureNotProposer(entity.ProposedByUserId, actorUserId);

            return entity;
        }

        // =================================================================
        // Pembantu
        // =================================================================

        // Predikat "berlaku pada now" yang dapat diterjemahkan ke SQL — padanan LabSafetyProposalRules.IsInForce.
        private static IQueryable<LabPathologyCriticalCondition> WhereInForce(
            IQueryable<LabPathologyCriticalCondition> source,
            DateTime now) =>
            source.Where(x =>
                x.RequestStatus == LabBoundChangeStatus.Approved &&
                x.ChangeKind != LabSafetyChangeKind.Retire &&
                x.DecidedAt != null && x.DecidedAt <= now &&
                (x.EffectiveFrom == null || x.EffectiveFrom <= now) &&
                (x.EffectiveUntil == null || x.EffectiveUntil > now));

        private static LabPathologyCriticalCondition NewProposal(
            LabSafetyChangeKind kind,
            Guid? supersedesConditionId,
            string code,
            string name,
            string? description,
            string reason,
            DateTime? effectiveFrom,
            Guid actorUserId,
            DateTime now) => new()
        {
            ConditionCode = code,
            Name = name,
            Description = description,
            RequestStatus = LabBoundChangeStatus.Submitted,
            ChangeKind = kind,
            SupersedesConditionId = supersedesConditionId,
            ProposalReason = reason,
            ProposedByUserId = actorUserId,
            ProposedAt = now,
            EffectiveFrom = effectiveFrom,
            CreateDateTime = now,
            CreateBy = actorUserId
        };

        private async Task<LabPathologyCriticalConditionResponse> SaveProposalAsync(
            LabPathologyCriticalCondition entity,
            CancellationToken cancellationToken)
        {
            _dbContext.LabPathologyCriticalConditions.Add(entity);

            try
            {
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException exception) when (LabSafetyProposalRules.IsUniqueViolation(exception))
            {
                // Dua pengusul serentak untuk baris yang sama: index unik pengajuan terbuka menolak yang kalah.
                throw new LabCriticalBoundConflictException(
                    "Masih ada pengajuan yang belum diputuskan untuk data ini.");
            }

            // Isi di teks pesan: LoggerService tidak menyimpan objek data.
            await _loggerService.AuditAsync(
                LogCategory,
                "LabPathologyCriticalCondition.Propose",
                $"Mengajukan kondisi kritis PA {entity.ConditionCode} \"{entity.Name}\" {entity.Id} ({entity.ChangeKind}" +
                $"{(entity.SupersedesConditionId.HasValue ? $" atas {entity.SupersedesConditionId}" : string.Empty)}); berlaku mulai " +
                $"{(entity.EffectiveFrom.HasValue ? entity.EffectiveFrom.Value.ToString("O") : "saat disetujui")}. Pengusul {entity.ProposedByUserId}.",
                new { entity.Id, entity.ChangeKind, entity.SupersedesConditionId });

            return await GetByIdAsync(entity.Id, cancellationToken);
        }

        private async Task SaveDecisionAsync(CancellationToken cancellationToken)
        {
            try
            {
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new LabCriticalBoundConflictException(
                    "Pengajuan ini baru saja diputuskan petugas lain. Muat ulang lalu periksa keputusannya.");
            }
        }

        private static LabPathologyCriticalConditionResponse MapToResponse(
            LabPathologyCriticalCondition entity,
            DateTime now,
            IReadOnlyDictionary<Guid, string> names) => new()
        {
            Id = entity.Id,
            ConditionCode = entity.ConditionCode,
            Name = entity.Name,
            Description = entity.Description,
            RequestStatus = entity.RequestStatus.ToString(),
            ChangeKind = entity.ChangeKind.ToString(),
            SupersedesConditionId = entity.SupersedesConditionId,
            EffectiveFrom = entity.EffectiveFrom,
            EffectiveAt = entity.RequestStatus == LabBoundChangeStatus.Approved && entity.DecidedAt.HasValue
                ? LabSafetyProposalRules.EffectiveAt(entity.EffectiveFrom, entity.DecidedAt.Value)
                : null,
            EffectiveUntil = entity.EffectiveUntil,
            IsInForce = LabSafetyProposalRules.IsInForce(
                entity.RequestStatus, entity.ChangeKind, entity.EffectiveFrom, entity.DecidedAt, entity.EffectiveUntil, now),
            IsScheduled = LabSafetyProposalRules.IsScheduled(
                entity.RequestStatus, entity.EffectiveFrom, entity.DecidedAt, entity.EffectiveUntil, now),
            ProposalReason = entity.ProposalReason,
            ProposedByUserId = entity.ProposedByUserId,
            ProposedByName = names.TryGetValue(entity.ProposedByUserId, out var pengusul) ? pengusul : string.Empty,
            ProposedAt = entity.ProposedAt,
            DecidedByName = entity.DecidedByUserId.HasValue && names.TryGetValue(entity.DecidedByUserId.Value, out var pemutus)
                ? pemutus
                : null,
            DecidedAt = entity.DecidedAt,
            DecisionNote = entity.DecisionNote
        };
    }
}
