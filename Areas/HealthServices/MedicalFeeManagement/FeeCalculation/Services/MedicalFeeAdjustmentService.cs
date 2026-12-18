using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Models;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.MasterData.Models;
using Npgsql;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Models;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Services;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Constants;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Services;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;
using System.Data;
using System.Security.Cryptography;
using System.Text;

namespace QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Services
{
    /// <summary>
    /// Benturan keadaan yang dipetakan controller ke HTTP 409 (Idempotency-Key dipakai muatan berbeda, atau hasil jasa sudah
    /// berada di jalur hilir). Turunan <see cref="InvalidOperationException"/> supaya pemanggil lama tetap menangkapnya.
    /// </summary>
    public sealed class MedicalFeeConflictException : InvalidOperationException
    {
        public MedicalFeeConflictException(string message) : base(message) { }
    }

    /// <summary>
    /// Service pengelola penyesuaian koreksi hasil jasa medis berjenjang (MdfServiceFeeAdjustment).
    /// Mengimplementasikan keputusan bisnis MF-DEC-007, arsitektur MDF-DES-017,
    /// siklus hidup status MDF-STATE-1.0 §3, dan aturan validasi MDF-VAL-1.0 §6.
    /// 
    /// ATURAN UTAMA:
    /// 1. Pembatalan/koreksi nilai hanya lewat penyesuaian selisih; angka historis lama tidak pernah diubah (MF-DEC-007).
    /// 2. Maker-Checker ditegakkan dua lapis (service dan database check constraint CK_MdfServiceFeeAdjustment_Maker):
    ///    RequestedBy wajib berbeda dari ApprovedBy (MDF-VAL-1.0 §6.8, T-60, T-61).
    /// 3. Status Approved dan Rejected bersifat final dan tidak dapat diubah (MDF-VAL-1.0 §6.9, T-68).
    /// 4. Koreksi Deduction tidak boleh menghasilkan FinalAmount negatif (MDF-VAL-1.0 §6.11, T-67).
    /// 5. Pengajuan koreksi wajib membawa header Idempotency-Key (MDF-VAL-1.0 §6.12, T-70), disimpan persisten per pengaju
    ///    (kolom IdempotencyKey + hash muatan); key sama dengan muatan berbeda ditolak 409.
    /// 6. Posisi hilir saat persetujuan (E-14, K1–K4): belum diserahkan → nilai fee berubah saja; sudah menjadi utang AP aktif →
    ///    nilai fee berubah DAN permohonan penyesuaian utang REQUESTED dibuat di transaksi yang sama (saldo utang berubah hanya
    ///    bila Finance menyetujui); sudah diklaim Payroll → satu input delta Payroll dibuat di transaksi yang sama
    ///    (PayrollMedicalFeeCorrectionService: run terbuka = run yang sama, Calculated mundur ke CollectingInput; run final =
    ///    run berikutnya, tahun pajak sama; Submitted/terkunci/lintas tahun pajak = 409); penyerahan yang belum menjadi utang,
    ///    klaim Payroll bersamaan dengan jalur Finance AP, atau data hilir yang tidak konsisten → 409.
    /// </summary>
    public class MedicalFeeAdjustmentService
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly ILogger<MedicalFeeAdjustmentService> _logger;

        private readonly PayrollMedicalFeeCorrectionService _payrollCorrection;

        public MedicalFeeAdjustmentService(
            ApplicationDbContext dbContext,
            ILogger<MedicalFeeAdjustmentService> logger,
            PayrollMedicalFeeCorrectionService payrollCorrection)
        {
            _dbContext = dbContext;
            _logger = logger;
            _payrollCorrection = payrollCorrection;
        }

        // =========================================================================
        // Metadata & Query
        // =========================================================================

        /// <summary>
        /// Mengambil metadata filter dan opsi konfigurasi penyesuaian hasil jasa medis.
        /// </summary>
        public AdjustmentFilterMetadataResponse GetFilterMetadata()
        {
            return new AdjustmentFilterMetadataResponse();
        }

        /// <summary>
        /// Mengambil daftar riwayat koreksi penyesuaian untuk satu hasil jasa medis tertentu.
        /// </summary>
        public async Task<List<ServiceFeeAdjustmentResponse>> GetAdjustmentsByServiceFeeIdAsync(
            Guid serviceFeeId,
            MedicalFeeActorContext? actorContext = null,
            CancellationToken ct = default)
        {
            var fee = await _dbContext.MdfServiceFees
                .AsNoTracking()
                .FirstOrDefaultAsync(sf => sf.Id == serviceFeeId && !sf.IsDelete, ct);

            if (fee == null)
            {
                throw new KeyNotFoundException($"Hasil jasa medis dengan ID '{serviceFeeId}' tidak ditemukan.");
            }

            // BE-MDF-017 / T-82: Pembatasan data tenaga medis di lapis service (404 jika bukan miliknya)
            MedicalFeeDataRestrictionPolicy.AssertCanAccessServiceFee(actorContext, fee.PayeeReferenceId, serviceFeeId);

            var adjustments = await _dbContext.MdfServiceFeeAdjustments
                .AsNoTracking()
                .Where(a => a.ServiceFeeId == serviceFeeId && !a.IsDelete)
                .OrderByDescending(a => a.RequestedAt)
                .ToListAsync(ct);

            var responses = adjustments.Select(a => MapToResponse(a, fee)).ToList();
            await EnrichUserNamesAsync(responses, ct);

            return responses;
        }

        /// <summary>
        /// Mengambil detail satu koreksi penyesuaian berdasarkan ID.
        /// </summary>
        public async Task<ServiceFeeAdjustmentResponse> GetAdjustmentByIdAsync(
            Guid serviceFeeId,
            Guid adjustmentId,
            MedicalFeeActorContext? actorContext = null,
            CancellationToken ct = default)
        {
            var fee = await _dbContext.MdfServiceFees
                .AsNoTracking()
                .FirstOrDefaultAsync(sf => sf.Id == serviceFeeId && !sf.IsDelete, ct);

            if (fee == null)
            {
                throw new KeyNotFoundException($"Hasil jasa medis dengan ID '{serviceFeeId}' tidak ditemukan.");
            }

            // BE-MDF-017 / T-82: Pembatasan data tenaga medis di lapis service (404 jika bukan miliknya)
            MedicalFeeDataRestrictionPolicy.AssertCanAccessServiceFee(actorContext, fee.PayeeReferenceId, serviceFeeId);

            var adj = await _dbContext.MdfServiceFeeAdjustments
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == adjustmentId && a.ServiceFeeId == serviceFeeId && !a.IsDelete, ct);

            if (adj == null)
            {
                throw new KeyNotFoundException($"Koreksi penyesuaian dengan ID '{adjustmentId}' pada hasil jasa '{serviceFeeId}' tidak ditemukan.");
            }

            var response = MapToResponse(adj, fee);
            var list = new List<ServiceFeeAdjustmentResponse> { response };
            await EnrichUserNamesAsync(list, ct);

            return response;
        }

        /// <summary>
        /// Mengambil detail satu koreksi penyesuaian langsung berdasarkan ID penyesuaian.
        /// </summary>
        public async Task<ServiceFeeAdjustmentResponse> GetAdjustmentByIdDirectAsync(
            Guid adjustmentId,
            CancellationToken ct = default)
        {
            var adj = await _dbContext.MdfServiceFeeAdjustments
                .AsNoTracking()
                .Include(a => a.ServiceFee)
                .FirstOrDefaultAsync(a => a.Id == adjustmentId && !a.IsDelete, ct);

            if (adj == null)
            {
                throw new KeyNotFoundException($"Koreksi penyesuaian dengan ID '{adjustmentId}' tidak ditemukan.");
            }

            var response = MapToResponse(adj, adj.ServiceFee!);
            var list = new List<ServiceFeeAdjustmentResponse> { response };
            await EnrichUserNamesAsync(list, ct);

            return response;
        }

        /// <summary>
        /// Mengambil daftar koreksi terpaginasi dengan filter status, direction, dan pencarian teks.
        /// </summary>
        public async Task<PagedResult<ServiceFeeAdjustmentResponse>> GetAdjustmentsPagedAsync(
            AdjustmentPagedQuery query,
            CancellationToken ct = default)
        {
            var q = _dbContext.MdfServiceFeeAdjustments
                .AsNoTracking()
                .Include(a => a.ServiceFee)
                .Where(a => !a.IsDelete);

            if (query.ServiceFeeId.HasValue)
            {
                q = q.Where(a => a.ServiceFeeId == query.ServiceFeeId.Value);
            }

            if (!string.IsNullOrWhiteSpace(query.Status))
            {
                q = q.Where(a => a.Status == query.Status.Trim());
            }

            if (!string.IsNullOrWhiteSpace(query.Direction))
            {
                q = q.Where(a => a.Direction == query.Direction.Trim());
            }

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var search = query.Search.Trim().ToLower();
                q = q.Where(a => EF.Functions.ILike(a.AdjustmentNumber, $"%{search}%") ||
                                 EF.Functions.ILike(a.Reason, $"%{search}%"));
            }

            var totalItems = await q.CountAsync(ct);

            var pageNumber = query.PageNumber <= 0 ? 1 : query.PageNumber;
            var pageSize = query.PageSize <= 0 ? 25 : query.PageSize;

            bool isAsc = string.Equals(query.SortDirection, "asc", StringComparison.OrdinalIgnoreCase);
            q = (query.SortBy?.ToLowerInvariant(), isAsc) switch
            {
                ("amount", true) => q.OrderBy(a => a.Amount),
                ("amount", false) => q.OrderByDescending(a => a.Amount),
                ("adjustmentnumber", true) => q.OrderBy(a => a.AdjustmentNumber),
                ("adjustmentnumber", false) => q.OrderByDescending(a => a.AdjustmentNumber),
                ("status", true) => q.OrderBy(a => a.Status),
                ("status", false) => q.OrderByDescending(a => a.Status),
                ("requestedat", true) => q.OrderBy(a => a.RequestedAt),
                _ => q.OrderByDescending(a => a.RequestedAt)
            };

            var items = await q
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            var responses = items.Select(a => MapToResponse(a, a.ServiceFee!)).ToList();
            await EnrichUserNamesAsync(responses, ct);

            return new PagedResult<ServiceFeeAdjustmentResponse>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalData = totalItems,
                TotalPage = (int)Math.Ceiling(totalItems / (double)pageSize),
                Items = responses
            };
        }

        // =========================================================================
        // Mutation Operations (Request, Approve, Reject)
        // =========================================================================

        /// <summary>
        /// Mengajukan penyesuaian koreksi jasa medis baru (status: Pending).
        /// Wajib menyertakan header Idempotency-Key untuk perlindungan eksekusi ganda (MDF-VAL-1.0 §6.12, T-70).
        /// </summary>
        public async Task<ServiceFeeAdjustmentResponse> RequestAdjustmentAsync(
            Guid serviceFeeId,
            CreateAdjustmentRequest request,
            string? idempotencyKey,
            Guid actorUserId,
            CancellationToken ct = default)
        {
            // 1. Validasi Idempotency-Key (MDF-VAL-1.0 §6.12, T-70)
            if (string.IsNullOrWhiteSpace(idempotencyKey))
            {
                throw new ArgumentException("Header 'Idempotency-Key' wajib disertakan saat mengajukan koreksi (MDF-VAL-1.0 §6.12).");
            }

            var normalizedKey = idempotencyKey.Trim();
            if (normalizedKey.Length > 100)
            {
                throw new ArgumentException("Header 'Idempotency-Key' maksimal 100 karakter.");
            }

            // Idempotency persisten (MDF-SAFE-001): dicari di database per pengaju, bukan di memori proses.
            var requestHash = ComputeRequestHash(serviceFeeId, request);
            var replay = await TryReplayAsync(actorUserId, normalizedKey, requestHash, ct);
            if (replay != null)
            {
                return replay;
            }

            // 2. Validasi Nominal & Arah (MDF-VAL-1.0 §6.5, §6.6, T-66)
            if (request.Amount <= 0)
            {
                throw new ArgumentException("Nominal koreksi penyesuaian harus lebih besar dari 0 (MDF-VAL-1.0 §6.6, T-66).");
            }

            if (request.Direction != MdfAdjustmentDirections.Addition && request.Direction != MdfAdjustmentDirections.Deduction)
            {
                throw new ArgumentException($"Arah koreksi '{request.Direction}' tidak valid. Hanya diizinkan 'Addition' atau 'Deduction' (MDF-VAL-1.0 §6.5).");
            }

            // 3. Validasi Alasan (MDF-VAL-1.0 §6.7, T-65)
            var trimmedReason = request.Reason?.Trim() ?? string.Empty;
            if (trimmedReason.Length < 10 || trimmedReason.Length > 500)
            {
                throw new ArgumentException("Alasan koreksi wajib diisi antara 10 sampai 500 karakter (MDF-VAL-1.0 §6.7, T-65).");
            }

            // 4. Validasi Keberadaan Hasil Jasa Medis
            var sf = await _dbContext.MdfServiceFees
                .FirstOrDefaultAsync(f => f.Id == serviceFeeId && !f.IsDelete, ct);

            if (sf == null)
            {
                throw new KeyNotFoundException($"Hasil jasa medis dengan ID '{serviceFeeId}' tidak ditemukan.");
            }

            if (request.ExpectedRowVersion.HasValue && sf.RowVersion != request.ExpectedRowVersion.Value)
            {
                throw new DbUpdateConcurrencyException("Data hasil jasa telah diperbarui oleh pengguna lain. Silakan muat ulang halaman.");
            }

            // 5. Validasi Koreksi Deduction tidak melebihi nilai kotor jasa (MDF-VAL-1.0 §6.11, T-67)
            if (request.Direction == MdfAdjustmentDirections.Deduction)
            {
                var projectedFinal = sf.GrossAmount + sf.AdjustmentAmount - request.Amount;
                if (projectedFinal < 0)
                {
                    throw new InvalidOperationException(
                        $"Koreksi pengurangan sebesar Rp{request.Amount:N2} melebihi nilai kotor jasa sehingga menghasilkan nilai akhir negatif Rp{projectedFinal:N2} (MDF-VAL-1.0 §6.11, T-67). Nilai akhir jasa tidak boleh negatif.");
                }
            }

            // 6. Generate AdjustmentNumber unik (ADJ-YYYYMM-XXXX) lalu simpan. Dua permintaan serentak dapat bertabrakan pada
            //    indeks unik nomor atau Idempotency-Key; keduanya ditangani tanpa galat 500.
            MdfServiceFeeAdjustment? adjustment = null;
            const int maxAttempts = 3;
            for (var attempt = 1; attempt <= maxAttempts; attempt++)
            {
                var yearMonth = DateTime.UtcNow.ToString("yyyyMM");
                var monthCount = await _dbContext.MdfServiceFeeAdjustments
                    .CountAsync(a => a.AdjustmentNumber.StartsWith($"ADJ-{yearMonth}-"), ct);
                var adjustmentNumber = $"ADJ-{yearMonth}-{(monthCount + attempt):D4}";

                var now = DateTime.UtcNow;
                adjustment = new MdfServiceFeeAdjustment
                {
                    Id = Guid.NewGuid(),
                    AdjustmentNumber = adjustmentNumber,
                    ServiceFeeId = serviceFeeId,
                    Direction = request.Direction,
                    Amount = request.Amount,
                    Reason = trimmedReason,
                    Status = MdfAdjustmentStatuses.Pending,
                    RequestedBy = actorUserId,
                    RequestedAt = now,
                    IdempotencyKey = normalizedKey,
                    IdempotencyRequestHash = requestHash,
                    RowVersion = Guid.NewGuid(),
                    CreateBy = actorUserId,
                    CreateDateTime = now,
                    UpdateBy = actorUserId,
                    UpdateDateTime = now
                };

                _dbContext.MdfServiceFeeAdjustments.Add(adjustment);
                try
                {
                    await _dbContext.SaveChangesAsync(ct);
                    break;
                }
                catch (DbUpdateException ex) when (IsUniqueViolation(ex))
                {
                    _dbContext.Entry(adjustment).State = EntityState.Detached;
                    adjustment = null;

                    // Permintaan serentak dengan key yang sama sudah tersimpan: kembalikan hasilnya (atau 409 bila muatan beda).
                    var concurrentReplay = await TryReplayAsync(actorUserId, normalizedKey, requestHash, ct);
                    if (concurrentReplay != null)
                    {
                        return concurrentReplay;
                    }
                    // Selain itu tabrakan nomor koreksi: ulangi dengan nomor berikutnya.
                }
            }

            if (adjustment == null)
            {
                throw new MedicalFeeConflictException("Nomor koreksi tidak dapat dibuat karena beberapa pengajuan berjalan bersamaan. Silakan ulangi pengajuan.");
            }

            _logger.LogInformation("Koreksi jasa '{AdjustmentNumber}' berhasil diajukan untuk hasil jasa '{FeeNumber}' oleh user '{UserId}'.",
                adjustment.AdjustmentNumber, sf.FeeNumber, actorUserId);

            var response = MapToResponse(adjustment, sf);
            var list = new List<ServiceFeeAdjustmentResponse> { response };
            await EnrichUserNamesAsync(list, ct);

            return response;
        }

        /// <summary>
        /// Mencari pengajuan yang sudah tersimpan untuk (pengaju, Idempotency-Key). Mengembalikan respons tersimpan bila muatan
        /// sama, melempar <see cref="MedicalFeeConflictException"/> bila key yang sama dipakai untuk muatan berbeda, dan
        /// <c>null</c> bila key belum pernah dipakai.
        /// </summary>
        private async Task<ServiceFeeAdjustmentResponse?> TryReplayAsync(
            Guid actorUserId, string normalizedKey, string requestHash, CancellationToken ct)
        {
            var existing = await _dbContext.MdfServiceFeeAdjustments
                .AsNoTracking()
                .Include(a => a.ServiceFee)
                .FirstOrDefaultAsync(a => a.RequestedBy == actorUserId && a.IdempotencyKey == normalizedKey && !a.IsDelete, ct);

            if (existing == null)
            {
                return null;
            }

            if (!string.Equals(existing.IdempotencyRequestHash, requestHash, StringComparison.Ordinal))
            {
                throw new MedicalFeeConflictException(
                    "Idempotency-Key ini sudah dipakai untuk pengajuan koreksi dengan isi berbeda. Gunakan key baru untuk pengajuan baru.");
            }

            _logger.LogInformation("Permintaan koreksi dengan Idempotency-Key '{Key}' telah diproses sebelumnya. Mengembalikan hasil yang tersimpan.", normalizedKey);
            var response = MapToResponse(existing, existing.ServiceFee!);
            await EnrichUserNamesAsync(new List<ServiceFeeAdjustmentResponse> { response }, ct);
            return response;
        }

        private static string ComputeRequestHash(Guid serviceFeeId, CreateAdjustmentRequest request)
        {
            var canonical = string.Join("|",
                serviceFeeId.ToString("N"),
                request.Direction ?? string.Empty,
                request.Amount.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture),
                (request.Reason ?? string.Empty).Trim());
            return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(canonical)));
        }

        private static bool IsUniqueViolation(DbUpdateException exception)
            => exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation };

        /// <summary>
        /// Hasil penilaian posisi hilir sebuah hasil jasa saat koreksinya disetujui (E-14 / DEC-14, DEC-15; K1–K4 18 Desember 2026).
        /// <c>LockReason</c> terisi = koreksi belum boleh disetujui (409). <c>PayableId</c> terisi = koreksi boleh disetujui dan
        /// WAJIB disertai permohonan penyesuaian utang AP berstatus REQUESTED. Keduanya null = belum ada jalur hilir; nilai fee
        /// cukup diubah (jasa belum diserahkan).
        /// </summary>
        private sealed record DownstreamPosition(string? LockReason, Guid? PayableId, bool HasPayrollClaim = false);

        /// <summary>
        /// Tiga keadaan yang dibedakan: (A) belum diserahkan → ubah nilai fee saja; (B) sudah menjadi utang AP yang aktif →
        /// ubah nilai fee DAN buat permohonan penyesuaian utang, nilai utang sendiri tidak berubah sampai Finance menyetujui;
        /// (C) klaim Payroll aktif → koreksi diterapkan ke Payroll lewat <see cref="PayrollMedicalFeeCorrectionService"/> (H3, K5–K7);
        /// penyerahan yang belum/tak jadi menjadi utang → ditolak 409. Klaim Payroll yang BERSAMAAN dengan penyerahan/utang AP
        /// adalah dua jalur sekaligus → 409, satu koreksi tidak boleh diproses di dua jalur.
        /// </summary>
        private async Task<DownstreamPosition> GetDownstreamPositionAsync(MdfServiceFee sf, CancellationToken ct)
        {
            var hasPayrollClaim = await _dbContext.PrlPayrollVariableInputs.AsNoTracking()
                .AnyAsync(i => i.SourceType == PayrollVariableInputSources.MedicalServiceFee
                               && i.SourceId == sf.Id
                               && !i.IsDelete
                               && i.InputStatus != "Cancelled" && i.InputStatus != "Rejected", ct);
            if (hasPayrollClaim)
            {
                var alsoOnFinance = await _dbContext.MdfFinanceHandoffs.AsNoTracking()
                        .AnyAsync(h => h.ServiceFeeId == sf.Id && !h.IsDelete && h.Status != MdfFinanceHandoffStatuses.Withdrawn, ct)
                    || await _dbContext.FinMedicalServicePayables.AsNoTracking()
                        .AnyAsync(p => p.SourceMedicalServiceFeeId == sf.Id && !p.IsDelete
                                       && p.Status != FinMedicalServicePayableStatuses.Cancelled, ct);
                if (alsoOnFinance)
                {
                    return new DownstreamPosition(
                        "tercatat di dua jalur sekaligus (klaim Payroll dan penyerahan/utang Finance AP); selesaikan salah satu jalur bersama Payroll dan Finance lebih dulu",
                        null);
                }
                return new DownstreamPosition(null, null, HasPayrollClaim: true);
            }

            var handoffStatus = await _dbContext.MdfFinanceHandoffs.AsNoTracking()
                .Where(h => h.ServiceFeeId == sf.Id && !h.IsDelete && h.Status != MdfFinanceHandoffStatuses.Withdrawn)
                .Select(h => h.Status)
                .FirstOrDefaultAsync(ct);

            var payable = await _dbContext.FinMedicalServicePayables.AsNoTracking()
                .Where(p => p.SourceMedicalServiceFeeId == sf.Id && !p.IsDelete && p.Status != FinMedicalServicePayableStatuses.Cancelled)
                .Select(p => new { p.Id })
                .FirstOrDefaultAsync(ct);

            if (payable != null)
            {
                // Utang hanya lahir dari penyerahan yang sudah di-ACK; selain itu datanya tidak konsisten dan tidak ditebak.
                if (handoffStatus != MdfFinanceHandoffStatuses.Acknowledged)
                {
                    return new DownstreamPosition(
                        "sudah memiliki utang AP tetapi status penyerahannya tidak konsisten; periksa jejak pembayaran bersama Finance", null);
                }
                return new DownstreamPosition(null, payable.Id);
            }

            if (handoffStatus != null)
            {
                return new DownstreamPosition(
                    $"memiliki penyerahan ke Finance AP berstatus {handoffStatus} yang belum menjadi utang; " +
                    "tunggu Finance menerimanya atau tarik penyerahan lebih dulu agar nilai utang tidak berselisih dari nilai jasa", null);
            }

            if (sf.Status == MdfServiceFeeStatuses.HandedOff)
            {
                return new DownstreamPosition("berstatus HandedOff tanpa penyerahan atau utang yang dapat ditelusuri", null);
            }

            return new DownstreamPosition(null, null);
        }

        /// <summary>
        /// Menyetujui pengajuan penyesuaian koreksi jasa medis (status: Pending -> Approved).
        /// Menerapkan kontrol Maker-Checker dua lapis: ApprovedBy wajib berbeda dari RequestedBy (MDF-DES-017, MDF-VAL-1.0 §6.8, T-60, T-61).
        /// Memperbarui AdjustmentAmount dan FinalAmount pada MdfServiceFee.
        /// </summary>
        public async Task<ServiceFeeAdjustmentResponse> ApproveAdjustmentAsync(
            Guid serviceFeeId,
            Guid adjustmentId,
            ApproveAdjustmentRequest request,
            Guid actorUserId,
            CancellationToken ct = default)
        {
            // BE-FIN-ADJ-003 (R-1, temuan T6): bila hasil jasa ini sudah menjadi utang AP, persetujuan koreksi mengambil kunci
            // FIN_PAYABLE_{id} yang sama dengan pembayaran (MarkPaid) dan keputusan Finance, supaya tidak ada selisih yang muncul
            // di tengah posting saldo. Id utang dicari SEBELUM transaksi (tanpa kunci) agar kunci diminta sebagai pernyataan
            // pertama di dalam transaksi; keberadaan utang dinilai ulang di GetDownstreamPositionAsync.
            var lockPayableId = await _dbContext.FinMedicalServicePayables.AsNoTracking()
                .Where(p => p.SourceMedicalServiceFeeId == serviceFeeId && !p.IsDelete
                    && p.Status != FinMedicalServicePayableStatuses.Cancelled)
                .Select(p => (Guid?)p.Id)
                .FirstOrDefaultAsync(ct);

            await using var tx = await _dbContext.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
            try
            {
                if (lockPayableId.HasValue && _dbContext.Database.IsRelational())
                {
                    await _dbContext.Database.ExecuteSqlRawAsync(
                        "SELECT pg_advisory_xact_lock(hashtext({0}));", [$"FIN_PAYABLE_{lockPayableId.Value:N}"], ct);
                }

                var adj = await _dbContext.MdfServiceFeeAdjustments
                    .Include(a => a.ServiceFee)
                    .FirstOrDefaultAsync(a => a.Id == adjustmentId && a.ServiceFeeId == serviceFeeId && !a.IsDelete, ct);

                if (adj == null)
                {
                    throw new KeyNotFoundException($"Koreksi penyesuaian dengan ID '{adjustmentId}' pada hasil jasa '{serviceFeeId}' tidak ditemukan.");
                }

                if (request.ExpectedRowVersion.HasValue && adj.RowVersion != request.ExpectedRowVersion.Value)
                {
                    throw new DbUpdateConcurrencyException("Data koreksi telah diperbarui oleh pengguna lain. Silakan muat ulang halaman.");
                }

                // 1. Validasi Status Final (MDF-VAL-1.0 §6.9, T-68)
                if (adj.Status != MdfAdjustmentStatuses.Pending)
                {
                    throw new InvalidOperationException(
                        $"Koreksi penyesuaian berstatus '{adj.Status}' tidak dapat diubah (MDF-VAL-1.0 §6.9, MDF_ADJUSTMENT_STATE_INVALID, T-68). Status Approved atau Rejected bersifat permanen.");
                }

                // 2. Validasi Maker-Checker (MDF-DES-017, MDF-VAL-1.0 §6.8, T-60, T-61)
                if (adj.RequestedBy == actorUserId)
                {
                    throw new InvalidOperationException(
                        "Penyetuju koreksi tidak boleh sama dengan pembuat pengajuan (RequestedBy == ApprovedBy) — pelanggaran aturan Maker-Checker (MDF-VAL-1.0 §6.8, MDF_MAKER_CHECKER_VIOLATION, T-60).");
                }

                var sf = adj.ServiceFee;
                if (sf == null)
                {
                    throw new InvalidOperationException("Data induk hasil jasa medis tidak ditemukan.");
                }

                // 2b. Posisi hilir (E-14, K1–K4): nilai fee hanya berubah bersama tindak lanjut hilirnya, atau bila belum ada hilir.
                var downstream = await GetDownstreamPositionAsync(sf, ct);
                if (downstream.LockReason != null)
                {
                    throw new MedicalFeeConflictException(
                        $"Koreksi tidak dapat disetujui karena hasil jasa {sf.FeeNumber} {downstream.LockReason}.");
                }

                // 3. Perhitungan dampak koreksi terhadap nilai akhir (MDF-VAL-1.0 §6.1, §6.11, T-64, T-67)
                decimal delta = adj.Direction == MdfAdjustmentDirections.Addition ? adj.Amount : -adj.Amount;
                decimal newAdjustmentTotal = sf.AdjustmentAmount + delta;
                decimal newFinalAmount = sf.GrossAmount + newAdjustmentTotal;

                if (newFinalAmount < 0)
                {
                    throw new InvalidOperationException(
                        $"Persetujuan koreksi dibatalkan karena menghasilkan nilai akhir jasa medis negatif Rp{newFinalAmount:N2} (MDF-VAL-1.0 §6.11, T-67).");
                }

                var now = DateTime.UtcNow;

                // Update koreksi ke Approved
                adj.Status = MdfAdjustmentStatuses.Approved;
                adj.ApprovedBy = actorUserId;
                adj.ApprovedAt = now;
                adj.RowVersion = Guid.NewGuid();
                adj.UpdateBy = actorUserId;
                adj.UpdateDateTime = now;

                // H3 (K5–K7): hasil jasa sudah diklaim Payroll → koreksi diterapkan sebagai satu input delta di Payroll (run yang sama
                // bila masih terbuka, run berikutnya bila run asal sudah final). Penolakan Payroll = 409 dan seluruh transaksi dibatalkan,
                // jadi nilai fee dan input Payroll lahir bersama atau tidak sama sekali.
                string payrollFollowUp = "tidak diperlukan";
                if (downstream.HasPayrollClaim)
                {
                    try
                    {
                        var payrollResult = await _payrollCorrection.ApplyAsync(adj, sf, actorUserId, ct);
                        payrollFollowUp = $"input koreksi Payroll {payrollResult.Outcome} pada run {payrollResult.RunNumber}";
                    }
                    catch (PayrollMedicalFeeCorrectionBlockedException ex)
                    {
                        throw new MedicalFeeConflictException(
                            $"Koreksi tidak dapat disetujui karena hasil jasa {sf.FeeNumber} sudah diklaim Payroll dan koreksinya belum dapat diterapkan: {ex.Message}");
                    }
                }

                // Update nilai pada aggregate root MdfServiceFee
                sf.AdjustmentAmount = newAdjustmentTotal;
                sf.FinalAmount = newFinalAmount;
                sf.RowVersion = Guid.NewGuid();
                sf.UpdateBy = actorUserId;
                sf.UpdateDateTime = now;

                // K1: utang sudah diakui → buat permohonan penyesuaian utang REQUESTED di transaksi yang sama. Saldo utang TIDAK
                // berubah di sini; persetujuan perubahan saldo tetap kewenangan Finance (maker-checker terpisah, K2). Nilai fee
                // dan permohonan lahir bersama atau tidak sama sekali.
                // R-2 (BE-FIN-ADJ-002): permohonan ditandai pengecualian sejak terbentuk. Tanpa migration, penanda ini dikembalikan
                // di respons dan dicatat di log, belum disimpan di baris permohonan (butuh kolom ExceptionCodeAtCreation, M2).
                string? followUpExceptionCode = null;
                string? followUpExceptionMessage = null;
                if (downstream.PayableId is Guid payableId)
                {
                    var followUp = FinanceMedicalServicePayableAdjustmentService.BuildFromMedicalFeeAdjustment(adj, payableId, actorUserId);
                    _dbContext.FinPayableAdjustments.Add(followUp);

                    var payableSnapshot = await _dbContext.FinMedicalServicePayables.AsNoTracking()
                        .Where(p => p.Id == payableId)
                        .Select(p => new { p.Status, p.OutstandingAmount, p.PaidAmount })
                        .FirstOrDefaultAsync(ct);
                    if (payableSnapshot != null)
                    {
                        followUpExceptionCode = MedicalServicePayableAdjustmentClassifier.Classify(
                            followUp.Direction, followUp.Amount, payableSnapshot.Status,
                            payableSnapshot.OutstandingAmount, payableSnapshot.PaidAmount);
                        if (followUpExceptionCode != null)
                            followUpExceptionMessage = MedicalServicePayableAdjustmentClassifier.BuildMessage(
                                followUpExceptionCode, followUp.Amount, payableSnapshot.OutstandingAmount);
                    }
                }

                await _dbContext.SaveChangesAsync(ct);
                await tx.CommitAsync(ct);

                _logger.LogInformation("Koreksi jasa '{AdjustmentNumber}' disetujui oleh user '{ApproverId}'. Nilai akhir jasa '{FeeNumber}' kini Rp{FinalAmount:N2}. Tindak lanjut AP: {FollowUp}.",
                    adj.AdjustmentNumber, actorUserId, sf.FeeNumber, sf.FinalAmount,
                    downstream.PayableId.HasValue
                        ? followUpExceptionCode == null
                            ? "permohonan penyesuaian utang REQUESTED dibuat"
                            : $"permohonan penyesuaian utang REQUESTED dibuat dengan pengecualian {followUpExceptionCode}"
                        : payrollFollowUp);

                var response = MapToResponse(adj, sf);
                response.ApFollowUpExceptionCode = followUpExceptionCode;
                response.ApFollowUpExceptionMessage = followUpExceptionMessage;
                var list = new List<ServiceFeeAdjustmentResponse> { response };
                await EnrichUserNamesAsync(list, ct);

                return response;
            }
            catch
            {
                await tx.RollbackAsync(ct);
                throw;
            }
        }

        /// <summary>
        /// Menolak pengajuan penyesuaian koreksi jasa medis (status: Pending -> Rejected).
        /// Wajib menyertakan alasan penolakan (MDF-VAL-1.0 §6.10, T-69).
        /// Menerapkan kontrol Maker-Checker: penolak wajib berbeda dari pengaju.
        /// </summary>
        public async Task<ServiceFeeAdjustmentResponse> RejectAdjustmentAsync(
            Guid serviceFeeId,
            Guid adjustmentId,
            RejectAdjustmentRequest request,
            Guid actorUserId,
            CancellationToken ct = default)
        {
            var trimmedRejection = request.RejectionReason?.Trim() ?? string.Empty;
            if (trimmedRejection.Length < 10 || trimmedRejection.Length > 500)
            {
                throw new ArgumentException("Alasan penolakan koreksi wajib diisi antara 10 sampai 500 karakter (MDF-VAL-1.0 §6.10, T-69).");
            }

            var adj = await _dbContext.MdfServiceFeeAdjustments
                .Include(a => a.ServiceFee)
                .FirstOrDefaultAsync(a => a.Id == adjustmentId && a.ServiceFeeId == serviceFeeId && !a.IsDelete, ct);

            if (adj == null)
            {
                throw new KeyNotFoundException($"Koreksi penyesuaian dengan ID '{adjustmentId}' pada hasil jasa '{serviceFeeId}' tidak ditemukan.");
            }

            if (request.ExpectedRowVersion.HasValue && adj.RowVersion != request.ExpectedRowVersion.Value)
            {
                throw new DbUpdateConcurrencyException("Data koreksi telah diperbarui oleh pengguna lain. Silakan muat ulang halaman.");
            }

            // 1. Validasi Status Final (MDF-VAL-1.0 §6.9, T-68)
            if (adj.Status != MdfAdjustmentStatuses.Pending)
            {
                throw new InvalidOperationException(
                    $"Koreksi penyesuaian berstatus '{adj.Status}' tidak dapat ditolak (MDF-VAL-1.0 §6.9, MDF_ADJUSTMENT_STATE_INVALID, T-68). Status Approved atau Rejected bersifat permanen.");
            }

            // 2. Validasi Maker-Checker
            if (adj.RequestedBy == actorUserId)
            {
                throw new InvalidOperationException(
                    "Penolak koreksi tidak boleh sama dengan pembuat pengajuan (RequestedBy == ApprovedBy) — pelanggaran aturan Maker-Checker (MDF-VAL-1.0 §6.8, MDF_MAKER_CHECKER_VIOLATION).");
            }

            var now = DateTime.UtcNow;
            adj.Status = MdfAdjustmentStatuses.Rejected;
            adj.ApprovedBy = actorUserId;
            adj.ApprovedAt = now;
            adj.RejectionReason = trimmedRejection;
            adj.RowVersion = Guid.NewGuid();
            adj.UpdateBy = actorUserId;
            adj.UpdateDateTime = now;

            // Nilai pada MdfServiceFee tidak berubah saat ditolak
            await _dbContext.SaveChangesAsync(ct);

            _logger.LogInformation("Koreksi jasa '{AdjustmentNumber}' ditolak oleh user '{ApproverId}'. Alasan: {Reason}",
                adj.AdjustmentNumber, actorUserId, trimmedRejection);

            var sf = adj.ServiceFee ?? await _dbContext.MdfServiceFees.FindAsync(new object[] { serviceFeeId }, ct);
            var response = MapToResponse(adj, sf!);
            var list = new List<ServiceFeeAdjustmentResponse> { response };
            await EnrichUserNamesAsync(list, ct);

            return response;
        }

        // =========================================================================
        // Bruto PPh 21 dokter (PAY-BE-FIX-049, K-18)
        // =========================================================================

        /// <summary>
        /// Mengisi manual komponen jasa dokter pada rincian atau koreksi yang tidak dapat dihitung otomatis (tagihan lama,
        /// lebih dari satu dokter, koreksi). Hanya data pajak yang berubah; nilai hak jasa tidak berubah. Hanya untuk hasil
        /// jasa dokter yang sudah disetujui (tidak lagi dihitung ulang). Sesudah ada pembayaran, hanya baris yang masih kosong
        /// yang boleh diisi.
        /// </summary>
        public async Task SetTaxGrossAsync(
            Guid serviceFeeId,
            SetServiceFeeTaxGrossRequest request,
            Guid userId,
            CancellationToken ct = default)
        {
            if (request.Lines.Count == 0)
                throw new ArgumentException("Baris yang diisi wajib ada.");
            if (request.Lines.Any(x => x.DetailId.HasValue == x.AdjustmentId.HasValue))
                throw new ArgumentException("Setiap baris harus menunjuk tepat satu rincian atau satu koreksi.");
            if (request.Lines.GroupBy(x => x.DetailId ?? x.AdjustmentId).Any(g => g.Count() > 1))
                throw new ArgumentException("Satu rincian atau koreksi tidak boleh diisi dua kali.");

            await using var transaction = await _dbContext.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);

            var fee = await _dbContext.MdfServiceFees
                .FirstOrDefaultAsync(f => f.Id == serviceFeeId && !f.IsDelete, ct)
                ?? throw new KeyNotFoundException($"Hasil jasa medis dengan ID '{serviceFeeId}' tidak ditemukan.");

            if (request.ExpectedRowVersion.HasValue && fee.RowVersion != request.ExpectedRowVersion.Value)
                throw new DbUpdateConcurrencyException("Data hasil jasa telah diperbarui oleh pengguna lain. Silakan muat ulang halaman.");
            if (fee.PayeeType != MdfPayeeTypes.Doctor)
                throw new InvalidOperationException("Bruto pajak jasa dokter hanya diisi untuk penerima dokter.");
            if (fee.Status != MdfServiceFeeStatuses.Approved && fee.Status != MdfServiceFeeStatuses.HandedOff)
                throw new InvalidOperationException(
                    "Bruto pajak diisi setelah hasil jasa disetujui, karena perhitungan ulang akan menimpa isian ini.");

            // Sesudah ada pembayaran, nilai yang sudah terisi tidak boleh diubah. Baris yang masih kosong (data lama) tetap boleh
            // diisi — tanpa itu sisa utang yang baru dibayar sebagian tidak akan pernah bisa dilunasi.
            var paid = await _dbContext.FinMedicalServicePayables.AsNoTracking()
                .AnyAsync(p => p.SourceMedicalServiceFeeId == serviceFeeId && !p.IsDelete && p.PaidAmount > 0, ct);
            const string PaidMessage = "Jasa ini sudah dibayar Finance (sebagian atau seluruh); bruto pajak yang sudah terisi tidak dapat diubah.";

            var detailIds = request.Lines.Where(x => x.DetailId.HasValue).Select(x => x.DetailId!.Value).ToList();
            var adjustmentIds = request.Lines.Where(x => x.AdjustmentId.HasValue).Select(x => x.AdjustmentId!.Value).ToList();
            var details = await _dbContext.MdfServiceFeeDetails
                .Where(d => d.ServiceFeeId == serviceFeeId && !d.IsDelete && detailIds.Contains(d.Id))
                .ToDictionaryAsync(d => d.Id, ct);
            var adjustments = await _dbContext.MdfServiceFeeAdjustments
                .Where(a => a.ServiceFeeId == serviceFeeId && !a.IsDelete && adjustmentIds.Contains(a.Id))
                .ToDictionaryAsync(a => a.Id, ct);

            var now = DateTime.UtcNow;
            foreach (var line in request.Lines)
            {
                if (line.DiscountAmount > line.GrossAmount)
                    throw new ArgumentException("Diskon tidak boleh melebihi komponen jasa dokter.");
                var note = $"Manual: {line.Reason.Trim()}";
                var net = line.GrossAmount - line.DiscountAmount;

                if (line.DetailId.HasValue)
                {
                    if (!details.TryGetValue(line.DetailId.Value, out var detail))
                        throw new KeyNotFoundException("Rincian jasa tidak ditemukan pada hasil jasa ini.");
                    if (paid && detail.DoctorServiceGrossAmount.HasValue)
                        throw new InvalidOperationException(PaidMessage);
                    if (line.GrossAmount > detail.BaseAmount)
                        throw new ArgumentException("Komponen jasa dokter tidak boleh melebihi nilai tagihan baris tersebut.");
                    detail.DoctorServiceGrossAmount = line.GrossAmount;
                    detail.DoctorDiscountAmount = line.DiscountAmount;
                    detail.DoctorServiceNote = note;
                    detail.UpdateBy = userId;
                    detail.UpdateDateTime = now;
                }
                else
                {
                    if (!adjustments.TryGetValue(line.AdjustmentId!.Value, out var adjustment))
                        throw new KeyNotFoundException("Koreksi tidak ditemukan pada hasil jasa ini.");
                    if (adjustment.Status != MdfAdjustmentStatuses.Approved)
                        throw new InvalidOperationException("Bruto pajak koreksi diisi setelah koreksi disetujui.");
                    if (paid && adjustment.TaxGrossAmount.HasValue)
                        throw new InvalidOperationException(PaidMessage);
                    adjustment.TaxGrossAmount = adjustment.Direction == MdfAdjustmentDirections.Deduction ? -net : net;
                    adjustment.TaxGrossNote = note;
                    adjustment.UpdateBy = userId;
                    adjustment.UpdateDateTime = now;
                }
            }

            fee.RowVersion = Guid.NewGuid();
            fee.UpdateBy = userId;
            fee.UpdateDateTime = now;

            await _dbContext.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);

            _logger.LogInformation("Bruto PPh 21 hasil jasa '{FeeNumber}' diisi manual untuk {Count} baris oleh user '{UserId}'.",
                fee.FeeNumber, request.Lines.Count, userId);
        }

        // =========================================================================
        // Internal Helpers
        // =========================================================================

        private static ServiceFeeAdjustmentResponse MapToResponse(MdfServiceFeeAdjustment a, MdfServiceFee sf)
        {
            return new ServiceFeeAdjustmentResponse
            {
                Id = a.Id,
                AdjustmentNumber = a.AdjustmentNumber,
                ServiceFeeId = a.ServiceFeeId,
                FeeNumber = sf != null ? sf.FeeNumber : string.Empty,
                Direction = a.Direction,
                Amount = a.Amount,
                Reason = a.Reason,
                Status = a.Status,
                RequestedBy = a.RequestedBy,
                RequestedByName = string.Empty,
                RequestedAt = a.RequestedAt,
                ApprovedBy = a.ApprovedBy,
                ApprovedByName = null,
                ApprovedAt = a.ApprovedAt,
                RejectionReason = a.RejectionReason,
                RowVersion = a.RowVersion,
                TaxGrossAmount = a.TaxGrossAmount,
                TaxGrossNote = a.TaxGrossNote,
                CurrentGrossAmount = sf != null ? sf.GrossAmount : 0m,
                CurrentAdjustmentAmount = sf != null ? sf.AdjustmentAmount : 0m,
                CurrentFinalAmount = sf != null ? sf.FinalAmount : 0m
            };
        }

        private async Task EnrichUserNamesAsync(List<ServiceFeeAdjustmentResponse> responses, CancellationToken ct)
        {
            if (responses == null || responses.Count == 0)
                return;

            var userIds = responses
                .Select(r => r.RequestedBy)
                .Concat(responses.Where(r => r.ApprovedBy.HasValue).Select(r => r.ApprovedBy!.Value))
                .Distinct()
                .ToList();

            if (userIds.Count == 0)
                return;

            var users = await _dbContext.Users
                .AsNoTracking()
                .Where(u => userIds.Contains(u.Id))
                .ToDictionaryAsync(u => u.Id, u => !string.IsNullOrWhiteSpace(u.DisplayName) ? u.DisplayName : u.UserName ?? "-", ct);

            foreach (var r in responses)
            {
                if (users.TryGetValue(r.RequestedBy, out var reqName))
                {
                    r.RequestedByName = reqName;
                }
                else
                {
                    r.RequestedByName = r.RequestedBy.ToString();
                }

                if (r.ApprovedBy.HasValue && users.TryGetValue(r.ApprovedBy.Value, out var appName))
                {
                    r.ApprovedByName = appName;
                }
            }
        }
    }
}
