using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.AccountingIntegration.Models;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.AccountingIntegration.Services;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Dtos;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Constants;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Models;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Models;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Services;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.MasterData.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Services.Logging;
using System.Data;

namespace QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Services;

/// <summary>
/// Intake penyerahan jasa tenaga medis bukan pegawai menjadi utang Finance (BE-FIN-150, FIN-DES-143, FR-FIN-285).
///
/// Per penyerahan <c>MdfFinanceHandoff</c> berstatus <c>Created</c> — dan HANYA <c>Created</c>; <c>Withdrawn</c>, <c>Failed</c>,
/// dan <c>Acknowledged</c> tidak pernah diolah (FIN-VAL-327) — dalam SATU transaksi database:
/// <list type="number">
/// <item>membuat <see cref="FinMedicalServicePayable"/> berstatus OUTSTANDING senilai GrossAmount beserta satu item;</item>
/// <item>menulis mutasi PENGAKUAN (FIN-VAL-329) lewat <see cref="FinanceSubledgerMovementService"/>;</item>
/// <item>menulis baris outbox PENGAKUAN-HUTANG-DOKTER lewat <see cref="FinanceAccountingOutboxService"/>;</item>
/// <item>mengonfirmasi penerimaan ke Medical Fee lewat <see cref="MedicalFeeHandoffService.AcknowledgeAsync"/> dengan HandoffKey.</item>
/// </list>
/// Finance tidak menulis tabel Medical Fee secara langsung; status penyerahan hanya diubah lewat service milik Medical Fee
/// yang memakai DbContext scoped yang sama, sehingga ikut transaksi ini (integration-contract.md X).
///
/// Idempoten (FIN-VAL-328): bila utang bersumber hasil jasa yang sama sudah ada, tidak ada utang baru — hanya ACK.
/// Data tidak sah (nilai ≤ 0, jenis penerima tidak dikenal, penerima tidak ada di data master) → <c>FailAsync</c> beralasan.
/// Kendala teknis → transaksi dibatalkan, penyerahan tetap <c>Created</c> dan dicoba lagi pada pengambilan berikutnya.
///
/// Tanggal pengakuan (keputusan pemilik 4 Desember 2026): tanggal terjadinya kewajiban = tanggal akhir periode jasa
/// (<c>MdfFeePeriod.PeriodEnd</c>), BUKAN tanggal utang diterima AP. Tanggal itu menjadi <c>AccountingDate</c> kejadian dan
/// <c>BusinessDate</c> mutasi (pola utang supplier: keduanya = tanggal faktur). Bila periode akuntansinya sudah tertutup,
/// Finance TIDAK menggeser tanggal sendiri: prosedur Accounting yang berlaku (<c>AccAccountingEventService</c> —
/// jurnal masuk periode terbuka berikutnya, atau kejadian ditahan beralasan) yang menanganinya. <c>RecognizedAt</c> tetap
/// waktu utang diterima AP.
///
/// Privasi: nominal per penerima dan nama penerima tidak pernah ditulis ke log atau audit.
/// </summary>
public sealed class FinanceMedicalServicePayableIntakeService
{
    public const int DefaultMaxCount = 200;
    public const int MaxAllowedCount = 500;

    private const string LogCategory = "Corporate.FinanceManagement.Payable";
    private const string TechnicalErrorReason =
        "Gagal diproses karena kendala teknis; penyerahan tetap menunggu dan akan dicoba lagi pada pengambilan berikutnya.";

    private readonly ApplicationDbContext _dbContext;
    private readonly MedicalFeeHandoffService _handoffService;
    private readonly FinanceAccountingOutboxService _accountingOutboxService;
    private readonly FinanceSubledgerMovementService _subledgerMovementService;
    private readonly LoggerService _loggerService;
    private readonly ILogger<FinanceMedicalServicePayableIntakeService> _logger;

    public FinanceMedicalServicePayableIntakeService(
        ApplicationDbContext dbContext,
        MedicalFeeHandoffService handoffService,
        FinanceAccountingOutboxService accountingOutboxService,
        FinanceSubledgerMovementService subledgerMovementService,
        LoggerService loggerService,
        ILogger<FinanceMedicalServicePayableIntakeService> logger)
    {
        _dbContext = dbContext;
        _handoffService = handoffService;
        _accountingOutboxService = accountingOutboxService;
        _subledgerMovementService = subledgerMovementService;
        _loggerService = loggerService;
        _logger = logger;
    }

    private sealed record HandoffCandidate(
        Guid Id,
        Guid HandoffKey,
        Guid ServiceFeeId,
        string PayeeType,
        Guid PayeeReferenceId,
        string PeriodCode,
        decimal GrossAmount,
        Guid CorrelationId,
        DateOnly? ServicePeriodEnd,
        string? PaymentRoute);

    /// <summary>
    /// Mengolah paling banyak <paramref name="maxCount"/> penyerahan <c>Created</c>, urut dari yang paling lama.
    /// Dipakai tombol Ambil Penyerahan (POST /intake) dan worker. Setiap penyerahan diolah dalam transaksinya sendiri,
    /// jadi kegagalan satu penyerahan tidak membatalkan yang lain.
    /// </summary>
    /// <param name="trigger">"MANUAL" atau "WORKER" — hanya untuk jejak audit.</param>
    public async Task<MedicalServicePayableIntakeResponse> RunAsync(
        int? maxCount, Guid actorUserId, string trigger, CancellationToken cancellationToken)
    {
        var limit = maxCount ?? DefaultMaxCount;
        if (limit < 1 || limit > MaxAllowedCount)
            throw new PayableBadRequestException($"Jumlah maksimal penyerahan yang diambil harus 1 sampai {MaxAllowedCount}.");

        // FIN-VAL-327: hanya penyerahan Created. Status diperiksa ulang di dalam kunci per penyerahan. Memakai index
        // (Status, CreateDateTime) milik Medical Fee dan hanya memproyeksikan kolom yang dipakai. Tanggal akhir periode jasa
        // dibaca baca-saja lewat navigasi penyerahan → hasil jasa → periode (preseden PayrollMedicalFeeIntakeService).
        var candidates = await _dbContext.MdfFinanceHandoffs.AsNoTracking()
            .Where(h => !h.IsDelete && h.Status == MdfFinanceHandoffStatuses.Created)
            .OrderBy(h => h.CreateDateTime).ThenBy(h => h.Id)
            .Take(limit)
            .Select(h => new HandoffCandidate(
                h.Id, h.HandoffKey, h.ServiceFeeId, h.PayeeType, h.PayeeReferenceId, h.PeriodCode, h.GrossAmount, h.CorrelationId,
                h.ServiceFee != null && h.ServiceFee.Period != null && !h.ServiceFee.Period.IsDelete
                    ? h.ServiceFee.Period.PeriodEnd
                    : (DateOnly?)null,
                h.ServiceFee != null ? h.ServiceFee.PaymentRoute : null))
            .ToListAsync(cancellationToken);

        var response = new MedicalServicePayableIntakeResponse();
        foreach (var candidate in candidates)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var item = await ProcessOneAsync(candidate, actorUserId, cancellationToken);
            response.Items.Add(item);
            switch (item.Outcome)
            {
                case MedicalServicePayableIntakeOutcomes.Accepted: response.AcceptedCount++; break;
                case MedicalServicePayableIntakeOutcomes.Failed: response.FailedCount++; break;
                case MedicalServicePayableIntakeOutcomes.Skipped: response.SkippedCount++; break;
                default: response.ErrorCount++; break;
            }
        }

        // permission-audit-matrix.md X: jumlah diterima/gagal dan pelaku — tanpa nominal, tanpa nama penerima.
        await _loggerService.AuditAsync(LogCategory, "FinanceMedicalServicePayable.Intake",
            $"Ambil penyerahan jasa medis selesai. Diterima={response.AcceptedCount} Ditolak={response.FailedCount} " +
            $"Dilewati={response.SkippedCount} Kendala={response.ErrorCount}",
            new
            {
                Trigger = trigger,
                response.AcceptedCount,
                response.FailedCount,
                response.SkippedCount,
                response.ErrorCount,
                ActorUserId = actorUserId
            });

        return response;
    }

    private async Task<MedicalServicePayableIntakeItemResponse> ProcessOneAsync(
        HandoffCandidate candidate, Guid actorUserId, CancellationToken cancellationToken)
    {
        var result = new MedicalServicePayableIntakeItemResponse
        {
            HandoffId = candidate.Id,
            ServiceFeeId = candidate.ServiceFeeId
        };

        IDbContextTransaction? transaction = null;
        try
        {
            transaction = await BeginTransactionAsync(cancellationToken);
            // Tombol dan worker dapat berjalan bersamaan: satu kunci per hasil jasa mencegah keduanya mengolah
            // penyerahan yang sama. Unique SourceMedicalServiceFeeId tetap menjadi pengaman terakhir (FIN-VAL-328).
            await AcquireLockAsync($"FIN_MSP_INTAKE_{candidate.ServiceFeeId:N}", cancellationToken);

            var current = await _dbContext.MdfFinanceHandoffs.AsNoTracking()
                .Where(h => h.Id == candidate.Id && !h.IsDelete)
                .Select(h => new { h.Status, h.RowVersion })
                .SingleOrDefaultAsync(cancellationToken);

            if (current is null || current.Status != MdfFinanceHandoffStatuses.Created)
            {
                await RollbackAsync(transaction);
                result.Outcome = MedicalServicePayableIntakeOutcomes.Skipped;
                result.Reason = current is null
                    ? "Penyerahan tidak ditemukan lagi; tidak diolah."
                    : $"Status penyerahan sudah berubah menjadi '{current.Status}'; tidak diolah.";
                return result;
            }

            // FIN-VAL-328: satu hasil jasa satu utang. Bila sudah ada (mis. ACK sebelumnya gagal), cukup konfirmasi ulang.
            var existingPayableNumber = await _dbContext.FinMedicalServicePayables.AsNoTracking()
                .Where(p => p.SourceMedicalServiceFeeId == candidate.ServiceFeeId && !p.IsDelete)
                .Select(p => p.PayableNumber)
                .FirstOrDefaultAsync(cancellationToken);

            if (existingPayableNumber is not null)
            {
                var acknowledged = await _handoffService.AcknowledgeAsync(candidate.Id,
                    new AcknowledgeHandoffRequest { HandoffKey = candidate.HandoffKey, ExpectedRowVersion = current.RowVersion },
                    actorUserId, cancellationToken);
                await CommitAsync(transaction, cancellationToken);

                result.Outcome = MedicalServicePayableIntakeOutcomes.Skipped;
                result.FeeNumber = acknowledged.FeeNumber;
                result.PayableNumber = existingPayableNumber;
                result.Reason = "Utang untuk hasil jasa ini sudah tercatat; penyerahan hanya dikonfirmasi ulang.";
                return result;
            }

            var payeeType = MapPayeeType(candidate.PayeeType);
            var invalidReason = await FindInvalidReasonAsync(candidate, payeeType, cancellationToken);
            if (invalidReason is not null)
            {
                var failed = await _handoffService.FailAsync(candidate.Id,
                    new FailHandoffRequest { FailureReason = invalidReason, ExpectedRowVersion = current.RowVersion },
                    actorUserId, cancellationToken);
                await CommitAsync(transaction, cancellationToken);

                result.Outcome = MedicalServicePayableIntakeOutcomes.Failed;
                result.FeeNumber = failed.FeeNumber;
                result.Reason = invalidReason;
                return result;
            }

            var now = DateTimeOffset.UtcNow;
            // Keputusan pemilik 4 Desember 2026: tanggal terjadinya kewajiban = akhir periode jasa (sudah dipastikan ada).
            var obligationDate = candidate.ServicePeriodEnd!.Value;

            var payable = new FinMedicalServicePayable
            {
                PayableNumber = GeneratePayableNumber(),
                PayeeType = payeeType!,
                PayeeReferenceId = candidate.PayeeReferenceId,
                SourceMedicalServiceFeeId = candidate.ServiceFeeId,
                PeriodCode = candidate.PeriodCode.Trim(),
                OriginalAmount = candidate.GrossAmount,
                OutstandingAmount = candidate.GrossAmount,
                PaidAmount = 0m,
                AdjustedAmount = 0m,
                Status = FinMedicalServicePayableStatuses.Outstanding,
                RecognizedAt = now,
                CreateDateTime = DateTime.UtcNow,
                CreateBy = actorUserId
            };
            payable.Items.Add(new FinMedicalServicePayableItem
            {
                Description = $"Jasa tenaga medis periode {payable.PeriodCode}",
                Amount = candidate.GrossAmount,
                CreateDateTime = DateTime.UtcNow,
                CreateBy = actorUserId
            });
            _dbContext.FinMedicalServicePayables.Add(payable);

            // FIN-VAL-329: perubahan OutstandingAmount (0 → GrossAmount) menulis satu mutasi di transaksi yang sama.
            await _subledgerMovementService.RecordMedicalServicePayableMovementAsync(
                payable: payable,
                movementType: FinMedicalServicePayableMovementTypes.Pengakuan,
                amount: candidate.GrossAmount,
                balanceBefore: 0m,
                occurredAt: now,
                actorUserId: actorUserId,
                correlationId: candidate.CorrelationId,
                causationId: candidate.Id,
                businessDateOverride: obligationDate,
                referenceNumber: candidate.HandoffKey.ToString(),
                notes: $"Penyerahan jasa medis periode {payable.PeriodCode}",
                cancellationToken: cancellationToken);

            // integration-contract.md X: kejadian PENGAKUAN-HUTANG-DOKTER (kode sudah ada di katalog). Payload dibangun
            // oleh outbox service dan tidak memuat identitas penerima (FR-FIN-073). AccountingDate = tanggal kewajiban; bila
            // periodenya sudah tertutup, Accounting yang menerapkan prosedur penyesuaiannya — Finance tidak menggesernya.
            await _accountingOutboxService.StageEventAsync(new AccountingOutboxEventRequest
            {
                EventTypeCode = FinAccountingEventTypeCodes.PengakuanHutangDokter,
                SourceTransactionId = payable.PayableNumber,
                EventOccurredAt = now,
                AccountingDate = obligationDate,
                Amount = candidate.GrossAmount,
                CorrelationId = candidate.CorrelationId,
                CausationId = candidate.Id,
                ActorUserId = actorUserId
            }, cancellationToken);

            await _dbContext.SaveChangesAsync(cancellationToken);

            // ACK lewat service Medical Fee; SaveChangesAsync di dalamnya ikut transaksi ini.
            var accepted = await _handoffService.AcknowledgeAsync(candidate.Id,
                new AcknowledgeHandoffRequest { HandoffKey = candidate.HandoffKey, ExpectedRowVersion = current.RowVersion },
                actorUserId, cancellationToken);

            await CommitAsync(transaction, cancellationToken);

            result.Outcome = MedicalServicePayableIntakeOutcomes.Accepted;
            result.FeeNumber = accepted.FeeNumber;
            result.PayableNumber = payable.PayableNumber;
            return result;
        }
        catch (OperationCanceledException)
        {
            await RollbackAsync(transaction);
            throw;
        }
        catch (Exception exception)
        {
            await RollbackAsync(transaction);
            // Tanpa nominal dan nama penerima. Pesan exception teknis tidak dikirim ke layar.
            _logger.LogWarning(exception,
                "Intake penyerahan jasa medis {HandoffId} gagal ({ExceptionType}); penyerahan tetap Created dan dicoba lagi.",
                candidate.Id, exception.GetType().Name);

            result.Outcome = MedicalServicePayableIntakeOutcomes.Error;
            result.Reason = exception is AccountingOutboxException or FinanceSubledgerException
                ? $"{exception.Message} Penyerahan tetap menunggu."
                : TechnicalErrorReason;
            return result;
        }
        finally
        {
            if (transaction is not null) await transaction.DisposeAsync();
            // Entity yang sudah ditambahkan pada penyerahan yang gagal tidak boleh ikut tersimpan pada penyerahan berikutnya,
            // dan entity yang sudah tersimpan tidak perlu terus dilacak.
            _dbContext.ChangeTracker.Clear();
        }
    }

    /// <summary>Pemetaan jenis penerima Medical Fee → Finance (FIN-DES-143). Null bila tidak dikenal.</summary>
    private static string? MapPayeeType(string? medicalFeePayeeType) => medicalFeePayeeType switch
    {
        MdfPayeeTypes.Doctor => FinMedicalServicePayeeTypes.Doctor,
        MdfPayeeTypes.Workforce => FinMedicalServicePayeeTypes.OtherPractitioner,
        _ => null
    };

    /// <summary>Alasan penolakan (≥ 10 karakter, syarat FailAsync), atau null bila penyerahan sah.</summary>
    private async Task<string?> FindInvalidReasonAsync(HandoffCandidate candidate, string? payeeType, CancellationToken cancellationToken)
    {
        if (candidate.GrossAmount <= 0)
            return "Nilai jasa kotor penyerahan harus lebih dari nol; Finance tidak dapat mencatat utang bernilai nol.";

        if (payeeType is null)
            return $"Jenis penerima '{candidate.PayeeType}' tidak dikenal Finance; hanya Doctor dan Workforce yang diterima.";

        if (string.IsNullOrWhiteSpace(candidate.PeriodCode))
            return "Kode periode penyerahan kosong; Finance tidak dapat mencatat utang tanpa periode.";

        if (candidate.PayeeReferenceId == Guid.Empty)
            return "Penerima jasa pada penyerahan kosong; Finance tidak dapat mencatat utang tanpa penerima.";

        if (candidate.ServicePeriodEnd is null)
            return "Periode jasa hasil jasa ini tidak ditemukan; Finance tidak dapat menentukan tanggal terjadinya kewajiban.";

        // AP-BE-02 (Fase 8): jalur bayar hasil jasa yang ditetapkan Medical Fee harus FINANCE_AP. PAYROLL dan HELD berarti
        // fee itu dibayar bersama gaji atau ditahan; utang AP untuk fee yang sama akan membayar dua kali. Jalur kosong
        // (data lama sebelum jalur bayar ada) dibiarkan lolos agar penyerahan lama tidak macet; cek klaim Payroll di bawah
        // tetap menjaga jalur ganda untuk data itu.
        if (candidate.PaymentRoute is not null && candidate.PaymentRoute != MdfPaymentRoutes.FinanceAp)
            return $"Jalur bayar hasil jasa ini adalah {candidate.PaymentRoute}, bukan FINANCE_AP; Finance tidak boleh mencatat utang untuk hasil jasa yang dibayar lewat jalur lain. Tetapkan ulang jalur bayar di Medical Fee lalu kirim ulang penyerahan.";

        // INT-SAFE-001: satu hasil jasa satu jalur aktif. Penyerahan AP tidak boleh menjadi utang bila fee yang sama sudah
        // diklaim Payroll (klaim aktif = bukan Cancelled/Rejected, sama dengan indeks UX_PrlPayrollVariableInput_MedicalFeeClaim).
        var hasActivePayrollClaim = await _dbContext.PrlPayrollVariableInputs.AsNoTracking()
            .AnyAsync(c => !c.IsDelete
                && c.SourceType == PayrollVariableInputSources.MedicalServiceFee
                && c.SourceId == candidate.ServiceFeeId
                && c.InputStatus != "Cancelled" && c.InputStatus != "Rejected", cancellationToken);
        if (hasActivePayrollClaim)
            return "Hasil jasa ini sudah diklaim Payroll sebagai penghasilan variabel; Finance tidak boleh mencatat utang untuk sumber yang sama. Selesaikan jalur ganda bersama Payroll dan Medical Fee.";

        var payeeExists = payeeType == FinMedicalServicePayeeTypes.Doctor
            ? await _dbContext.MstDoctors.AsNoTracking()
                .AnyAsync(d => d.Id == candidate.PayeeReferenceId && !d.IsDelete, cancellationToken)
            : await _dbContext.MstWorkforceProfiles.AsNoTracking()
                .AnyAsync(w => w.Id == candidate.PayeeReferenceId && !w.IsDelete, cancellationToken);

        if (!payeeExists)
        {
            return payeeType == FinMedicalServicePayeeTypes.Doctor
                ? "Penerima jasa tidak ditemukan di data master dokter; periksa data dokter lalu kirim ulang penyerahan."
                : "Penerima jasa tidak ditemukan di data master tenaga kerja; periksa data tenaga kerja lalu kirim ulang penyerahan.";
        }

        return null;
    }

    private async Task<IDbContextTransaction?> BeginTransactionAsync(CancellationToken cancellationToken)
    {
        if (!_dbContext.Database.IsRelational()) return null;
        return await _dbContext.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
    }

    private Task AcquireLockAsync(string key, CancellationToken cancellationToken) =>
        _dbContext.Database.IsRelational()
            ? _dbContext.Database.ExecuteSqlRawAsync("SELECT pg_advisory_xact_lock(hashtext({0}));", [key], cancellationToken)
            : Task.CompletedTask;

    private static Task CommitAsync(IDbContextTransaction? transaction, CancellationToken cancellationToken) =>
        transaction is null ? Task.CompletedTask : transaction.CommitAsync(cancellationToken);

    private async Task RollbackAsync(IDbContextTransaction? transaction)
    {
        if (transaction is null) return;
        try
        {
            await transaction.RollbackAsync(CancellationToken.None);
        }
        catch (Exception rollbackException) when (rollbackException is InvalidOperationException or System.Data.Common.DbException)
        {
            // Transaksi sudah selesai atau koneksi terputus; kesalahan asli tetap yang dilaporkan.
            _logger.LogDebug(rollbackException, "Rollback intake jasa medis diabaikan karena transaksi sudah tidak aktif.");
        }
    }

    // Nomor utang tidak punya format baku pada kontrak; dibuat unik lewat Guid, bukan Count/Max/Last+1
    // (QBE-CODE-002/003), sama dengan GeneratePayableNumber utang supplier. Prefix "APJM" membedakan asal domain.
    private static string GeneratePayableNumber()
    {
        var candidate = $"APJM-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid():N}";
        return candidate.Length <= 50 ? candidate : candidate[..50];
    }
}
