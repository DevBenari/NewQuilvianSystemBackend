using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Enums;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Models;
using QuilvianSystemBackend.Helpers.QuilvianSystemBackend.Helpers;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Services.Logging;

namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Services
{
    /// <summary>Satu aturan kritis dalam bentuk yang dapat dicocokkan di memori.</summary>
    public readonly record struct LabCriticalRuleSnapshot(
        Guid? LabOrganismId,
        Guid? LabAntibioticId,
        LabSusceptibilityResult? SusceptibilityResult)
    {
        /// <summary>
        /// Antibiotik dan interpretasi kosong — aturan <i>hanya kuman</i> yang menandai isolat
        /// (<c>LAB-DEC-336</c>).
        /// </summary>
        public bool IsOrganismOnly => LabOrganismId.HasValue && !LabAntibioticId.HasValue && !SusceptibilityResult.HasValue;
    }

    /// <summary>
    /// Kumpulan aturan kritis yang <b>disetujui dan berlaku pada satu waktu</b>, beserta penilainya.
    ///
    /// <b><see cref="Available"/> membedakan dua keadaan yang terlihat sama.</b> Nol penanda
    /// menyala dapat berarti <i>"tidak ada yang kritis"</i> atau <i>"belum ada aturannya"</i>,
    /// dan layar wajib dapat menyatakan yang mana (<c>LAB-DEC-103</c> butir 5).
    ///
    /// <b>Dua penilai, dua sasaran</b> (<c>LAB-DEC-336</c>, <c>AC-414</c>): aturan <i>hanya kuman</i>
    /// menandai <b>isolat</b> lewat <see cref="IsIsolateCritical"/>, ada atau tanpa uji kepekaan; aturan
    /// yang menyebut antibiotik atau interpretasi menandai <b>baris kepekaan</b> lewat
    /// <see cref="IsCritical"/>, dan tidak pernah menandai isolat tanpa baris kepekaan yang cocok.
    /// </summary>
    public sealed class LabCriticalRuleSet
    {
        private readonly IReadOnlyList<LabCriticalRuleSnapshot> _rules;

        public LabCriticalRuleSet(IReadOnlyList<LabCriticalRuleSnapshot> rules) => _rules = rules;

        /// <summary>Ada tidaknya aturan kritis yang berlaku sama sekali.</summary>
        public bool Available => _rules.Count > 0;

        /// <summary>
        /// Apakah satu baris antibiogram tergolong kritis menurut aturan yang menyebut antibiotik
        /// atau interpretasi. Aturan <i>hanya kuman</i> tidak dinilai di sini — ia menandai isolatnya.
        ///
        /// <b>Cukup satu aturan cocok.</b> Ruas aturan yang kosong berarti "apa saja".
        /// <b>Nol aturan berarti nol kritis</b>, bukan "semuanya kritis".
        /// </summary>
        public bool IsCritical(Guid organismId, Guid antibioticId, LabSusceptibilityResult result)
        {
            foreach (var rule in _rules)
            {
                if (rule.IsOrganismOnly)
                    continue;

                if (rule.LabOrganismId.HasValue && rule.LabOrganismId.Value != organismId)
                    continue;

                if (rule.LabAntibioticId.HasValue && rule.LabAntibioticId.Value != antibioticId)
                    continue;

                if (rule.SusceptibilityResult.HasValue && rule.SusceptibilityResult.Value != result)
                    continue;

                return true;
            }

            return false;
        }

        /// <summary>
        /// Apakah isolat kuman ini kritis begitu teridentifikasi — ada aturan <i>hanya kuman</i> yang
        /// cocok (<c>LAB-DEC-336</c>).
        /// </summary>
        public bool IsIsolateCritical(Guid organismId) =>
            _rules.Any(x => x.IsOrganismOnly && x.LabOrganismId!.Value == organismId);
    }

    /// <summary>
    /// Aturan kritis Mikrobiologi sebagai <b>pengajuan berversi</b> (<c>LAB-DEC-103</c>,
    /// <c>LAB-DEC-327</c>, <c>LAB-DEC-335</c>; <c>r53</c> 48.4).
    ///
    /// Sejak <c>S5</c> tidak ada tulis langsung: <c>POST</c> mengajukan aturan baru (<c>Add</c>),
    /// <c>PUT</c> mengajukan penggantian (<c>Replace</c>), <c>DELETE</c> mengajukan pensiun
    /// (<c>Retire</c>). Baris baru baru menandai sesudah disetujui pemegang
    /// <c>LabCriticalBound : Approve</c> yang bukan pengusulnya dan saat berlakunya tiba. Baris yang
    /// diganti atau dipensiunkan tetap ada dengan <c>EffectiveUntil</c>, supaya hasil lama tetap dapat
    /// dijelaskan dengan aturan yang berlaku saat itu.
    ///
    /// <b>Isinya diisi wewenang klinis Mikrobiologi (<c>DR-LAB-002</c>)</b>; hak tulisnya tetap
    /// <c>LabMicrobiologyCriticalRule : Create/Update/Delete</c>.
    /// </summary>
    public class LabMicrobiologyCriticalRuleService
    {
        private const string LogCategory = "HealthServices.LaboratoryManagement";
        private const string NamaSasaran = "aturan kritis Mikrobiologi";

        private readonly ApplicationDbContext _dbContext;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly LoggerService _loggerService;

        public LabMicrobiologyCriticalRuleService(
            ApplicationDbContext dbContext,
            IHttpContextAccessor httpContextAccessor,
            LoggerService loggerService)
        {
            _dbContext = dbContext;
            _httpContextAccessor = httpContextAccessor;
            _loggerService = loggerService;
        }

        // =================================================================
        // Penilai
        // =================================================================

        /// <summary>Aturan yang berlaku <b>saat ini</b>.</summary>
        public Task<LabCriticalRuleSet> LoadRuleSetAsync(CancellationToken cancellationToken = default) =>
            LoadRuleSetAtAsync(DateTime.UtcNow, cancellationToken);

        /// <summary>
        /// Menarik aturan yang <b>disetujui dan berlaku pada <paramref name="at"/></b> sekali, lalu
        /// mencocokkannya di memori terhadap setiap isolat dan baris antibiogram. Baris yang masih
        /// diajukan, ditolak, ditarik, dipensiunkan, atau belum tiba saat berlakunya tidak ikut.
        /// </summary>
        public async Task<LabCriticalRuleSet> LoadRuleSetAtAsync(
            DateTime at,
            CancellationToken cancellationToken = default)
        {
            var t = AppDateTimeHelper.ToUtc(at);

            var rules = await _dbContext.LabMicrobiologyCriticalRules
                .AsNoTracking()
                .Where(x => !x.IsDelete &&
                            x.RequestStatus == LabBoundChangeStatus.Approved &&
                            x.ChangeKind != LabSafetyChangeKind.Retire &&
                            x.DecidedAt != null && x.DecidedAt <= t &&
                            (x.EffectiveFrom == null || x.EffectiveFrom <= t) &&
                            (x.EffectiveUntil == null || x.EffectiveUntil > t))
                .Select(x => new LabCriticalRuleSnapshot(
                    x.LabOrganismId, x.LabAntibioticId, x.SusceptibilityResult))
                .ToListAsync(cancellationToken);

            return new LabCriticalRuleSet(rules);
        }

        // =================================================================
        // Baca
        // =================================================================

        public async Task<PagedResult<LabMicrobiologyCriticalRuleResponse>> GetListAsync(
            LabMicrobiologyCriticalRulePagedQuery query,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(query);

            var pageNumber = query.PageNumber < 1 ? 1 : query.PageNumber;
            var pageSize = query.PageSize is < 1 or > 200 ? 20 : query.PageSize;
            var now = DateTime.UtcNow;

            var source = _dbContext.LabMicrobiologyCriticalRules
                .AsNoTracking()
                .Include(x => x.LabOrganism)
                .Include(x => x.LabAntibiotic)
                .Where(x => !x.IsDelete);

            // isActive lama dibaca sebagai "berlaku saat ini" — kolom IsActive tidak lagi
            // menentukan penilaian sejak S5.
            var berlaku = query.InForceOnly == true ? true : query.IsActive;

            if (berlaku.HasValue)
            {
                source = berlaku.Value
                    ? source.Where(x =>
                        x.RequestStatus == LabBoundChangeStatus.Approved &&
                        x.ChangeKind != LabSafetyChangeKind.Retire &&
                        x.DecidedAt != null && x.DecidedAt <= now &&
                        (x.EffectiveFrom == null || x.EffectiveFrom <= now) &&
                        (x.EffectiveUntil == null || x.EffectiveUntil > now))
                    : source.Where(x => !(
                        x.RequestStatus == LabBoundChangeStatus.Approved &&
                        x.ChangeKind != LabSafetyChangeKind.Retire &&
                        x.DecidedAt != null && x.DecidedAt <= now &&
                        (x.EffectiveFrom == null || x.EffectiveFrom <= now) &&
                        (x.EffectiveUntil == null || x.EffectiveUntil > now)));
            }

            if (query.RequestStatus.HasValue)
                source = source.Where(x => x.RequestStatus == query.RequestStatus.Value);

            if (query.LabOrganismId.HasValue)
                source = source.Where(x => x.LabOrganismId == query.LabOrganismId.Value);

            if (query.LabAntibioticId.HasValue)
                source = source.Where(x => x.LabAntibioticId == query.LabAntibioticId.Value);

            var totalData = await source.CountAsync(cancellationToken);

            var items = await source
                .OrderByDescending(x => x.ProposedAt)
                .ThenBy(x => x.CreateDateTime)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            var names = await LabSafetyProposalRules.LoadUserNamesAsync(
                _dbContext, items.SelectMany(x => new[] { (Guid?)x.ProposedByUserId, x.DecidedByUserId }), cancellationToken);

            return new PagedResult<LabMicrobiologyCriticalRuleResponse>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalData = totalData,
                TotalPage = pageSize == 0 ? 0 : (int)Math.Ceiling(totalData / (double)pageSize),
                Items = [.. items.Select(x => MapToResponse(x, now, names))]
            };
        }

        public async Task<LabMicrobiologyCriticalRuleResponse> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            var entity = await _dbContext.LabMicrobiologyCriticalRules
                .AsNoTracking()
                .Include(x => x.LabOrganism)
                .Include(x => x.LabAntibiotic)
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete, cancellationToken)
                ?? throw new KeyNotFoundException("Aturan kritis tidak ditemukan.");

            var names = await LabSafetyProposalRules.LoadUserNamesAsync(
                _dbContext, [entity.ProposedByUserId, entity.DecidedByUserId], cancellationToken);

            return MapToResponse(entity, DateTime.UtcNow, names);
        }

        // =================================================================
        // Mengajukan
        // =================================================================

        /// <summary>Mengajukan aturan baru (<c>Add</c>).</summary>
        public async Task<LabMicrobiologyCriticalRuleResponse> CreateAsync(
            CreateLabMicrobiologyCriticalRuleRequest request,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            var actorUserId = LabSafetyProposalRules.RequireActor(_httpContextAccessor);

            EnsureRuleMeaningful(request.LabOrganismId, request.LabAntibioticId, request.SusceptibilityResult);
            await EnsureMasterDataValidAsync(request.LabOrganismId, request.LabAntibioticId, cancellationToken);

            var reason = LabSafetyProposalRules.RequireReason(request.ProposalReason, NamaSasaran);
            var now = DateTime.UtcNow;
            var effectiveFrom = LabSafetyProposalRules.NormalizeEffectiveFrom(request.EffectiveFrom, now);

            await EnsureNoDuplicateAsync(
                request.LabOrganismId, request.LabAntibioticId, request.SusceptibilityResult, [], now, cancellationToken);

            var entity = NewProposal(
                LabSafetyChangeKind.Add, null,
                request.LabOrganismId, request.LabAntibioticId, request.SusceptibilityResult,
                Normalize(request.RuleNote), reason, effectiveFrom, actorUserId, now);

            return await SaveProposalAsync(entity, cancellationToken);
        }

        /// <summary>Mengajukan penggantian aturan berlaku <paramref name="id"/> (<c>Replace</c>).</summary>
        public async Task<LabMicrobiologyCriticalRuleResponse> UpdateAsync(
            Guid id,
            UpdateLabMicrobiologyCriticalRuleRequest request,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            var actorUserId = LabSafetyProposalRules.RequireActor(_httpContextAccessor);
            var target = await LoadReplaceableAsync(id, cancellationToken);

            EnsureRuleMeaningful(request.LabOrganismId, request.LabAntibioticId, request.SusceptibilityResult);
            await EnsureMasterDataValidAsync(request.LabOrganismId, request.LabAntibioticId, cancellationToken);

            var reason = LabSafetyProposalRules.RequireReason(request.ProposalReason, NamaSasaran);
            var now = DateTime.UtcNow;
            var effectiveFrom = LabSafetyProposalRules.NormalizeEffectiveFrom(request.EffectiveFrom, now);

            var garis = await LoadLineageIdsAsync(target.Id, cancellationToken);
            await EnsureNoDuplicateAsync(
                request.LabOrganismId, request.LabAntibioticId, request.SusceptibilityResult, garis, now, cancellationToken);

            var entity = NewProposal(
                LabSafetyChangeKind.Replace, target.Id,
                request.LabOrganismId, request.LabAntibioticId, request.SusceptibilityResult,
                Normalize(request.RuleNote), reason, effectiveFrom, actorUserId, now);

            return await SaveProposalAsync(entity, cancellationToken);
        }

        /// <summary>
        /// Mengajukan pensiun aturan berlaku <paramref name="id"/> (<c>Retire</c>). Tidak menghapus apa
        /// pun; aturan tetap menandai sampai pensiunnya disetujui dan berlaku.
        /// </summary>
        public async Task<LabMicrobiologyCriticalRuleResponse> RetireAsync(
            Guid id,
            RetireLabSafetyProposalRequest? request,
            CancellationToken cancellationToken = default)
        {
            var actorUserId = LabSafetyProposalRules.RequireActor(_httpContextAccessor);
            var target = await LoadReplaceableAsync(id, cancellationToken);

            var reason = LabSafetyProposalRules.RequireReason(request?.ProposalReason, NamaSasaran);
            var now = DateTime.UtcNow;
            var effectiveFrom = LabSafetyProposalRules.NormalizeEffectiveFrom(request?.EffectiveFrom, now);

            // Baris pensiun menyalin isi aturannya, supaya pemutus melihat apa yang dihentikan.
            var entity = NewProposal(
                LabSafetyChangeKind.Retire, target.Id,
                target.LabOrganismId, target.LabAntibioticId, target.SusceptibilityResult,
                target.RuleNote, reason, effectiveFrom, actorUserId, now);

            return await SaveProposalAsync(entity, cancellationToken);
        }

        // =================================================================
        // Memutuskan
        // =================================================================

        public async Task<LabMicrobiologyCriticalRuleResponse> ApproveAsync(
            Guid id,
            DecideLabSafetyProposalRequest? request,
            CancellationToken cancellationToken = default)
        {
            var actorUserId = LabSafetyProposalRules.RequireActor(_httpContextAccessor);
            var entity = await LoadDecidableAsync(id, actorUserId, cancellationToken);
            var note = LabSafetyProposalRules.NormalizeDecisionNote(request?.DecisionNote);
            var now = DateTime.UtcNow;
            var effectiveAt = LabSafetyProposalRules.EffectiveAt(entity.EffectiveFrom, now);

            // Aturan yang diganti/dipensiunkan — beserta pendahulunya yang masih berlaku sampai
            // aturan itu sendiri mulai — berakhir tepat pada waktu berlaku keputusan ini. Sampai saat
            // itu aturan lama tetap menandai (AC-410, AC-413).
            var diakhiri = 0;
            var berikut = entity.SupersedesRuleId;

            for (var i = 0; berikut.HasValue && i < LabSafetyProposalRules.MaxLineageDepth; i++)
            {
                var lama = await _dbContext.LabMicrobiologyCriticalRules
                    .FirstOrDefaultAsync(x => x.Id == berikut.Value && !x.IsDelete, cancellationToken);

                if (lama == null || (lama.EffectiveUntil.HasValue && lama.EffectiveUntil.Value <= effectiveAt))
                    break;

                lama.EffectiveUntil = effectiveAt;
                lama.UpdateDateTime = now;
                lama.UpdateBy = actorUserId;
                lama.Version++;
                diakhiri++;
                berikut = lama.SupersedesRuleId;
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
                "LabMicrobiologyCriticalRule.Approve",
                $"Menyetujui aturan kritis Mikrobiologi {entity.Id} ({entity.ChangeKind}); " +
                $"{(effectiveAt > now ? "terjadwal berlaku" : "berlaku seketika")} {effectiveAt:O}; {diakhiri} aturan lama diakhiri. " +
                $"Pengusul {entity.ProposedByUserId}, penyetuju {actorUserId}.",
                new { entity.Id, entity.ChangeKind, entity.SupersedesRuleId, EffectiveAt = effectiveAt });

            return await GetByIdAsync(entity.Id, cancellationToken);
        }

        public async Task<LabMicrobiologyCriticalRuleResponse> RejectAsync(
            Guid id,
            DecideLabSafetyProposalRequest? request,
            CancellationToken cancellationToken = default)
        {
            var actorUserId = LabSafetyProposalRules.RequireActor(_httpContextAccessor);
            var entity = await LoadDecidableAsync(id, actorUserId, cancellationToken);
            var note = LabSafetyProposalRules.NormalizeDecisionNote(request?.DecisionNote);
            var now = DateTime.UtcNow;

            // Penolakan tidak menyentuh aturan lain; yang berlaku tetap menandai.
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
                "LabMicrobiologyCriticalRule.Reject",
                $"Menolak pengajuan aturan kritis Mikrobiologi {entity.Id} ({entity.ChangeKind}). " +
                $"Pengusul {entity.ProposedByUserId}, penolak {actorUserId}.",
                new { entity.Id, entity.ChangeKind });

            return await GetByIdAsync(entity.Id, cancellationToken);
        }

        public async Task<LabMicrobiologyCriticalRuleResponse> WithdrawAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            var actorUserId = LabSafetyProposalRules.RequireActor(_httpContextAccessor);

            var entity = await _dbContext.LabMicrobiologyCriticalRules
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete, cancellationToken)
                ?? throw new KeyNotFoundException("Aturan kritis tidak ditemukan.");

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
                "LabMicrobiologyCriticalRule.Withdraw",
                $"Menarik pengajuan aturan kritis Mikrobiologi {entity.Id} ({entity.ChangeKind}). Pengusul {actorUserId}.",
                new { entity.Id, entity.ChangeKind });

            return await GetByIdAsync(entity.Id, cancellationToken);
        }

        // =================================================================
        // Penjaga
        // =================================================================

        // VAL-106. Aturan yang ketiga ruas penilainya kosong berarti SELURUH hasil kritis, dan
        // itu mematikan guna penandanya — alarm yang berbunyi terus-menerus berhenti dibaca.
        private static void EnsureRuleMeaningful(
            Guid? organismId,
            Guid? antibioticId,
            LabSusceptibilityResult? result)
        {
            if (organismId is null && antibioticId is null && result is null)
            {
                throw new ArgumentException(
                    "Aturan kritis harus menyebut sedikitnya organisme, antibiotik, atau hasil kepekaan.");
            }
        }

        private async Task EnsureMasterDataValidAsync(
            Guid? organismId,
            Guid? antibioticId,
            CancellationToken cancellationToken)
        {
            if (organismId.HasValue)
            {
                var ada = await _dbContext.LabOrganisms
                    .AsNoTracking()
                    .AnyAsync(x => x.Id == organismId.Value && !x.IsDelete && x.IsActive, cancellationToken);

                if (!ada)
                    throw new ArgumentException("Organisme yang dipilih tidak berlaku.");
            }

            if (antibioticId.HasValue)
            {
                var ada = await _dbContext.LabAntibiotics
                    .AsNoTracking()
                    .AnyAsync(x => x.Id == antibioticId.Value && !x.IsDelete && x.IsActive, cancellationToken);

                if (!ada)
                    throw new ArgumentException("Antibiotik yang dipilih tidak berlaku.");
            }
        }

        /// <summary>
        /// Hanya baris terakhir sebuah rantai yang dapat diganti atau dipensiunkan: disetujui, bukan
        /// pensiun, dan belum diakhiri keputusan lain (berlaku atau terjadwal). Satu pengajuan menunggu
        /// per baris (<c>VAL-199</c>).
        /// </summary>
        private async Task<LabMicrobiologyCriticalRule> LoadReplaceableAsync(Guid id, CancellationToken cancellationToken)
        {
            var target = await _dbContext.LabMicrobiologyCriticalRules
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete, cancellationToken)
                ?? throw new KeyNotFoundException("Aturan kritis tidak ditemukan.");

            if (target.RequestStatus != LabBoundChangeStatus.Approved ||
                target.ChangeKind == LabSafetyChangeKind.Retire ||
                target.EffectiveUntil.HasValue)
            {
                throw new LabCriticalBoundConflictException(
                    "Hanya aturan yang disetujui dan masih berlaku yang dapat diganti atau dipensiunkan.");
            }

            var adaPengajuan = await _dbContext.LabMicrobiologyCriticalRules
                .AsNoTracking()
                .AnyAsync(x =>
                    !x.IsDelete &&
                    x.SupersedesRuleId == id &&
                    x.RequestStatus == LabBoundChangeStatus.Submitted,
                    cancellationToken);

            if (adaPengajuan)
                throw new LabCriticalBoundConflictException(
                    "Masih ada pengajuan yang belum diputuskan untuk data ini.");

            return target;
        }

        /// <summary>Id baris dan seluruh pendahulunya — dikecualikan dari pemeriksaan kembar penggantinya.</summary>
        private async Task<List<Guid>> LoadLineageIdsAsync(Guid id, CancellationToken cancellationToken)
        {
            var hasil = new List<Guid>();
            Guid? berikut = id;

            for (var i = 0; berikut.HasValue && i < LabSafetyProposalRules.MaxLineageDepth; i++)
            {
                hasil.Add(berikut.Value);
                var current = berikut.Value;
                berikut = await _dbContext.LabMicrobiologyCriticalRules
                    .AsNoTracking()
                    .Where(x => x.Id == current)
                    .Select(x => x.SupersedesRuleId)
                    .FirstOrDefaultAsync(cancellationToken);
            }

            return hasil;
        }

        /// <summary>
        /// <c>VAL-200</c>: kombinasi organisme–antibiotik–interpretasi yang sama sudah berlaku,
        /// terjadwal, atau sedang diajukan.
        /// </summary>
        private async Task EnsureNoDuplicateAsync(
            Guid? organismId,
            Guid? antibioticId,
            LabSusceptibilityResult? result,
            List<Guid> kecuali,
            DateTime now,
            CancellationToken cancellationToken)
        {
            var kembar = await _dbContext.LabMicrobiologyCriticalRules
                .AsNoTracking()
                .AnyAsync(x =>
                    !x.IsDelete &&
                    !kecuali.Contains(x.Id) &&
                    x.ChangeKind != LabSafetyChangeKind.Retire &&
                    x.LabOrganismId == organismId &&
                    x.LabAntibioticId == antibioticId &&
                    x.SusceptibilityResult == result &&
                    (x.RequestStatus == LabBoundChangeStatus.Submitted ||
                     (x.RequestStatus == LabBoundChangeStatus.Approved &&
                      (x.EffectiveUntil == null || x.EffectiveUntil > now))),
                    cancellationToken);

            if (kembar)
                throw new LabCriticalBoundConflictException("Aturan atau kondisi yang sama sudah ada.");
        }

        private async Task<LabMicrobiologyCriticalRule> LoadDecidableAsync(
            Guid id,
            Guid actorUserId,
            CancellationToken cancellationToken)
        {
            var entity = await _dbContext.LabMicrobiologyCriticalRules
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete, cancellationToken)
                ?? throw new KeyNotFoundException("Aturan kritis tidak ditemukan.");

            // VAL-34 lalu VAL-33.
            if (entity.RequestStatus != LabBoundChangeStatus.Submitted)
                throw new LabCriticalBoundConflictException("Pengajuan ini sudah diputuskan.");

            LabSafetyProposalRules.EnsureNotProposer(entity.ProposedByUserId, actorUserId);

            return entity;
        }

        // =================================================================
        // Pembantu
        // =================================================================

        private static LabMicrobiologyCriticalRule NewProposal(
            LabSafetyChangeKind kind,
            Guid? supersedesRuleId,
            Guid? organismId,
            Guid? antibioticId,
            LabSusceptibilityResult? result,
            string? ruleNote,
            string reason,
            DateTime? effectiveFrom,
            Guid actorUserId,
            DateTime now) => new()
        {
            LabOrganismId = organismId,
            LabAntibioticId = antibioticId,
            SusceptibilityResult = result,
            RuleNote = ruleNote,
            // Kolom lama; penilai sejak S5 membaca keberlakuan, bukan IsActive.
            IsActive = true,
            RequestStatus = LabBoundChangeStatus.Submitted,
            ChangeKind = kind,
            SupersedesRuleId = supersedesRuleId,
            ProposalReason = reason,
            ProposedByUserId = actorUserId,
            ProposedAt = now,
            EffectiveFrom = effectiveFrom,
            CreateDateTime = now,
            CreateBy = actorUserId
        };

        private async Task<LabMicrobiologyCriticalRuleResponse> SaveProposalAsync(
            LabMicrobiologyCriticalRule entity,
            CancellationToken cancellationToken)
        {
            _dbContext.LabMicrobiologyCriticalRules.Add(entity);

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

            // Aturan keselamatan: setiap perubahannya wajib dapat ditelusuri. Isi di teks pesan.
            await _loggerService.AuditAsync(
                LogCategory,
                "LabMicrobiologyCriticalRule.Propose",
                $"Mengajukan aturan kritis Mikrobiologi {entity.Id} ({entity.ChangeKind}" +
                $"{(entity.SupersedesRuleId.HasValue ? $" atas {entity.SupersedesRuleId}" : string.Empty)}): " +
                $"kuman {entity.LabOrganismId?.ToString() ?? "apa saja"}, antibiotik {entity.LabAntibioticId?.ToString() ?? "apa saja"}, " +
                $"hasil {entity.SusceptibilityResult?.ToString() ?? "apa saja"}; berlaku mulai " +
                $"{(entity.EffectiveFrom.HasValue ? entity.EffectiveFrom.Value.ToString("O") : "saat disetujui")}. Pengusul {entity.ProposedByUserId}.",
                new { entity.Id, entity.ChangeKind, entity.SupersedesRuleId });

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

        private static LabMicrobiologyCriticalRuleResponse MapToResponse(
            LabMicrobiologyCriticalRule entity,
            DateTime now,
            IReadOnlyDictionary<Guid, string> names)
        {
            var kuman = entity.LabOrganism?.OrganismName ?? "kuman apa saja";
            var obat = entity.LabAntibiotic?.AntibioticName ?? "antibiotik apa saja";
            var hasil = entity.SusceptibilityResult?.ToString() ?? "hasil apa saja";
            var hanyaKuman = entity.LabOrganismId.HasValue && !entity.LabAntibioticId.HasValue && !entity.SusceptibilityResult.HasValue;

            var berlaku = LabSafetyProposalRules.IsInForce(
                entity.RequestStatus, entity.ChangeKind, entity.EffectiveFrom, entity.DecidedAt, entity.EffectiveUntil, now);

            return new LabMicrobiologyCriticalRuleResponse
            {
                Id = entity.Id,
                LabOrganismId = entity.LabOrganismId,
                OrganismName = entity.LabOrganism?.OrganismName,
                LabAntibioticId = entity.LabAntibioticId,
                AntibioticName = entity.LabAntibiotic?.AntibioticName,
                SusceptibilityResult = entity.SusceptibilityResult,
                RuleNote = entity.RuleNote,
                RuleSummary = hanyaKuman
                    ? $"Isolat {kuman} kritis begitu teridentifikasi, ada atau tanpa uji kepekaan."
                    : $"Kritis bila {kuman} diuji terhadap {obat} dengan {hasil}.",
                IsActive = berlaku,
                IsOrganismOnly = hanyaKuman,
                RequestStatus = entity.RequestStatus.ToString(),
                ChangeKind = entity.ChangeKind.ToString(),
                SupersedesRuleId = entity.SupersedesRuleId,
                EffectiveFrom = entity.EffectiveFrom,
                EffectiveAt = entity.RequestStatus == LabBoundChangeStatus.Approved && entity.DecidedAt.HasValue
                    ? LabSafetyProposalRules.EffectiveAt(entity.EffectiveFrom, entity.DecidedAt.Value)
                    : null,
                EffectiveUntil = entity.EffectiveUntil,
                IsInForce = berlaku,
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

        private static string? Normalize(string? value)
            => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
