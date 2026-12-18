using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Models;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.MasterData.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;

namespace QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Services
{
    /// <summary>
    /// Service pengelola siklus hidup penyerahan hasil jasa medis ke Finance AP (MdfFinanceHandoff).
    /// Mengimplementasikan kontrak MDF-INTEGRATION-1.0 §7, MDF-STATE-1.0 §5, MDF-VAL-1.0 §7.
    /// Pola arsitektur: Handoff / Integration Gateway (pola BilArHandoff).
    /// 
    /// ATURAN KESELAMATAN & INTEGRASI:
    /// 1. Nilai penyerahan adalah nilai kotor (GrossAmount = FinalAmount), sebelum potongan pajak PPh 21 atau kasbon (MF-DEC-005, T-72).
    /// 2. Handoff hanya dibuat untuk hasil jasa yang berstatus Approved (MDF-VAL-1.0 §7.4, T-74).
    /// 3. Satu hasil jasa hanya boleh memiliki tepat satu baris penyerahan (MDF-VAL-1.0 §7.5, T-73).
    /// 4. HandoffKey bersifat unik dan TIDAK BOLEH berubah saat pengiriman ulang (Rule 7.7, T-76).
    /// 5. Konfirmasi (ACK) dari Finance wajib menyertakan HandoffKey yang cocok (Rule 7.8, T-75).
    /// 6. Penolakan dari Finance wajib membawa failureReason minimal 10 karakter (Rule 7.9, T-77).
    /// 7. Medical Fee TIDAK PERNAH menulis langsung ke tabel milik modul Finance (Rule 8).
    /// </summary>
    public class MedicalFeeHandoffService
    {
        /// <summary>Alasan jalur yang diisi migration 20261203090000_AddMdfServiceFeePaymentRoute pada hasil jasa HandedOff lama.</summary>
        private const string LegacyHandedOffRouteReason = "Diserahkan sebelum pemilahan jalur (data lama)";
        private const int RerouteReasonMinLength = 10;
        private const int RerouteReasonMaxLength = 500;

        private readonly ApplicationDbContext _dbContext;
        private readonly ILogger<MedicalFeeHandoffService> _logger;
        private readonly MedicalFeePaymentRouteResolver _paymentRouteResolver;

        public MedicalFeeHandoffService(
            ApplicationDbContext dbContext,
            ILogger<MedicalFeeHandoffService> logger,
            MedicalFeePaymentRouteResolver paymentRouteResolver)
        {
            _dbContext = dbContext;
            _logger = logger;
            _paymentRouteResolver = paymentRouteResolver;
        }

        /// <summary>Satu penyerahan Created/Failed beserta data hasil jasanya, dibaca tanpa pelacakan untuk penilaian.</summary>
        private sealed record RerouteCandidate(
            Guid HandoffId,
            string HandoffStatus,
            Guid HandoffRowVersion,
            Guid ServiceFeeId,
            Guid FeeRowVersion,
            string FeeNumber,
            string FeeStatus,
            string PayeeType,
            Guid PayeeReferenceId,
            string PeriodCode,
            DateOnly PeriodEnd,
            string? PaymentRoute,
            string? PaymentRouteReason,
            string? PaymentRouteCause);

        /// <summary>
        /// Mengambil daftar penyerahan ke Finance terpaginasi dengan filter status, periodCode, payeeType, dan tanggal.
        /// </summary>
        public async Task<PagedResult<MedicalFeeHandoffItemDto>> GetPagedAsync(
            MedicalFeeHandoffListQuery query,
            CancellationToken ct = default)
        {
            var baseQuery = _dbContext.MdfFinanceHandoffs
                .Include(h => h.ServiceFee)
                .Where(h => !h.IsDelete);

            // Filter kode periode
            if (!string.IsNullOrWhiteSpace(query.PeriodCode))
            {
                var periodCode = query.PeriodCode.Trim();
                baseQuery = baseQuery.Where(h => h.PeriodCode == periodCode);
            }

            // Filter status
            if (!string.IsNullOrWhiteSpace(query.Status))
            {
                var status = query.Status.Trim();
                baseQuery = baseQuery.Where(h => h.Status == status);
            }

            // Filter jenis penerima
            if (!string.IsNullOrWhiteSpace(query.PayeeType))
            {
                var payeeType = query.PayeeType.Trim();
                baseQuery = baseQuery.Where(h => h.PayeeType == payeeType);
            }

            // Filter rentang tanggal pembuatan
            if (query.DateFrom.HasValue)
            {
                baseQuery = baseQuery.Where(h => h.CreateDateTime >= query.DateFrom.Value);
            }
            if (query.DateTo.HasValue)
            {
                baseQuery = baseQuery.Where(h => h.CreateDateTime <= query.DateTo.Value);
            }

            // Pencarian kata kunci bebas
            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var term = query.Search.Trim();
                if (Guid.TryParse(term, out var searchGuid))
                {
                    baseQuery = baseQuery.Where(h =>
                        h.HandoffKey == searchGuid ||
                        h.ServiceFeeId == searchGuid ||
                        h.PayeeReferenceId == searchGuid);
                }
                else
                {
                    baseQuery = baseQuery.Where(h =>
                        EF.Functions.ILike(h.PeriodCode, $"%{term}%") ||
                        (h.ServiceFee != null && EF.Functions.ILike(h.ServiceFee.FeeNumber, $"%{term}%")));
                }
            }

            var totalCount = await baseQuery.CountAsync(ct);

            // Pengurutan
            IOrderedQueryable<MdfFinanceHandoff> orderedQuery = (query.SortBy?.ToLowerInvariant(), query.SortDirection?.ToLowerInvariant()) switch
            {
                ("periodcode", "asc") => baseQuery.OrderBy(h => h.PeriodCode),
                ("periodcode", "desc") => baseQuery.OrderByDescending(h => h.PeriodCode),
                ("grossamount", "asc") => baseQuery.OrderBy(h => h.GrossAmount),
                ("grossamount", "desc") => baseQuery.OrderByDescending(h => h.GrossAmount),
                ("status", "asc") => baseQuery.OrderBy(h => h.Status),
                ("status", "desc") => baseQuery.OrderByDescending(h => h.Status),
                ("createdatetime", "asc") => baseQuery.OrderBy(h => h.CreateDateTime),
                _ => baseQuery.OrderByDescending(h => h.CreateDateTime)
            };

            var pageNumber = Math.Max(1, query.PageNumber);
            var pageSize = Math.Clamp(query.PageSize, 1, 100);

            var items = await orderedQuery
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(h => new MedicalFeeHandoffItemDto
                {
                    Id = h.Id,
                    ServiceFeeId = h.ServiceFeeId,
                    FeeNumber = h.ServiceFee != null ? h.ServiceFee.FeeNumber : string.Empty,
                    HandoffKey = h.HandoffKey,
                    PayeeType = h.PayeeType,
                    PayeeReferenceId = h.PayeeReferenceId,
                    PeriodCode = h.PeriodCode,
                    GrossAmount = h.GrossAmount,
                    Status = h.Status,
                    CorrelationId = h.CorrelationId,
                    CreatedAt = h.CreateDateTime,
                    AcknowledgedAt = h.AcknowledgedAt,
                    FailureReason = h.FailureReason,
                    WithdrawnAt = h.WithdrawnAt,
                    WithdrawReason = h.WithdrawReason,
                    RowVersion = h.RowVersion
                })
                .ToListAsync(ct);

            // Nama penerima diturunkan di memori: operator range [..8] tidak boleh ada di dalam expression tree EF.
            foreach (var item in items)
            {
                item.PayeeName = BuildPayeeLabel(item.PayeeType, item.PayeeReferenceId);
            }

            return new PagedResult<MedicalFeeHandoffItemDto>
            {
                Items = items,
                TotalData = totalCount,
                TotalPage = (int)Math.Ceiling(totalCount / (double)pageSize),
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        /// <summary>
        /// Mengambil detail satu penyerahan ke Finance berdasarkan ID.
        /// </summary>
        public async Task<MedicalFeeHandoffDetailDto> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            var handoff = await _dbContext.MdfFinanceHandoffs
                .Include(h => h.ServiceFee)
                    .ThenInclude(sf => sf!.Period)
                .Include(h => h.ServiceFee)
                    .ThenInclude(sf => sf!.Details)
                .FirstOrDefaultAsync(h => h.Id == id && !h.IsDelete, ct);

            if (handoff == null)
            {
                throw new KeyNotFoundException($"Data penyerahan ke Finance dengan ID '{id}' tidak ditemukan.");
            }

            var sf = handoff.ServiceFee;
            return new MedicalFeeHandoffDetailDto
            {
                Id = handoff.Id,
                ServiceFeeId = handoff.ServiceFeeId,
                FeeNumber = sf != null ? sf.FeeNumber : string.Empty,
                HandoffKey = handoff.HandoffKey,
                PayeeType = handoff.PayeeType,
                PayeeReferenceId = handoff.PayeeReferenceId,
                PayeeName = BuildPayeeLabel(handoff.PayeeType, handoff.PayeeReferenceId),
                PeriodId = sf != null ? sf.PeriodId : Guid.Empty,
                PeriodCode = handoff.PeriodCode,
                GrossAmount = handoff.GrossAmount,
                Status = handoff.Status,
                CorrelationId = handoff.CorrelationId,
                CausationId = handoff.CausationId,
                AcknowledgedAt = handoff.AcknowledgedAt,
                FailureReason = handoff.FailureReason,
                WithdrawnAt = handoff.WithdrawnAt,
                WithdrawReason = handoff.WithdrawReason,
                RowVersion = handoff.RowVersion,
                CreateDateTime = handoff.CreateDateTime,
                CreateBy = handoff.CreateBy,
                LastUpdateDateTime = handoff.UpdateDateTime,
                LastUpdateBy = handoff.UpdateDateTime.HasValue ? handoff.UpdateBy : (Guid?)null,
                ServiceFeeFinalAmount = sf != null ? sf.FinalAmount : handoff.GrossAmount,
                ServiceFeeStatus = sf != null ? sf.Status : string.Empty,
                DetailCount = sf?.Details?.Count ?? 0
            };
        }

        /// <summary>
        /// Mengambil opsi metadata untuk filter antarmuka penyerahan Finance.
        /// </summary>
        public async Task<MedicalFeeHandoffMetadataResponse> GetMetadataAsync(CancellationToken ct = default)
        {
            var periodCodes = await _dbContext.MdfFinanceHandoffs
                .Where(h => !h.IsDelete)
                .Select(h => h.PeriodCode)
                .Distinct()
                .OrderByDescending(p => p)
                .ToListAsync(ct);

            return new MedicalFeeHandoffMetadataResponse
            {
                Statuses = new List<HandoffFilterOptionItem>
                {
                    new() { Key = MdfFinanceHandoffStatuses.Created, Label = "Created (Diserahkan)" },
                    new() { Key = MdfFinanceHandoffStatuses.Acknowledged, Label = "Acknowledged (Diterima Finance)" },
                    new() { Key = MdfFinanceHandoffStatuses.Failed, Label = "Failed (Ditolak Finance)" },
                    new() { Key = MdfFinanceHandoffStatuses.Withdrawn, Label = "Withdrawn (Ditarik)" }
                },
                PayeeTypes = new List<HandoffFilterOptionItem>
                {
                    new() { Key = MdfPayeeTypes.Doctor, Label = "Dokter" },
                    new() { Key = MdfPayeeTypes.Workforce, Label = "Tenaga Kesehatan" }
                },
                PeriodCodes = periodCodes
            };
        }

        /// <summary>
        /// Finance mengonfirmasi penerimaan penyerahan (ACK) — MDF-VAL-1.0 §7.8, T-75.
        /// HandoffKey wajib cocok dengan data tersimpan.
        /// </summary>
        public async Task<MedicalFeeHandoffDetailDto> AcknowledgeAsync(
            Guid id,
            AcknowledgeHandoffRequest request,
            Guid actorUserId,
            CancellationToken ct = default)
        {
            var handoff = await _dbContext.MdfFinanceHandoffs
                .Include(h => h.ServiceFee)
                .FirstOrDefaultAsync(h => h.Id == id && !h.IsDelete, ct);

            if (handoff == null)
            {
                throw new KeyNotFoundException($"Data penyerahan dengan ID '{id}' tidak ditemukan.");
            }

            if (request.ExpectedRowVersion.HasValue && handoff.RowVersion != request.ExpectedRowVersion.Value)
            {
                throw new DbUpdateConcurrencyException("Data penyerahan telah diperbarui oleh proses lain. Silakan muat ulang halaman.");
            }

            // Jika sudah Acknowledged dengan HandoffKey yang sama, operasi bersifat idempoten
            if (handoff.Status == MdfFinanceHandoffStatuses.Acknowledged)
            {
                if (handoff.HandoffKey != request.HandoffKey)
                {
                    throw new InvalidOperationException("Kunci penyerahan (HandoffKey) tidak cocok dengan data tercatat (MDF-VAL-1.0 §7.8, T-75).");
                }
                return await GetByIdAsync(id, ct);
            }

            // Transisi hanya sah dari Created -> Acknowledged (MDF-STATE-1.0 §5)
            if (handoff.Status != MdfFinanceHandoffStatuses.Created)
            {
                throw new InvalidOperationException($"Penyerahan berstatus '{handoff.Status}' tidak dapat dikonfirmasi. Hanya penyerahan berstatus 'Created' yang dapat di-ACK.");
            }

            // Validasi kecocokan HandoffKey (MDF-VAL-1.0 §7.8, T-75)
            if (request.HandoffKey == Guid.Empty || request.HandoffKey != handoff.HandoffKey)
            {
                throw new InvalidOperationException("Kunci penyerahan (HandoffKey) tidak cocok dengan data tercatat (MDF-VAL-1.0 §7.8, T-75).");
            }

            var now = DateTime.UtcNow;
            handoff.Status = MdfFinanceHandoffStatuses.Acknowledged;
            handoff.AcknowledgedAt = now;
            handoff.RowVersion = Guid.NewGuid();
            handoff.UpdateBy = actorUserId;
            handoff.UpdateDateTime = now;

            await _dbContext.SaveChangesAsync(ct);

            _logger.LogInformation("Penyerahan hasil jasa ID '{HandoffId}' berhasil dikonfirmasi (ACK) oleh Finance. HandoffKey: {HandoffKey}.",
                handoff.Id, handoff.HandoffKey);

            return await GetByIdAsync(id, ct);
        }

        /// <summary>
        /// Finance menolak penyerahan karena ketidakkonsistenan data (Failure) — MDF-VAL-1.0 §7.9, T-77.
        /// Wajib menyertakan failureReason minimal 10 karakter.
        /// </summary>
        public async Task<MedicalFeeHandoffDetailDto> FailAsync(
            Guid id,
            FailHandoffRequest request,
            Guid actorUserId,
            CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(request.FailureReason) || request.FailureReason.Trim().Length < 10)
            {
                throw new ArgumentException("Alasan penolakan (FailureReason) wajib diisi minimal 10 karakter (MDF-VAL-1.0 §7.9, T-77).", nameof(request.FailureReason));
            }

            var handoff = await _dbContext.MdfFinanceHandoffs
                .Include(h => h.ServiceFee)
                .FirstOrDefaultAsync(h => h.Id == id && !h.IsDelete, ct);

            if (handoff == null)
            {
                throw new KeyNotFoundException($"Data penyerahan dengan ID '{id}' tidak ditemukan.");
            }

            if (request.ExpectedRowVersion.HasValue && handoff.RowVersion != request.ExpectedRowVersion.Value)
            {
                throw new DbUpdateConcurrencyException("Data penyerahan telah diperbarui oleh proses lain. Silakan muat ulang halaman.");
            }

            // Transisi hanya sah dari Created -> Failed (MDF-STATE-1.0 §5)
            if (handoff.Status != MdfFinanceHandoffStatuses.Created)
            {
                throw new InvalidOperationException($"Penyerahan berstatus '{handoff.Status}' tidak dapat ditolak. Hanya penyerahan berstatus 'Created' yang dapat dinyatakan Failed.");
            }

            var now = DateTime.UtcNow;
            handoff.Status = MdfFinanceHandoffStatuses.Failed;
            handoff.FailureReason = request.FailureReason.Trim();
            handoff.RowVersion = Guid.NewGuid();
            handoff.UpdateBy = actorUserId;
            handoff.UpdateDateTime = now;

            await _dbContext.SaveChangesAsync(ct);

            _logger.LogWarning("Penyerahan hasil jasa ID '{HandoffId}' ditolak oleh Finance. Alasan: {Reason}.",
                handoff.Id, handoff.FailureReason);

            return await GetByIdAsync(id, ct);
        }

        /// <summary>
        /// Mengirim ulang penyerahan yang berstatus Failed setelah penyebabnya diperbaiki — MDF-STATE-1.0 §5, T-76.
        /// INVARIAN KRUSIAL: HandoffKey TIDAK BOLEH BERUBAH saat pengiriman ulang (Rule 7.7, T-76).
        /// </summary>
        public async Task<MedicalFeeHandoffDetailDto> ResendAsync(
            Guid id,
            ResendHandoffRequest? request,
            Guid actorUserId,
            CancellationToken ct = default)
        {
            var handoff = await _dbContext.MdfFinanceHandoffs
                .Include(h => h.ServiceFee)
                .FirstOrDefaultAsync(h => h.Id == id && !h.IsDelete, ct);

            if (handoff == null)
            {
                throw new KeyNotFoundException($"Data penyerahan dengan ID '{id}' tidak ditemukan.");
            }

            if (request?.ExpectedRowVersion.HasValue == true && handoff.RowVersion != request.ExpectedRowVersion.Value)
            {
                throw new DbUpdateConcurrencyException("Data penyerahan telah diperbarui oleh proses lain. Silakan muat ulang halaman.");
            }

            // MDF-VAL-1.2 9.8, MDF-STATE-1.2 §7.2: Withdrawn adalah status akhir dan tidak dapat dikirim ulang.
            if (handoff.Status == MdfFinanceHandoffStatuses.Withdrawn)
            {
                throw new InvalidOperationException("Penyerahan ini sudah ditarik (Withdrawn) dan tidak dapat dikirim ulang. Hasil jasanya dibayar lewat jalur Payroll atau ditahan.");
            }

            // Transisi hanya sah dari Failed -> Created (MDF-STATE-1.0 §5)
            if (handoff.Status != MdfFinanceHandoffStatuses.Failed)
            {
                throw new InvalidOperationException($"Penyerahan berstatus '{handoff.Status}' tidak dapat dikirim ulang. Hanya penyerahan berstatus 'Failed' yang dapat dikirim ulang.");
            }

            var now = DateTime.UtcNow;
            // CATATAN KRUSIAL (Rule 7.7, T-76): HandoffKey sengaja DIPERTAHANKAN dan TIDAK dibuat ulang!
            handoff.Status = MdfFinanceHandoffStatuses.Created;
            handoff.FailureReason = null;
            handoff.AcknowledgedAt = null;
            handoff.RowVersion = Guid.NewGuid();
            handoff.UpdateBy = actorUserId;
            handoff.UpdateDateTime = now;

            await _dbContext.SaveChangesAsync(ct);

            _logger.LogInformation("Penyerahan hasil jasa ID '{HandoffId}' berhasil dikirim ulang ke status Created dengan HandoffKey tetap: {HandoffKey}.",
                handoff.Id, handoff.HandoffKey);

            return await GetByIdAsync(id, ct);
        }

        /// <summary>
        /// "Alihkan Jasa Pegawai ke Payroll" (MDF-DES-025, MDF-STATE-1.2 §7.2, MDF-API-1.2 employee-reroute).
        ///
        /// 1. Menilai SEMUA penyerahan Created/Failed dengan penentu jalur, per tanggal akhir periode masing-masing.
        ///    Penyerahan Acknowledged DATA LAMA (jalur kosong atau beralasan "data lama") juga dinilai, tetapi hanya yang
        ///    milik pegawai yang dilaporkan, sebagai "Dilewati" (MDF-STATE-1.2 §7.2 contoh, MDF-UAT-J5).
        /// 2. Jalur FINANCE_AP (bukan pegawai) → tetap diserahkan. Alasan "data lama" dari migration diganti alasan penentu.
        /// 3. Jalur PAYROLL/HELD → penyerahan Withdrawn, hasil jasa kembali Approved dengan jalur baru — HANYA bila Finance
        ///    belum membuat utang bersumber hasil jasa/penyerahan itu (MDF-VAL-1.2 9.6). Satu transaksi per penyerahan;
        ///    RowVersion penyerahan dan hasil jasa (token konkurensi) mencegah balapan dengan intake Finance.
        /// 4. DryRun = true: hanya membaca; tidak ada yang disimpan.
        /// Aman diulang: penyerahan yang sudah Withdrawn tidak dinilai lagi, dan alasan bukan pegawai hanya ditulis sekali.
        /// Medical Fee hanya MEMBACA tabel utang Finance; tidak menulisnya.
        /// </summary>
        public async Task<EmployeeRerouteResponse> RerouteEmployeeHandoffsAsync(
            EmployeeRerouteRequest request,
            Guid actorUserId,
            CancellationToken ct = default)
        {
            var reason = request.Reason?.Trim() ?? string.Empty;
            if (reason.Length < RerouteReasonMinLength || reason.Length > RerouteReasonMaxLength)
            {
                throw new ArgumentException(
                    $"Alasan pengalihan wajib diisi {RerouteReasonMinLength}–{RerouteReasonMaxLength} karakter (MDF_REROUTE_REASON_REQUIRED).");
            }

            // Bila DryRun tidak terisi (seharusnya ditolak validasi model), pilih mode yang aman.
            var dryRun = request.DryRun ?? true;

            var candidates = await _dbContext.MdfFinanceHandoffs
                .AsNoTracking()
                .Where(h => !h.IsDelete
                    && (h.Status == MdfFinanceHandoffStatuses.Created
                        || h.Status == MdfFinanceHandoffStatuses.Failed
                        || (h.Status == MdfFinanceHandoffStatuses.Acknowledged
                            && (h.ServiceFee!.PaymentRoute == null || h.ServiceFee!.PaymentRouteReason == LegacyHandedOffRouteReason))))
                .OrderBy(h => h.PeriodCode)
                .ThenBy(h => h.ServiceFee!.FeeNumber)
                .Select(h => new RerouteCandidate(
                    h.Id,
                    h.Status,
                    h.RowVersion,
                    h.ServiceFeeId,
                    h.ServiceFee!.RowVersion,
                    h.ServiceFee!.FeeNumber,
                    h.ServiceFee!.Status,
                    h.ServiceFee!.PayeeType,
                    h.ServiceFee!.PayeeReferenceId,
                    h.PeriodCode,
                    h.ServiceFee!.Period!.PeriodEnd,
                    h.ServiceFee!.PaymentRoute,
                    h.ServiceFee!.PaymentRouteReason,
                    h.ServiceFee!.PaymentRouteCause))
                .ToListAsync(ct);

            var response = new EmployeeRerouteResponse { DryRun = dryRun, EvaluatedCount = candidates.Count };
            if (candidates.Count == 0)
            {
                return response;
            }

            var feeIds = candidates.Select(c => c.ServiceFeeId).ToList();
            var handoffIds = candidates.Select(c => c.HandoffId).ToList();
            var payableSources = await _dbContext.FinMedicalServicePayables
                .AsNoTracking()
                .Where(p => !p.IsDelete
                    && (feeIds.Contains(p.SourceMedicalServiceFeeId)
                        || (p.SourceApHandoffId != null && handoffIds.Contains(p.SourceApHandoffId.Value))))
                .Select(p => new { p.SourceMedicalServiceFeeId, p.SourceApHandoffId })
                .ToListAsync(ct);
            var feesWithPayable = payableSources.Select(p => p.SourceMedicalServiceFeeId).ToHashSet();
            var handoffsWithPayable = payableSources.Where(p => p.SourceApHandoffId.HasValue).Select(p => p.SourceApHandoffId!.Value).ToHashSet();

            var routes = await _paymentRouteResolver.ResolveAsync(
                candidates.Select(c => new MedicalFeePaymentRouteRequest(c.ServiceFeeId, c.PayeeType, c.PayeeReferenceId, c.PeriodEnd)).ToList(),
                ct);
            var payeeLabels = await LoadPayeeLabelsAsync(candidates, ct);

            foreach (var candidate in candidates)
            {
                var isAcknowledged = candidate.HandoffStatus == MdfFinanceHandoffStatuses.Acknowledged;
                routes.TryGetValue(candidate.ServiceFeeId, out var route);

                // Penyerahan lama yang sudah diterima Finance hanya dilaporkan bila milik pegawai.
                if (isAcknowledged && (route is null || route.PaymentRoute == MdfPaymentRoutes.FinanceAp))
                {
                    continue;
                }

                var item = new EmployeeRerouteItemResponse
                {
                    HandoffId = candidate.HandoffId,
                    FeeNumber = candidate.FeeNumber,
                    PeriodCode = candidate.PeriodCode,
                    PayeeLabel = payeeLabels.TryGetValue(candidate.ServiceFeeId, out var payeeLabel)
                        ? payeeLabel
                        : BuildPayeeLabel(candidate.PayeeType, candidate.PayeeReferenceId)
                };
                response.Items.Add(item);

                if (route is null)
                {
                    MarkSkipped(response, item, candidate.PaymentRoute ?? string.Empty, "Jalur bayar tidak dapat ditentukan; penyerahan dibiarkan apa adanya.");
                    continue;
                }

                // Fase 6: jalur Finance yang diputuskan manual oleh pengguna berizin tidak dinilai ulang oleh alat ini.
                if (candidate.PaymentRouteCause == MdfRouteCauses.OwnerDecision)
                {
                    MarkSkipped(response, item, candidate.PaymentRoute ?? MdfPaymentRoutes.FinanceAp,
                        "Jalur Finance diputuskan manual oleh pengguna berizin; tidak dinilai ulang.");
                    continue;
                }

                item.Route = route.PaymentRoute;
                item.Reason = route.Reason;

                if (route.PaymentRoute == MdfPaymentRoutes.FinanceAp)
                {
                    item.Outcome = EmployeeRerouteOutcomes.StaysWithFinance;
                    response.NonEmployeeCount++;

                    var reasonNeverDetermined = candidate.PaymentRoute is null
                        || (candidate.PaymentRoute == MdfPaymentRoutes.FinanceAp && candidate.PaymentRouteReason == LegacyHandedOffRouteReason);
                    if (!dryRun && reasonNeverDetermined && !await TryRefreshNonEmployeeRouteAsync(candidate, route, actorUserId, ct))
                    {
                        item.Reason = $"{route.Reason} (alasan belum tersimpan: data berubah di tengah proses; jalankan ulang)";
                    }

                    continue;
                }

                if (isAcknowledged)
                {
                    MarkSkipped(response, item, route.PaymentRoute,
                        "Sudah diterima Finance (Acknowledged); tidak dapat ditarik (MDF_HANDOFF_NOT_WITHDRAWABLE). Selesaikan bersama Finance dan Payroll.");
                    continue;
                }

                if (candidate.FeeStatus != MdfServiceFeeStatuses.HandedOff)
                {
                    MarkSkipped(response, item, route.PaymentRoute,
                        $"Hasil jasa berstatus '{candidate.FeeStatus}', bukan 'HandedOff'; periksa data sebelum mengalihkan.");
                    continue;
                }

                if (feesWithPayable.Contains(candidate.ServiceFeeId) || handoffsWithPayable.Contains(candidate.HandoffId))
                {
                    MarkSkipped(response, item, route.PaymentRoute,
                        "Sudah menjadi utang Finance; tidak dapat ditarik (MDF_HANDOFF_NOT_WITHDRAWABLE).");
                    continue;
                }

                if (!dryRun)
                {
                    var skipReason = await TryWithdrawAsync(candidate, route, reason, actorUserId, ct);
                    if (skipReason is not null)
                    {
                        MarkSkipped(response, item, route.PaymentRoute, skipReason);
                        continue;
                    }
                }

                item.Outcome = EmployeeRerouteOutcomes.Withdrawn;
                response.WithdrawnCount++;
                if (route.PaymentRoute == MdfPaymentRoutes.Payroll)
                {
                    response.ToPayrollCount++;
                }
                else
                {
                    response.HeldCount++;
                }
            }

            // Baris Acknowledged milik bukan pegawai tidak dilaporkan, jadi jumlah yang dinilai = jumlah baris hasil.
            response.EvaluatedCount = response.Items.Count;

            if (!dryRun)
            {
                _logger.LogInformation(
                    "Alihkan Jasa Pegawai ke Payroll oleh user '{UserId}': dinilai {Evaluated}, ditarik {Withdrawn} (Payroll {ToPayroll}, ditahan {Held}), tetap ke Finance {NonEmployee}, dilewati {Skipped}.",
                    actorUserId, response.EvaluatedCount, response.WithdrawnCount, response.ToPayrollCount, response.HeldCount,
                    response.NonEmployeeCount, response.SkippedCount);
            }

            return response;
        }

        /// <summary>
        /// Menarik satu penyerahan dalam transaksinya sendiri. Mengembalikan null bila berhasil, atau alasan dilewati.
        /// Status, RowVersion, dan ketiadaan utang Finance diperiksa ulang di dalam transaksi.
        /// </summary>
        private async Task<string?> TryWithdrawAsync(
            RerouteCandidate candidate,
            MedicalFeePaymentRouteResult route,
            string withdrawReason,
            Guid actorUserId,
            CancellationToken ct)
        {
            const string ChangedMidway = "Data penyerahan atau hasil jasa berubah di tengah proses; jalankan ulang pengalihan.";

            await using var tx = await _dbContext.Database.BeginTransactionAsync(ct);
            try
            {
                // INT-SAFE-001: kunci yang sama dengan intake utang Finance (FinanceMedicalServicePayableIntakeService) supaya
                // penarikan dan pengakuan utang untuk hasil jasa yang sama berjalan bergantian, bukan serentak. Pemeriksaan
                // "belum ada utang" di bawah baru dibaca SESUDAH kunci diperoleh.
                if (_dbContext.Database.IsRelational())
                {
                    await _dbContext.Database.ExecuteSqlRawAsync(
                        "SELECT pg_advisory_xact_lock(hashtext({0}));", new object[] { $"FIN_MSP_INTAKE_{candidate.ServiceFeeId:N}" }, ct);
                }

                var handoff = await _dbContext.MdfFinanceHandoffs
                    .FirstOrDefaultAsync(h => h.Id == candidate.HandoffId && !h.IsDelete, ct);
                var fee = await _dbContext.MdfServiceFees
                    .FirstOrDefaultAsync(f => f.Id == candidate.ServiceFeeId && !f.IsDelete, ct);

                if (handoff is null || fee is null
                    || handoff.RowVersion != candidate.HandoffRowVersion
                    || fee.RowVersion != candidate.FeeRowVersion
                    || (handoff.Status != MdfFinanceHandoffStatuses.Created && handoff.Status != MdfFinanceHandoffStatuses.Failed)
                    || fee.Status != MdfServiceFeeStatuses.HandedOff)
                {
                    await tx.RollbackAsync(ct);
                    return ChangedMidway;
                }

                var hasPayable = await _dbContext.FinMedicalServicePayables
                    .AsNoTracking()
                    .AnyAsync(p => !p.IsDelete
                        && (p.SourceMedicalServiceFeeId == fee.Id || p.SourceApHandoffId == handoff.Id), ct);
                if (hasPayable)
                {
                    await tx.RollbackAsync(ct);
                    return "Sudah menjadi utang Finance; tidak dapat ditarik (MDF_HANDOFF_NOT_WITHDRAWABLE).";
                }

                var now = DateTime.UtcNow;
                handoff.Status = MdfFinanceHandoffStatuses.Withdrawn;
                handoff.WithdrawnAt = now;
                handoff.WithdrawnBy = actorUserId;
                handoff.WithdrawReason = withdrawReason;
                handoff.RowVersion = Guid.NewGuid();
                handoff.UpdateBy = actorUserId;
                handoff.UpdateDateTime = now;

                // MDF-STATE-1.2 §7.1: HandedOff -> Approved dengan jalur PAYROLL/HELD dari penentu.
                fee.Status = MdfServiceFeeStatuses.Approved;
                route.ApplyTo(fee, now);
                fee.RowVersion = Guid.NewGuid();
                fee.UpdateBy = actorUserId;
                fee.UpdateDateTime = now;

                await _dbContext.SaveChangesAsync(ct);
                await tx.CommitAsync(ct);
                return null;
            }
            catch (DbUpdateConcurrencyException)
            {
                await tx.RollbackAsync(ct);
                return ChangedMidway;
            }
            finally
            {
                // Setiap penyerahan diproses dengan pelacakan bersih; penilaian awal memakai AsNoTracking.
                _dbContext.ChangeTracker.Clear();
            }
        }

        /// <summary>
        /// Mengganti alasan "data lama" pada hasil jasa bukan pegawai dengan alasan penentu (02-backend-architecture §11.8 langkah 2).
        /// Jalur tetap FINANCE_AP dan penyerahan tidak disentuh. Mengembalikan false bila data berubah di tengah proses.
        /// </summary>
        private async Task<bool> TryRefreshNonEmployeeRouteAsync(
            RerouteCandidate candidate,
            MedicalFeePaymentRouteResult route,
            Guid actorUserId,
            CancellationToken ct)
        {
            try
            {
                var fee = await _dbContext.MdfServiceFees
                    .FirstOrDefaultAsync(f => f.Id == candidate.ServiceFeeId && !f.IsDelete, ct);
                if (fee is null || fee.RowVersion != candidate.FeeRowVersion)
                {
                    return false;
                }

                var now = DateTime.UtcNow;
                route.ApplyTo(fee, now);
                fee.RowVersion = Guid.NewGuid();
                fee.UpdateBy = actorUserId;
                fee.UpdateDateTime = now;
                await _dbContext.SaveChangesAsync(ct);
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                return false;
            }
            finally
            {
                _dbContext.ChangeTracker.Clear();
            }
        }

        private static void MarkSkipped(EmployeeRerouteResponse response, EmployeeRerouteItemResponse item, string route, string reason)
        {
            item.Route = route;
            item.Reason = reason;
            item.Outcome = EmployeeRerouteOutcomes.Skipped;
            response.SkippedCount++;
        }

        /// <summary>
        /// Label penerima berisi jenis dan inisial nama saja (MDF-API-1.2: "payeeLabel (inisial saja)").
        /// Doctor = MstDoctor.Id; Workforce = MstWorkforceProfile.Id (karyawan lebih dulu, lalu dokter).
        /// </summary>
        private async Task<Dictionary<Guid, string>> LoadPayeeLabelsAsync(List<RerouteCandidate> candidates, CancellationToken ct)
        {
            var doctorIds = candidates.Where(c => c.PayeeType == MdfPayeeTypes.Doctor).Select(c => c.PayeeReferenceId).Distinct().ToList();
            var workforceIds = candidates.Where(c => c.PayeeType != MdfPayeeTypes.Doctor).Select(c => c.PayeeReferenceId).Distinct().ToList();

            var doctors = await _dbContext.MstDoctors
                .AsNoTracking()
                .Where(d => !d.IsDelete && (doctorIds.Contains(d.Id) || workforceIds.Contains(d.WorkforceProfileId)))
                .Select(d => new { d.Id, d.WorkforceProfileId, d.FullName })
                .ToListAsync(ct);
            var employees = workforceIds.Count == 0
                ? new Dictionary<Guid, string>()
                : (await _dbContext.MstEmployees
                    .AsNoTracking()
                    .Where(e => !e.IsDelete && workforceIds.Contains(e.WorkforceProfileId))
                    .Select(e => new { e.WorkforceProfileId, e.FullName })
                    .ToListAsync(ct))
                    .GroupBy(e => e.WorkforceProfileId)
                    .ToDictionary(g => g.Key, g => g.First().FullName);

            var doctorsById = doctors.GroupBy(d => d.Id).ToDictionary(g => g.Key, g => g.First().FullName);
            var doctorsByWorkforce = doctors.GroupBy(d => d.WorkforceProfileId).ToDictionary(g => g.Key, g => g.First().FullName);

            var labels = new Dictionary<Guid, string>(candidates.Count);
            foreach (var candidate in candidates)
            {
                string? name;
                if (candidate.PayeeType == MdfPayeeTypes.Doctor)
                {
                    doctorsById.TryGetValue(candidate.PayeeReferenceId, out name);
                }
                else if (!employees.TryGetValue(candidate.PayeeReferenceId, out name))
                {
                    doctorsByWorkforce.TryGetValue(candidate.PayeeReferenceId, out name);
                }

                var initials = ToInitials(name);
                if (initials.Length > 0)
                {
                    labels[candidate.ServiceFeeId] = $"{(candidate.PayeeType == MdfPayeeTypes.Doctor ? "Dokter" : "Tenaga")} {initials}";
                }
            }

            return labels;
        }

        /// <summary>
        /// Inisial nama tanpa gelar: bagian sesudah koma dibuang dan kata bertitik (dr., drg., Sp.PD) dilewati.
        /// Contoh: "dr. Sari Wulandari, Sp.PD" → "S.W.". Paling banyak tiga huruf.
        /// </summary>
        private static string ToInitials(string? fullName)
        {
            var withoutDegree = (fullName ?? string.Empty).Split(',')[0];
            var letters = withoutDegree
                .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Where(word => !word.Contains('.'))
                .Select(word => word.FirstOrDefault(char.IsLetter))
                .Where(letter => letter != default)
                .Take(3)
                .Select(letter => $"{char.ToUpperInvariant(letter)}.");
            return string.Concat(letters);
        }

        /// <summary>
        /// Helper pembentukan handoff untuk satu hasil jasa yang sudah Approved (MDF-VAL-1.0 §7.4, §7.5).
        /// Dipanggil dalam transaksi persetujuan periode atau dispatch.
        /// </summary>
        public async Task<MdfFinanceHandoff> CreateHandoffForServiceFeeAsync(
            Guid serviceFeeId,
            Guid correlationId,
            Guid? causationId,
            Guid actorUserId,
            CancellationToken ct = default)
        {
            var sf = await _dbContext.MdfServiceFees
                .Include(s => s.Period)
                .FirstOrDefaultAsync(s => s.Id == serviceFeeId && !s.IsDelete, ct);

            if (sf == null)
            {
                throw new KeyNotFoundException($"Hasil jasa ID '{serviceFeeId}' tidak ditemukan.");
            }

            // Validasi status: hanya hasil jasa Approved yang dapat diserahkan (MDF-VAL-1.0 §7.4, T-74)
            if (sf.Status != MdfServiceFeeStatuses.Approved)
            {
                throw new InvalidOperationException($"Hasil jasa '{sf.FeeNumber}' berstatus '{sf.Status}'. Penyerahan ke Finance hanya dapat dibuat untuk hasil jasa yang berstatus 'Approved' (MDF-VAL-1.0 §7.4, T-74).");
            }

            // MDF-VAL-1.2 9.3, MDF-DES-023: penyerahan hanya untuk jalur FINANCE_AP. Jalur Payroll, ditahan, atau belum
            // ditetapkan ditolak agar jasa pegawai tidak pernah menjadi utang Finance (gagal-tertutup).
            if (sf.PaymentRoute != MdfPaymentRoutes.FinanceAp)
            {
                var routeLabel = sf.PaymentRoute is not null && MdfPaymentRoutes.Labels.TryGetValue(sf.PaymentRoute, out var label)
                    ? label
                    : "belum ditetapkan";
                throw new InvalidOperationException($"Hasil jasa '{sf.FeeNumber}' berjalur '{routeLabel}'. Penyerahan ke Finance hanya untuk hasil jasa berjalur 'Dibayar Finance' (MDF-VAL-1.2 9.3).");
            }

            // Validasi keunikan: satu hasil jasa paling banyak satu penyerahan (MDF-VAL-1.0 §7.5, T-73)
            var exists = await _dbContext.MdfFinanceHandoffs
                .AnyAsync(h => h.ServiceFeeId == serviceFeeId && !h.IsDelete, ct);

            if (exists)
            {
                throw new InvalidOperationException($"Hasil jasa '{sf.FeeNumber}' sudah memiliki data penyerahan ke Finance (MDF_HANDOFF_ALREADY_EXISTS, MDF-VAL-1.0 §7.5, T-73).");
            }

            var now = DateTime.UtcNow;
            var handoff = new MdfFinanceHandoff
            {
                Id = Guid.NewGuid(),
                ServiceFeeId = sf.Id,
                HandoffKey = Guid.NewGuid(),
                PayeeType = sf.PayeeType,
                PayeeReferenceId = sf.PayeeReferenceId,
                PeriodCode = sf.Period?.PeriodCode ?? "UNKNOWN",
                GrossAmount = sf.FinalAmount, // Nilai kotor sebelum potongan (MF-DEC-005, T-72)
                Status = MdfFinanceHandoffStatuses.Created,
                CorrelationId = correlationId,
                CausationId = causationId,
                RowVersion = Guid.NewGuid(),
                CreateBy = actorUserId,
                CreateDateTime = now
            };

            _dbContext.MdfFinanceHandoffs.Add(handoff);

            // Transisi status hasil jasa: Approved -> HandedOff (MDF-STATE-1.0 §2)
            sf.Status = MdfServiceFeeStatuses.HandedOff;
            sf.RowVersion = Guid.NewGuid();
            sf.UpdateBy = actorUserId;
            sf.UpdateDateTime = now;

            return handoff;
        }

        /// <summary>Label penerima sementara (jenis + 8 karakter pertama ID rujukan) sampai nama sungguhan diselesaikan.</summary>
        private static string BuildPayeeLabel(string payeeType, Guid payeeReferenceId) =>
            $"{(payeeType == MdfPayeeTypes.Doctor ? "Dokter" : "Tenaga")} #{payeeReferenceId.ToString()[..8]}";
    }
}
