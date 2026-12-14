using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Enums;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Models;
using QuilvianSystemBackend.Areas.HealthServices.MedicalRecordManagement.Enums;
using QuilvianSystemBackend.Areas.HealthServices.MedicalRecordManagement.Services;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Services.Logging;
using System.Security.Claims;

namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Services
{
    /// <summary>
    /// Validasi, rilis, dan <i>Kembalikan ke penulis</i> atas <b>laporan</b> Patologi Anatomi
    /// (<c>S4e</c>, <c>BE-LAB-109</c>; <c>LAB-API-v1</c> <c>r52</c> 47; BR-160).
    ///
    /// <para>
    /// <b>Satuannya laporan per pesanan</b> (<c>INV-82</c>). Lapis jabatan — aksi <c>Validate</c>,
    /// <c>Release</c>, <c>Return</c> pada <c>LabExaminationResult</c> — ditegakkan filter hak akses;
    /// lapis orang — kode PA pada kredensial Human Resource — ditegakkan di sini lewat
    /// <see cref="LabClinicalPrivilegeResolver"/>, sama dengan PK/Mikro.
    /// </para>
    ///
    /// <para>
    /// <b>Empat mata PA berbeda dari PK/Mikro</b> (<c>LAB-DEC-174</c>, <c>LAB-DEC-319</c>): penulis
    /// (yang memfinalkan) <b>boleh</b> memvalidasi tanpa penanda; perilis wajib bukan penulis dan
    /// bukan pemvalidasi, <b>tanpa</b> jalur pengecualian (<c>INV-83</c>).
    /// </para>
    ///
    /// <para>
    /// <b>Rilis = rilis seluruh pemeriksaan terhitung pesanan</b> (<c>INV-87</c>): kolom validasi
    /// dan rilis laporan disalin ke setiap pemeriksaan yang tidak batal dan tidak gugur, beserta
    /// satu riwayat per pemeriksaan dan satu dokumen rekam medis — satu <c>SaveChangesAsync</c>.
    /// </para>
    /// </summary>
    public class LabPathologyReportSignOffService
    {
        private const string LogCategory = "HealthServices.LaboratoryManagement";

        internal const string ConcurrencyMessage =
            "Laporan ini baru saja diubah orang lain. Muat ulang lalu coba lagi.";

        private readonly ApplicationDbContext _dbContext;
        private readonly LabClinicalPrivilegeResolver _privilegeResolver;
        private readonly ClinicalDocumentIntegrityService _integrityService;
        private readonly LabPathologyReportService _reportService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly LoggerService _loggerService;
        private readonly LabCriticalEventOpener _criticalEventOpener;

        public LabPathologyReportSignOffService(
            ApplicationDbContext dbContext,
            LabClinicalPrivilegeResolver privilegeResolver,
            ClinicalDocumentIntegrityService integrityService,
            LabPathologyReportService reportService,
            IHttpContextAccessor httpContextAccessor,
            LoggerService loggerService,
            LabCriticalEventOpener criticalEventOpener)
        {
            _dbContext = dbContext;
            _privilegeResolver = privilegeResolver;
            _integrityService = integrityService;
            _reportService = reportService;
            _httpContextAccessor = httpContextAccessor;
            _loggerService = loggerService;
            _criticalEventOpener = criticalEventOpener;
        }

        // =================================================================
        // Validasi
        // =================================================================

        /// <summary>
        /// <c>POST …/pathology-report/validate</c>. Urutan 36.5: pesanan PA tidak batal → laporan
        /// Final (<c>VAL-183</c>) → belum divalidasi (<c>VAL-125</c>) → belum dirilis
        /// (<c>VAL-133</c>) → lapis orang <c>LAB-VAL-PA</c> (<c>VAL-128</c>) → tulis.
        /// </summary>
        public async Task<LabPathologyReportResponse> ValidateAsync(
            Guid labOrderId,
            CancellationToken cancellationToken = default)
        {
            var order = await ResolveOrderAsync(labOrderId, cancellationToken);
            var report = await FindReportAsync(labOrderId, cancellationToken);

            // VAL-183.
            if (report is null || report.FinalizedAt is null)
            {
                throw new LabPathologyReportValidationException(
                    "Laporan ini belum diselesaikan penulisnya, jadi belum dapat divalidasi.");
            }

            if (report.ReleasedAt is not null)
            {
                throw new LabPathologyReportConflictException("Laporan ini sudah dirilis.");
            }

            // VAL-125.
            if (report.ValidatedAt is not null)
            {
                throw new LabPathologyReportConflictException("Laporan ini sudah divalidasi.");
            }

            // VAL-128 — lapis orang. Penulis BOLEH memvalidasi (LAB-DEC-319); tidak ada
            // pemeriksaan "merangkap" dan tidak ada penanda pengecualian (INV-84).
            var actorUserId = GetCurrentUserId();
            var now = DateTime.UtcNow;
            var privilege = await EnsureAppointedAsync(actorUserId, LabPrivilegeKind.Validation, now, cancellationToken);

            var acting = await _privilegeResolver.ResolveActingPositionAsync(
                actorUserId, LabPrivilegeKind.Validation, cancellationToken);

            report.ValidatedAt = now;
            report.ValidatedByUserId = NullIfEmpty(actorUserId);
            report.ValidatedByPositionId = acting?.PositionId;
            report.ValidatedByPositionNameSnapshot = acting?.PositionName;
            report.ValidatedByPrivilegeId = privilege.PrivilegeId;
            report.UpdateDateTime = now;
            report.UpdateBy = actorUserId;
            report.Version += 1;

            AddOrderHistory(order, "PathologyReport.Validate", "Final", "Validated", null, null, actorUserId, now);

            await SaveAsync(cancellationToken);

            await _loggerService.AuditAsync(
                LogCategory,
                "LabPathologyReport.Validate",
                $"Laporan Patologi Anatomi divalidasi — laporan {report.Id}, pesanan {order.Id}.",
                new { ReportId = report.Id, LabOrderId = order.Id, ValidatedAt = now });

            return await _reportService.GetReportAsync(labOrderId, cancellationToken);
        }

        // =================================================================
        // Rilis
        // =================================================================

        /// <summary>
        /// <c>POST …/pathology-report/release</c>. Urutan 36.5: pesanan → body tanpa pengecualian
        /// (<c>VAL-184</c>) → tervalidasi (<c>VAL-133</c>) → penulis tercatat (<c>VAL-185</c>) →
        /// lapis orang <c>LAB-REL-PA</c> → empat mata ketat (<c>VAL-186</c>) → rekam medis
        /// (<c>VAL-137</c>) → stempel + tulis dalam satu transaksi.
        /// </summary>
        public async Task<LabPathologyReportResponse> ReleaseAsync(
            Guid labOrderId,
            LabResultSignOffRequest? request,
            string? deviceInfo,
            string? ipAddress,
            CancellationToken cancellationToken = default)
        {
            var order = await ResolveOrderAsync(labOrderId, cancellationToken);

            // VAL-184 — PA tidak punya jalur pengecualian; penanda tidak boleh pernah tercatat.
            if (request?.ExceptionReasonId is not null || !string.IsNullOrWhiteSpace(request?.ExceptionNote))
            {
                throw new LabPathologyReportValidationException(
                    "Rilis laporan Patologi Anatomi tidak menerima alasan pengecualian.");
            }

            var report = await FindReportAsync(labOrderId, cancellationToken);

            // VAL-133 — belum divalidasi, lalu sudah dirilis.
            if (report is null || report.ValidatedAt is null)
            {
                throw new LabPathologyReportValidationException(
                    "Laporan ini belum divalidasi, jadi belum dapat dirilis.");
            }

            if (report.ReleasedAt is not null)
            {
                throw new LabPathologyReportConflictException("Laporan ini sudah dirilis.");
            }

            // VAL-185 — tanpa penulis tercatat, "perilis bukan penulis" tidak dapat dibuktikan.
            if (report.FinalizedByUserId is null || report.FinalizedByUserId == Guid.Empty)
            {
                throw new LabPathologyReportValidationException(
                    "Penulis laporan ini tidak tercatat, sehingga perilis lain tidak dapat dipastikan. Minta penulis membuka kembali lalu menyelesaikan ulang laporannya.");
            }

            var actorUserId = GetCurrentUserId();
            var now = DateTime.UtcNow;
            var privilege = await EnsureAppointedAsync(actorUserId, LabPrivilegeKind.Release, now, cancellationToken);

            // VAL-186 — empat mata ketat (INV-83). Diperiksa sesudah lapis orang: dokter yang tidak
            // ditunjuk membaca sebab penunjukan, bukan sebab merangkap.
            if (actorUserId == report.FinalizedByUserId || actorUserId == report.ValidatedByUserId)
            {
                throw new LabPathologyReportValidationException(
                    "Laporan ini Anda tulis atau validasi sendiri; rilis harus oleh Sp.PA lain.");
            }

            var acting = await _privilegeResolver.ResolveActingPositionAsync(
                actorUserId, LabPrivilegeKind.Release, cancellationToken);

            var patientId = await _dbContext.RegPatientEncounters
                .AsNoTracking()
                .Where(x => x.Id == order.EncounterId)
                .Select(x => (Guid?)x.PatientId)
                .FirstOrDefaultAsync(cancellationToken);

            // INT-08 r8 — SEBELUM kolom rilis diubah. Gagal → VAL-137, laporan tetap tervalidasi.
            try
            {
                await _integrityService.RegisterSignedAsync(
                    ClinicalDocumentKind.PathologyAnatomyResult,
                    report.Id,
                    patientId ?? Guid.Empty,
                    order.EncounterId,
                    actorUserId,
                    deviceInfo,
                    ipAddress,
                    now,
                    cancellationToken);
            }
            catch (InvalidOperationException pendaftaranGagal)
            {
                throw new LabPathologyReportValidationException(
                    $"Laporan tidak dapat dirilis karena pendaftaran ke rekam medis gagal: {pendaftaranGagal.Message} Laporan tetap tervalidasi.");
            }

            report.ReleasedAt = now;
            report.ReleasedByUserId = NullIfEmpty(actorUserId);
            report.ReleasedByPositionId = acting?.PositionId;
            report.ReleasedByPositionNameSnapshot = acting?.PositionName;
            report.ReleasedByPrivilegeId = privilege.PrivilegeId;
            report.UpdateDateTime = now;
            report.UpdateBy = actorUserId;
            report.Version += 1;

            // INV-87 — stempel setiap pemeriksaan terhitung (tidak batal, tidak gugur). Yang sudah
            // dirilis tidak disentuh ulang.
            var examinations = await _dbContext.LabExaminations
                .Where(x => x.LabOrderId == order.Id &&
                            !x.IsDelete &&
                            x.ExaminationStatus != LabExaminationStatus.Voided &&
                            x.ExaminationStatus != LabExaminationStatus.Cancelled &&
                            x.ReleasedAt == null)
                .ToListAsync(cancellationToken);

            foreach (var examination in examinations)
            {
                examination.FinalizedAt ??= report.FinalizedAt;
                examination.FinalizedByUserId ??= report.FinalizedByUserId;
                examination.ValidatedAt = report.ValidatedAt;
                examination.ValidatedByUserId = report.ValidatedByUserId;
                examination.ValidatedByPositionId = report.ValidatedByPositionId;
                examination.ValidatedByPositionNameSnapshot = report.ValidatedByPositionNameSnapshot;
                examination.ValidatedByPrivilegeId = report.ValidatedByPrivilegeId;
                examination.ValidationExceptionReasonId = null;
                examination.ValidationExceptionReasonNameSnapshot = null;
                examination.ReleasedAt = now;
                examination.ReleasedByUserId = report.ReleasedByUserId;
                examination.ReleasedByPositionId = report.ReleasedByPositionId;
                examination.ReleasedByPositionNameSnapshot = report.ReleasedByPositionNameSnapshot;
                examination.ReleasedByPrivilegeId = report.ReleasedByPrivilegeId;
                examination.ReleaseExceptionReasonId = null;
                examination.ReleaseExceptionReasonNameSnapshot = null;
                examination.UpdateDateTime = now;
                examination.UpdateBy = actorUserId;
                examination.Version += 1;

                _dbContext.LabTransitionHistories.Add(new LabTransitionHistory
                {
                    LabOrderId = order.Id,
                    LabExaminationId = examination.Id,
                    EncounterId = order.EncounterId,
                    Scope = LabTransitionScope.LabExamination,
                    Action = "LabExamination.ReleaseByPathologyReport",
                    FromStatus = "Final",
                    ToStatus = "Released",
                    ActorUserId = actorUserId,
                    OccurredAt = now,
                    CorrelationId = report.Id,
                    CreateDateTime = now,
                    CreateBy = actorUserId
                });
            }

            AddOrderHistory(order, "PathologyReport.Release", "Validated", "Released", null, null, actorUserId, now);

            // S5 — laporan bertemuan Kritis membuka kejadian DI DALAM unit kerja rilis (INV-89,
            // AC-404). Pembuka tidak menyimpan sendiri.
            var kejadianKritis = await _criticalEventOpener.OpenForPathologyReportAsync(
                report, order, now, actorUserId, cancellationToken);

            await SaveAsync(cancellationToken);

            if (kejadianKritis is not null)
            {
                await _criticalEventOpener.AuditOpenedAsync(kejadianKritis);
            }

            await _loggerService.AuditAsync(
                LogCategory,
                "LabPathologyReport.Release",
                $"Laporan Patologi Anatomi dirilis — laporan {report.Id}, pesanan {order.Id}, {examinations.Count} pemeriksaan distempel.",
                new { ReportId = report.Id, LabOrderId = order.Id, ReleasedAt = now, StampedCount = examinations.Count });

            return await _reportService.GetReportAsync(labOrderId, cancellationToken);
        }

        // =================================================================
        // Kembalikan ke penulis
        // =================================================================

        /// <summary>
        /// <c>POST …/pathology-report/return</c>. Urutan 36.5: pesanan → tervalidasi
        /// (<c>VAL-134</c>) → belum dirilis (<c>VAL-182</c>) → lapis orang kode validasi ATAU rilis PA
        /// (<c>VAL-138</c>) → alasan (<c>VAL-135</c>) → laporan kembali Draft.
        /// </summary>
        public async Task<LabPathologyReportResponse> ReturnAsync(
            Guid labOrderId,
            LabResultReturnRequest? request,
            CancellationToken cancellationToken = default)
        {
            var order = await ResolveOrderAsync(labOrderId, cancellationToken);
            var report = await FindReportAsync(labOrderId, cancellationToken);

            // VAL-182 lebih dulu: laporan terrilis tidak pernah dapat dikembalikan.
            if (report?.ReleasedAt is not null)
            {
                throw new LabPathologyReportConflictException(
                    "Laporan yang sudah dirilis hanya dapat diubah lewat koreksi.");
            }

            // VAL-134.
            if (report is null || report.ValidatedAt is null)
            {
                throw new LabPathologyReportValidationException(
                    "Laporan ini belum divalidasi; penulis dapat membukanya kembali sendiri.");
            }

            // VAL-138 — kode validasi lebih dulu, lalu kode rilis.
            var actorUserId = GetCurrentUserId();
            var now = DateTime.UtcNow;

            var bolehValidasi = await _privilegeResolver.ResolveAsync(
                actorUserId, LabDiscipline.AnatomicalPathology, LabPrivilegeKind.Validation, now, cancellationToken);

            if (!bolehValidasi.IsGranted)
            {
                var bolehRilis = await _privilegeResolver.ResolveAsync(
                    actorUserId, LabDiscipline.AnatomicalPathology, LabPrivilegeKind.Release, now, cancellationToken);

                if (!bolehRilis.IsGranted)
                {
                    throw new LabExaminationForbiddenException(
                        "Anda bukan pemegang kewenangan validasi atau rilis Patologi Anatomi.");
                }
            }

            // VAL-135.
            if (request?.CorrectionReasonId is not Guid reasonId)
            {
                throw new LabPathologyReportValidationException("Alasan pengembalian wajib dipilih dari daftar.");
            }

            var reason = await _dbContext.LabResultCorrectionReasons
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == reasonId && !x.IsDelete && x.IsActive, cancellationToken);

            if (reason is null)
            {
                throw new LabPathologyReportValidationException("Alasan pengembalian wajib dipilih dari daftar.");
            }

            var note = string.IsNullOrWhiteSpace(request.Note) ? null : request.Note.Trim();

            if (reason.RequiresNote && note is null)
            {
                throw new LabPathologyReportValidationException("Alasan ini mewajibkan catatan.");
            }

            if (note is not null && note.Length > 500)
            {
                throw new LabPathologyReportValidationException("Catatan paling panjang 500 karakter.");
            }

            // Laporan kembali Draft: Final dan seluruh kolom validasi dikosongkan, ReopenCount tetap
            // (pola LAB-DEC-138). Riwayat validasi yang dibatalkan tetap terbaca dari riwayat.
            report.FinalizedAt = null;
            report.FinalizedByUserId = null;
            report.ValidatedAt = null;
            report.ValidatedByUserId = null;
            report.ValidatedByPositionId = null;
            report.ValidatedByPositionNameSnapshot = null;
            report.ValidatedByPrivilegeId = null;
            report.UpdateDateTime = now;
            report.UpdateBy = actorUserId;
            report.Version += 1;

            AddOrderHistory(order, "PathologyReport.Return", "Validated", "Draft", reason.ReasonCode, note, actorUserId, now);

            await SaveAsync(cancellationToken);

            await _loggerService.AuditAsync(
                LogCategory,
                "LabPathologyReport.Return",
                $"Laporan Patologi Anatomi tervalidasi dikembalikan kepada penulis sebelum dirilis — laporan {report.Id}, pesanan {order.Id}; alasan: {reason.ReasonCode}.",
                new { ReportId = report.Id, LabOrderId = order.Id, ReturnedAt = now, CorrectionReasonCode = reason.ReasonCode });

            return await _reportService.GetReportAsync(labOrderId, cancellationToken);
        }

        // =================================================================
        // Pembantu
        // =================================================================

        /// <summary><c>VAL-92</c> dan <c>VAL-127</c> — pesanan ada, berdisiplin PA, tidak batal.</summary>
        private async Task<LabOrder> ResolveOrderAsync(Guid labOrderId, CancellationToken cancellationToken)
        {
            var order = await _dbContext.LabOrders
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == labOrderId && !x.IsDelete, cancellationToken)
                ?? throw new KeyNotFoundException("Pesanan laboratorium tidak ditemukan.");

            if (order.Discipline != LabDiscipline.AnatomicalPathology)
            {
                throw new LabPathologyReportValidationException("Pesanan ini bukan pemeriksaan Patologi Anatomi.");
            }

            if (order.OrderStatus == LabOrderStatus.Cancelled)
            {
                throw new LabPathologyReportValidationException(
                    "Pesanan ini sudah dibatalkan, sehingga laporannya tidak dapat divalidasi maupun dirilis.");
            }

            return order;
        }

        private Task<LabPathologyReport?> FindReportAsync(Guid labOrderId, CancellationToken cancellationToken) =>
            _dbContext.LabPathologyReports
                .FirstOrDefaultAsync(x => x.LabOrderId == labOrderId && !x.IsDelete, cancellationToken);

        /// <summary><c>VAL-128</c> — lapis orang dengan kode disiplin Patologi Anatomi.</summary>
        private async Task<LabPrivilegeCheck> EnsureAppointedAsync(
            Guid actorUserId,
            LabPrivilegeKind kind,
            DateTime now,
            CancellationToken cancellationToken)
        {
            var privilege = await _privilegeResolver.ResolveAsync(
                actorUserId, LabDiscipline.AnatomicalPathology, kind, now, cancellationToken);

            if (!privilege.IsGranted)
            {
                throw new LabExaminationForbiddenException(privilege.Message!);
            }

            return privilege;
        }

        private void AddOrderHistory(
            LabOrder order,
            string action,
            string fromStatus,
            string toStatus,
            string? reasonCode,
            string? reasonNote,
            Guid actorUserId,
            DateTime now)
        {
            _dbContext.LabTransitionHistories.Add(new LabTransitionHistory
            {
                LabOrderId = order.Id,
                EncounterId = order.EncounterId,
                Scope = LabTransitionScope.LabOrder,
                Action = action,
                FromStatus = fromStatus,
                ToStatus = toStatus,
                ReasonCode = reasonCode,
                ReasonNote = reasonNote,
                ActorUserId = actorUserId,
                OccurredAt = now,
                CorrelationId = order.Id,
                CreateDateTime = now,
                CreateBy = actorUserId
            });
        }

        /// <summary><c>VAL-187</c> — bentrok token atau index unik dokumen rekam medis → <c>409</c>.</summary>
        private async Task SaveAsync(CancellationToken cancellationToken)
        {
            try
            {
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new LabPathologyReportConflictException(ConcurrencyMessage);
            }
            catch (DbUpdateException exception)
                when (LabCriticalEventOpener.IsEventUniqueViolation(exception))
            {
                // VAL-204 — perilis lain baru saja membuka kejadian untuk laporan ini.
                throw new LabPathologyReportConflictException(LabCriticalEventOpener.ConcurrencyMessage);
            }
            catch (DbUpdateException exception)
                when (exception.InnerException is Npgsql.PostgresException { SqlState: "23505" })
            {
                throw new LabPathologyReportConflictException(ConcurrencyMessage);
            }
        }

        private static Guid? NullIfEmpty(Guid value) => value == Guid.Empty ? null : value;

        private Guid GetCurrentUserId()
        {
            var user = _httpContextAccessor.HttpContext?.User;
            var value = user?.FindFirstValue(ClaimTypes.NameIdentifier) ??
                        user?.FindFirstValue("user_id");

            return Guid.TryParse(value, out var userId) ? userId : Guid.Empty;
        }
    }
}
