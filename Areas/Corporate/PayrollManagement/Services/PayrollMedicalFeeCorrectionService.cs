using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Constants;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Options;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Models;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Services;

/// <summary>
/// Koreksi yang tidak dapat diterapkan ke Payroll (run sedang di-review, run sudah dibatalkan/dibalik, lintas tahun pajak, komponen belum
/// siap, dst.). Dipetakan Medical Fee ke 409 dan tidak mengubah apa pun (transaksi pemanggil dibatalkan).
/// </summary>
public sealed class PayrollMedicalFeeCorrectionBlockedException(string message) : Exception(message);

/// <summary>Hasil penerapan satu koreksi jasa medis ke Payroll.</summary>
public sealed record PayrollMedicalFeeCorrectionResult(string Outcome, string RunNumber, Guid InputId)
{
    public const string AppliedSameRun = "AppliedSameRun";
    public const string AppliedNextRun = "AppliedNextRun";
    public const string AlreadyApplied = "AlreadyApplied";
}

/// <summary>
/// Tindak lanjut Payroll atas koreksi hasil jasa medis yang disetujui SESUDAH jasa diklaim Payroll (H3; keputusan pemilik 18 Desember
/// 2026: K5 = B bersyarat, K6 = B, K7 = A dengan pembatasan).
///
/// Prinsip: nominal klaim asal TIDAK diubah. Satu koreksi disetujui = satu input delta aktif (<c>SourceType = MdfServiceFeeAdjustment</c>,
/// <c>SourceId = MdfServiceFeeAdjustment.Id</c>), dijaga indeks unik parsial <c>UX_PrlPayrollVariableInput_MedicalFeeCorrection</c>
/// dan pemeriksaan idempotensi di sini. Total jasa di Payroll = klaim asal + jumlah delta aktif.
///
/// Keadaan run tempat klaim berada:
/// <list type="bullet">
/// <item><c>Draft/CollectingInput/Calculated</c> (dan tidak terkunci): delta masuk run yang SAMA. Run <c>Calculated</c> dimundurkan ke
/// <c>CollectingInput</c> di transaksi yang sama sehingga wajib dihitung ulang (gaji, PPh 21, dan seluruh turunannya dihitung ulang oleh
/// mesin; tidak ada angka yang diubah langsung di sini).</item>
/// <item><c>Submitted</c>: DITOLAK. Run harus dikembalikan lewat alur review lebih dulu; koreksi tidak mengembalikan run otomatis.</item>
/// <item><c>Approved</c> dan seterusnya (final): run TIDAK disentuh. Delta masuk run Regular berikutnya yang masih menerima input
/// (pola restitusi: run penampung bila belum ada), dengan syarat tahun pajaknya sama dengan run asal.</item>
/// <item><c>Cancelled/Reversed</c> atau terkunci: DITOLAK.</item>
/// </list>
///
/// Pajak (K5): koreksi penambah memakai komponen jasa medis (Earning, kena pajak). Koreksi pengurang memakai komponen potongan koreksi
/// dan oleh mesin mengurangi bruto kena pajak (<c>PayrollCalculationService.IsMedicalFeeCorrection</c>); potongan gaji bersih biasa tetap
/// tidak. Koreksi lintas tahun pajak ditolak: wajib divalidasi PIC Pajak dan, bila perlu, lewat mekanisme pembetulan. Status "masa pajak
/// sudah dilaporkan / bukti potong sudah diterbitkan" TIDAK dimodelkan di source ini, jadi tidak dapat diperiksa otomatis; penerapan di
/// run berikutnya pada tahun pajak yang sama tetap harus dipantau PIC Pajak.
///
/// WAJIB dipanggil di dalam transaksi pemanggil (persetujuan koreksi Medical Fee, Serializable). Tidak membuka transaksi dan tidak
/// menyimpan; pemanggil menyimpan bersama perubahan nilai fee. Privasi: tidak menulis nominal atau nama penerima ke log.
/// </summary>
public sealed class PayrollMedicalFeeCorrectionService
{
    private const string ClaimCancelledStatus = "Cancelled";
    private const string ClaimRejectedStatus = "Rejected";
    private const string InputStatusApproved = "Approved";
    private const string InputType = "MedicalServiceFee";
    private const string CorrectionNumberPrefix = "MFC-";
    private const int MaxPeriodHops = 3;

    private readonly ApplicationDbContext _dbContext;
    private readonly PayrollRestitutionService _runResolver;
    private readonly PayrollPolicyOptions _policy;

    public PayrollMedicalFeeCorrectionService(
        ApplicationDbContext dbContext,
        PayrollRestitutionService runResolver,
        IOptions<PayrollPolicyOptions> policyOptions)
    {
        _dbContext = dbContext;
        _runResolver = runResolver;
        _policy = policyOptions.Value;
    }

    public async Task<PayrollMedicalFeeCorrectionResult> ApplyAsync(
        MdfServiceFeeAdjustment adjustment, MdfServiceFee fee, Guid actorUserId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(adjustment);
        ArgumentNullException.ThrowIfNull(fee);
        if (_dbContext.Database.IsRelational() && _dbContext.Database.CurrentTransaction is null)
            throw new InvalidOperationException("ApplyAsync harus dipanggil di dalam transaksi persetujuan koreksi.");
        if (adjustment.Amount <= 0m)
            throw new PayrollMedicalFeeCorrectionBlockedException("Nominal koreksi harus lebih dari nol.");

        // Idempotensi (K6): satu koreksi paling banyak satu input aktif. Indeks unik adalah penjaga terakhir bila ada balapan.
        var existing = await _dbContext.PrlPayrollVariableInputs.AsNoTracking()
            .Where(x => !x.IsDelete
                && x.SourceType == PayrollVariableInputSources.MedicalFeeCorrection
                && x.SourceId == adjustment.Id
                && x.InputStatus != ClaimCancelledStatus && x.InputStatus != ClaimRejectedStatus)
            .Select(x => new { x.Id, RunNumber = x.PayrollRunEmployee!.PayrollRun!.RunNumber })
            .FirstOrDefaultAsync(cancellationToken);
        if (existing is not null)
            return new PayrollMedicalFeeCorrectionResult(PayrollMedicalFeeCorrectionResult.AlreadyApplied, existing.RunNumber, existing.Id);

        var claim = await _dbContext.PrlPayrollVariableInputs
            .Include(x => x.PayrollRunEmployee).ThenInclude(e => e!.PayrollRun).ThenInclude(r => r!.PayrollPeriod)
            .Where(x => !x.IsDelete
                && x.SourceType == PayrollVariableInputSources.MedicalServiceFee
                && x.SourceId == fee.Id
                && x.InputStatus != ClaimCancelledStatus && x.InputStatus != ClaimRejectedStatus)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new PayrollMedicalFeeCorrectionBlockedException("Klaim Payroll untuk hasil jasa ini tidak ditemukan.");

        var claimEmployee = claim.PayrollRunEmployee
            ?? throw new PayrollMedicalFeeCorrectionBlockedException("Data penerima pada klaim Payroll tidak ditemukan.");
        var claimRun = claimEmployee.PayrollRun
            ?? throw new PayrollMedicalFeeCorrectionBlockedException("Payroll run tempat klaim berada tidak ditemukan.");

        // Kunci yang sama dengan seluruh operasi run (PayrollTransactionRunner.RunLockKey), diambil di transaksi pemanggil.
        await AcquireRunLockAsync(claimRun.Id, cancellationToken);
        await _dbContext.Entry(claimRun).ReloadAsync(cancellationToken);

        var componentId = await LoadComponentIdAsync(adjustment.Direction, cancellationToken);
        var now = DateTime.UtcNow;
        var note = $"Koreksi {adjustment.AdjustmentNumber} atas jasa medis {fee.FeeNumber} (klaim run {claimRun.RunNumber}): " + adjustment.Reason;

        // 1. Run asal masih menerima input: delta masuk run yang sama.
        if (!claimRun.IsLocked && PayrollRunStatuses.AcceptsInputs(claimRun.RunStatus))
        {
            var input = AddInput(adjustment, claimEmployee, componentId, actorUserId, now, note);
            ReopenForRecalculation(claimRun, actorUserId, now);
            return new PayrollMedicalFeeCorrectionResult(PayrollMedicalFeeCorrectionResult.AppliedSameRun, claimRun.RunNumber, input.Id);
        }

        // 2. Keadaan yang tidak diubah otomatis.
        if (claimRun.IsLocked)
            throw new PayrollMedicalFeeCorrectionBlockedException(
                $"Payroll run {claimRun.RunNumber} terkunci; koreksi tidak dapat diterapkan otomatis.");
        if (string.Equals(claimRun.RunStatus, PayrollRunStatuses.Submitted, StringComparison.OrdinalIgnoreCase))
            throw new PayrollMedicalFeeCorrectionBlockedException(
                $"Payroll run {claimRun.RunNumber} berstatus Submitted. Kembalikan run lewat alur review lebih dulu, lalu setujui koreksi ini; " +
                "koreksi tidak mengembalikan run otomatis.");
        if (!PayrollRunStatuses.IsFinalized(claimRun.RunStatus)
            || string.Equals(claimRun.RunStatus, PayrollRunStatuses.Reversed, StringComparison.OrdinalIgnoreCase))
            throw new PayrollMedicalFeeCorrectionBlockedException(
                $"Payroll run {claimRun.RunNumber} berstatus {claimRun.RunStatus}; koreksi tidak dapat diterapkan otomatis. " +
                "Selesaikan bersama Payroll.");

        // 3. Run asal sudah final: run itu tidak disentuh. Delta masuk run Regular berikutnya pada tahun pajak yang sama.
        var originPeriod = claimRun.PayrollPeriod
            ?? throw new PayrollMedicalFeeCorrectionBlockedException("Periode penggajian run asal tidak ditemukan.");

        var hasPayrollProfile = await _dbContext.PrlPayrolls.AsNoTracking()
            .AnyAsync(p => p.WorkforceProfileId == claimEmployee.WorkforceProfileId && !p.IsDelete && p.IsActive && p.IsPayrollEligible, cancellationToken);
        if (!hasPayrollProfile)
            throw new PayrollMedicalFeeCorrectionBlockedException(
                "Penerima belum memiliki profil payroll eligible, sehingga koreksi tidak dapat disematkan ke run berikutnya. Selesaikan bersama Payroll.");

        PrlPayrollRun? targetRun = null;
        var period = originPeriod;
        for (var hop = 0; hop < MaxPeriodHops && targetRun is null; hop++)
        {
            var following = await _runResolver.ResolveFollowingPeriodAsync(period, cancellationToken);
            if (following is null) break;
            period = following;
            targetRun = await _runResolver.ResolveOrCreateRunAsync(period, actorUserId, cancellationToken);
        }
        if (targetRun is null)
            throw new PayrollMedicalFeeCorrectionBlockedException(
                "Tidak ada payroll run berikutnya yang masih menerima input. Buka periode berikutnya lalu setujui ulang koreksi ini.");

        // K5: lintas tahun pajak wajib divalidasi PIC Pajak dan, bila perlu, lewat pembetulan; tidak diterapkan otomatis.
        if (targetRun.PeriodEndDateSnapshot.Year != claimRun.PeriodEndDateSnapshot.Year)
            throw new PayrollMedicalFeeCorrectionBlockedException(
                $"Run berikutnya ({targetRun.RunNumber}) berada pada tahun pajak {targetRun.PeriodEndDateSnapshot.Year}, berbeda dari run asal " +
                $"({claimRun.RunNumber}, tahun {claimRun.PeriodEndDateSnapshot.Year}). Koreksi lintas tahun pajak harus divalidasi PIC Pajak " +
                "dan, bila perlu, lewat mekanisme pembetulan; tidak diterapkan otomatis.");

        var person = new PayrollRestitutionService.PayrollPerson(
            claimEmployee.WorkforceProfileId, claimEmployee.EmployeeId,
            claimEmployee.EmployeeNumberSnapshot ?? string.Empty, claimEmployee.EmployeeNameSnapshot);
        var targetEmployee = await _runResolver.ResolveOrCreateRunEmployeeAsync(targetRun, person, actorUserId, cancellationToken);

        await AcquireRunLockAsync(targetRun.Id, cancellationToken);
        var nextInput = AddInput(adjustment, targetEmployee, componentId, actorUserId, now, note);
        ReopenForRecalculation(targetRun, actorUserId, now);
        return new PayrollMedicalFeeCorrectionResult(PayrollMedicalFeeCorrectionResult.AppliedNextRun, targetRun.RunNumber, nextInput.Id);
    }

    /// <summary>
    /// Pembatalan run (gerbang Fase 1 "payroll run cancelled"), langkah 1 — dipanggil SEBELUM klaim run dilepas dan sebelum status run
    /// diubah. Delta koreksi yang klaim asalnya juga berada di run yang dibatalkan ikut dibatalkan: klaim dilepas, lalu hasil jasanya
    /// diklaim ulang dari nilai akhir (<c>FinalAmount</c>) yang sudah memuat koreksi itu, sehingga delta lama akan menghitung dua kali.
    /// Tidak menyimpan; pemanggil menyimpan. Mengembalikan jumlah delta yang dibatalkan.
    /// </summary>
    public async Task<int> CancelPairedCorrectionsOfRunAsync(
        Guid runId, string reason, Guid actorUserId, DateTime now, CancellationToken cancellationToken)
    {
        var deltas = await LoadActiveCorrectionsOfRunAsync(runId, cancellationToken);
        if (deltas.Count == 0) return 0;

        var adjustmentIds = deltas.Select(d => d.SourceId!.Value).Distinct().ToList();
        var feeByAdjustment = await _dbContext.MdfServiceFeeAdjustments.AsNoTracking()
            .Where(a => adjustmentIds.Contains(a.Id))
            .Select(a => new { a.Id, a.ServiceFeeId })
            .ToDictionaryAsync(a => a.Id, a => a.ServiceFeeId, cancellationToken);

        var claimedFeeIds = (await _dbContext.PrlPayrollVariableInputs.AsNoTracking()
            .Where(x => !x.IsDelete
                && x.SourceType == PayrollVariableInputSources.MedicalServiceFee
                && x.SourceId != null
                && x.PayrollRunEmployee != null && x.PayrollRunEmployee.PayrollRunId == runId
                && x.InputStatus != ClaimCancelledStatus && x.InputStatus != ClaimRejectedStatus)
            .Select(x => x.SourceId!.Value)
            .ToListAsync(cancellationToken)).ToHashSet();

        var count = 0;
        foreach (var delta in deltas)
        {
            if (feeByAdjustment.TryGetValue(delta.SourceId!.Value, out var feeId) && claimedFeeIds.Contains(feeId))
            {
                CancelInput(delta, reason, actorUserId, now);
                count++;
            }
        }
        return count;
    }

    /// <summary>
    /// Pembatalan run, langkah 2 — dipanggil SESUDAH run berstatus Cancelled tersimpan di transaksi yang sama. Delta aktif yang masih
    /// tersisa di run itu adalah koreksi atas klaim yang berada di run final LAIN: delta dibatalkan lalu diterapkan ulang ke run
    /// berikutnya (aturan yang sama dengan <see cref="ApplyAsync"/>), supaya koreksi tidak hilang diam-diam. Bila tidak bisa diterapkan
    /// ulang, melempar <see cref="PayrollMedicalFeeCorrectionBlockedException"/> dan pemanggil membatalkan seluruh transaksi
    /// pembatalan run. Menyimpan perubahan sendiri (idempotensi ApplyAsync membaca database).
    /// </summary>
    public async Task<int> RelocateOrphanedCorrectionsOfCancelledRunAsync(
        Guid runId, string reason, Guid actorUserId, CancellationToken cancellationToken)
    {
        var deltas = await LoadActiveCorrectionsOfRunAsync(runId, cancellationToken);
        if (deltas.Count == 0) return 0;

        var now = DateTime.UtcNow;
        foreach (var delta in deltas) CancelInput(delta, reason, actorUserId, now);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var adjustmentIds = deltas.Select(d => d.SourceId!.Value).Distinct().ToList();
        var adjustments = await _dbContext.MdfServiceFeeAdjustments
            .Where(a => adjustmentIds.Contains(a.Id)).ToListAsync(cancellationToken);
        var feeIds = adjustments.Select(a => a.ServiceFeeId).Distinct().ToList();
        var fees = await _dbContext.MdfServiceFees
            .Where(f => feeIds.Contains(f.Id)).ToDictionaryAsync(f => f.Id, cancellationToken);

        foreach (var adjustment in adjustments)
        {
            if (!fees.TryGetValue(adjustment.ServiceFeeId, out var fee))
                throw new PayrollMedicalFeeCorrectionBlockedException(
                    $"Hasil jasa untuk koreksi {adjustment.AdjustmentNumber} tidak ditemukan.");
            await ApplyAsync(adjustment, fee, actorUserId, cancellationToken);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return adjustments.Count;
    }

    private Task<List<PrlPayrollVariableInput>> LoadActiveCorrectionsOfRunAsync(Guid runId, CancellationToken cancellationToken) =>
        _dbContext.PrlPayrollVariableInputs
            .Where(x => !x.IsDelete
                && x.SourceType == PayrollVariableInputSources.MedicalFeeCorrection
                && x.SourceId != null
                && x.PayrollRunEmployee != null && x.PayrollRunEmployee.PayrollRunId == runId
                && x.InputStatus != ClaimCancelledStatus && x.InputStatus != ClaimRejectedStatus)
            .ToListAsync(cancellationToken);

    private static void CancelInput(PrlPayrollVariableInput input, string reason, Guid actorUserId, DateTime now)
    {
        input.InputStatus = ClaimCancelledStatus;
        input.IsCancel = true;
        input.CancelDateTime = now;
        input.CancelBy = actorUserId;
        input.DecisionReason = reason;
        input.UpdateDateTime = now;
        input.UpdateBy = actorUserId;
    }

    /// <summary>
    /// Penambah → komponen jasa medis (aktif, Earning, kena pajak, sama dengan klaim asal). Pengurang → komponen potongan koreksi
    /// (aktif, Deduction). Komponen yang belum siap = koreksi ditolak, tidak diganti komponen lain.
    /// </summary>
    private async Task<Guid> LoadComponentIdAsync(string direction, CancellationToken cancellationToken)
    {
        var isAddition = string.Equals(direction, MdfAdjustmentDirections.Addition, StringComparison.Ordinal);
        var code = isAddition ? _policy.MedicalFeeComponentCode : _policy.MedicalFeeCorrectionDeductionComponentCode;
        var component = await _dbContext.MstPayrollComponents.AsNoTracking()
            .Where(c => !c.IsDelete && c.PayrollComponentCode == code)
            .Select(c => new { c.Id, c.IsActive, c.ComponentType, c.IsTaxable })
            .FirstOrDefaultAsync(cancellationToken);

        if (isAddition)
        {
            if (component is null || !component.IsActive || component.ComponentType != "Earning" || !component.IsTaxable)
                throw new PayrollMedicalFeeCorrectionBlockedException(
                    $"Komponen jasa tenaga medis ({code}) harus aktif, bertipe penghasilan, dan kena pajak sebelum koreksi penambah dapat diterapkan.");
        }
        else if (component is null || !component.IsActive || component.ComponentType != "Deduction")
        {
            throw new PayrollMedicalFeeCorrectionBlockedException(
                $"Komponen potongan koreksi jasa medis ({code}) belum ada, tidak aktif, atau bukan bertipe potongan. " +
                "Buat komponennya di Data Induk > Komponen Penggajian sebelum koreksi pengurang dapat diterapkan.");
        }

        return component!.Id;
    }

    private PrlPayrollVariableInput AddInput(
        MdfServiceFeeAdjustment adjustment, PrlPayrollRunEmployee runEmployee, Guid componentId, Guid actorUserId, DateTime now, string note)
    {
        var number = $"{CorrectionNumberPrefix}{adjustment.AdjustmentNumber}";
        var input = new PrlPayrollVariableInput
        {
            PayrollRunEmployeeId = runEmployee.Id,
            PayrollComponentId = componentId,
            InputNumber = number.Length <= 50 ? number : number[..50],
            InputDate = DateOnly.FromDateTime(now),
            InputType = InputType,
            InputStatus = InputStatusApproved,
            CurrencyCode = runEmployee.CurrencyCode,
            Quantity = 1m,
            Rate = adjustment.Amount,
            Amount = adjustment.Amount,
            SourceType = PayrollVariableInputSources.MedicalFeeCorrection,
            SourceId = adjustment.Id,
            Notes = note.Length <= 1000 ? note : note[..1000],
            SubmittedAt = now,
            SubmittedByUserId = actorUserId,
            VerifiedAt = adjustment.ApprovedAt ?? now,
            VerifiedByUserId = adjustment.ApprovedBy ?? actorUserId,
            CreateDateTime = now,
            CreateBy = actorUserId
        };
        _dbContext.PrlPayrollVariableInputs.Add(input);
        return input;
    }

    /// <summary>Run yang sudah dihitung dimundurkan supaya wajib dihitung ulang sebelum diajukan (pola klaim manual dan restitusi).</summary>
    private static void ReopenForRecalculation(PrlPayrollRun run, Guid actorUserId, DateTime now)
    {
        if (string.Equals(run.RunStatus, PayrollRunStatuses.Calculated, StringComparison.OrdinalIgnoreCase))
            run.RunStatus = PayrollRunStatuses.CollectingInput;
        run.UpdateDateTime = now;
        run.UpdateBy = actorUserId;
    }

    private async Task AcquireRunLockAsync(Guid runId, CancellationToken cancellationToken)
    {
        // pg_advisory_xact_lock hanya ada di PostgreSQL; penyedia lain (uji) dilewati — pola AccYearEndClosingService.
        if (!_dbContext.Database.IsNpgsql()) return;
        await _dbContext.Database.ExecuteSqlRawAsync(
            "SELECT pg_advisory_xact_lock(hashtext({0}));", [PayrollTransactionRunner.RunLockKey(runId)], cancellationToken);
    }
}
