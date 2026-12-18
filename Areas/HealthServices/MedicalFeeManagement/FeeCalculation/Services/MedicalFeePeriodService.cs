using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.Models;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Constants;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Models;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.MasterData.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;
using System.Data;

namespace QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Services
{
    /// <summary>
    /// Service pengelola siklus hidup periode perhitungan jasa medis (MdfFeePeriod)
    /// sesuai spesifikasi MDF-DES-005, 010, 012, 015, 016, 017 dan matriks status MDF-STATE-1.0 §1.
    /// Mengatur transisi Open -> Calculated -> Verified -> Approved -> Closed dan Reopen / Return.
    /// </summary>
    public class MedicalFeePeriodService
    {
        // Status klaim Payroll yang tidak lagi aktif; sama dengan PayrollMedicalFeeIntakeService (dipakai untuk nomor run, MDF-DES-027).
        private const string PayrollClaimCancelledStatus = "Cancelled";
        private const string PayrollClaimRejectedStatus = "Rejected";

        private readonly ApplicationDbContext _dbContext;
        private readonly ILogger<MedicalFeePeriodService> _logger;
        private readonly MedicalFeePaymentRouteResolver _paymentRouteResolver;
        private readonly MedicalFeeInsuranceTraceReader _insuranceTraceReader;
        private readonly MedicalFeeDoctorReviewService _doctorReviewService;

        public MedicalFeePeriodService(
            ApplicationDbContext dbContext,
            ILogger<MedicalFeePeriodService> logger,
            MedicalFeePaymentRouteResolver paymentRouteResolver,
            MedicalFeeDoctorReviewService doctorReviewService,
            MedicalFeeInsuranceTraceReader insuranceTraceReader)
        {
            _insuranceTraceReader = insuranceTraceReader;
            _dbContext = dbContext;
            _logger = logger;
            _paymentRouteResolver = paymentRouteResolver;
            _doctorReviewService = doctorReviewService;
        }

        // =====================================================================
        // Query Operations
        // =====================================================================

        /// <summary>
        /// Mengambil konfigurasi metadata filter untuk tabel periode kalkulasi.
        /// </summary>
        public FeePeriodFilterMetadataResponse GetFilterMetadata()
        {
            return new FeePeriodFilterMetadataResponse
            {
                DefaultFilter = new FeePeriodDefaultFilterResponse(),
                SortOptions = new List<FeePeriodSortOptionResponse>
                {
                    new() { Value = "PeriodStart", Label = "Tanggal Awal" },
                    new() { Value = "PeriodEnd", Label = "Tanggal Akhir" },
                    new() { Value = "PeriodCode", Label = "Kode Periode" },
                    new() { Value = "Status", Label = "Status" },
                    new() { Value = "CreatedAt", Label = "Waktu Pembuatan" }
                },
                SortDirections = new List<string> { "asc", "desc" },
                PageSizeOptions = new List<int> { 10, 25, 50, 100 },
                StatusOptions = new List<string>
                {
                    MdfFeePeriodStatuses.Open,
                    MdfFeePeriodStatuses.Calculated,
                    MdfFeePeriodStatuses.Verified,
                    MdfFeePeriodStatuses.Approved,
                    MdfFeePeriodStatuses.Closed
                },
                ResetButtonLabel = "Reset"
            };
        }

        /// <summary>
        /// Mengambil ringkasan statistik periode perhitungan (Total, Open, Calculated, Verified, Approved, Closed).
        /// </summary>
        public async Task<FeePeriodSummaryResponse> GetSummaryAsync(CancellationToken ct = default)
        {
            var activePeriods = _dbContext.MdfFeePeriods.AsNoTracking().Where(p => !p.IsDelete);

            var total = await activePeriods.CountAsync(ct);
            var open = await activePeriods.CountAsync(p => p.Status == MdfFeePeriodStatuses.Open, ct);
            var calculated = await activePeriods.CountAsync(p => p.Status == MdfFeePeriodStatuses.Calculated, ct);
            var verified = await activePeriods.CountAsync(p => p.Status == MdfFeePeriodStatuses.Verified, ct);
            var approved = await activePeriods.CountAsync(p => p.Status == MdfFeePeriodStatuses.Approved, ct);
            var closed = await activePeriods.CountAsync(p => p.Status == MdfFeePeriodStatuses.Closed, ct);

            return new FeePeriodSummaryResponse
            {
                TotalPeriods = total,
                OpenPeriods = open,
                CalculatedPeriods = calculated,
                VerifiedPeriods = verified,
                ApprovedPeriods = approved,
                ClosedPeriods = closed
            };
        }

        /// <summary>
        /// Mengambil daftar periode perhitungan secara terpaginasi dengan agregasi angka ringkas.
        /// </summary>
        public async Task<PagedResult<FeePeriodHeaderResponse>> GetPagedAsync(
            FeePeriodPagedQuery query,
            CancellationToken ct = default)
        {
            var pageNumber = query.PageNumber < 1 ? 1 : query.PageNumber;
            var pageSize = query.PageSize < 1 ? 25 : (query.PageSize > 200 ? 200 : query.PageSize);

            var q = _dbContext.MdfFeePeriods
                .AsNoTracking()
                .Where(p => !p.IsDelete);

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var keyword = query.Search.Trim().ToLower();
                q = q.Where(p => p.PeriodCode.ToLower().Contains(keyword));
            }

            if (!string.IsNullOrWhiteSpace(query.Status))
            {
                q = q.Where(p => p.Status == query.Status);
            }

            if (query.Year.HasValue)
            {
                q = q.Where(p => p.PeriodStart.Year == query.Year.Value);
            }

            var totalData = await q.CountAsync(ct);

            var sortDesc = string.Equals(query.SortDirection, "desc", StringComparison.OrdinalIgnoreCase);
            q = (query.SortBy?.ToLowerInvariant()) switch
            {
                "periodcode" => sortDesc ? q.OrderByDescending(p => p.PeriodCode) : q.OrderBy(p => p.PeriodCode),
                "periodend" => sortDesc ? q.OrderByDescending(p => p.PeriodEnd) : q.OrderBy(p => p.PeriodEnd),
                "status" => sortDesc ? q.OrderByDescending(p => p.Status) : q.OrderBy(p => p.Status),
                "createdat" => sortDesc ? q.OrderByDescending(p => p.CreateDateTime) : q.OrderBy(p => p.CreateDateTime),
                _ => sortDesc ? q.OrderByDescending(p => p.PeriodStart) : q.OrderBy(p => p.PeriodStart),
            };

            var items = await q
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new FeePeriodHeaderResponse
                {
                    Id = p.Id,
                    PeriodCode = p.PeriodCode,
                    PeriodStart = p.PeriodStart,
                    PeriodEnd = p.PeriodEnd,
                    Status = p.Status,
                    CalculatedAt = p.CalculatedAt,
                    VerifiedAt = p.VerifiedAt,
                    ApprovedAt = p.ApprovedAt,
                    ClosedAt = p.ClosedAt,
                    PayeeCount = p.ServiceFees.Where(sf => !sf.IsDelete).Select(sf => sf.PayeeReferenceId).Distinct().Count(),
                    GrossTotal = p.ServiceFees.Where(sf => !sf.IsDelete).Sum(sf => (decimal?)sf.GrossAmount) ?? 0m,
                    UnresolvedCount = p.UnresolvedServices.Where(u => !u.IsDelete && u.Status == MdfUnresolvedStatuses.Open).Count(),
                    RowVersion = p.RowVersion
                })
                .ToListAsync(ct);

            return new PagedResult<FeePeriodHeaderResponse>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalData = totalData,
                TotalPage = (int)Math.Ceiling(totalData / (double)pageSize),
                Items = items
            };
        }

        /// <summary>
        /// Mengambil detail lengkap satu periode beserta rincian statistik dan layanan unresolved.
        /// </summary>
        public async Task<FeePeriodDetailResponse> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            var period = await _dbContext.MdfFeePeriods
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id && !p.IsDelete, ct);

            if (period == null)
            {
                throw new KeyNotFoundException($"Periode perhitungan dengan ID '{id}' tidak ditemukan.");
            }

            var serviceFees = await _dbContext.MdfServiceFees
                .AsNoTracking()
                .Where(sf => sf.PeriodId == id && !sf.IsDelete)
                .ToListAsync(ct);

            var payeeCount = serviceFees.Select(sf => sf.PayeeReferenceId).Distinct().Count();
            var grossTotal = serviceFees.Sum(sf => sf.GrossAmount);
            var adjustmentTotal = serviceFees.Sum(sf => sf.AdjustmentAmount);
            var finalTotal = serviceFees.Sum(sf => sf.FinalAmount);

            var detailCount = await _dbContext.MdfServiceFeeDetails
                .AsNoTracking()
                .Where(d => d.ServiceFee!.PeriodId == id && !d.IsDelete)
                .CountAsync(ct);

            var unresolvedList = await _dbContext.MdfUnresolvedServices
                .AsNoTracking()
                .Where(u => u.PeriodId == id && !u.IsDelete && u.Status == MdfUnresolvedStatuses.Open)
                .ToListAsync(ct);

            var unresolvedByReason = unresolvedList
                .GroupBy(u => u.Reason)
                .ToDictionary(g => g.Key, g => g.Count());

            var paymentRouteSummary = BuildPaymentRouteSummary(serviceFees);

            return new FeePeriodDetailResponse
            {
                Id = period.Id,
                PeriodCode = period.PeriodCode,
                PeriodStart = period.PeriodStart,
                PeriodEnd = period.PeriodEnd,
                Status = period.Status,
                CalculatedAt = period.CalculatedAt,
                CalculatedBy = period.CalculatedBy,
                VerifiedAt = period.VerifiedAt,
                VerifiedBy = period.VerifiedBy,
                ApprovedAt = period.ApprovedAt,
                ApprovedBy = period.ApprovedBy,
                ClosedAt = period.ClosedAt,
                ClosedBy = period.ClosedBy,
                PayeeCount = payeeCount,
                DetailCount = detailCount,
                GrossTotal = grossTotal,
                AdjustmentTotal = adjustmentTotal,
                FinalTotal = finalTotal,
                UnresolvedCount = unresolvedList.Count,
                UnresolvedByReason = unresolvedByReason,
                PaymentRouteSummary = paymentRouteSummary,
                RowVersion = period.RowVersion
            };
        }

        /// <summary>
        /// Ringkasan jumlah dan nilai akhir hasil jasa per jalur bayar (MDF-API-1.2). Hasil jasa tanpa jalur (belum disetujui)
        /// tidak dihitung. Urutan tetap: Dibayar Finance, Dibayar bersama gaji, Ditahan.
        /// </summary>
        private static List<FeePeriodPaymentRouteSummaryResponse> BuildPaymentRouteSummary(IEnumerable<MdfServiceFee> serviceFees)
        {
            return serviceFees
                .Where(sf => !string.IsNullOrEmpty(sf.PaymentRoute))
                .GroupBy(sf => sf.PaymentRoute!)
                .Select(g => new FeePeriodPaymentRouteSummaryResponse
                {
                    Route = g.Key,
                    RouteLabel = MdfPaymentRoutes.Labels.TryGetValue(g.Key, out var label) ? label : g.Key,
                    Count = g.Count(),
                    Amount = g.Sum(sf => sf.FinalAmount)
                })
                .OrderBy(s => s.Route == MdfPaymentRoutes.FinanceAp ? 0 : s.Route == MdfPaymentRoutes.Payroll ? 1 : 2)
                .ToList();
        }

        // =====================================================================
        // Lifecycle Operations (State Machine)
        // =====================================================================

        /// <summary>
        /// Membuka periode kalkulasi baru (Status = Open).
        /// </summary>
        public async Task<FeePeriodHeaderResponse> CreatePeriodAsync(
            CreateFeePeriodRequest request,
            Guid userId,
            CancellationToken ct = default)
        {
            if (request.PeriodEnd < request.PeriodStart)
            {
                throw new InvalidOperationException("Tanggal akhir periode (PeriodEnd) tidak boleh lebih awal dari tanggal awal (PeriodStart).");
            }

            var normalizedCode = request.PeriodCode.Trim();
            var exists = await _dbContext.MdfFeePeriods
                .AnyAsync(p => p.PeriodCode.ToLower() == normalizedCode.ToLower() && !p.IsDelete, ct);

            if (exists)
            {
                throw new InvalidOperationException($"Kode periode '{normalizedCode}' sudah terdaftar.");
            }

            var period = new MdfFeePeriod
            {
                Id = Guid.NewGuid(),
                PeriodCode = normalizedCode,
                PeriodStart = request.PeriodStart,
                PeriodEnd = request.PeriodEnd,
                Status = MdfFeePeriodStatuses.Open,
                RowVersion = Guid.NewGuid(),
                CreateBy = userId,
                CreateDateTime = DateTime.UtcNow
            };

            _dbContext.MdfFeePeriods.Add(period);
            await _dbContext.SaveChangesAsync(ct);

            _logger.LogInformation("Periode kalkulasi '{PeriodCode}' (ID: {PeriodId}) berhasil dibuat oleh user '{UserId}'.",
                period.PeriodCode, period.Id, userId);

            return new FeePeriodHeaderResponse
            {
                Id = period.Id,
                PeriodCode = period.PeriodCode,
                PeriodStart = period.PeriodStart,
                PeriodEnd = period.PeriodEnd,
                Status = period.Status,
                PayeeCount = 0,
                GrossTotal = 0m,
                UnresolvedCount = 0,
                RowVersion = period.RowVersion
            };
        }

        /// <summary>
        /// Membuka kembali periode dari status Calculated ke Open (MDF-DES-015, MDF-STATE-1.0).
        /// Membersihkan rincian layanan dan daftar unresolved berstatus Open.
        /// </summary>
        public async Task<FeePeriodDetailResponse> ReopenPeriodAsync(
            Guid id,
            ReopenFeePeriodRequest request,
            Guid userId,
            CancellationToken ct = default)
        {
            var period = await _dbContext.MdfFeePeriods
                .FirstOrDefaultAsync(p => p.Id == id && !p.IsDelete, ct);

            if (period == null)
            {
                throw new KeyNotFoundException($"Periode perhitungan dengan ID '{id}' tidak ditemukan.");
            }

            if (period.Status != MdfFeePeriodStatuses.Calculated)
            {
                throw new InvalidOperationException($"Periode berstatus '{period.Status}' tidak dapat dibuka kembali. Hanya periode berstatus 'Calculated' yang dapat dibuka kembali.");
            }

            if (request.ExpectedRowVersion.HasValue && period.RowVersion != request.ExpectedRowVersion.Value)
            {
                throw new DbUpdateConcurrencyException("Data periode telah diperbarui oleh pengguna lain. Silakan muat ulang halaman.");
            }

            await using var tx = await _dbContext.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
            try
            {
                // Soft-delete rincian perhitungan lama (MdfServiceFeeDetail)
                var oldDetails = await _dbContext.MdfServiceFeeDetails
                    .Where(d => d.ServiceFee!.PeriodId == id && !d.IsDelete)
                    .ToListAsync(ct);
                foreach (var d in oldDetails)
                {
                    d.IsDelete = true;
                    d.DeleteBy = userId;
                    d.DeleteDateTime = DateTime.UtcNow;
                }

                // Soft-delete ringkasan hasil jasa (MdfServiceFee)
                var oldFees = await _dbContext.MdfServiceFees
                    .Where(sf => sf.PeriodId == id && !sf.IsDelete)
                    .ToListAsync(ct);
                foreach (var sf in oldFees)
                {
                    sf.IsDelete = true;
                    sf.DeleteBy = userId;
                    sf.DeleteDateTime = DateTime.UtcNow;
                }

                // Soft-delete unresolved services yang masih Open
                var openUnresolved = await _dbContext.MdfUnresolvedServices
                    .Where(u => u.PeriodId == id && !u.IsDelete && u.Status == MdfUnresolvedStatuses.Open)
                    .ToListAsync(ct);
                foreach (var u in openUnresolved)
                {
                    u.IsDelete = true;
                    u.DeleteBy = userId;
                    u.DeleteDateTime = DateTime.UtcNow;
                }

                // Kembalikan status periode ke Open
                period.Status = MdfFeePeriodStatuses.Open;
                period.CalculatedAt = null;
                period.CalculatedBy = null;
                period.RowVersion = Guid.NewGuid();
                period.UpdateBy = userId;
                period.UpdateDateTime = DateTime.UtcNow;

                await _dbContext.SaveChangesAsync(ct);
                await tx.CommitAsync(ct);

                _logger.LogInformation("Periode kalkulasi '{PeriodCode}' (ID: {PeriodId}) berhasil dibuka kembali ke status Open oleh user '{UserId}'.",
                    period.PeriodCode, period.Id, userId);

                return await GetByIdAsync(id, ct);
            }
            catch
            {
                await tx.RollbackAsync(ct);
                throw;
            }
        }

        /// <summary>
        /// Memverifikasi periode kalkulasi: Calculated -> Verified (MDF-STATE-1.0 §1, MDF-VAL-1.0 §4.7, T-55).
        /// Prasyarat mutlak: Seluruh MdfServiceFee pada periode tersebut wajib sudah berstatus 'Verified'.
        /// </summary>
        public async Task<FeePeriodDetailResponse> VerifyPeriodAsync(
            Guid id,
            VerifyFeePeriodRequest request,
            Guid userId,
            CancellationToken ct = default)
        {
            var period = await _dbContext.MdfFeePeriods
                .FirstOrDefaultAsync(p => p.Id == id && !p.IsDelete, ct);

            if (period == null)
            {
                throw new KeyNotFoundException($"Periode perhitungan dengan ID '{id}' tidak ditemukan.");
            }

            if (period.Status != MdfFeePeriodStatuses.Calculated)
            {
                throw new InvalidOperationException($"Periode berstatus '{period.Status}' tidak dapat diverifikasi. Hanya periode berstatus 'Calculated' yang dapat diverifikasi (MDF-STATE-1.0 §1).");
            }

            if (request.ExpectedRowVersion.HasValue && period.RowVersion != request.ExpectedRowVersion.Value)
            {
                throw new DbUpdateConcurrencyException("Data periode telah diperbarui oleh pengguna lain. Silakan muat ulang halaman.");
            }

            // Gerbang ACC dokter: sanggahan terbuka menahan seluruh periode; bila ACC diwajibkan, setiap penerima harus
            // sudah disetujui/dikecualikan pada versi yang berlaku (keputusan pemilik 14 Des 2026). Baca-saja, tanpa menulis.
            await _doctorReviewService.EnsurePeriodGateAsync(id, ct);

            // Validasi Rule 4.7 (T-55): Seluruh MdfServiceFee periode itu sudah Verified
            var fees = await _dbContext.MdfServiceFees
                .Where(sf => sf.PeriodId == id && !sf.IsDelete)
                .ToListAsync(ct);

            if (fees.Count == 0)
            {
                throw new InvalidOperationException("Periode tidak memiliki hasil jasa kalkulasi untuk diverifikasi.");
            }

            var unverifiedCount = fees.Count(sf => sf.Status == MdfServiceFeeStatuses.Calculated);
            if (unverifiedCount > 0)
            {
                throw new InvalidOperationException(
                    $"Periode tidak dapat diverifikasi: terdapat {unverifiedCount} hasil jasa penerima yang masih berstatus 'Calculated' (MDF-VAL-1.0 §4.7). Seluruh hasil jasa wajib diverifikasi terlebih dahulu sebelum periode dapat diverifikasi.");
            }

            var now = DateTime.UtcNow;
            period.Status = MdfFeePeriodStatuses.Verified;
            period.VerifiedBy = userId;
            period.VerifiedAt = now;
            period.RowVersion = Guid.NewGuid();
            period.UpdateBy = userId;
            period.UpdateDateTime = now;

            await _dbContext.SaveChangesAsync(ct);

            _logger.LogInformation("Periode kalkulasi '{PeriodCode}' (ID: {PeriodId}) berhasil diverifikasi oleh user '{UserId}'.",
                period.PeriodCode, period.Id, userId);

            return await GetByIdAsync(id, ct);
        }

        /// <summary>
        /// Mengembalikan periode yang telah diverifikasi kembali ke status Calculated: Verified -> Calculated (MDF-STATE-1.0 §1).
        /// </summary>
        public async Task<FeePeriodDetailResponse> ReturnPeriodAsync(
            Guid id,
            ReturnFeePeriodRequest request,
            Guid userId,
            CancellationToken ct = default)
        {
            var period = await _dbContext.MdfFeePeriods
                .FirstOrDefaultAsync(p => p.Id == id && !p.IsDelete, ct);

            if (period == null)
            {
                throw new KeyNotFoundException($"Periode perhitungan dengan ID '{id}' tidak ditemukan.");
            }

            if (period.Status != MdfFeePeriodStatuses.Verified)
            {
                throw new InvalidOperationException($"Periode berstatus '{period.Status}' tidak dapat dikembalikan. Hanya periode berstatus 'Verified' yang dapat dikembalikan.");
            }

            if (request.ExpectedRowVersion.HasValue && period.RowVersion != request.ExpectedRowVersion.Value)
            {
                throw new DbUpdateConcurrencyException("Data periode telah diperbarui oleh pengguna lain. Silakan muat ulang halaman.");
            }

            await using var tx = await _dbContext.Database.BeginTransactionAsync(ct);
            try
            {
                var now = DateTime.UtcNow;

                // Turunkan status seluruh MdfServiceFee kembali ke Calculated
                var fees = await _dbContext.MdfServiceFees
                    .Where(sf => sf.PeriodId == id && !sf.IsDelete)
                    .ToListAsync(ct);

                foreach (var sf in fees)
                {
                    sf.Status = MdfServiceFeeStatuses.Calculated;
                    sf.VerifiedBy = null;
                    sf.VerifiedAt = null;
                    sf.RowVersion = Guid.NewGuid();
                    sf.UpdateBy = userId;
                    sf.UpdateDateTime = now;
                }

                // Update status periode kembali ke Calculated
                period.Status = MdfFeePeriodStatuses.Calculated;
                period.VerifiedBy = null;
                period.VerifiedAt = null;
                period.RowVersion = Guid.NewGuid();
                period.UpdateBy = userId;
                period.UpdateDateTime = now;

                await _dbContext.SaveChangesAsync(ct);
                await tx.CommitAsync(ct);

                _logger.LogInformation("Periode kalkulasi '{PeriodCode}' (ID: {PeriodId}) dikembalikan ke status Calculated oleh user '{UserId}'. Alasan: {Reason}",
                    period.PeriodCode, period.Id, userId, request.Reason);

                return await GetByIdAsync(id, ct);
            }
            catch
            {
                await tx.RollbackAsync(ct);
                throw;
            }
        }

        /// <summary>
        /// Menyetujui periode kalkulasi: Verified -> Approved (MDF-DES-017, MDF-STATE-1.0 §1).
        /// Menerapkan kontrol Maker-Checker: ApprovedBy wajib berbeda dari VerifiedBy.
        /// Menetapkan jalur bayar setiap hasil jasa per tanggal akhir periode (MDF-DES-022, MDF-STATE-1.2 §7.1):
        /// FINANCE_AP → penyerahan Created + HandedOff (perilaku lama); PAYROLL/HELD → tetap Approved tanpa penyerahan
        /// (MDF-DES-023). Seluruhnya dalam satu transaksi; hasil jasa yang gagal mendapat jalur membatalkan persetujuan (MDF-VAL-1.2 9.2).
        /// </summary>
        public async Task<FeePeriodDetailResponse> ApprovePeriodAsync(
            Guid id,
            ApproveFeePeriodRequest request,
            Guid userId,
            CancellationToken ct = default)
        {
            var period = await _dbContext.MdfFeePeriods
                .FirstOrDefaultAsync(p => p.Id == id && !p.IsDelete, ct);

            if (period == null)
            {
                throw new KeyNotFoundException($"Periode perhitungan dengan ID '{id}' tidak ditemukan.");
            }

            if (period.Status != MdfFeePeriodStatuses.Verified)
            {
                throw new InvalidOperationException($"Periode berstatus '{period.Status}' tidak dapat disetujui. Hanya periode berstatus 'Verified' yang dapat disetujui.");
            }

            // Maker-Checker Check (MDF-DES-017)
            if (period.VerifiedBy.HasValue && period.VerifiedBy.Value == userId)
            {
                throw new InvalidOperationException("Penyetuju (ApprovedBy) tidak boleh sama dengan pemverifikasi (VerifiedBy) — pelanggaran aturan Maker-Checker (MDF-DES-017).");
            }

            if (request.ExpectedRowVersion.HasValue && period.RowVersion != request.ExpectedRowVersion.Value)
            {
                throw new DbUpdateConcurrencyException("Data periode telah diperbarui oleh pengguna lain. Silakan muat ulang halaman.");
            }

            await using var tx = await _dbContext.Database.BeginTransactionAsync(ct);
            try
            {
                // Gerbang ACC dokter diperiksa ulang saat pengesahan: sanggahan baru atau perubahan nilai sejak verifikasi menahan periode.
                await _doctorReviewService.EnsurePeriodGateAsync(id, ct);

                var now = DateTime.UtcNow;

                // Update status seluruh MdfServiceFee ke Approved
                var fees = await _dbContext.MdfServiceFees
                    .Where(sf => sf.PeriodId == id && !sf.IsDelete)
                    .ToListAsync(ct);

                // MDF-DES-022/024: jalur bayar ditetapkan sekali, dari data HR per tanggal akhir periode (bukan per hari ini).
                var routes = await _paymentRouteResolver.ResolveAsync(fees, period.PeriodEnd, ct);

                foreach (var sf in fees)
                {
                    if (sf.VerifiedBy.HasValue && sf.VerifiedBy.Value == userId)
                    {
                        throw new InvalidOperationException($"Penyetuju (ApprovedBy) tidak boleh sama dengan pemverifikasi (VerifiedBy) pada hasil jasa penerima '{sf.FeeNumber}' — pelanggaran aturan Maker-Checker (MDF-DES-017, T-59).");
                    }

                    // MDF-VAL-1.2 9.2: setiap hasil jasa yang disetujui wajib berjalur dan beralasan; bila tidak, seluruh persetujuan batal.
                    if (!routes.TryGetValue(sf.Id, out var route)
                        || !MdfPaymentRoutes.IsKnown(route.PaymentRoute)
                        || string.IsNullOrWhiteSpace(route.Reason))
                    {
                        throw new MedicalFeePaymentRouteException(
                            $"Jalur bayar hasil jasa '{sf.FeeNumber}' gagal ditentukan. Persetujuan periode dibatalkan seluruhnya; hubungi tim IT.");
                    }

                    sf.Status = MdfServiceFeeStatuses.Approved;
                    sf.ApprovedBy = userId;
                    sf.ApprovedAt = now;
                    sf.RowVersion = Guid.NewGuid();
                    sf.UpdateBy = userId;
                    sf.UpdateDateTime = now;
                    route.ApplyTo(sf, now);

                    // MDF-DES-023, MDF-VAL-1.2 9.3: hanya jalur FINANCE_AP yang diserahkan ke Finance.
                    // PAYROLL dan HELD tetap Approved tanpa baris penyerahan; Payroll mengambilnya sendiri (PRL-DEC-53).
                    if (route.PaymentRoute != MdfPaymentRoutes.FinanceAp)
                    {
                        continue;
                    }

                    // MDF-DES-018, T-71, T-78, MDF-STATE-1.0 §1 & §2:
                    // Penyerahan ke Finance dibuat di transaksi yang sama persis dengan persetujuan periode.
                    // Nilai penyerahan adalah nilai kotor (GrossAmount = FinalAmount, MF-DEC-005, T-72).
                    // ServiceFee status otomatis bertransisi Approved -> HandedOff.
                    var handoff = new MdfFinanceHandoff
                    {
                        Id = Guid.NewGuid(),
                        ServiceFeeId = sf.Id,
                        HandoffKey = Guid.NewGuid(),
                        PayeeType = sf.PayeeType,
                        PayeeReferenceId = sf.PayeeReferenceId,
                        PeriodCode = period.PeriodCode,
                        GrossAmount = sf.FinalAmount,
                        Status = MdfFinanceHandoffStatuses.Created,
                        CorrelationId = Guid.NewGuid(),
                        CausationId = period.Id,
                        RowVersion = Guid.NewGuid(),
                        CreateBy = userId,
                        CreateDateTime = now
                    };
                    _dbContext.MdfFinanceHandoffs.Add(handoff);
                    sf.Status = MdfServiceFeeStatuses.HandedOff;
                }

                // Update periode ke Approved
                period.Status = MdfFeePeriodStatuses.Approved;
                period.ApprovedBy = userId;
                period.ApprovedAt = now;
                period.RowVersion = Guid.NewGuid();
                period.UpdateBy = userId;
                period.UpdateDateTime = now;

                await _dbContext.SaveChangesAsync(ct);
                await tx.CommitAsync(ct);

                _logger.LogInformation(
                    "Periode kalkulasi '{PeriodCode}' (ID: {PeriodId}) disetujui oleh user '{UserId}'. Jalur: FINANCE_AP {FinanceApCount}, PAYROLL {PayrollCount}, HELD {HeldCount}.",
                    period.PeriodCode, period.Id, userId,
                    fees.Count(f => f.PaymentRoute == MdfPaymentRoutes.FinanceAp),
                    fees.Count(f => f.PaymentRoute == MdfPaymentRoutes.Payroll),
                    fees.Count(f => f.PaymentRoute == MdfPaymentRoutes.Held));

                return await GetByIdAsync(id, ct);
            }
            catch
            {
                await tx.RollbackAsync(ct);
                throw;
            }
        }

        /// <summary>
        /// Menutup periode kalkulasi: Approved -> Closed (MDF-DES-016, MDF-STATE-1.0 §1).
        /// Memvalidasi bahwa tidak ada layanan unresolved berstatus Open (MDF_PERIOD_HAS_UNRESOLVED).
        /// Setelah Closed, angka terkunci permanen dan tidak dapat dibuka kembali.
        /// </summary>
        public async Task<FeePeriodDetailResponse> ClosePeriodAsync(
            Guid id,
            CloseFeePeriodRequest request,
            Guid userId,
            CancellationToken ct = default)
        {
            var period = await _dbContext.MdfFeePeriods
                .FirstOrDefaultAsync(p => p.Id == id && !p.IsDelete, ct);

            if (period == null)
            {
                throw new KeyNotFoundException($"Periode perhitungan dengan ID '{id}' tidak ditemukan.");
            }

            if (period.Status != MdfFeePeriodStatuses.Approved)
            {
                throw new InvalidOperationException($"Periode berstatus '{period.Status}' tidak dapat ditutup. Hanya periode berstatus 'Approved' yang dapat ditutup.");
            }

            // Validasi Penutupan Periode: Tidak boleh ada MdfUnresolvedService berstatus Open (MDF-DES-016)
            var openUnresolvedCount = await _dbContext.MdfUnresolvedServices
                .CountAsync(u => u.PeriodId == id && !u.IsDelete && u.Status == MdfUnresolvedStatuses.Open, ct);

            if (openUnresolvedCount > 0)
            {
                throw new InvalidOperationException($"Periode tidak dapat ditutup: {openUnresolvedCount} layanan belum dapat dihitung jasanya (MDF_PERIOD_HAS_UNRESOLVED). Selesaikan atau diskualifikasi layanan terlebih dahulu.");
            }

            if (request.ExpectedRowVersion.HasValue && period.RowVersion != request.ExpectedRowVersion.Value)
            {
                throw new DbUpdateConcurrencyException("Data periode telah diperbarui oleh pengguna lain. Silakan muat ulang halaman.");
            }

            var now = DateTime.UtcNow;
            period.Status = MdfFeePeriodStatuses.Closed;
            period.ClosedBy = userId;
            period.ClosedAt = now;
            period.RowVersion = Guid.NewGuid();
            period.UpdateBy = userId;
            period.UpdateDateTime = now;

            await _dbContext.SaveChangesAsync(ct);

            _logger.LogInformation("Periode kalkulasi '{PeriodCode}' (ID: {PeriodId}) berhasil ditutup secara permanen oleh user '{UserId}'.",
                period.PeriodCode, period.Id, userId);

            return await GetByIdAsync(id, ct);
        }

        // =========================================================================
        // Hasil Jasa Medis (MdfServiceFee) — MDF-API-1.0 §5, MDF-STATE-1.0 §2, MDF-VAL-1.0 §4.7
        // =========================================================================

        /// <summary>
        /// Mengambil konfigurasi metadata filter, opsi pengurutan, dan opsi status untuk daftar hasil jasa medis.
        /// </summary>
        public ServiceFeeFilterMetadataResponse GetServiceFeeFilterMetadata()
        {
            return new ServiceFeeFilterMetadataResponse
            {
                DefaultFilter = new ServiceFeeDefaultFilterResponse
                {
                    SortBy = "GrossAmount",
                    SortDirection = "desc",
                    PageNumber = 1,
                    PageSize = 25
                },
                SortOptions = new List<ServiceFeeSortOptionResponse>
                {
                    new() { Value = "GrossAmount", Label = "Nilai Kotor Jasa" },
                    new() { Value = "FinalAmount", Label = "Nilai Akhir Jasa" },
                    new() { Value = "FeeNumber", Label = "Nomor Hasil Jasa" },
                    new() { Value = "Status", Label = "Status" },
                    new() { Value = "CalculatedAt", Label = "Tanggal Perhitungan" }
                },
                SortDirections = new List<string> { "asc", "desc" },
                PageSizeOptions = new List<int> { 10, 25, 50, 100 },
                StatusOptions = new List<string>
                {
                    MdfServiceFeeStatuses.Calculated,
                    MdfServiceFeeStatuses.Verified,
                    MdfServiceFeeStatuses.Approved,
                    MdfServiceFeeStatuses.HandedOff
                },
                PayeeTypeOptions = new List<string>
                {
                    MdfPayeeTypes.Doctor,
                    MdfPayeeTypes.Workforce
                },
                ResetButtonLabel = "Reset"
            };
        }

        /// <summary>
        /// Mengambil daftar hasil perhitungan jasa medis (MdfServiceFee) terpaginasi dengan filter periodId, payeeType, status, dan pencarian.
        /// Nama penerima jasa diperkaya secara polimorfik dari master data (MstDoctor atau MstWorkforceProfile).
        /// </summary>
        public async Task<PagedResult<ServiceFeeHeaderResponse>> GetServiceFeesPagedAsync(
            ServiceFeePagedQuery query,
            MedicalFeeActorContext? actorContext = null,
            CancellationToken ct = default)
        {
            Guid? effectivePayeeRefId = query.PayeeReferenceId;
            if (MedicalFeeDataRestrictionPolicy.ApplyListFilter(actorContext, ref effectivePayeeRefId, out bool shouldReturnEmpty))
            {
                if (shouldReturnEmpty)
                {
                    return new PagedResult<ServiceFeeHeaderResponse>
                    {
                        PageNumber = query.PageNumber <= 0 ? 1 : query.PageNumber,
                        PageSize = query.PageSize <= 0 ? 25 : query.PageSize,
                        TotalData = 0,
                        TotalPage = 0,
                        Items = new List<ServiceFeeHeaderResponse>()
                    };
                }
            }

            var q = _dbContext.MdfServiceFees
                .AsNoTracking()
                .Include(sf => sf.Period)
                .Where(sf => !sf.IsDelete);

            if (query.PeriodId.HasValue)
            {
                q = q.Where(sf => sf.PeriodId == query.PeriodId.Value);
            }

            if (!string.IsNullOrWhiteSpace(query.PayeeType))
            {
                q = q.Where(sf => sf.PayeeType == query.PayeeType.Trim());
            }

            if (effectivePayeeRefId.HasValue)
            {
                q = q.Where(sf => sf.PayeeReferenceId == effectivePayeeRefId.Value);
            }

            if (!string.IsNullOrWhiteSpace(query.Status))
            {
                q = q.Where(sf => sf.Status == query.Status.Trim());
            }

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                // Dicari pada nomor jasa dan nama penerima. Sumber nama sama dengan EnrichPayeeNamesAsync,
                // sehingga yang tampil di daftar juga yang bisa ditemukan.
                var term = $"%{query.Search.Trim()}%";
                var matchingDoctorIds = _dbContext.MstDoctors
                    .Where(d => EF.Functions.ILike(d.FullName, term))
                    .Select(d => d.Id);
                var matchingWorkforceIds = _dbContext.MstWorkforceProfiles
                    .Where(w => EF.Functions.ILike(w.DisplayName, term))
                    .Select(w => w.Id);

                q = q.Where(sf => EF.Functions.ILike(sf.FeeNumber, term)
                    || (sf.PayeeType == MdfPayeeTypes.Doctor && matchingDoctorIds.Contains(sf.PayeeReferenceId))
                    || (sf.PayeeType == MdfPayeeTypes.Workforce && matchingWorkforceIds.Contains(sf.PayeeReferenceId)));
            }

            var totalItems = await q.CountAsync(ct);

            var pageNumber = query.PageNumber <= 0 ? 1 : query.PageNumber;
            var pageSize = query.PageSize <= 0 ? 25 : query.PageSize;

            bool isAsc = string.Equals(query.SortDirection, "asc", StringComparison.OrdinalIgnoreCase);
            q = (query.SortBy?.ToLowerInvariant(), isAsc) switch
            {
                ("feenumber", true) => q.OrderBy(sf => sf.FeeNumber),
                ("feenumber", false) => q.OrderByDescending(sf => sf.FeeNumber),
                ("finalamount", true) => q.OrderBy(sf => sf.FinalAmount),
                ("finalamount", false) => q.OrderByDescending(sf => sf.FinalAmount),
                ("status", true) => q.OrderBy(sf => sf.Status),
                ("status", false) => q.OrderByDescending(sf => sf.Status),
                ("calculatedat", true) => q.OrderBy(sf => sf.CalculatedAt),
                ("calculatedat", false) => q.OrderByDescending(sf => sf.CalculatedAt),
                ("grossamount", true) => q.OrderBy(sf => sf.GrossAmount),
                _ => q.OrderByDescending(sf => sf.GrossAmount)
            };

            var items = await q
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(sf => new ServiceFeeHeaderResponse
                {
                    Id = sf.Id,
                    FeeNumber = sf.FeeNumber,
                    PeriodId = sf.PeriodId,
                    PeriodCode = sf.Period != null ? sf.Period.PeriodCode : string.Empty,
                    PayeeType = sf.PayeeType,
                    PayeeReferenceId = sf.PayeeReferenceId,
                    PayeeName = string.Empty,
                    GrossAmount = sf.GrossAmount,
                    AdjustmentAmount = sf.AdjustmentAmount,
                    FinalAmount = sf.FinalAmount,
                    Status = sf.Status,
                    CalculatedAt = sf.CalculatedAt,
                    VerifiedAt = sf.VerifiedAt,
                    VerifiedBy = sf.VerifiedBy,
                    ApprovedAt = sf.ApprovedAt,
                    ApprovedBy = sf.ApprovedBy,
                    DetailCount = _dbContext.MdfServiceFeeDetails.Count(d => d.ServiceFeeId == sf.Id && !d.IsDelete),
                    AdjustmentCount = _dbContext.MdfServiceFeeAdjustments.Count(a => a.ServiceFeeId == sf.Id && !a.IsDelete),
                    PaymentRoute = sf.PaymentRoute,
                    PaymentRouteReason = sf.PaymentRouteReason,
                    RowVersion = sf.RowVersion
                })
                .ToListAsync(ct);

            await EnrichPayeeNamesAsync(items, ct);
            await EnrichPaymentRoutesAsync(items, ct);

            return new PagedResult<ServiceFeeHeaderResponse>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalData = totalItems,
                TotalPage = (int)Math.Ceiling(totalItems / (double)pageSize),
                Items = items
            };
        }

        /// <summary>
        /// Mengambil rincian header satu hasil jasa medis berdasarkan ID.
        /// </summary>
        public Task<ServiceFeeHeaderResponse> GetServiceFeeByIdAsync(
            Guid id,
            CancellationToken ct)
            => GetServiceFeeByIdAsync(id, null, ct);

        public async Task<ServiceFeeHeaderResponse> GetServiceFeeByIdAsync(
            Guid id,
            MedicalFeeActorContext? actorContext = null,
            CancellationToken ct = default)
        {
            var sf = await _dbContext.MdfServiceFees
                .AsNoTracking()
                .Include(f => f.Period)
                .FirstOrDefaultAsync(f => f.Id == id && !f.IsDelete, ct);

            if (sf == null)
            {
                throw new KeyNotFoundException($"Hasil jasa medis dengan ID '{id}' tidak ditemukan.");
            }

            // BE-MDF-017 / T-82: Pembatasan data tenaga medis di lapis service (404 jika bukan miliknya)
            MedicalFeeDataRestrictionPolicy.AssertCanAccessServiceFee(actorContext, sf.PayeeReferenceId, id);

            var response = new ServiceFeeHeaderResponse
            {
                Id = sf.Id,
                FeeNumber = sf.FeeNumber,
                PeriodId = sf.PeriodId,
                PeriodCode = sf.Period != null ? sf.Period.PeriodCode : string.Empty,
                PayeeType = sf.PayeeType,
                PayeeReferenceId = sf.PayeeReferenceId,
                PayeeName = string.Empty,
                GrossAmount = sf.GrossAmount,
                AdjustmentAmount = sf.AdjustmentAmount,
                FinalAmount = sf.FinalAmount,
                Status = sf.Status,
                CalculatedAt = sf.CalculatedAt,
                VerifiedAt = sf.VerifiedAt,
                VerifiedBy = sf.VerifiedBy,
                ApprovedAt = sf.ApprovedAt,
                ApprovedBy = sf.ApprovedBy,
                DetailCount = await _dbContext.MdfServiceFeeDetails.CountAsync(d => d.ServiceFeeId == sf.Id && !d.IsDelete, ct),
                AdjustmentCount = await _dbContext.MdfServiceFeeAdjustments.CountAsync(a => a.ServiceFeeId == sf.Id && !a.IsDelete, ct),
                PaymentRoute = sf.PaymentRoute,
                PaymentRouteReason = sf.PaymentRouteReason,
                RowVersion = sf.RowVersion
            };

            var list = new List<ServiceFeeHeaderResponse> { response };
            await EnrichPayeeNamesAsync(list, ct);
            await EnrichPaymentRoutesAsync(list, ct);
            return response;
        }

        /// <summary>
        /// Mengambil rincian per layanan/tindakan (MdfServiceFeeDetail) untuk satu hasil jasa medis.
        /// Menjawab pertanyaan audit "Dari mana angkanya" (MDF-API-1.0 §5, MDF-DES-010).
        /// </summary>
        public async Task<List<ServiceFeeDetailBreakdownResponse>> GetServiceFeeDetailsAsync(
            Guid serviceFeeId,
            MedicalFeeActorContext? actorContext = null,
            CancellationToken ct = default)
        {
            var sf = await _dbContext.MdfServiceFees
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == serviceFeeId && !s.IsDelete, ct);

            if (sf == null)
            {
                throw new KeyNotFoundException($"Hasil jasa medis dengan ID '{serviceFeeId}' tidak ditemukan.");
            }

            // BE-MDF-017 / T-82: Pembatasan data tenaga medis di lapis service (404 jika bukan miliknya)
            MedicalFeeDataRestrictionPolicy.AssertCanAccessServiceFee(actorContext, sf.PayeeReferenceId, serviceFeeId);

            var details = await _dbContext.MdfServiceFeeDetails
                .AsNoTracking()
                .Include(d => d.Tariff)
                .Include(d => d.Role)
                .Include(d => d.SharingRule)
                    .ThenInclude(r => r!.Agreement)
                .Where(d => d.ServiceFeeId == serviceFeeId && !d.IsDelete)
                .OrderBy(d => d.ServiceDate)
                .ThenBy(d => d.SourceDetailId)
                .Select(d => new ServiceFeeDetailBreakdownResponse
                {
                    Id = d.Id,
                    ServiceFeeId = d.ServiceFeeId,
                    SourceDomain = d.SourceDomain,
                    SourceDetailId = d.SourceDetailId,
                    InvoiceItemId = d.InvoiceItemId,
                    ServiceDate = d.ServiceDate,
                    TariffId = d.TariffId,
                    TariffName = d.Tariff != null ? d.Tariff.TariffName : null,
                    RoleId = d.RoleId,
                    RoleCode = d.Role != null ? d.Role.RoleCode : string.Empty,
                    RoleName = d.Role != null ? d.Role.RoleName : null,
                    BaseAmount = d.BaseAmount,
                    SharingPercentage = d.SharingPercentage,
                    CalculatedAmount = d.CalculatedAmount,
                    DoctorServiceGrossAmount = d.DoctorServiceGrossAmount,
                    DoctorDiscountAmount = d.DoctorDiscountAmount,
                    DoctorServiceNote = d.DoctorServiceNote,
                    SharingRuleId = d.SharingRuleId,
                    AgreementNumber = d.SharingRule != null && d.SharingRule.Agreement != null ? d.SharingRule.Agreement.AgreementNumber : string.Empty,
                    SharingBaseType = d.SharingBaseType,
                    SharingBaseLabel = MdfSharingBaseTypes.Label(d.SharingBaseType),
                    RuleEffectiveStart = d.SharingRule != null ? d.SharingRule.EffectiveStart : (DateOnly?)null,
                    RuleEffectiveEnd = d.SharingRule != null ? d.SharingRule.EffectiveEnd : null
                })
                .ToListAsync(ct);

            // MDF-BE-06: dasar harga + tanggal bisnis invoice, dibaca dari snapshot Billing tanpa menghitung ulang.
            var bases = await MedicalFeeDetailBasisReader.ReadAsync(
                _dbContext,
                details.Where(d => d.InvoiceItemId.HasValue).Select(d => d.InvoiceItemId!.Value).ToList(),
                ct);
            foreach (var detail in details)
            {
                if (detail.InvoiceItemId.HasValue && bases.TryGetValue(detail.InvoiceItemId.Value, out var basis))
                {
                    detail.Basis = basis;
                }
            }

            // Penerima jasa yang dibatasi hanya melihat jenis penjamin dan alasan cakupan; nama penjamin, harga kontrak,
            // serta nominal tagihan pasien hanya untuk petugas. Tanpa konteks pemanggil diperlakukan sebagai dibatasi.
            var traces = await _insuranceTraceReader.ReadAsync(
                details.Where(d => d.InvoiceItemId.HasValue).Select(d => d.InvoiceItemId!.Value).ToList(),
                includeRestricted: actorContext?.IsUnrestricted == true,
                ct);

            foreach (var detail in details)
            {
                detail.Insurance = detail.InvoiceItemId.HasValue && traces.TryGetValue(detail.InvoiceItemId.Value, out var trace)
                    ? trace
                    : new MedicalFeeInsuranceTraceResponse();
            }

            return details;
        }

        /// <summary>
        /// Memverifikasi satu hasil jasa medis: Calculated -> Verified (MDF-STATE-1.0 §2, MDF-VAL-1.0 §4.7).
        /// </summary>
        public async Task<ServiceFeeHeaderResponse> VerifyServiceFeeAsync(
            Guid id,
            VerifyServiceFeeRequest request,
            Guid userId,
            CancellationToken ct = default)
        {
            var sf = await _dbContext.MdfServiceFees
                .Include(f => f.Period)
                .FirstOrDefaultAsync(f => f.Id == id && !f.IsDelete, ct);

            if (sf == null)
            {
                throw new KeyNotFoundException($"Hasil jasa medis dengan ID '{id}' tidak ditemukan.");
            }

            if (sf.Period != null && sf.Period.Status == MdfFeePeriodStatuses.Closed)
            {
                throw new InvalidOperationException("Periode kalkulasi sudah ditutup secara permanen (Closed). Hasil jasa tidak dapat diverifikasi (MDF-VAL-1.0 §4.11, T-52).");
            }

            if (sf.Status != MdfServiceFeeStatuses.Calculated)
            {
                throw new InvalidOperationException($"Hasil jasa berstatus '{sf.Status}' tidak dapat diverifikasi. Hanya hasil jasa berstatus 'Calculated' yang dapat diverifikasi (MDF-STATE-1.0 §2).");
            }

            if (request.ExpectedRowVersion.HasValue && sf.RowVersion != request.ExpectedRowVersion.Value)
            {
                throw new DbUpdateConcurrencyException("Data hasil jasa telah diperbarui oleh pengguna lain. Silakan muat ulang halaman.");
            }

            // Gerbang ACC dokter per penerima (sanggahan terbuka / belum ACC / versi berubah).
            await _doctorReviewService.EnsurePayeeGateAsync(sf.PeriodId, sf.PayeeType, sf.PayeeReferenceId, ct);

            var now = DateTime.UtcNow;
            sf.Status = MdfServiceFeeStatuses.Verified;
            sf.VerifiedBy = userId;
            sf.VerifiedAt = now;
            sf.RowVersion = Guid.NewGuid();
            sf.UpdateBy = userId;
            sf.UpdateDateTime = now;

            await _dbContext.SaveChangesAsync(ct);

            _logger.LogInformation("Hasil jasa '{FeeNumber}' (ID: {FeeId}) berhasil diverifikasi oleh user '{UserId}'.",
                sf.FeeNumber, sf.Id, userId);

            return await GetServiceFeeByIdAsync(id, ct: ct);
        }

        /// <summary>
        /// Mengembalikan status satu hasil jasa medis: Verified -> Calculated (MDF-STATE-1.0 §2).
        /// Jika periode induk berstatus Verified, status periode otomatis diturunkan kembali ke Calculated (MDF-VAL-1.0 §4.7).
        /// </summary>
        public async Task<ServiceFeeHeaderResponse> ReturnServiceFeeAsync(
            Guid id,
            ReturnServiceFeeRequest request,
            Guid userId,
            CancellationToken ct = default)
        {
            var sf = await _dbContext.MdfServiceFees
                .Include(f => f.Period)
                .FirstOrDefaultAsync(f => f.Id == id && !f.IsDelete, ct);

            if (sf == null)
            {
                throw new KeyNotFoundException($"Hasil jasa medis dengan ID '{id}' tidak ditemukan.");
            }

            if (sf.Period != null && (sf.Period.Status == MdfFeePeriodStatuses.Closed || sf.Period.Status == MdfFeePeriodStatuses.Approved))
            {
                throw new InvalidOperationException($"Periode kalkulasi berstatus '{sf.Period.Status}'. Hasil jasa tidak dapat dikembalikan ke status Calculated (MDF-VAL-1.0 §4.11, §6.4).");
            }

            if (sf.Status != MdfServiceFeeStatuses.Verified)
            {
                throw new InvalidOperationException($"Hasil jasa berstatus '{sf.Status}' tidak dapat dikembalikan. Hanya hasil jasa berstatus 'Verified' yang dapat dikembalikan ke 'Calculated' (MDF-STATE-1.0 §2).");
            }

            if (request.ExpectedRowVersion.HasValue && sf.RowVersion != request.ExpectedRowVersion.Value)
            {
                throw new DbUpdateConcurrencyException("Data hasil jasa telah diperbarui oleh pengguna lain. Silakan muat ulang halaman.");
            }

            var now = DateTime.UtcNow;
            sf.Status = MdfServiceFeeStatuses.Calculated;
            sf.VerifiedBy = null;
            sf.VerifiedAt = null;
            sf.RowVersion = Guid.NewGuid();
            sf.UpdateBy = userId;
            sf.UpdateDateTime = now;

            // Jika periode induk sudah berstatus Verified, kembalikan status periode ke Calculated karena ada item yang kembali ke Calculated (MDF-VAL-1.0 §4.7)
            if (sf.Period != null && sf.Period.Status == MdfFeePeriodStatuses.Verified)
            {
                sf.Period.Status = MdfFeePeriodStatuses.Calculated;
                sf.Period.VerifiedBy = null;
                sf.Period.VerifiedAt = null;
                sf.Period.RowVersion = Guid.NewGuid();
                sf.Period.UpdateBy = userId;
                sf.Period.UpdateDateTime = now;
            }

            await _dbContext.SaveChangesAsync(ct);

            _logger.LogInformation("Hasil jasa '{FeeNumber}' (ID: {FeeId}) dikembalikan ke status Calculated oleh user '{UserId}'. Alasan: {Reason}",
                sf.FeeNumber, sf.Id, userId, request.Reason);

            return await GetServiceFeeByIdAsync(id, ct: ct);
        }

        /// <summary>
        /// Melakukan verifikasi massal terhadap seluruh hasil jasa medis berstatus 'Calculated' pada satu periode.
        /// </summary>
        public async Task<BatchVerifyResultResponse> BatchVerifyServiceFeesAsync(
            Guid periodId,
            Guid userId,
            CancellationToken ct = default)
        {
            var period = await _dbContext.MdfFeePeriods
                .FirstOrDefaultAsync(p => p.Id == periodId && !p.IsDelete, ct);

            if (period == null)
            {
                throw new KeyNotFoundException($"Periode perhitungan dengan ID '{periodId}' tidak ditemukan.");
            }

            if (period.Status == MdfFeePeriodStatuses.Closed || period.Status == MdfFeePeriodStatuses.Approved)
            {
                throw new InvalidOperationException($"Periode berstatus '{period.Status}'. Hasil jasa tidak dapat diverifikasi (MDF-VAL-1.0 §4.11).");
            }

            var fees = await _dbContext.MdfServiceFees
                .Where(sf => sf.PeriodId == periodId && !sf.IsDelete)
                .ToListAsync(ct);

            // Penerima yang tertahan ACC dokter/sanggahan dilewati (bukan menggagalkan seluruh batch) dan dilaporkan jumlahnya.
            var blockedPayees = await _doctorReviewService.GetBlockedPayeesAsync(periodId, ct);

            var now = DateTime.UtcNow;
            int verifiedCount = 0;
            int alreadyVerifiedCount = 0;
            int blockedCount = 0;

            foreach (var sf in fees)
            {
                if (sf.Status == MdfServiceFeeStatuses.Calculated && blockedPayees.Contains((sf.PayeeType, sf.PayeeReferenceId)))
                {
                    blockedCount++;
                    continue;
                }

                if (sf.Status == MdfServiceFeeStatuses.Calculated)
                {
                    sf.Status = MdfServiceFeeStatuses.Verified;
                    sf.VerifiedBy = userId;
                    sf.VerifiedAt = now;
                    sf.RowVersion = Guid.NewGuid();
                    sf.UpdateBy = userId;
                    sf.UpdateDateTime = now;
                    verifiedCount++;
                }
                else if (sf.Status == MdfServiceFeeStatuses.Verified || sf.Status == MdfServiceFeeStatuses.Approved)
                {
                    alreadyVerifiedCount++;
                }
            }

            if (verifiedCount > 0)
            {
                await _dbContext.SaveChangesAsync(ct);
            }

            _logger.LogInformation("Batch verifikasi periode '{PeriodCode}': {VerifiedCount} hasil jasa diverifikasi, {AlreadyVerified} sudah terverifikasi sebelumnya.",
                period.PeriodCode, verifiedCount, alreadyVerifiedCount);

            return new BatchVerifyResultResponse
            {
                PeriodId = periodId,
                TotalFees = fees.Count,
                VerifiedCount = verifiedCount,
                AlreadyVerifiedCount = alreadyVerifiedCount,
                BlockedCount = blockedCount
            };
        }

        /// <summary>
        /// Memperkaya nama penerima jasa secara polimorfik dari tabel MstDoctors atau MstWorkforceProfiles.
        /// </summary>
        private async Task EnrichPayeeNamesAsync(List<ServiceFeeHeaderResponse> items, CancellationToken ct)
        {
            if (items == null || items.Count == 0)
                return;

            var doctorIds = items
                .Where(i => i.PayeeType == MdfPayeeTypes.Doctor)
                .Select(i => i.PayeeReferenceId)
                .Distinct()
                .ToList();

            var workforceIds = items
                .Where(i => i.PayeeType == MdfPayeeTypes.Workforce)
                .Select(i => i.PayeeReferenceId)
                .Distinct()
                .ToList();

            Dictionary<Guid, string> doctorNames = new();
            if (doctorIds.Count > 0)
            {
                doctorNames = await _dbContext.MstDoctors
                    .AsNoTracking()
                    .Where(d => doctorIds.Contains(d.Id))
                    .ToDictionaryAsync(d => d.Id, d => d.FullName, ct);
            }

            Dictionary<Guid, string> workforceNames = new();
            if (workforceIds.Count > 0)
            {
                workforceNames = await _dbContext.MstWorkforceProfiles
                    .AsNoTracking()
                    .Where(w => workforceIds.Contains(w.Id))
                    .ToDictionaryAsync(w => w.Id, w => w.DisplayName, ct);
            }

            foreach (var item in items)
            {
                if (item.PayeeType == MdfPayeeTypes.Doctor && doctorNames.TryGetValue(item.PayeeReferenceId, out var docName))
                {
                    item.PayeeName = docName;
                }
                else if (item.PayeeType == MdfPayeeTypes.Workforce && workforceNames.TryGetValue(item.PayeeReferenceId, out var wfName))
                {
                    item.PayeeName = wfName;
                }
                else
                {
                    item.PayeeName = "-";
                }
            }
        }

        /// <summary>
        /// Melengkapi label jalur bayar dan nomor payroll run yang memuat setiap hasil jasa (MDF-DES-027).
        /// Nomor run dibaca dari klaim Payroll (PrlPayrollVariableInput, SourceType = MdfServiceFee) secara baca-saja, dengan
        /// syarat klaim aktif yang sama persis dengan PayrollMedicalFeeIntakeService: tidak dihapus, bukan Cancelled/Rejected.
        /// </summary>
        private async Task EnrichPaymentRoutesAsync(List<ServiceFeeHeaderResponse> items, CancellationToken ct)
        {
            if (items == null || items.Count == 0)
                return;

            var feeIds = items.Select(i => i.Id).Distinct().ToList();
            var claims = await _dbContext.PrlPayrollVariableInputs
                .AsNoTracking()
                .Where(x => !x.IsDelete
                    && x.SourceType == PayrollVariableInputSources.MedicalServiceFee
                    && x.SourceId != null
                    && feeIds.Contains(x.SourceId.Value)
                    && x.InputStatus != PayrollClaimCancelledStatus
                    && x.InputStatus != PayrollClaimRejectedStatus
                    && x.PayrollRunEmployee != null
                    && x.PayrollRunEmployee.PayrollRun != null)
                .Select(x => new
                {
                    ServiceFeeId = x.SourceId!.Value,
                    x.CreateDateTime,
                    RunNumber = x.PayrollRunEmployee!.PayrollRun!.RunNumber
                })
                .ToListAsync(ct);

            // Indeks unik Payroll menjaga satu klaim aktif per hasil jasa; bila tetap ada lebih dari satu, pakai yang terbaru.
            var runNumbers = claims
                .GroupBy(c => c.ServiceFeeId)
                .ToDictionary(g => g.Key, g => g.OrderByDescending(c => c.CreateDateTime).First().RunNumber);

            foreach (var item in items)
            {
                item.PaymentRouteLabel = item.PaymentRoute is not null && MdfPaymentRoutes.Labels.TryGetValue(item.PaymentRoute, out var label)
                    ? label
                    : null;
                item.PayrollRunNumber = runNumbers.TryGetValue(item.Id, out var runNumber) && !string.IsNullOrWhiteSpace(runNumber)
                    ? runNumber
                    : null;
            }
        }
    }
}

