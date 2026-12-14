using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Models;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.MasterData.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;
using System.Data;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Services
{
    /// <summary>
    /// Layanan ACC dokter atas draf hasil jasa medis dan sanggahannya.
    ///
    /// Prinsip utama:
    /// 1. Dimensi status review TERPISAH dari status periode (Open..Closed) dan status hasil jasa (Calculated..HandedOff);
    ///    layanan ini tidak pernah mengubah keduanya.
    /// 2. Review dikunci pada (periode, jenis penerima, penerima, nomor versi), BUKAN pada MdfServiceFee.Id, karena hitung ulang
    ///    periode membuat ulang hasil jasa dengan Id baru. Perubahan nilai/rincian dideteksi lewat hash isi (SHA-256).
    /// 3. Gerbang (EvaluateGateAsync) bersifat baca-saja: membandingkan hash terkini dengan versi review, tanpa menulis apa pun.
    /// 4. Terlambat dihitung saat dibaca (IsOverdue). Tidak ada persetujuan otomatis dan tidak ada mekanisme notifikasi.
    /// 5. Identitas dokter selalu berasal dari <see cref="MedicalFeeActorContext"/> (klaim atau tabel Users), tidak pernah dari FE.
    /// </summary>
    public class MedicalFeeDoctorReviewService
    {
        private const int MinTextLength = 10;
        private const int MaxTextLength = 1000;

        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        private readonly ApplicationDbContext _dbContext;
        private readonly ILogger<MedicalFeeDoctorReviewService> _logger;
        private readonly MedicalFeeUnresolvedPayeeResolver _payeeResolver;

        public MedicalFeeDoctorReviewService(
            ApplicationDbContext dbContext,
            ILogger<MedicalFeeDoctorReviewService> logger,
            MedicalFeeUnresolvedPayeeResolver payeeResolver)
        {
            _dbContext = dbContext;
            _logger = logger;
            _payeeResolver = payeeResolver;
        }

        private readonly record struct PayeeKey(string Type, Guid Id);

        // =====================================================================
        // Metadata
        // =====================================================================

        public DoctorReviewMetadataResponse GetMetadata()
        {
            return new DoctorReviewMetadataResponse
            {
                Statuses = new List<DoctorReviewOptionResponse>
                {
                    new() { Key = MdfReviewStatuses.PendingReview, Label = DoctorReviewLabels.Status(MdfReviewStatuses.PendingReview) },
                    new() { Key = MdfReviewStatuses.Approved, Label = DoctorReviewLabels.Status(MdfReviewStatuses.Approved) },
                    new() { Key = MdfReviewStatuses.Disputed, Label = DoctorReviewLabels.Status(MdfReviewStatuses.Disputed) },
                    new() { Key = MdfReviewStatuses.Exempted, Label = DoctorReviewLabels.Status(MdfReviewStatuses.Exempted) }
                },
                DisputeStatuses = new List<DoctorReviewOptionResponse>
                {
                    new() { Key = MdfDisputeStatuses.Open, Label = DoctorReviewLabels.DisputeStatus(MdfDisputeStatuses.Open) },
                    new() { Key = MdfDisputeStatuses.Rejected, Label = DoctorReviewLabels.DisputeStatus(MdfDisputeStatuses.Rejected) },
                    new() { Key = MdfDisputeStatuses.Corrected, Label = DoctorReviewLabels.DisputeStatus(MdfDisputeStatuses.Corrected) }
                },
                ResolutionTypes = new List<DoctorReviewOptionResponse>
                {
                    new() { Key = ResolutionRejected, Label = "Tolak sanggahan (perhitungan sudah benar)" },
                    new() { Key = ResolutionCorrected, Label = "Perhitungan sudah dikoreksi" }
                }
            };
        }

        private const string ResolutionRejected = "REJECTED";
        private const string ResolutionCorrected = "CORRECTED";

        // =====================================================================
        // Pengaturan wajib ACC per periode
        // =====================================================================

        public async Task<DoctorReviewSettingResponse> GetSettingAsync(Guid periodId, CancellationToken ct = default)
        {
            var period = await _dbContext.MdfFeePeriods.AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == periodId && !p.IsDelete, ct);
            if (period == null)
            {
                throw new KeyNotFoundException($"Periode perhitungan dengan ID '{periodId}' tidak ditemukan.");
            }

            var setting = await _dbContext.MdfDoctorReviewSettings.AsNoTracking()
                .FirstOrDefaultAsync(s => s.PeriodId == periodId && !s.IsDelete, ct);

            return MapSetting(period, setting);
        }

        public async Task<DoctorReviewSettingResponse> UpsertSettingAsync(
            Guid periodId,
            UpsertDoctorReviewSettingRequest request,
            MedicalFeeActorContext actor,
            CancellationToken ct = default)
        {
            RequireOfficer(actor);

            if (request.IsRequired && !request.DueAt.HasValue)
            {
                throw new ArgumentException("MDF_REVIEW_DUE_REQUIRED: Batas waktu ACC wajib diisi bila ACC dokter diwajibkan.");
            }

            var dueAt = request.DueAt.HasValue ? NormalizeUtc(request.DueAt.Value) : (DateTime?)null;
            var note = string.IsNullOrWhiteSpace(request.Note) ? null : request.Note.Trim();

            await InTransactionAsync(async () =>
            {
                var period = await _dbContext.MdfFeePeriods.FirstOrDefaultAsync(p => p.Id == periodId && !p.IsDelete, ct);
                if (period == null)
                {
                    throw new KeyNotFoundException($"Periode perhitungan dengan ID '{periodId}' tidak ditemukan.");
                }

                if (period.Status == MdfFeePeriodStatuses.Approved || period.Status == MdfFeePeriodStatuses.Closed)
                {
                    throw new InvalidOperationException(
                        $"MDF_REVIEW_PERIOD_STATE: Periode berstatus '{period.Status}'. Pengaturan ACC dokter tidak dapat diubah lagi.");
                }

                var now = DateTime.UtcNow;
                var setting = await _dbContext.MdfDoctorReviewSettings
                    .FirstOrDefaultAsync(s => s.PeriodId == periodId && !s.IsDelete, ct);

                if (setting == null)
                {
                    setting = new MdfDoctorReviewSetting
                    {
                        Id = Guid.NewGuid(),
                        PeriodId = periodId,
                        CreateBy = actor.UserId,
                        CreateDateTime = now
                    };
                    _dbContext.MdfDoctorReviewSettings.Add(setting);
                }
                else
                {
                    if (request.ExpectedRowVersion.HasValue && setting.RowVersion != request.ExpectedRowVersion.Value)
                    {
                        throw new DbUpdateConcurrencyException("Pengaturan ACC dokter telah diperbarui oleh pengguna lain. Silakan muat ulang halaman.");
                    }

                    setting.UpdateBy = actor.UserId;
                    setting.UpdateDateTime = now;
                }

                var dueChanged = setting.DueAt != dueAt;
                setting.IsRequired = request.IsRequired;
                setting.DueAt = dueAt;
                setting.Note = note;
                setting.RowVersion = Guid.NewGuid();

                // Batas waktu pada review yang masih menunggu ikut disesuaikan (salinan; keputusan dokter tidak disentuh).
                if (dueChanged)
                {
                    var pending = await _dbContext.MdfServiceFeeReviews
                        .Where(r => r.PeriodId == periodId && !r.IsDelete && r.IsCurrent && r.Status == MdfReviewStatuses.PendingReview)
                        .ToListAsync(ct);
                    foreach (var review in pending)
                    {
                        review.DueAt = dueAt;
                        review.UpdateBy = actor.UserId;
                        review.UpdateDateTime = now;
                    }
                }

                await _dbContext.SaveChangesAsync(ct);
                return true;
            }, ct);

            _logger.LogInformation("Pengaturan ACC dokter periode {PeriodId} diubah oleh user {UserId}: wajib={IsRequired}.",
                periodId, actor.UserId, request.IsRequired);

            return await GetSettingAsync(periodId, ct);
        }

        // =====================================================================
        // Permintaan review (petugas): membuat versi baru bila nilai/rincian berubah
        // =====================================================================

        public async Task<RequestDoctorReviewsResponse> RequestReviewsAsync(
            Guid periodId,
            MedicalFeeActorContext actor,
            CancellationToken ct = default)
        {
            RequireOfficer(actor);

            return await InTransactionAsync(async () =>
            {
                var period = await _dbContext.MdfFeePeriods.AsNoTracking()
                    .FirstOrDefaultAsync(p => p.Id == periodId && !p.IsDelete, ct);
                if (period == null)
                {
                    throw new KeyNotFoundException($"Periode perhitungan dengan ID '{periodId}' tidak ditemukan.");
                }

                if (period.Status != MdfFeePeriodStatuses.Calculated)
                {
                    throw new InvalidOperationException(
                        $"MDF_REVIEW_PERIOD_STATE: Periode berstatus '{period.Status}'. Permintaan ACC dokter hanya dapat dibuat saat periode berstatus 'Calculated'.");
                }

                var setting = await _dbContext.MdfDoctorReviewSettings.AsNoTracking()
                    .FirstOrDefaultAsync(s => s.PeriodId == periodId && !s.IsDelete, ct);
                if (setting == null || !setting.IsRequired)
                {
                    throw new InvalidOperationException(
                        "MDF_REVIEW_NOT_REQUIRED: ACC dokter belum diwajibkan untuk periode ini. Aktifkan pengaturannya terlebih dahulu.");
                }

                var fees = await LoadFeesByPayeeAsync(periodId, ct);
                if (fees.Count == 0)
                {
                    throw new InvalidOperationException("Periode tidak memiliki hasil jasa kalkulasi untuk direview dokter.");
                }

                var now = DateTime.UtcNow;

                var currentReviews = await _dbContext.MdfServiceFeeReviews
                    .Where(r => r.PeriodId == periodId && !r.IsDelete && r.IsCurrent)
                    .ToListAsync(ct);
                var currentByKey = currentReviews.ToDictionary(r => new PayeeKey(r.PayeeType, r.PayeeReferenceId));

                var maxVersionRows = await _dbContext.MdfServiceFeeReviews.AsNoTracking()
                    .Where(r => r.PeriodId == periodId && !r.IsDelete)
                    .GroupBy(r => new { r.PayeeType, r.PayeeReferenceId })
                    .Select(g => new { g.Key.PayeeType, g.Key.PayeeReferenceId, MaxVersion = g.Max(x => x.VersionNo) })
                    .ToListAsync(ct);
                var maxVersion = maxVersionRows.ToDictionary(x => new PayeeKey(x.PayeeType, x.PayeeReferenceId), x => x.MaxVersion);

                var created = 0;
                var newVersions = 0;
                var unchanged = 0;
                var toCreate = new List<(MdfServiceFee Fee, int VersionNo)>();

                // Tahap 1: tutup versi lama yang tidak berlaku lagi (disimpan lebih dulu agar indeks unik "versi berlaku" tidak bentrok).
                foreach (var review in currentReviews)
                {
                    var key = new PayeeKey(review.PayeeType, review.PayeeReferenceId);
                    if (!fees.TryGetValue(key, out var fee))
                    {
                        Supersede(review, actor.UserId, now, "Penerima tidak lagi memiliki hasil jasa pada periode ini.");
                        continue;
                    }

                    if (!string.Equals(review.ContentHash, ComputeContentHash(fee), StringComparison.Ordinal))
                    {
                        Supersede(review, actor.UserId, now, "Nilai atau rincian hasil jasa berubah sejak versi sebelumnya.");
                    }
                }

                await _dbContext.SaveChangesAsync(ct);

                // Tahap 2: buat versi baru bagi penerima yang belum punya versi berlaku.
                foreach (var (key, fee) in fees)
                {
                    var hasCurrent = currentByKey.TryGetValue(key, out var existing) && existing.IsCurrent;
                    if (hasCurrent)
                    {
                        unchanged++;
                        if (existing!.Status == MdfReviewStatuses.PendingReview && existing.DueAt != setting.DueAt)
                        {
                            existing.DueAt = setting.DueAt;
                            existing.UpdateBy = actor.UserId;
                            existing.UpdateDateTime = now;
                        }
                        continue;
                    }

                    var previousMax = maxVersion.TryGetValue(key, out var max) ? max : 0;
                    toCreate.Add((fee, previousMax + 1));
                    if (previousMax == 0)
                    {
                        created++;
                    }
                    else
                    {
                        newVersions++;
                    }
                }

                foreach (var (fee, versionNo) in toCreate)
                {
                    var review = NewReviewVersion(periodId, fee, versionNo, setting.DueAt, actor.UserId, now);
                    _dbContext.MdfServiceFeeReviews.Add(review);
                    AddEvent(review, versionNo == 1 ? MdfReviewEventTypes.Requested : MdfReviewEventTypes.VersionCreated,
                        actor.UserId, now, versionNo == 1 ? null : "Versi baru dibuat karena nilai atau rincian berubah.");
                }

                await _dbContext.SaveChangesAsync(ct);

                _logger.LogInformation(
                    "Permintaan ACC dokter periode {PeriodId} oleh user {UserId}: {Created} baru, {NewVersions} versi baru, {Unchanged} tetap.",
                    periodId, actor.UserId, created, newVersions, unchanged);

                return new RequestDoctorReviewsResponse
                {
                    PeriodId = periodId,
                    TotalPayees = fees.Count,
                    CreatedCount = created,
                    NewVersionCount = newVersions,
                    UnchangedCount = unchanged
                };
            }, ct);
        }

        // =====================================================================
        // Gerbang (baca-saja)
        // =====================================================================

        /// <summary>
        /// Mengevaluasi apakah periode boleh diverifikasi/disahkan dari sisi ACC dokter dan sanggahan. Tidak menulis apa pun.
        /// Sanggahan terbuka SELALU menahan, walaupun ACC tidak diwajibkan; sisanya hanya bila ACC diwajibkan.
        /// </summary>
        public async Task<DoctorReviewGateResponse> EvaluateGateAsync(Guid periodId, CancellationToken ct = default)
        {
            var periodExists = await _dbContext.MdfFeePeriods.AsNoTracking()
                .AnyAsync(p => p.Id == periodId && !p.IsDelete, ct);
            if (!periodExists)
            {
                throw new KeyNotFoundException($"Periode perhitungan dengan ID '{periodId}' tidak ditemukan.");
            }

            var setting = await _dbContext.MdfDoctorReviewSettings.AsNoTracking()
                .FirstOrDefaultAsync(s => s.PeriodId == periodId && !s.IsDelete, ct);
            var required = setting?.IsRequired == true;

            // Hash hanya diperlukan bila ACC diwajibkan; bila tidak, gerbang cukup memeriksa sanggahan terbuka (lebih ringan).
            var fees = required
                ? await LoadFeesByPayeeAsync(periodId, ct)
                : new Dictionary<PayeeKey, MdfServiceFee>();

            var blockers = new Dictionary<PayeeKey, (string Code, string Message)>();

            var openDisputes = await _dbContext.MdfServiceFeeDisputes.AsNoTracking()
                .Where(d => d.PeriodId == periodId && !d.IsDelete && d.Status == MdfDisputeStatuses.Open)
                .Select(d => new { d.PayeeType, d.PayeeReferenceId })
                .ToListAsync(ct);
            foreach (var dispute in openDisputes)
            {
                blockers.TryAdd(new PayeeKey(dispute.PayeeType, dispute.PayeeReferenceId),
                    ("DISPUTE_OPEN", "Ada sanggahan dokter yang belum diselesaikan."));
            }

            if (required)
            {
                var currentReviews = await _dbContext.MdfServiceFeeReviews.AsNoTracking()
                    .Where(r => r.PeriodId == periodId && !r.IsDelete && r.IsCurrent)
                    .ToListAsync(ct);
                var currentByKey = currentReviews.ToDictionary(r => new PayeeKey(r.PayeeType, r.PayeeReferenceId));

                foreach (var (key, fee) in fees)
                {
                    if (blockers.ContainsKey(key))
                    {
                        continue;
                    }

                    if (!currentByKey.TryGetValue(key, out var review))
                    {
                        blockers[key] = ("REVIEW_NOT_REQUESTED", "ACC dokter belum diminta untuk penerima ini.");
                        continue;
                    }

                    if (!string.Equals(review.ContentHash, ComputeContentHash(fee), StringComparison.Ordinal))
                    {
                        blockers[key] = ("REVIEW_STALE", "Nilai atau rincian berubah sejak ACC diminta; minta ACC ulang.");
                        continue;
                    }

                    if (review.Status == MdfReviewStatuses.PendingReview)
                    {
                        blockers[key] = ("REVIEW_PENDING", "Menunggu ACC dokter.");
                    }
                    else if (review.Status == MdfReviewStatuses.Disputed)
                    {
                        blockers[key] = ("DISPUTE_OPEN", "Dokter mengajukan sanggahan yang belum diselesaikan.");
                    }
                }
            }

            var names = await ResolvePayeeNamesAsync(blockers.Keys, ct);

            var response = new DoctorReviewGateResponse
            {
                PeriodId = periodId,
                IsRequired = required
            };

            foreach (var (key, info) in blockers
                .OrderBy(b => names.GetValueOrDefault(b.Key) ?? string.Empty, StringComparer.OrdinalIgnoreCase))
            {
                fees.TryGetValue(key, out var fee);
                response.Blockers.Add(new DoctorReviewBlockerResponse
                {
                    PayeeType = key.Type,
                    PayeeReferenceId = key.Id,
                    PayeeName = names.GetValueOrDefault(key),
                    FeeNumber = fee?.FeeNumber,
                    Code = info.Code,
                    Message = info.Message
                });
            }

            response.BlockerCount = response.Blockers.Count;
            response.IsSatisfied = response.BlockerCount == 0;
            return response;
        }

        /// <summary>Melempar InvalidOperationException (422, MDF_REVIEW_BLOCKED) bila periode tertahan ACC/sanggahan.</summary>
        public async Task EnsurePeriodGateAsync(Guid periodId, CancellationToken ct = default)
        {
            var gate = await EvaluateGateAsync(periodId, ct);
            if (!gate.IsSatisfied)
            {
                throw new InvalidOperationException(BuildBlockedMessage(gate, null));
            }
        }

        /// <summary>Melempar InvalidOperationException (422, MDF_REVIEW_BLOCKED) bila penerima tertentu tertahan.</summary>
        public async Task EnsurePayeeGateAsync(Guid periodId, string payeeType, Guid payeeReferenceId, CancellationToken ct = default)
        {
            var gate = await EvaluateGateAsync(periodId, ct);
            var blocker = gate.Blockers.FirstOrDefault(b => b.PayeeType == payeeType && b.PayeeReferenceId == payeeReferenceId);
            if (blocker != null)
            {
                throw new InvalidOperationException(BuildBlockedMessage(gate, blocker));
            }
        }

        /// <summary>Kunci penerima yang tertahan, untuk verifikasi massal yang melewati penerima tertahan.</summary>
        public async Task<HashSet<(string PayeeType, Guid PayeeReferenceId)>> GetBlockedPayeesAsync(Guid periodId, CancellationToken ct = default)
        {
            var gate = await EvaluateGateAsync(periodId, ct);
            return gate.Blockers.Select(b => (b.PayeeType, b.PayeeReferenceId)).ToHashSet();
        }

        private static string BuildBlockedMessage(DoctorReviewGateResponse gate, DoctorReviewBlockerResponse? single)
        {
            if (single != null)
            {
                var who = string.IsNullOrWhiteSpace(single.PayeeName) ? "penerima ini" : single.PayeeName;
                return $"MDF_REVIEW_BLOCKED: Hasil jasa {who} tertahan. {single.Message}";
            }

            var disputes = gate.Blockers.Count(b => b.Code == "DISPUTE_OPEN");
            var others = gate.Blockers.Count - disputes;
            var parts = new List<string>();
            if (disputes > 0)
            {
                parts.Add($"Masih ada {disputes} sanggahan terbuka.");
            }

            if (others > 0)
            {
                parts.Add($"{others} penerima belum selesai ACC dokter (belum diminta, menunggu, atau versi berubah).");
            }

            var sample = string.Join(", ", gate.Blockers.Where(b => !string.IsNullOrWhiteSpace(b.PayeeName)).Take(3).Select(b => b.PayeeName));
            if (!string.IsNullOrWhiteSpace(sample))
            {
                parts.Add($"Contoh: {sample}.");
            }

            parts.Add("Selesaikan terlebih dahulu di layar Review Dokter.");
            return "MDF_REVIEW_BLOCKED: " + string.Join(" ", parts);
        }

        // =====================================================================
        // Sisi dokter
        // =====================================================================

        public async Task<PagedResult<DoctorReviewItemResponse>> GetMyReviewsAsync(
            DoctorReviewPagedQuery query,
            MedicalFeeActorContext actor,
            CancellationToken ct = default)
        {
            RequireDoctorOrViewer(actor);

            var reviews = _dbContext.MdfServiceFeeReviews.AsNoTracking()
                .Include(r => r.Period)
                .Where(r => !r.IsDelete && r.IsCurrent);

            if (IsDoctorActor(actor))
            {
                var myPayeeType = actor.RestrictedPayeeType!;
                var myPayeeId = actor.RestrictedPayeeReferenceId!.Value;
                reviews = reviews.Where(r => r.PayeeType == myPayeeType && r.PayeeReferenceId == myPayeeId);
            }

            var paged = await PageReviewsAsync(reviews, query, ct);
            if (!IsDoctorActor(actor))
            {
                // Pengguna tanpa-batas (mis. SuperAdmin) hanya melihat; persetujuan/sanggahan milik dokter penerima.
                foreach (var item in paged.Items)
                {
                    item.CanRespond = false;
                }
            }

            return paged;
        }

        public async Task<DoctorReviewItemResponse> GetMyReviewAsync(Guid reviewId, MedicalFeeActorContext actor, CancellationToken ct = default)
        {
            RequireDoctorOrViewer(actor);

            var review = await _dbContext.MdfServiceFeeReviews.AsNoTracking()
                .Include(r => r.Period)
                .FirstOrDefaultAsync(r => r.Id == reviewId && !r.IsDelete, ct);

            if (IsDoctorActor(actor))
            {
                EnsureOwner(actor, review, reviewId);
            }
            else if (review == null)
            {
                throw new KeyNotFoundException($"Review dengan ID '{reviewId}' tidak ditemukan.");
            }

            var item = (await BuildItemsAsync(new List<MdfServiceFeeReview> { review! }, ct)).First();
            if (!IsDoctorActor(actor))
            {
                item.CanRespond = false;
            }

            return item;
        }

        public async Task<DoctorReviewItemResponse> ApproveAsync(
            Guid reviewId,
            ApproveDoctorReviewRequest request,
            MedicalFeeActorContext actor,
            CancellationToken ct = default)
        {
            RequireDoctor(actor);

            await InTransactionAsync(async () =>
            {
                var review = await _dbContext.MdfServiceFeeReviews
                    .Include(r => r.Period)
                    .FirstOrDefaultAsync(r => r.Id == reviewId && !r.IsDelete, ct);
                EnsureOwner(actor, review, reviewId);

                await EnsureRespondableAsync(review!, request.ExpectedRowVersion, ct);

                var now = DateTime.UtcNow;
                review!.Status = MdfReviewStatuses.Approved;
                review.DecidedAt = now;
                review.DecidedBy = actor.UserId;
                review.DecisionReason = null;
                review.RowVersion = Guid.NewGuid();
                review.UpdateBy = actor.UserId;
                review.UpdateDateTime = now;

                AddEvent(review, MdfReviewEventTypes.Approved, actor.UserId, now, null);
                await _dbContext.SaveChangesAsync(ct);
                return true;
            }, ct);

            _logger.LogInformation("Dokter user {UserId} menyetujui draf review {ReviewId}.", actor.UserId, reviewId);
            return await GetMyReviewAsync(reviewId, actor, ct);
        }

        public async Task<DoctorReviewItemResponse> DisputeAsync(
            Guid reviewId,
            DisputeDoctorReviewRequest request,
            MedicalFeeActorContext actor,
            CancellationToken ct = default)
        {
            RequireDoctor(actor);
            var reason = ValidateText(request.Reason, "MDF_DISPUTE_REASON_INVALID", "Alasan sanggahan");

            await InTransactionAsync(async () =>
            {
                var review = await _dbContext.MdfServiceFeeReviews
                    .Include(r => r.Period)
                    .FirstOrDefaultAsync(r => r.Id == reviewId && !r.IsDelete, ct);
                EnsureOwner(actor, review, reviewId);

                await EnsureRespondableAsync(review!, request.ExpectedRowVersion, ct);

                var now = DateTime.UtcNow;
                var dispute = new MdfServiceFeeDispute
                {
                    Id = Guid.NewGuid(),
                    ReviewId = review!.Id,
                    PeriodId = review.PeriodId,
                    PayeeType = review.PayeeType,
                    PayeeReferenceId = review.PayeeReferenceId,
                    VersionNo = review.VersionNo,
                    Reason = reason,
                    Status = MdfDisputeStatuses.Open,
                    RaisedBy = actor.UserId,
                    RaisedAt = now,
                    RowVersion = Guid.NewGuid(),
                    CreateBy = actor.UserId,
                    CreateDateTime = now
                };
                _dbContext.MdfServiceFeeDisputes.Add(dispute);

                review.Status = MdfReviewStatuses.Disputed;
                review.DecidedAt = null;
                review.DecidedBy = null;
                review.DecisionReason = null;
                review.RowVersion = Guid.NewGuid();
                review.UpdateBy = actor.UserId;
                review.UpdateDateTime = now;

                AddEvent(review, MdfReviewEventTypes.Disputed, actor.UserId, now, reason);
                await _dbContext.SaveChangesAsync(ct);
                return true;
            }, ct);

            _logger.LogInformation("Dokter user {UserId} mengajukan sanggahan atas review {ReviewId}.", actor.UserId, reviewId);
            return await GetMyReviewAsync(reviewId, actor, ct);
        }

        /// <summary>
        /// Tindakan milik dokter yang belum bisa dihitung jasanya (baris Open). Identitas pelaksana diturunkan dari catatan sumber;
        /// baris yang pelaksananya tidak dapat ditentukan TIDAK dapat dikaitkan ke dokter mana pun dan tidak muncul di sini.
        /// </summary>
        public async Task<PagedResult<MyPendingServiceItemResponse>> GetMyPendingServicesAsync(
            MyPendingServicePagedQuery query,
            MedicalFeeActorContext actor,
            CancellationToken ct = default)
        {
            RequireDoctorOrViewer(actor);
            var (page, size) = NormalizePaging(query.PageNumber, query.PageSize);

            if (!IsDoctorActor(actor))
            {
                // Pengguna tanpa-batas tidak terhubung ke penerima jasa mana pun, sehingga tidak ada butir "milik saya".
                return ToPaged(new List<MyPendingServiceItemResponse>(), 0, page, size);
            }

            var baseQuery = _dbContext.MdfUnresolvedServices.AsNoTracking()
                .Include(u => u.Period)
                .Include(u => u.Tariff)
                .Where(u => !u.IsDelete
                    && u.Status == MdfUnresolvedStatuses.Open
                    && u.Period != null
                    && !u.Period.IsDelete
                    && u.Period.Status != MdfFeePeriodStatuses.Closed)
                .OrderBy(u => u.DetectedAt)
                .ThenBy(u => u.Id);

            const int chunkSize = 500;
            var skip = 0;
            var matched = new List<UnresolvedServiceItemResponse>();

            while (true)
            {
                var rows = await baseQuery.Skip(skip).Take(chunkSize).ToListAsync(ct);
                if (rows.Count == 0)
                {
                    break;
                }

                var items = rows.Select(u => new UnresolvedServiceItemResponse
                {
                    Id = u.Id,
                    PeriodId = u.PeriodId,
                    PeriodCode = u.Period?.PeriodCode ?? string.Empty,
                    SourceDomain = u.SourceDomain,
                    SourceDetailId = u.SourceDetailId,
                    InvoiceItemId = u.InvoiceItemId,
                    TariffId = u.TariffId,
                    TariffName = u.Tariff?.TariffName,
                    ServiceDate = u.ServiceDate,
                    BaseAmount = u.BaseAmount,
                    Reason = u.Reason,
                    ReasonDetail = u.ReasonDetail,
                    DetectedAt = u.DetectedAt,
                    Status = u.Status
                }).ToList();

                await _payeeResolver.EnrichAsync(items, ct);

                matched.AddRange(items.Where(i =>
                    i.PayeeResolution == MdfUnresolvedPayeeResolutions.Resolved
                    && i.PayeeType == actor.RestrictedPayeeType
                    && i.PayeeReferenceId == actor.RestrictedPayeeReferenceId));

                if (rows.Count < chunkSize)
                {
                    break;
                }

                skip += chunkSize;
            }

            var ordered = matched.OrderByDescending(i => i.DetectedAt).ToList();
            var pageItems = ordered.Skip((page - 1) * size).Take(size).Select(i => new MyPendingServiceItemResponse
            {
                Id = i.Id,
                PeriodId = i.PeriodId,
                PeriodCode = i.PeriodCode,
                SourceDomain = i.SourceDomain,
                SourceDetailId = i.SourceDetailId,
                TariffName = i.TariffName,
                ServiceDate = i.ServiceDate,
                BaseAmount = i.BaseAmount,
                Reason = i.Reason,
                ReasonLabel = DoctorReviewLabels.UnresolvedReason(i.Reason),
                ReasonDetail = i.ReasonDetail,
                DetectedAt = i.DetectedAt
            }).ToList();

            return ToPaged(pageItems, ordered.Count, page, size);
        }

        // =====================================================================
        // Riwayat (dokter pemilik atau petugas)
        // =====================================================================

        /// <summary>Riwayat review milik dokter yang sedang masuk. Review milik orang lain dijawab 404.</summary>
        public async Task<List<DoctorReviewEventResponse>> GetMyReviewEventsAsync(
            Guid reviewId,
            MedicalFeeActorContext actor,
            CancellationToken ct = default)
        {
            RequireDoctorOrViewer(actor);
            return await GetEventsAsync(reviewId, actor, ct);
        }

        public async Task<List<DoctorReviewEventResponse>> GetEventsAsync(
            Guid reviewId,
            MedicalFeeActorContext actor,
            CancellationToken ct = default)
        {
            var review = await _dbContext.MdfServiceFeeReviews.AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == reviewId && !r.IsDelete, ct);

            if (IsDoctorActor(actor))
            {
                EnsureOwner(actor, review, reviewId);
            }
            else if (review == null)
            {
                throw new KeyNotFoundException($"Review dengan ID '{reviewId}' tidak ditemukan.");
            }

            // Riwayat mencakup seluruh versi penerima pada periode yang sama.
            var eventPeriodId = review!.PeriodId;
            var eventPayeeType = review.PayeeType;
            var eventPayeeId = review.PayeeReferenceId;
            var events = await _dbContext.MdfServiceFeeReviewEvents.AsNoTracking()
                .Where(e => !e.IsDelete
                    && e.PeriodId == eventPeriodId
                    && e.PayeeType == eventPayeeType
                    && e.PayeeReferenceId == eventPayeeId)
                .OrderBy(e => e.OccurredAt)
                .ThenBy(e => e.VersionNo)
                .ToListAsync(ct);

            return events.Select(e => new DoctorReviewEventResponse
            {
                Id = e.Id,
                ReviewId = e.ReviewId,
                VersionNo = e.VersionNo,
                EventType = e.EventType,
                EventLabel = DoctorReviewLabels.Event(e.EventType),
                ActorUserId = e.ActorUserId,
                OccurredAt = e.OccurredAt,
                Reason = e.Reason
            }).ToList();
        }

        // =====================================================================
        // Sisi petugas
        // =====================================================================

        public async Task<PagedResult<DoctorReviewItemResponse>> GetReviewsPagedAsync(
            DoctorReviewPagedQuery query,
            MedicalFeeActorContext actor,
            CancellationToken ct = default)
        {
            RequireOfficer(actor);

            var reviews = _dbContext.MdfServiceFeeReviews.AsNoTracking()
                .Include(r => r.Period)
                .Where(r => !r.IsDelete && r.IsCurrent);

            if (!string.IsNullOrWhiteSpace(query.PayeeType))
            {
                var payeeType = query.PayeeType.Trim();
                reviews = reviews.Where(r => r.PayeeType == payeeType);
            }

            if (query.PayeeReferenceId.HasValue)
            {
                var payeeId = query.PayeeReferenceId.Value;
                reviews = reviews.Where(r => r.PayeeReferenceId == payeeId);
            }

            return await PageReviewsAsync(reviews, query, ct);
        }

        public async Task<PagedResult<DoctorDisputeItemResponse>> GetDisputesPagedAsync(
            DoctorDisputePagedQuery query,
            MedicalFeeActorContext actor,
            CancellationToken ct = default)
        {
            RequireOfficer(actor);
            var (page, size) = NormalizePaging(query.PageNumber, query.PageSize);

            var disputes = _dbContext.MdfServiceFeeDisputes.AsNoTracking().Where(d => !d.IsDelete);

            if (query.PeriodId.HasValue)
            {
                var periodId = query.PeriodId.Value;
                disputes = disputes.Where(d => d.PeriodId == periodId);
            }

            if (!string.IsNullOrWhiteSpace(query.Status))
            {
                var status = query.Status.Trim();
                disputes = disputes.Where(d => d.Status == status);
            }

            var total = await disputes.CountAsync(ct);
            var rows = await disputes
                .OrderBy(d => d.Status == MdfDisputeStatuses.Open ? 0 : 1)
                .ThenByDescending(d => d.RaisedAt)
                .ThenBy(d => d.Id)
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync(ct);

            var items = await BuildDisputeItemsAsync(rows, ct);
            return ToPaged(items, total, page, size);
        }

        public async Task<DoctorDisputeItemResponse> ResolveDisputeAsync(
            Guid disputeId,
            ResolveDoctorDisputeRequest request,
            MedicalFeeActorContext actor,
            CancellationToken ct = default)
        {
            RequireOfficer(actor);

            var resolutionType = (request.ResolutionType ?? string.Empty).Trim().ToUpperInvariant();
            if (resolutionType != ResolutionRejected && resolutionType != ResolutionCorrected)
            {
                throw new ArgumentException("MDF_DISPUTE_RESOLUTION_INVALID: Jenis penyelesaian harus REJECTED atau CORRECTED.");
            }

            var note = ValidateText(request.Note, "MDF_DISPUTE_NOTE_INVALID", "Catatan penyelesaian");

            await InTransactionAsync(async () =>
            {
                var dispute = await _dbContext.MdfServiceFeeDisputes
                    .FirstOrDefaultAsync(d => d.Id == disputeId && !d.IsDelete, ct);
                if (dispute == null)
                {
                    throw new KeyNotFoundException($"Sanggahan dengan ID '{disputeId}' tidak ditemukan.");
                }

                if (dispute.Status != MdfDisputeStatuses.Open)
                {
                    throw new InvalidOperationException(
                        $"MDF_DISPUTE_STATE_INVALID: Sanggahan berstatus '{DoctorReviewLabels.DisputeStatus(dispute.Status)}' dan tidak dapat diselesaikan lagi.");
                }

                if (request.ExpectedRowVersion.HasValue && dispute.RowVersion != request.ExpectedRowVersion.Value)
                {
                    throw new DbUpdateConcurrencyException("Sanggahan telah diperbarui oleh pengguna lain. Silakan muat ulang halaman.");
                }

                var review = await _dbContext.MdfServiceFeeReviews
                    .Include(r => r.Period)
                    .FirstOrDefaultAsync(r => r.Id == dispute.ReviewId && !r.IsDelete, ct);
                if (review == null)
                {
                    throw new KeyNotFoundException("Review untuk sanggahan ini tidak ditemukan.");
                }

                if (review.Period == null || review.Period.Status != MdfFeePeriodStatuses.Calculated)
                {
                    throw new InvalidOperationException(
                        $"MDF_REVIEW_PERIOD_STATE: Periode berstatus '{review.Period?.Status}'. Sanggahan hanya dapat diselesaikan saat periode berstatus 'Calculated'.");
                }

                var now = DateTime.UtcNow;
                dispute.Status = resolutionType == ResolutionRejected ? MdfDisputeStatuses.Rejected : MdfDisputeStatuses.Corrected;
                dispute.ResolvedBy = actor.UserId;
                dispute.ResolvedAt = now;
                dispute.ResolutionNote = note;
                dispute.RowVersion = Guid.NewGuid();
                dispute.UpdateBy = actor.UserId;
                dispute.UpdateDateTime = now;

                AddEvent(review,
                    resolutionType == ResolutionRejected ? MdfReviewEventTypes.DisputeRejected : MdfReviewEventTypes.DisputeCorrected,
                    actor.UserId, now, note);

                // Dokter tetap harus meninjau ulang: review kembali menunggu. Bila nilai/rincian sudah berubah, buat versi baru.
                MdfServiceFee? replacementFee = null;
                if (review.IsCurrent && review.Status == MdfReviewStatuses.Disputed)
                {
                    review.Status = MdfReviewStatuses.PendingReview;
                    review.DecidedAt = null;
                    review.DecidedBy = null;
                    review.DecisionReason = null;
                    review.RowVersion = Guid.NewGuid();
                    review.UpdateBy = actor.UserId;
                    review.UpdateDateTime = now;

                    var fee = await LoadFeeAsync(review.PeriodId, review.PayeeType, review.PayeeReferenceId, ct);
                    if (fee != null && !string.Equals(review.ContentHash, ComputeContentHash(fee), StringComparison.Ordinal))
                    {
                        Supersede(review, actor.UserId, now, "Nilai atau rincian berubah setelah sanggahan dikoreksi.");
                        replacementFee = fee;
                    }
                }

                // Simpan dulu agar indeks unik "versi berlaku" tidak bentrok dengan versi pengganti.
                await _dbContext.SaveChangesAsync(ct);

                if (replacementFee != null)
                {
                    var setting = await _dbContext.MdfDoctorReviewSettings.AsNoTracking()
                        .FirstOrDefaultAsync(s => s.PeriodId == review.PeriodId && !s.IsDelete, ct);
                    var replacement = NewReviewVersion(review.PeriodId, replacementFee, review.VersionNo + 1, setting?.DueAt, actor.UserId, now);
                    _dbContext.MdfServiceFeeReviews.Add(replacement);
                    AddEvent(replacement, MdfReviewEventTypes.VersionCreated, actor.UserId, now,
                        "Versi baru dibuat karena nilai atau rincian berubah setelah sanggahan.");
                    await _dbContext.SaveChangesAsync(ct);
                }

                return true;
            }, ct);

            _logger.LogInformation("Petugas user {UserId} menyelesaikan sanggahan {DisputeId} sebagai {Resolution}.",
                actor.UserId, disputeId, resolutionType);

            var saved = await _dbContext.MdfServiceFeeDisputes.AsNoTracking().FirstAsync(d => d.Id == disputeId, ct);
            return (await BuildDisputeItemsAsync(new List<MdfServiceFeeDispute> { saved }, ct)).First();
        }

        public async Task<DoctorReviewItemResponse> ExemptAsync(
            Guid reviewId,
            ExemptDoctorReviewRequest request,
            MedicalFeeActorContext actor,
            CancellationToken ct = default)
        {
            RequireOfficer(actor);
            var reason = ValidateText(request.Reason, "MDF_EXEMPT_REASON_INVALID", "Alasan pengecualian");

            await InTransactionAsync(async () =>
            {
                var review = await _dbContext.MdfServiceFeeReviews
                    .Include(r => r.Period)
                    .FirstOrDefaultAsync(r => r.Id == reviewId && !r.IsDelete, ct);
                if (review == null)
                {
                    throw new KeyNotFoundException($"Review dengan ID '{reviewId}' tidak ditemukan.");
                }

                await EnsureRespondableAsync(review, request.ExpectedRowVersion, ct);

                var now = DateTime.UtcNow;
                review.Status = MdfReviewStatuses.Exempted;
                review.DecidedAt = now;
                review.DecidedBy = actor.UserId;
                review.DecisionReason = reason;
                review.RowVersion = Guid.NewGuid();
                review.UpdateBy = actor.UserId;
                review.UpdateDateTime = now;

                AddEvent(review, MdfReviewEventTypes.Exempted, actor.UserId, now, reason);
                await _dbContext.SaveChangesAsync(ct);
                return true;
            }, ct);

            _logger.LogInformation("Petugas user {UserId} mengecualikan ACC review {ReviewId}.", actor.UserId, reviewId);

            var saved = await _dbContext.MdfServiceFeeReviews.AsNoTracking()
                .Include(r => r.Period)
                .FirstAsync(r => r.Id == reviewId, ct);
            return (await BuildItemsAsync(new List<MdfServiceFeeReview> { saved }, ct)).First();
        }

        // =====================================================================
        // Pembantu: akses
        // =====================================================================

        /// <summary>Tenaga medis penerima jasa: tidak tanpa-batas dan terhubung ke penerima yang nyata.</summary>
        private static bool IsDoctorActor(MedicalFeeActorContext actor) =>
            !actor.IsUnrestricted
            && actor.RestrictedPayeeReferenceId.HasValue
            && actor.RestrictedPayeeReferenceId.Value != Guid.Empty
            && !string.IsNullOrWhiteSpace(actor.RestrictedPayeeType);

        public static void RequireDoctor(MedicalFeeActorContext actor)
        {
            if (actor.UserId == Guid.Empty || !IsDoctorActor(actor))
            {
                throw new UnauthorizedAccessException(actor.UserId != Guid.Empty && actor.IsUnrestricted
                    ? "Persetujuan dan sanggahan hanya dapat dilakukan oleh tenaga medis penerima jasa itu sendiri. Akun ini hanya dapat melihat."
                    : "Hanya tenaga medis penerima jasa yang terhubung ke akunnya yang dapat menggunakan fitur ini.");
            }
        }

        /// <summary>
        /// Layar "Review Draf Jasa": tenaga medis penerima jasa (data miliknya sendiri, dapat menyetujui/menyanggah) atau
        /// pengguna tanpa-batas seperti SuperAdmin (seluruh review, hanya melihat). Pengguna lain tetap ditolak.
        /// </summary>
        public static void RequireDoctorOrViewer(MedicalFeeActorContext actor)
        {
            if (actor.UserId == Guid.Empty || !(IsDoctorActor(actor) || actor.IsUnrestricted))
            {
                throw new UnauthorizedAccessException("Hanya tenaga medis penerima jasa yang terhubung ke akunnya yang dapat menggunakan fitur ini.");
            }
        }

        public static void RequireOfficer(MedicalFeeActorContext actor)
        {
            if (actor.UserId == Guid.Empty)
            {
                throw new UnauthorizedAccessException("Identitas pengguna tidak dapat ditentukan.");
            }

            if (IsDoctorActor(actor))
            {
                throw new UnauthorizedAccessException("Tenaga medis penerima jasa tidak dapat menjalankan fitur petugas ini.");
            }
        }

        /// <summary>Review milik orang lain diperlakukan sama dengan tidak ada (tanpa membocorkan keberadaannya).</summary>
        private static void EnsureOwner(MedicalFeeActorContext actor, MdfServiceFeeReview? review, Guid reviewId)
        {
            if (review == null
                || !IsDoctorActor(actor)
                || !string.Equals(actor.RestrictedPayeeType, review.PayeeType, StringComparison.Ordinal)
                || actor.RestrictedPayeeReferenceId != review.PayeeReferenceId)
            {
                throw new KeyNotFoundException($"Review dengan ID '{reviewId}' tidak ditemukan.");
            }
        }

        // =====================================================================
        // Pembantu: aturan keputusan
        // =====================================================================

        /// <summary>Review boleh diputuskan (disetujui, disanggah, dikecualikan) hanya bila berlaku, menunggu, periode Calculated, dan isinya tidak berubah.</summary>
        private async Task EnsureRespondableAsync(MdfServiceFeeReview review, Guid? expectedRowVersion, CancellationToken ct)
        {
            if (!review.IsCurrent)
            {
                throw new InvalidOperationException("MDF_REVIEW_NOT_CURRENT: Versi ini sudah digantikan versi baru. Muat ulang untuk melihat versi terbaru.");
            }

            if (review.Status == MdfReviewStatuses.Disputed)
            {
                throw new InvalidOperationException("MDF_REVIEW_STATE_INVALID: Review sedang disanggah. Selesaikan sanggahan terlebih dahulu.");
            }

            if (review.Status != MdfReviewStatuses.PendingReview)
            {
                throw new InvalidOperationException(
                    $"MDF_REVIEW_STATE_INVALID: Review berstatus '{DoctorReviewLabels.Status(review.Status)}' dan tidak dapat diputuskan lagi.");
            }

            if (review.Period == null || review.Period.Status != MdfFeePeriodStatuses.Calculated)
            {
                throw new InvalidOperationException(
                    $"MDF_REVIEW_PERIOD_STATE: Periode berstatus '{review.Period?.Status}'. Review hanya dapat diputuskan saat periode berstatus 'Calculated'.");
            }

            if (expectedRowVersion.HasValue && review.RowVersion != expectedRowVersion.Value)
            {
                throw new DbUpdateConcurrencyException("Review telah diperbarui oleh pengguna lain. Silakan muat ulang halaman.");
            }

            var fee = await LoadFeeAsync(review.PeriodId, review.PayeeType, review.PayeeReferenceId, ct);
            if (fee == null || !string.Equals(review.ContentHash, ComputeContentHash(fee), StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    "MDF_REVIEW_STALE: Nilai atau rincian hasil jasa sudah berubah sejak draf ini dibuat. Petugas perlu meminta ACC ulang.");
            }
        }

        private static string ValidateText(string? value, string code, string label)
        {
            var text = (value ?? string.Empty).Trim();
            if (text.Length < MinTextLength || text.Length > MaxTextLength)
            {
                throw new ArgumentException($"{code}: {label} wajib {MinTextLength} sampai {MaxTextLength} karakter.");
            }

            return text;
        }

        // =====================================================================
        // Pembantu: versi dan hash
        // =====================================================================

        /// <summary>
        /// Hash isi hasil jasa: nilai kotor/penyesuaian/akhir dan rincian (sumber, peran, aturan, persentase, jumlah) terurut.
        /// Hanya hal yang memengaruhi nominal yang ikut; Id baris tidak ikut karena berganti saat periode dihitung ulang.
        /// </summary>
        private static string ComputeContentHash(MdfServiceFee fee)
        {
            var sb = new StringBuilder();
            sb.Append(fee.GrossAmount.ToString("F2", Inv)).Append('|')
              .Append(fee.AdjustmentAmount.ToString("F2", Inv)).Append('|')
              .Append(fee.FinalAmount.ToString("F2", Inv));

            foreach (var d in fee.Details
                .Where(x => !x.IsDelete)
                .OrderBy(x => x.SourceDomain, StringComparer.Ordinal)
                .ThenBy(x => x.SourceDetailId, StringComparer.Ordinal)
                .ThenBy(x => x.RoleId)
                .ThenBy(x => x.SharingRuleId)
                .ThenBy(x => x.CalculatedAmount))
            {
                sb.Append('\n')
                  .Append(d.SourceDomain).Append('|')
                  .Append(d.SourceDetailId).Append('|')
                  .Append(d.RoleId.ToString("N")).Append('|')
                  .Append(d.SharingRuleId.ToString("N")).Append('|')
                  .Append(d.SharingPercentage.ToString("F4", Inv)).Append('|')
                  .Append(d.CalculatedAmount.ToString("F2", Inv));
            }

            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(sb.ToString()));
            return Convert.ToHexString(bytes).ToLowerInvariant();
        }

        private MdfServiceFeeReview NewReviewVersion(
            Guid periodId, MdfServiceFee fee, int versionNo, DateTime? dueAt, Guid userId, DateTime now)
        {
            return new MdfServiceFeeReview
            {
                Id = Guid.NewGuid(),
                PeriodId = periodId,
                PayeeType = fee.PayeeType,
                PayeeReferenceId = fee.PayeeReferenceId,
                VersionNo = versionNo,
                ContentHash = ComputeContentHash(fee),
                GrossAmount = fee.GrossAmount,
                AdjustmentAmount = fee.AdjustmentAmount,
                FinalAmount = fee.FinalAmount,
                Status = MdfReviewStatuses.PendingReview,
                IsCurrent = true,
                RequestedAt = now,
                DueAt = dueAt,
                RowVersion = Guid.NewGuid(),
                CreateBy = userId,
                CreateDateTime = now
            };
        }

        private void Supersede(MdfServiceFeeReview review, Guid userId, DateTime now, string reason)
        {
            review.Status = MdfReviewStatuses.Superseded;
            review.IsCurrent = false;
            review.RowVersion = Guid.NewGuid();
            review.UpdateBy = userId;
            review.UpdateDateTime = now;
            AddEvent(review, MdfReviewEventTypes.Superseded, userId, now, reason);
        }

        private void AddEvent(MdfServiceFeeReview review, string eventType, Guid actorUserId, DateTime now, string? reason)
        {
            _dbContext.MdfServiceFeeReviewEvents.Add(new MdfServiceFeeReviewEvent
            {
                Id = Guid.NewGuid(),
                ReviewId = review.Id,
                PeriodId = review.PeriodId,
                PayeeType = review.PayeeType,
                PayeeReferenceId = review.PayeeReferenceId,
                VersionNo = review.VersionNo,
                EventType = eventType,
                ActorUserId = actorUserId,
                OccurredAt = now,
                Reason = reason,
                CreateBy = actorUserId,
                CreateDateTime = now
            });
        }

        // =====================================================================
        // Pembantu: data
        // =====================================================================

        private async Task<Dictionary<PayeeKey, MdfServiceFee>> LoadFeesByPayeeAsync(Guid periodId, CancellationToken ct)
        {
            var fees = await _dbContext.MdfServiceFees.AsNoTracking()
                .Include(f => f.Details.Where(d => !d.IsDelete))
                .Where(f => f.PeriodId == periodId && !f.IsDelete)
                .OrderBy(f => f.FeeNumber)
                .ToListAsync(ct);

            return fees
                .GroupBy(f => new PayeeKey(f.PayeeType, f.PayeeReferenceId))
                .ToDictionary(g => g.Key, g => g.First());
        }

        private async Task<MdfServiceFee?> LoadFeeAsync(Guid periodId, string payeeType, Guid payeeReferenceId, CancellationToken ct)
        {
            return await _dbContext.MdfServiceFees.AsNoTracking()
                .Include(f => f.Details.Where(d => !d.IsDelete))
                .Where(f => f.PeriodId == periodId && !f.IsDelete
                    && f.PayeeType == payeeType && f.PayeeReferenceId == payeeReferenceId)
                .OrderBy(f => f.FeeNumber)
                .FirstOrDefaultAsync(ct);
        }

        private async Task<Dictionary<PayeeKey, string>> ResolvePayeeNamesAsync(IEnumerable<PayeeKey> keys, CancellationToken ct)
        {
            var list = keys.Distinct().ToList();
            var result = new Dictionary<PayeeKey, string>();
            if (list.Count == 0)
            {
                return result;
            }

            var doctorIds = list.Where(k => k.Type == MdfPayeeTypes.Doctor).Select(k => k.Id).ToList();
            var workforceIds = list.Where(k => k.Type == MdfPayeeTypes.Workforce).Select(k => k.Id).ToList();

            if (doctorIds.Count > 0)
            {
                var doctors = await _dbContext.MstDoctors.AsNoTracking()
                    .Where(d => !d.IsDelete && doctorIds.Contains(d.Id))
                    .ToDictionaryAsync(d => d.Id, d => d.FullName, ct);
                foreach (var (id, name) in doctors)
                {
                    result[new PayeeKey(MdfPayeeTypes.Doctor, id)] = name;
                }
            }

            if (workforceIds.Count > 0)
            {
                var workforce = await _dbContext.MstWorkforceProfiles.AsNoTracking()
                    .Where(w => workforceIds.Contains(w.Id))
                    .ToDictionaryAsync(w => w.Id, w => w.DisplayName, ct);
                foreach (var (id, name) in workforce)
                {
                    result[new PayeeKey(MdfPayeeTypes.Workforce, id)] = name;
                }
            }

            return result;
        }

        private async Task<PagedResult<DoctorReviewItemResponse>> PageReviewsAsync(
            IQueryable<MdfServiceFeeReview> reviews,
            DoctorReviewPagedQuery query,
            CancellationToken ct)
        {
            var (page, size) = NormalizePaging(query.PageNumber, query.PageSize);

            if (query.PeriodId.HasValue)
            {
                var periodId = query.PeriodId.Value;
                reviews = reviews.Where(r => r.PeriodId == periodId);
            }

            if (!string.IsNullOrWhiteSpace(query.Status))
            {
                var status = query.Status.Trim();
                reviews = reviews.Where(r => r.Status == status);
            }

            if (query.OverdueOnly)
            {
                var now = DateTime.UtcNow;
                reviews = reviews.Where(r => r.Status == MdfReviewStatuses.PendingReview && r.DueAt != null && r.DueAt < now);
            }

            var total = await reviews.CountAsync(ct);
            var rows = await reviews
                .OrderByDescending(r => r.RequestedAt)
                .ThenBy(r => r.Id)
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync(ct);

            var items = await BuildItemsAsync(rows, ct);
            return ToPaged(items, total, page, size);
        }

        private async Task<List<DoctorReviewItemResponse>> BuildItemsAsync(List<MdfServiceFeeReview> reviews, CancellationToken ct)
        {
            if (reviews.Count == 0)
            {
                return new List<DoctorReviewItemResponse>();
            }

            var periodIds = reviews.Select(r => r.PeriodId).Distinct().ToList();
            var payeeIds = reviews.Select(r => r.PayeeReferenceId).Distinct().ToList();

            var fees = await _dbContext.MdfServiceFees.AsNoTracking()
                .Include(f => f.Details.Where(d => !d.IsDelete))
                .Where(f => !f.IsDelete && periodIds.Contains(f.PeriodId) && payeeIds.Contains(f.PayeeReferenceId))
                .ToListAsync(ct);
            var feeLookup = fees
                .GroupBy(f => (f.PeriodId, Key: new PayeeKey(f.PayeeType, f.PayeeReferenceId)))
                .ToDictionary(g => g.Key, g => g.OrderBy(x => x.FeeNumber, StringComparer.Ordinal).First());

            var reviewIds = reviews.Select(r => r.Id).ToList();
            var openDisputes = await _dbContext.MdfServiceFeeDisputes.AsNoTracking()
                .Where(d => !d.IsDelete && d.Status == MdfDisputeStatuses.Open && reviewIds.Contains(d.ReviewId))
                .Select(d => new { d.ReviewId, d.Id })
                .ToListAsync(ct);
            var openDisputeByReview = openDisputes
                .GroupBy(d => d.ReviewId)
                .ToDictionary(g => g.Key, g => g.First().Id);

            var names = await ResolvePayeeNamesAsync(reviews.Select(r => new PayeeKey(r.PayeeType, r.PayeeReferenceId)), ct);
            var now = DateTime.UtcNow;

            var items = new List<DoctorReviewItemResponse>(reviews.Count);
            foreach (var review in reviews)
            {
                var key = new PayeeKey(review.PayeeType, review.PayeeReferenceId);
                feeLookup.TryGetValue((review.PeriodId, key), out var fee);

                var stale = review.IsCurrent
                    && (fee == null || !string.Equals(review.ContentHash, ComputeContentHash(fee), StringComparison.Ordinal));
                var overdue = review.Status == MdfReviewStatuses.PendingReview && review.DueAt.HasValue && review.DueAt.Value < now;
                var periodStatus = review.Period?.Status ?? string.Empty;

                items.Add(new DoctorReviewItemResponse
                {
                    Id = review.Id,
                    PeriodId = review.PeriodId,
                    PeriodCode = review.Period?.PeriodCode ?? string.Empty,
                    PeriodStatus = periodStatus,
                    PayeeType = review.PayeeType,
                    PayeeReferenceId = review.PayeeReferenceId,
                    PayeeName = names.GetValueOrDefault(key),
                    ServiceFeeId = fee?.Id,
                    FeeNumber = fee?.FeeNumber,
                    VersionNo = review.VersionNo,
                    Status = review.Status,
                    StatusLabel = DoctorReviewLabels.Status(review.Status),
                    IsCurrent = review.IsCurrent,
                    IsStale = stale,
                    IsOverdue = overdue,
                    GrossAmount = review.GrossAmount,
                    AdjustmentAmount = review.AdjustmentAmount,
                    FinalAmount = review.FinalAmount,
                    CurrentFinalAmount = stale && fee != null ? fee.FinalAmount : null,
                    RequestedAt = review.RequestedAt,
                    DueAt = review.DueAt,
                    DecidedAt = review.DecidedAt,
                    DecisionReason = review.DecisionReason,
                    OpenDisputeId = openDisputeByReview.TryGetValue(review.Id, out var disputeId) ? disputeId : null,
                    CanRespond = review.IsCurrent
                        && review.Status == MdfReviewStatuses.PendingReview
                        && !stale
                        && periodStatus == MdfFeePeriodStatuses.Calculated,
                    RowVersion = review.RowVersion
                });
            }

            return items;
        }

        private async Task<List<DoctorDisputeItemResponse>> BuildDisputeItemsAsync(List<MdfServiceFeeDispute> disputes, CancellationToken ct)
        {
            if (disputes.Count == 0)
            {
                return new List<DoctorDisputeItemResponse>();
            }

            var periodIds = disputes.Select(d => d.PeriodId).Distinct().ToList();
            var payeeIds = disputes.Select(d => d.PayeeReferenceId).Distinct().ToList();

            var periodCodes = await _dbContext.MdfFeePeriods.AsNoTracking()
                .Where(p => periodIds.Contains(p.Id))
                .ToDictionaryAsync(p => p.Id, p => p.PeriodCode, ct);

            var feeRows = await _dbContext.MdfServiceFees.AsNoTracking()
                .Where(f => !f.IsDelete && periodIds.Contains(f.PeriodId) && payeeIds.Contains(f.PayeeReferenceId))
                .Select(f => new { f.Id, f.PeriodId, f.PayeeType, f.PayeeReferenceId, f.FeeNumber })
                .ToListAsync(ct);
            var feeLookup = feeRows
                .GroupBy(f => (f.PeriodId, Key: new PayeeKey(f.PayeeType, f.PayeeReferenceId)))
                .ToDictionary(g => g.Key, g => g.OrderBy(x => x.FeeNumber, StringComparer.Ordinal).First().Id);

            var names = await ResolvePayeeNamesAsync(disputes.Select(d => new PayeeKey(d.PayeeType, d.PayeeReferenceId)), ct);

            return disputes.Select(d =>
            {
                var key = new PayeeKey(d.PayeeType, d.PayeeReferenceId);
                Guid? feeId = feeLookup.TryGetValue((d.PeriodId, key), out var id) ? id : null;
                return new DoctorDisputeItemResponse
                {
                    Id = d.Id,
                    ReviewId = d.ReviewId,
                    PeriodId = d.PeriodId,
                    PeriodCode = periodCodes.GetValueOrDefault(d.PeriodId) ?? string.Empty,
                    PayeeType = d.PayeeType,
                    PayeeReferenceId = d.PayeeReferenceId,
                    PayeeName = names.GetValueOrDefault(key),
                    VersionNo = d.VersionNo,
                    Reason = d.Reason,
                    Status = d.Status,
                    StatusLabel = DoctorReviewLabels.DisputeStatus(d.Status),
                    RaisedAt = d.RaisedAt,
                    ResolvedAt = d.ResolvedAt,
                    ResolutionNote = d.ResolutionNote,
                    ServiceFeeId = feeId,
                    RowVersion = d.RowVersion
                };
            }).ToList();
        }

        private static DoctorReviewSettingResponse MapSetting(MdfFeePeriod period, MdfDoctorReviewSetting? setting)
        {
            return new DoctorReviewSettingResponse
            {
                PeriodId = period.Id,
                PeriodCode = period.PeriodCode,
                PeriodStatus = period.Status,
                Exists = setting != null,
                IsRequired = setting?.IsRequired ?? false,
                DueAt = setting?.DueAt,
                Note = setting?.Note,
                RowVersion = setting?.RowVersion
            };
        }

        private static (int Page, int Size) NormalizePaging(int pageNumber, int pageSize) =>
            (Math.Max(1, pageNumber), Math.Clamp(pageSize, 1, 100));

        private static PagedResult<T> ToPaged<T>(List<T> items, int total, int page, int size) => new()
        {
            PageNumber = page,
            PageSize = size,
            TotalData = total,
            TotalPage = (int)Math.Ceiling(total / (double)size),
            Items = items
        };

        private static DateTime NormalizeUtc(DateTime value) => value.Kind switch
        {
            DateTimeKind.Utc => value,
            DateTimeKind.Local => value.ToUniversalTime(),
            _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
        };

        private async Task<T> InTransactionAsync<T>(Func<Task<T>> work, CancellationToken ct)
        {
            await using var tx = await _dbContext.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
            try
            {
                var result = await work();
                await tx.CommitAsync(ct);
                return result;
            }
            catch
            {
                await tx.RollbackAsync(ct);
                throw;
            }
        }
    }
}
