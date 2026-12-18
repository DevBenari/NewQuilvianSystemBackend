using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.AccountingIntegration.Models;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.AccountingIntegration.Services;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.CashManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.MasterData.Models;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Dtos;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Models;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Purchasing.Models;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Purchasing.Services;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Services.Logging;
using System.Data;

namespace QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Services;

/// <summary>
/// Layanan pembayaran keluar dan potongan AP (BE-FIN-020, FIN-DES-015, FIN-DES-026..028, 02-backend-architecture.md §4.22).
/// Diperluas oleh BE-FIN-036 (FIN-DES-045..047, FIN-DEC-057): pemakaian Deposit Retur sebagai sumber dana.
/// Diperluas oleh BE-FIN-154 (FIN-DES-146, FIN-DES-147, FIN-DEC-300, FIN-DEC-304): pembayaran MEDICAL_SERVICE — alokasi hanya ke
/// utang jasa medis milik penerima (boleh sebagian), satu baris PPh 21 dihitung sistem lewat FinanceMedicalServiceTaxService
/// (dihitung ulang saat disimpan, diajukan, dan disetujui; dibekukan sesudah disetujui), dan saat PAID: utang, mutasi
/// PEMBAYARAN-DOKUMEN, kejadian PEMBAYARAN-HUTANG-DOKTER.
/// </summary>
public sealed class FinancePaymentService
{
    private const string LogCategory = "Corporate.FinanceManagement.Payable";
    private readonly ApplicationDbContext _dbContext;
    private readonly LoggerService _loggerService;
    private readonly FinanceAccountingOutboxService _accountingOutboxService;
    private readonly FinanceSupplierReturnService _supplierReturnService;
    private readonly FinanceSubledgerMovementService _subledgerMovementService;
    private readonly FinanceApprovalAuthorizationService _approvalAuthorizationService;
    private readonly FinanceMedicalServiceTaxService _medicalServiceTaxService;

    public FinancePaymentService(
        ApplicationDbContext dbContext,
        LoggerService loggerService,
        FinanceAccountingOutboxService accountingOutboxService,
        FinanceSupplierReturnService supplierReturnService,
        FinanceSubledgerMovementService subledgerMovementService,
        FinanceApprovalAuthorizationService approvalAuthorizationService,
        FinanceMedicalServiceTaxService medicalServiceTaxService)
    {
        _medicalServiceTaxService = medicalServiceTaxService;
        _dbContext = dbContext;
        _loggerService = loggerService;
        _accountingOutboxService = accountingOutboxService;
        _supplierReturnService = supplierReturnService;
        _subledgerMovementService = subledgerMovementService;
        _approvalAuthorizationService = approvalAuthorizationService;
    }

    // ------------------------------------------------------------------------------------
    // 1. Pembuatan Draft Pembayaran (FIN-DEC-019, FIN-DES-015, state-transition-matrix.md §6)
    // ------------------------------------------------------------------------------------

    public async Task<FinPayment> CreateDraftAsync(
        string paymentType,
        Guid payeeReferenceId,
        Guid bankAccountId,
        string paymentMethod,
        string? notes,
        IReadOnlyList<PaymentAllocationRequest> allocations,
        IReadOnlyList<PaymentDeductionRequest>? deductions,
        Guid actorUserId,
        CancellationToken cancellationToken)
    {
        var normalizedPaymentType = ValidatePaymentType(paymentType);
        var normalizedPaymentMethod = ValidatePaymentMethod(paymentMethod);
        if (payeeReferenceId == Guid.Empty)
            throw new PaymentBadRequestException("Identitas penerima pembayaran (PayeeReferenceId) wajib diisi.");
        if (allocations is not { Count: > 0 })
            throw new PaymentBadRequestException("Rincian alokasi utang wajib diisi minimal satu baris.");

        // FIN-VAL-055: Rekening sumber harus aktif.
        var bankAccount = await _dbContext.MstBankAccounts.AsNoTracking()
            .SingleOrDefaultAsync(x => x.Id == bankAccountId && !x.IsDelete, cancellationToken)
            ?? throw new KeyNotFoundException("Rekening bank sumber pembayaran tidak ditemukan.");
        if (!bankAccount.IsActive)
            throw new PaymentValidationException("Rekening sumber pembayaran sedang tidak aktif.");

        // FIN-VAL-057: Utang yang sama tidak boleh dibayar dua kali dalam satu pembayaran.
        var duplicatePayable = allocations.GroupBy(x => x.PayableId).FirstOrDefault(g => g.Count() > 1);
        if (duplicatePayable is not null)
            throw new PaymentBadRequestException($"Utang {duplicatePayable.Key} muncul lebih dari sekali dalam pembayaran ini.");

        // Validasi dan susun baris alokasi
        var allocationEntities = new List<FinPaymentAllocation>(allocations.Count);
        var medicalServicePayeeTypes = new HashSet<string>();
        decimal totalAmount = 0m;

        foreach (var alloc in allocations)
        {
            var allocPayableType = ValidatePayableType(alloc.PayableType);
            if (alloc.Amount <= 0)
                throw new PaymentBadRequestException("Nilai alokasi pembayaran harus lebih dari nol.");

            if (allocPayableType == FinPaymentAllocationPayableTypes.Supplier)
            {
                var payable = await _dbContext.FinSupplierPayables.AsNoTracking()
                    .SingleOrDefaultAsync(x => x.Id == alloc.PayableId && !x.IsDelete, cancellationToken)
                    ?? throw new KeyNotFoundException($"Utang supplier {alloc.PayableId} tidak ditemukan.");

                EnsureSupplierAllocationMatchesPayee(normalizedPaymentType, payeeReferenceId, payable);

                if (payable.Status is FinSupplierPayableStatuses.Cancelled or FinSupplierPayableStatuses.Paid)
                    throw new PaymentValidationException(
                        $"Utang {payable.PayableNumber} berstatus {payable.Status} sehingga tidak dapat dibayar.");

                // FIN-VAL-053: Alokasi tidak boleh melebihi sisa utang.
                if (alloc.Amount > payable.OutstandingAmount)
                    throw new PaymentValidationException(
                        $"Nilai pembayaran melebihi sisa utang {payable.PayableNumber}. Sisa Rp {payable.OutstandingAmount:N0}.");

                allocationEntities.Add(new FinPaymentAllocation
                {
                    PayableType = FinPaymentAllocationPayableTypes.Supplier,
                    SupplierPayableId = payable.Id,
                    MedicalServicePayableId = null,
                    Amount = alloc.Amount,
                    IsReversal = false,
                    CreateDateTime = DateTime.UtcNow,
                    CreateBy = actorUserId
                });
            }
            else
            {
                // BE-FIN-154 (FIN-DES-146, FIN-VAL-317/318): utang jasa medis milik penerima, nominal ≤ sisa; sebagian boleh.
                var (allocation, payeeType) = await BuildMedicalServiceAllocationAsync(
                    normalizedPaymentType, payeeReferenceId, alloc, actorUserId, cancellationToken);
                medicalServicePayeeTypes.Add(payeeType);
                allocationEntities.Add(allocation);
            }

            totalAmount += alloc.Amount;
        }

        if (totalAmount <= 0)
            throw new PaymentBadRequestException("Total pembayaran harus lebih dari nol.");

        // Validasi dan susun baris potongan/tambahan (FR-FIN-050, Amendment A.3)
        var deductionEntities = new List<FinPaymentDeduction>();
        decimal deductionAmount = 0m;
        decimal additionAmount = 0m;

        if (deductions is { Count: > 0 })
        {
            foreach (var ded in deductions)
            {
                // BE-FIN-153: satu jalur validasi untuk susun dan ubah draft (FIN-VAL-321, FIN-VAL-322).
                var entity = BuildDeduction(ded, actorUserId);

                if (entity.Direction == FinPaymentDeductionDirections.Deduction)
                    deductionAmount += entity.Amount;
                else
                    additionAmount += entity.Amount;

                deductionEntities.Add(entity);
            }
        }

        // BE-FIN-154 (FIN-DES-147, MF-DEC-020): satu baris PPh 21 dihitung sistem dari bruto pajak alokasi (K-18; potongan
        // lain tidak mengurangi DPP); dihitung ulang setiap draft disimpan.
        if (normalizedPaymentType == FinPaymentTypes.MedicalService)
        {
            EnsureNoTypedPph21(deductionEntities);
            var taxLine = await BuildMedicalServiceTaxLineAsync(
                SingleMedicalServicePayeeType(medicalServicePayeeTypes), payeeReferenceId, MedicalAllocationPairs(allocationEntities), null,
                actorUserId, cancellationToken);
            if (taxLine is not null)
            {
                deductionEntities.Add(taxLine);
                deductionAmount += taxLine.Amount;
            }
        }

        // FR-FIN-050, CK_FinPayment_NetTransfer: NetTransferAmount = TotalAmount - DeductionAmount + AdditionAmount
        var netTransferAmount = totalAmount - deductionAmount + additionAmount;
        if (netTransferAmount < 0)
            throw new PaymentValidationException(
                $"Nilai transfer bersih tidak boleh kurang dari nol. Total utang Rp {totalAmount:N0}, potongan Rp {deductionAmount:N0}, tambahan Rp {additionAmount:N0}.");

        // FIN-DEC-022, FIN-DEC-052: Penentuan jenjang persetujuan
        var approvalTier = FinanceApprovalTierResolver.Resolve(totalAmount);

        var payment = new FinPayment
        {
            PaymentNumber = GeneratePaymentNumber(),
            PaymentType = normalizedPaymentType,
            PayeeReferenceId = payeeReferenceId,
            BankAccountId = bankAccountId,
            PaymentMethod = normalizedPaymentMethod,
            TotalAmount = totalAmount,
            AllocatedAmount = totalAmount, // Teralokasi penuh pada saat penyusunan draft
            DeductionAmount = deductionAmount,
            AdditionAmount = additionAmount,
            NetTransferAmount = netTransferAmount,
            Status = FinPaymentStatuses.Draft,
            ApprovalTier = approvalTier,
            RequestedBy = actorUserId,
            RequestedAt = DateTimeOffset.UtcNow,
            Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim(),
            CreateDateTime = DateTime.UtcNow,
            CreateBy = actorUserId
        };

        foreach (var item in allocationEntities) payment.Allocations.Add(item);
        foreach (var item in deductionEntities) payment.Deductions.Add(item);

        _dbContext.FinPayments.Add(payment);
        await _dbContext.SaveChangesAsync(cancellationToken);
        await AuditAsync("CreateDraft", payment.Id, actorUserId);
        return payment;
    }

    // ------------------------------------------------------------------------------------
    // 2. Pengubahan Draft Pembayaran (state-transition-matrix.md §6)
    // ------------------------------------------------------------------------------------

    public async Task<FinPayment> UpdateDraftAsync(
        Guid paymentId,
        Guid expectedRowVersion,
        Guid bankAccountId,
        string paymentMethod,
        string? notes,
        IReadOnlyList<PaymentAllocationRequest> allocations,
        IReadOnlyList<PaymentDeductionRequest>? deductions,
        Guid actorUserId,
        CancellationToken cancellationToken)
    {
        var payment = await _dbContext.FinPayments
            .Include(x => x.Allocations)
            .Include(x => x.Deductions)
            .SingleOrDefaultAsync(x => x.Id == paymentId && !x.IsDelete, cancellationToken)
            ?? throw new KeyNotFoundException("Pembayaran tidak ditemukan.");

        EnsureCurrent(payment.RowVersion, expectedRowVersion);

        if (payment.Status != FinPaymentStatuses.Draft)
            throw new PaymentValidationException($"Hanya pembayaran berstatus DRAFT yang dapat diubah. Status saat ini: {payment.Status}.");

        var normalizedPaymentMethod = ValidatePaymentMethod(paymentMethod);
        var bankAccount = await _dbContext.MstBankAccounts.AsNoTracking()
            .SingleOrDefaultAsync(x => x.Id == bankAccountId && !x.IsDelete, cancellationToken)
            ?? throw new KeyNotFoundException("Rekening bank sumber pembayaran tidak ditemukan.");
        if (!bankAccount.IsActive)
            throw new PaymentValidationException("Rekening sumber pembayaran sedang tidak aktif.");

        if (allocations is not { Count: > 0 })
            throw new PaymentBadRequestException("Rincian alokasi utang wajib diisi minimal satu baris.");

        var duplicatePayable = allocations.GroupBy(x => x.PayableId).FirstOrDefault(g => g.Count() > 1);
        if (duplicatePayable is not null)
            throw new PaymentBadRequestException($"Utang {duplicatePayable.Key} muncul lebih dari sekali dalam pembayaran ini.");

        // Bersihkan alokasi & potongan lama
        var allocationsToRemove = payment.Allocations.ToHashSet();
        _dbContext.FinPaymentAllocations.RemoveRange(payment.Allocations);
        _dbContext.FinPaymentDeductions.RemoveRange(payment.Deductions);

        decimal totalAmount = 0m;
        var medicalServicePayeeTypes = new HashSet<string>();
        foreach (var alloc in allocations)
        {
            var allocPayableType = ValidatePayableType(alloc.PayableType);
            if (alloc.Amount <= 0)
                throw new PaymentBadRequestException("Nilai alokasi pembayaran harus lebih dari nol.");

            if (allocPayableType == FinPaymentAllocationPayableTypes.Supplier)
            {
                var payable = await _dbContext.FinSupplierPayables.AsNoTracking()
                    .SingleOrDefaultAsync(x => x.Id == alloc.PayableId && !x.IsDelete, cancellationToken)
                    ?? throw new KeyNotFoundException($"Utang supplier {alloc.PayableId} tidak ditemukan.");

                EnsureSupplierAllocationMatchesPayee(payment.PaymentType, payment.PayeeReferenceId, payable);

                if (payable.Status is FinSupplierPayableStatuses.Cancelled or FinSupplierPayableStatuses.Paid)
                    throw new PaymentValidationException($"Utang {payable.PayableNumber} berstatus {payable.Status} sehingga tidak dapat dibayar.");

                if (alloc.Amount > payable.OutstandingAmount)
                    throw new PaymentValidationException($"Nilai pembayaran melebihi sisa utang {payable.PayableNumber}. Sisa Rp {payable.OutstandingAmount:N0}.");

                payment.Allocations.Add(new FinPaymentAllocation
                {
                    PaymentId = payment.Id,
                    PayableType = FinPaymentAllocationPayableTypes.Supplier,
                    SupplierPayableId = payable.Id,
                    Amount = alloc.Amount,
                    IsReversal = false,
                    CreateDateTime = DateTime.UtcNow,
                    CreateBy = actorUserId
                });
            }
            else
            {
                // BE-FIN-154 (FIN-DES-146, FIN-VAL-317/318)
                var (allocation, payeeType) = await BuildMedicalServiceAllocationAsync(
                    payment.PaymentType, payment.PayeeReferenceId, alloc, actorUserId, cancellationToken);
                allocation.PaymentId = payment.Id;
                medicalServicePayeeTypes.Add(payeeType);
                payment.Allocations.Add(allocation);
            }
            totalAmount += alloc.Amount;
        }

        decimal deductionAmount = 0m;
        decimal additionAmount = 0m;
        var newDeductions = new List<FinPaymentDeduction>();
        if (deductions is { Count: > 0 })
        {
            foreach (var ded in deductions)
            {
                // BE-FIN-153: satu jalur validasi untuk susun dan ubah draft (FIN-VAL-321, FIN-VAL-322).
                var entity = BuildDeduction(ded, actorUserId);
                entity.PaymentId = payment.Id;
                newDeductions.Add(entity);

                if (entity.Direction == FinPaymentDeductionDirections.Deduction)
                    deductionAmount += entity.Amount;
                else
                    additionAmount += entity.Amount;

                payment.Deductions.Add(entity);
            }
        }

        // BE-FIN-154 (FIN-DES-147): PPh 21 sistem dihitung ulang setiap draft disimpan.
        if (payment.PaymentType == FinPaymentTypes.MedicalService)
        {
            EnsureNoTypedPph21(newDeductions);
            var taxLine = await BuildMedicalServiceTaxLineAsync(
                SingleMedicalServicePayeeType(medicalServicePayeeTypes), payment.PayeeReferenceId,
                MedicalAllocationPairs(payment.Allocations.Where(a => !allocationsToRemove.Contains(a))), payment.Id,
                actorUserId, cancellationToken);
            if (taxLine is not null)
            {
                taxLine.PaymentId = payment.Id;
                payment.Deductions.Add(taxLine);
                deductionAmount += taxLine.Amount;
            }
        }

        // FR-FIN-050, CK_FinPayment_NetTransfer: NetTransferAmount = TotalAmount - DeductionAmount + AdditionAmount - DepositAppliedAmount
        var netTransferAmount = totalAmount - deductionAmount + additionAmount - payment.DepositAppliedAmount;
        if (netTransferAmount < 0)
            throw new PaymentValidationException(
                $"Nilai transfer bersih tidak boleh kurang dari nol. Total utang Rp {totalAmount:N0}, potongan Rp {deductionAmount:N0}, tambahan Rp {additionAmount:N0}, deposit retur Rp {payment.DepositAppliedAmount:N0}.");

        payment.BankAccountId = bankAccountId;
        payment.PaymentMethod = normalizedPaymentMethod;
        payment.Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();
        payment.TotalAmount = totalAmount;
        payment.AllocatedAmount = totalAmount;
        payment.DeductionAmount = deductionAmount;
        payment.AdditionAmount = additionAmount;
        payment.NetTransferAmount = netTransferAmount;
        payment.ApprovalTier = FinanceApprovalTierResolver.Resolve(totalAmount);
        payment.UpdateDateTime = DateTime.UtcNow;
        payment.UpdateBy = actorUserId;
        payment.RowVersion = Guid.NewGuid();

        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            throw Stale(ex);
        }

        await AuditAsync("UpdateDraft", payment.Id, actorUserId);
        return payment;
    }

    // ------------------------------------------------------------------------------------
    // 3. Pengajuan Pembayaran (DRAFT -> SUBMITTED) (state-transition-matrix.md §6)
    // ------------------------------------------------------------------------------------

    public async Task<FinPayment> SubmitAsync(
        Guid paymentId,
        Guid expectedRowVersion,
        Guid actorUserId,
        CancellationToken cancellationToken)
    {
        var payment = await _dbContext.FinPayments
            .Include(x => x.Allocations)
            .Include(x => x.Deductions)
            .SingleOrDefaultAsync(x => x.Id == paymentId && !x.IsDelete, cancellationToken)
            ?? throw new KeyNotFoundException("Pembayaran tidak ditemukan.");

        EnsureCurrent(payment.RowVersion, expectedRowVersion);

        if (payment.Status != FinPaymentStatuses.Draft)
            throw new PaymentValidationException($"Hanya pembayaran berstatus DRAFT yang dapat diajukan. Status saat ini: {payment.Status}.");

        // FIN-VAL-050: Total pembayaran harus sama dengan rincian utang yang dilunasi
        if (payment.TotalAmount != payment.AllocatedAmount)
            throw new PaymentValidationException(
                $"Total pembayaran Rp {payment.TotalAmount:N0} tidak sama dengan jumlah utang yang dipilih Rp {payment.AllocatedAmount:N0}.");

        // BE-FIN-ADJ-003 (R-1): selisih dapat muncul setelah draf dibuat (koreksi Medical Fee disetujui kemudian).
        await EnsureMedicalServiceAllocationsHaveNoDifferenceAsync(payment, cancellationToken);

        // BE-FIN-154 (FIN-DES-147): PPh 21 sistem dihitung ulang saat diajukan.
        await RecalculateMedicalServiceTaxAsync(payment, actorUserId, cancellationToken);

        // FIN-VAL-091: Nilai transfer harus lebih dari nol bila tidak memakai deposit retur (FIN-VAL-091 diubah BE-FIN-036)
        if (payment.NetTransferAmount == 0m && payment.DepositAppliedAmount == 0m)
            throw new PaymentValidationException(
                "Seluruh jasa habis oleh potongan, sehingga tidak ada uang yang perlu ditransfer. Selesaikan lewat koreksi utang, bukan pembayaran.");

        payment.Status = FinPaymentStatuses.Submitted;
        payment.UpdateDateTime = DateTime.UtcNow;
        payment.UpdateBy = actorUserId;
        payment.RowVersion = Guid.NewGuid();

        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            throw Stale(ex);
        }

        await AuditAsync("Submit", payment.Id, actorUserId);
        return payment;
    }

    // ------------------------------------------------------------------------------------
    // 4. Persetujuan Pembayaran (SUBMITTED -> APPROVED) (state-transition-matrix.md §6)
    // ------------------------------------------------------------------------------------

    public async Task<FinPayment> ApproveAsync(
        Guid paymentId,
        Guid expectedRowVersion,
        Guid actorUserId,
        CancellationToken cancellationToken)
    {
        var payment = await _dbContext.FinPayments
            .Include(x => x.Allocations)
            .Include(x => x.Deductions)
            .SingleOrDefaultAsync(x => x.Id == paymentId && !x.IsDelete, cancellationToken)
            ?? throw new KeyNotFoundException("Pembayaran tidak ditemukan.");

        EnsureCurrent(payment.RowVersion, expectedRowVersion);

        if (payment.Status != FinPaymentStatuses.Submitted)
            throw new PaymentValidationException($"Hanya pembayaran berstatus SUBMITTED yang dapat disetujui. Status saat ini: {payment.Status}.");

        // FIN-VAL-051 & CK_FinPayment_MakerChecker: Pengaju tidak boleh menyetujui pembayarannya sendiri
        if (actorUserId == payment.RequestedBy)
            throw new PaymentValidationException("Pengaju tidak boleh menyetujui pembayarannya sendiri.");

        // FIN-VAL-052 (403): penyetuju harus sesuai jenjang nominal. Sebelumnya hanya self-approval
        // yang dicegah, sehingga pembayaran TIER_2 (>= Rp 50.000.000) dapat disetujui siapa pun yang
        // memegang permission Approve. Pola sama dengan FinancePurchasingInvoiceService.ApproveAsync.
        // ApprovalTier pada FinPayment boleh null (kolom nullable, baris lama); bila kosong jenjang
        // dihitung ulang dari total supaya tidak ada pembayaran besar yang lolos tanpa jenjang.
        var approvalTier = payment.ApprovalTier ?? FinanceApprovalTierResolver.Resolve(payment.TotalAmount);
        var canApprove = await _approvalAuthorizationService.CanApproveAsync(actorUserId, approvalTier, cancellationToken);
        if (!canApprove)
            throw new PaymentForbiddenException("Nominal pembayaran ini memerlukan persetujuan tingkat yang lebih tinggi.");

        // BE-FIN-ADJ-003 (R-1): jangan menyetujui pembayaran atas utang yang kini berselisih dari nilai jasa.
        await EnsureMedicalServiceAllocationsHaveNoDifferenceAsync(payment, cancellationToken);

        IDbContextTransaction? transaction = null;
        try
        {
            // K-04: PPh jasa medis memperhitungkan pembayaran lain orang itu yang sudah disetujui. Persetujuan untuk penerima yang
            // sama diantrekan; ReadCommitted supaya yang menunggu membaca persetujuan sebelumnya sesudah kunci didapat.
            if (payment.PaymentType == FinPaymentTypes.MedicalService && _dbContext.Database.IsRelational())
            {
                transaction = await _dbContext.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);
                await AcquireLockAsync($"FIN_MEDICAL_TAX_{payment.PayeeReferenceId:N}", cancellationToken);
            }

            // BE-FIN-154 (FIN-DES-147, X.T10): PPh 21 sistem dihitung ulang dengan Kebijakan PPh yang berlaku saat disetujui,
            // lalu DIBEKUKAN — sesudah APPROVED tidak ada jalur yang menghitung ulang (mark-paid memakai nilai ini apa adanya).
            await RecalculateMedicalServiceTaxAsync(payment, actorUserId, cancellationToken);
            if (payment.NetTransferAmount == 0m && payment.DepositAppliedAmount == 0m)
                throw new PaymentValidationException(
                    "Seluruh jasa habis oleh potongan, sehingga tidak ada uang yang perlu ditransfer. Selesaikan lewat koreksi utang, bukan pembayaran.");

            payment.Status = FinPaymentStatuses.Approved;
            payment.ApprovedBy = actorUserId;
            payment.ApprovedAt = DateTimeOffset.UtcNow;
            payment.UpdateDateTime = DateTime.UtcNow;
            payment.UpdateBy = actorUserId;
            payment.RowVersion = Guid.NewGuid();

            await _dbContext.SaveChangesAsync(cancellationToken);
            await CommitAsync(transaction, cancellationToken);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            await RollbackAsync(transaction);
            throw Stale(ex);
        }
        catch
        {
            await RollbackAsync(transaction);
            throw;
        }
        finally
        {
            if (transaction is not null) await transaction.DisposeAsync();
        }

        await AuditAsync("Approve", payment.Id, actorUserId);
        return payment;
    }

    // ------------------------------------------------------------------------------------
    // 5. Penolakan Pembayaran (SUBMITTED -> REJECTED) (state-transition-matrix.md §6)
    // ------------------------------------------------------------------------------------

    public async Task<FinPayment> RejectAsync(
        Guid paymentId,
        Guid expectedRowVersion,
        string rejectionReason,
        Guid actorUserId,
        CancellationToken cancellationToken)
    {
        IDbContextTransaction? transaction = null;
        try
        {
            transaction = await BeginTransactionAsync(cancellationToken);
            await AcquireLockAsync($"FIN_PAYMENT_{paymentId:N}", cancellationToken);

            var payment = await _dbContext.FinPayments
                .SingleOrDefaultAsync(x => x.Id == paymentId && !x.IsDelete, cancellationToken)
                ?? throw new KeyNotFoundException("Pembayaran tidak ditemukan.");

            EnsureCurrent(payment.RowVersion, expectedRowVersion);

            if (payment.Status != FinPaymentStatuses.Submitted)
                throw new PaymentValidationException($"Hanya pembayaran berstatus SUBMITTED yang dapat ditolak. Status saat ini: {payment.Status}.");

            var reason = ValidateText(rejectionReason, "Alasan penolakan", maxLength: 500);

            payment.Status = FinPaymentStatuses.Rejected;
            payment.RejectionReason = reason;
            payment.ApprovedBy = actorUserId;
            payment.ApprovedAt = DateTimeOffset.UtcNow;

            // FIN-DES-046: pelepasan deposit saat REJECTED
            if (payment.DepositAppliedAmount > 0)
            {
                await _supplierReturnService.ReleaseReservedByPaymentAsync(payment.Id, actorUserId, cancellationToken);
                payment.DepositAppliedAmount = 0m;
                payment.NetTransferAmount = payment.TotalAmount - payment.DeductionAmount + payment.AdditionAmount;
            }

            payment.UpdateDateTime = DateTime.UtcNow;
            payment.UpdateBy = actorUserId;
            payment.RowVersion = Guid.NewGuid();

            await _dbContext.SaveChangesAsync(cancellationToken);
            await CommitAsync(transaction, cancellationToken);
            await AuditAsync("Reject", payment.Id, actorUserId);
            return payment;
        }
        catch (DbUpdateConcurrencyException ex)
        {
            await RollbackAsync(transaction);
            throw Stale(ex);
        }
        catch
        {
            await RollbackAsync(transaction);
            throw;
        }
        finally
        {
            if (transaction is not null) await transaction.DisposeAsync();
        }
    }

    // ------------------------------------------------------------------------------------
    // 6. Penandaan Pembayaran Lunas / Uang Keluar (APPROVED -> PAID)
    //    (FR-FIN-050, FR-FIN-051, state-transition-matrix.md §6)
    // ------------------------------------------------------------------------------------

    public async Task<FinPayment> MarkPaidAsync(
        Guid paymentId,
        Guid expectedRowVersion,
        string? referenceNumber,
        Guid actorUserId,
        CancellationToken cancellationToken)
    {
        IDbContextTransaction? transaction = null;
        try
        {
            transaction = await BeginTransactionAsync(cancellationToken);
            await AcquireLockAsync($"FIN_PAYMENT_{paymentId:N}", cancellationToken);

            var payment = await _dbContext.FinPayments
                .Include(x => x.Allocations)
                .SingleOrDefaultAsync(x => x.Id == paymentId && !x.IsDelete, cancellationToken)
                ?? throw new KeyNotFoundException("Pembayaran tidak ditemukan.");

            EnsureCurrent(payment.RowVersion, expectedRowVersion);

            // state-transition-matrix.md §6: DRAFT/SUBMITTED ditolak ("Wajib lewat pengajuan dan persetujuan")
            // PAID ditolak ("Status akhir")
            if (payment.Status != FinPaymentStatuses.Approved)
                throw new PaymentValidationException(
                    $"Pembayaran berstatus {payment.Status} tidak dapat ditandai lunas. Pembayaran harus berstatus APPROVED terlebih dahulu.");

            // FIN-VAL-056: Nomor bukti transfer wajib hanya bila NetTransferAmount > 0 (diubah BE-FIN-036)
            string? refNumber;
            if (payment.NetTransferAmount > 0)
            {
                refNumber = ValidateText(referenceNumber, "Nomor bukti transfer", maxLength: 150);
            }
            else
            {
                refNumber = string.IsNullOrWhiteSpace(referenceNumber) ? null : referenceNumber.Trim();
            }

            // FR-FIN-051: Sisa utang berkurang sebesar alokasinya, bukan sebesar uang yang ditransfer.
            // FinancePaymentService adalah SATU-SATUNYA penulis PaidAmount pada FinSupplierPayable (BE-FIN-019 note 5).
            foreach (var alloc in payment.Allocations)
            {
                if (alloc.SupplierPayableId.HasValue)
                {
                    await AcquireLockAsync($"FIN_PAYABLE_{alloc.SupplierPayableId.Value:N}", cancellationToken);
                    var payable = await _dbContext.FinSupplierPayables
                        .SingleOrDefaultAsync(x => x.Id == alloc.SupplierPayableId.Value && !x.IsDelete, cancellationToken)
                        ?? throw new KeyNotFoundException($"Utang supplier {alloc.SupplierPayableId.Value} tidak ditemukan.");

                    if (payable.Status is FinSupplierPayableStatuses.Cancelled)
                        throw new PaymentValidationException($"Utang supplier {payable.PayableNumber} telah dibatalkan.");

                    if (alloc.Amount > payable.OutstandingAmount)
                        throw new PaymentValidationException(
                            $"Nilai alokasi Rp {alloc.Amount:N0} melebihi sisa utang {payable.PayableNumber} (Rp {payable.OutstandingAmount:N0}).");

                    var prevOutstanding = payable.OutstandingAmount;
                    payable.OutstandingAmount -= alloc.Amount;
                    payable.PaidAmount += alloc.Amount;

                    if (payable.OutstandingAmount == 0m)
                        payable.Status = FinSupplierPayableStatuses.Paid;
                    else
                        payable.Status = FinSupplierPayableStatuses.Partial;

                    payable.UpdateDateTime = DateTime.UtcNow;
                    payable.UpdateBy = actorUserId;
                    payable.RowVersion = Guid.NewGuid();

                    // BE-FIN-061, FIN-DES-079: Mutasi subledger PEMBAYARAN-DOKUMEN (satu baris per alokasi utang supplier)
                    // Tanggal bisnis disalin dari FinPayment.ApprovedAt dalam WIB (FIN-DEC-130), BUKAN dari PaidAt!
                    var approvedAt = payment.ApprovedAt ?? DateTimeOffset.UtcNow;
                    var approvedAtWibDate = FinanceBusinessDate.ToDateOnly(approvedAt);
                    var fundingSourceType = string.Equals(payment.PaymentMethod, "CASH", StringComparison.OrdinalIgnoreCase) ? "CASH" : "BANK_ACCOUNT";

                    await _subledgerMovementService.RecordSupplierPayableMovementAsync(
                        payable: payable,
                        movementType: FinSupplierPayableMovementTypes.PembayaranDokumen,
                        deltaAmount: -alloc.Amount,
                        balanceBefore: prevOutstanding,
                        occurredAt: DateTimeOffset.UtcNow,
                        actorUserId: actorUserId,
                        correlationId: payable.Id,
                        causationId: payment.Id,
                        businessDateOverride: approvedAtWibDate,
                        paymentId: payment.Id,
                        paymentAllocationId: alloc.Id,
                        paymentMethodCode: payment.PaymentMethod,
                        fundingSourceType: fundingSourceType,
                        fundingSourceId: payment.BankAccountId,
                        referenceNumber: payment.PaymentNumber,
                        notes: $"Pembayaran dokumen {payment.PaymentNumber} alokasi {alloc.Amount:N0}",
                        cancellationToken: cancellationToken);
                }
                else if (alloc.MedicalServicePayableId.HasValue)
                {
                    // BE-FIN-154 (FIN-DES-146, FR-FIN-292): sisa utang jasa medis berkurang sebesar alokasi (bukan transfer
                    // bersih), status PARTIAL/PAID, dan satu mutasi PEMBAYARAN-DOKUMEN di transaksi yang sama (FIN-VAL-329).
                    await AcquireLockAsync($"FIN_PAYABLE_{alloc.MedicalServicePayableId.Value:N}", cancellationToken);
                    var medicalPayable = await _dbContext.FinMedicalServicePayables
                        .SingleOrDefaultAsync(x => x.Id == alloc.MedicalServicePayableId.Value && !x.IsDelete, cancellationToken)
                        ?? throw new KeyNotFoundException($"Utang jasa medis {alloc.MedicalServicePayableId.Value} tidak ditemukan.");

                    if (medicalPayable.Status is not (FinMedicalServicePayableStatuses.Outstanding or FinMedicalServicePayableStatuses.Partial))
                        throw new PaymentValidationException(
                            $"Utang jasa medis {medicalPayable.PayableNumber} berstatus {medicalPayable.Status} sehingga tidak dapat dibayar.");

                    // BE-FIN-ADJ-003 (R-1) GERBANG KERAS: di dalam kunci FIN_PAYABLE_{id} dan transaksi yang sama dengan penulisan
                    // saldo. Persetujuan koreksi Medical Fee mengambil kunci yang sama, jadi selisih tidak dapat muncul di antara
                    // pemeriksaan ini dan posting. Pembayaran yang sudah APPROVED tertahan sampai selisih selesai.
                    await MedicalServicePayableDifferenceReader.EnsureNoUnresolvedDifferenceAsync(
                        _dbContext, medicalPayable.Id, cancellationToken);

                    // FIN-VAL-318: diperiksa ulang di dalam kunci — pembayaran lain mungkin sudah lunas lebih dulu.
                    if (alloc.Amount > medicalPayable.OutstandingAmount)
                        throw new PaymentValidationException(
                            $"Nilai alokasi Rp {alloc.Amount:N0} melebihi sisa utang {medicalPayable.PayableNumber} (Rp {medicalPayable.OutstandingAmount:N0}).");

                    var prevMedicalOutstanding = medicalPayable.OutstandingAmount;
                    medicalPayable.OutstandingAmount -= alloc.Amount;
                    medicalPayable.PaidAmount += alloc.Amount;
                    medicalPayable.Status = medicalPayable.OutstandingAmount == 0m
                        ? FinMedicalServicePayableStatuses.Paid
                        : FinMedicalServicePayableStatuses.Partial;
                    medicalPayable.UpdateDateTime = DateTime.UtcNow;
                    medicalPayable.UpdateBy = actorUserId;
                    medicalPayable.RowVersion = Guid.NewGuid();

                    // Tanggal bisnis = tanggal disetujui (WIB), pola utang supplier (FIN-DEC-130).
                    var medicalApprovedAtWibDate = FinanceBusinessDate.ToDateOnly(payment.ApprovedAt ?? DateTimeOffset.UtcNow);
                    await _subledgerMovementService.RecordMedicalServicePayableMovementAsync(
                        payable: medicalPayable,
                        movementType: FinMedicalServicePayableMovementTypes.PembayaranDokumen,
                        amount: alloc.Amount,
                        balanceBefore: prevMedicalOutstanding,
                        occurredAt: DateTimeOffset.UtcNow,
                        actorUserId: actorUserId,
                        correlationId: medicalPayable.Id,
                        causationId: payment.Id,
                        businessDateOverride: medicalApprovedAtWibDate,
                        paymentId: payment.Id,
                        paymentAllocationId: alloc.Id,
                        referenceNumber: payment.PaymentNumber,
                        notes: $"Pembayaran jasa medis {payment.PaymentNumber} alokasi {alloc.Amount:N0}",
                        cancellationToken: cancellationToken);
                }
            }

            // FIN-DES-046: baris pemakaian deposit berstatus RESERVED berubah menjadi APPLIED
            if (payment.DepositAppliedAmount > 0)
            {
                await _supplierReturnService.MarkAppliedByPaymentAsync(payment.Id, actorUserId, cancellationToken);
            }

            payment.Status = FinPaymentStatuses.Paid;
            payment.PaidAt = DateTimeOffset.UtcNow;
            payment.ReferenceNumber = refNumber;
            payment.UpdateDateTime = DateTime.UtcNow;
            payment.UpdateBy = actorUserId;
            payment.RowVersion = Guid.NewGuid();

            // BE-FIN-153 (FIN-DES-148): masa pajak setiap baris jenis pajak diisi saat PAID dari tanggal bayar (WIB).
            // Baris yang sudah bermasa (pembalik/pengganti koreksi menyalin masa baris asli, BE-FIN-155) tidak diubah.
            var paidWibDate = FinanceBusinessDate.ToDateOnly(payment.PaidAt.Value);
            var taxLines = await _dbContext.FinPaymentDeductions
                .Where(d => d.PaymentId == payment.Id && !d.IsDelete && d.TaxPeriodYear == null
                    && (d.DeductionType == FinPaymentDeductionTypes.Pph21
                        || d.DeductionType == FinPaymentDeductionTypes.Pph23
                        || d.DeductionType == FinPaymentDeductionTypes.Pph4_2))
                .ToListAsync(cancellationToken);
            foreach (var taxLine in taxLines)
            {
                taxLine.TaxPeriodYear = paidWibDate.Year;
                taxLine.TaxPeriodMonth = (short)paidWibDate.Month;
                taxLine.UpdateDateTime = DateTime.UtcNow;
                taxLine.UpdateBy = actorUserId;
            }

            // BE-FIN-062, FIN-DES-081: Mutasi kas keluar PEMBAYARAN-TUNAI-DOKUMEN untuk FinPayment CASH (Sumber 4)
            // PENTING: Nilai mutasi kas adalah NetTransferAmount, BUKAN jumlah alokasi! (FIN-VAL-168)
            if (string.Equals(payment.PaymentMethod, "CASH", StringComparison.OrdinalIgnoreCase) && payment.NetTransferAmount > 0)
            {
                var approvedAt = payment.ApprovedAt ?? DateTimeOffset.UtcNow;
                var approvedAtWibDate = FinanceBusinessDate.ToDateOnly(approvedAt);
                await _subledgerMovementService.RecordCashMovementAsync(
                    movementType: FinCashMovementTypes.PembayaranTunaiDokumen,
                    direction: FinCashMovementDirections.Out,
                    amount: payment.NetTransferAmount,
                    businessDate: approvedAtWibDate,
                    occurredAt: payment.PaidAt ?? DateTimeOffset.UtcNow,
                    sourceReferenceType: FinCashMovementSourceReferenceTypes.Payment,
                    sourceReferenceId: payment.Id.ToString(),
                    actorUserId: actorUserId,
                    correlationId: payment.Id,
                    causationId: payment.Id,
                    paymentMethodCode: "CASH",
                    notes: $"Pembayaran kas dokumen {payment.PaymentNumber} net {payment.NetTransferAmount:N0}",
                    cancellationToken: cancellationToken);
            }

            var eventOccurredAt = DateTimeOffset.UtcNow;
            var apPaymentAmount = payment.TotalAmount - payment.DepositAppliedAmount;

            // FIN-DES-047, FIN-VAL-131: Stage event PEMBAYARAN-HUTANG-SUPPLIER hanya jika Amount > 0 (dilewati bila nol).
            // BE-FIN-154 (FIN-DES-146, integrasi X): pembayaran jasa medis memakai PEMBAYARAN-HUTANG-DOKTER (kode yang sudah ada)
            // dengan pola yang sama — nilai = jumlah alokasi, termasuk porsi potongannya; tanpa identitas penerima.
            if (apPaymentAmount > 0)
            {
                await _accountingOutboxService.StageEventAsync(new AccountingOutboxEventRequest
                {
                    EventTypeCode = payment.PaymentType == FinPaymentTypes.MedicalService
                        ? FinAccountingEventTypeCodes.PembayaranHutangDokter
                        : FinAccountingEventTypeCodes.PembayaranHutangSupplier,
                    SourceTransactionId = payment.PaymentNumber,
                    EventOccurredAt = eventOccurredAt,
                    AccountingDate = FinanceBusinessDate.ToDateOnly(eventOccurredAt),
                    Amount = apPaymentAmount,
                    CorrelationId = payment.Id,
                    CausationId = payment.Id,
                    ActorUserId = actorUserId
                }, cancellationToken);
            }

            // FIN-DES-047, FIN-DEC-061/066: Stage event PEMAKAIAN-KREDIT-RETUR-PEMBELIAN jika DepositAppliedAmount > 0
            if (payment.DepositAppliedAmount > 0)
            {
                await _accountingOutboxService.StageEventAsync(new AccountingOutboxEventRequest
                {
                    EventTypeCode = FinAccountingEventTypeCodes.PemakaianKreditReturPembelian,
                    SourceTransactionId = payment.PaymentNumber,
                    EventOccurredAt = eventOccurredAt,
                    AccountingDate = FinanceBusinessDate.ToDateOnly(eventOccurredAt),
                    Amount = payment.DepositAppliedAmount,
                    CorrelationId = payment.Id,
                    CausationId = payment.Id,
                    ActorUserId = actorUserId
                }, cancellationToken);
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
            await CommitAsync(transaction, cancellationToken);
            await AuditAsync("MarkPaid", payment.Id, actorUserId);
            return payment;
        }
        catch (DbUpdateConcurrencyException ex)
        {
            await RollbackAsync(transaction);
            throw Stale(ex);
        }
        catch
        {
            await RollbackAsync(transaction);
            throw;
        }
        finally
        {
            if (transaction is not null) await transaction.DisposeAsync();
        }
    }

    // ------------------------------------------------------------------------------------
    // 7. Pembatalan Pembayaran (state-transition-matrix.md §6)
    // ------------------------------------------------------------------------------------

    public async Task<FinPayment> CancelAsync(
        Guid paymentId,
        Guid expectedRowVersion,
        Guid actorUserId,
        CancellationToken cancellationToken)
    {
        IDbContextTransaction? transaction = null;
        try
        {
            transaction = await BeginTransactionAsync(cancellationToken);
            await AcquireLockAsync($"FIN_PAYMENT_{paymentId:N}", cancellationToken);

            var payment = await _dbContext.FinPayments
                .SingleOrDefaultAsync(x => x.Id == paymentId && !x.IsDelete, cancellationToken)
                ?? throw new KeyNotFoundException("Pembayaran tidak ditemukan.");

            EnsureCurrent(payment.RowVersion, expectedRowVersion);

            // state-transition-matrix.md §6: PAID adalah status akhir, tidak dapat dibatalkan.
            if (payment.Status == FinPaymentStatuses.Paid)
                throw new PaymentValidationException("Pembayaran yang sudah dibayar tidak dapat dibatalkan. Kekeliruan dibetulkan lewat koreksi utang.");

            if (payment.Status == FinPaymentStatuses.Cancelled)
                throw new PaymentValidationException("Pembayaran sudah dibatalkan sebelumnya.");

            payment.Status = FinPaymentStatuses.Cancelled;

            // FIN-DES-046: pelepasan deposit saat CANCELLED
            if (payment.DepositAppliedAmount > 0)
            {
                await _supplierReturnService.ReleaseReservedByPaymentAsync(payment.Id, actorUserId, cancellationToken);
                payment.DepositAppliedAmount = 0m;
                payment.NetTransferAmount = payment.TotalAmount - payment.DeductionAmount + payment.AdditionAmount;
            }

            payment.UpdateDateTime = DateTime.UtcNow;
            payment.UpdateBy = actorUserId;
            payment.RowVersion = Guid.NewGuid();

            await _dbContext.SaveChangesAsync(cancellationToken);
            await CommitAsync(transaction, cancellationToken);
            await AuditAsync("Cancel", payment.Id, actorUserId);
            return payment;
        }
        catch (DbUpdateConcurrencyException ex)
        {
            await RollbackAsync(transaction);
            throw Stale(ex);
        }
        catch
        {
            await RollbackAsync(transaction);
            throw;
        }
        finally
        {
            if (transaction is not null) await transaction.DisposeAsync();
        }
    }

    // ------------------------------------------------------------------------------------
    // 8. Pemakaian Deposit Retur (BE-FIN-036, FIN-DES-045, FIN-DES-046, FIN-DEC-057)
    // ------------------------------------------------------------------------------------

    public async Task<FinPayment> AddReturnDepositAsync(
        Guid paymentId,
        Guid expectedRowVersion,
        Guid supplierReturnDepositId,
        decimal usedAmount,
        Guid actorUserId,
        CancellationToken cancellationToken)
    {
        if (supplierReturnDepositId == Guid.Empty)
            throw new PaymentBadRequestException("Deposit Retur (SupplierReturnDepositId) wajib diisi.");
        if (usedAmount <= 0)
            throw new PaymentBadRequestException("Nilai pemakaian deposit harus lebih dari nol.");

        IDbContextTransaction? transaction = null;
        try
        {
            transaction = await BeginTransactionAsync(cancellationToken);
            await AcquireLockAsync($"FIN_PAYMENT_{paymentId:N}", cancellationToken);
            await AcquireLockAsync($"FIN_RETURN_DEPOSIT_{supplierReturnDepositId:N}", cancellationToken);

            var payment = await _dbContext.FinPayments
                .SingleOrDefaultAsync(x => x.Id == paymentId && !x.IsDelete, cancellationToken)
                ?? throw new KeyNotFoundException("Pembayaran tidak ditemukan.");

            EnsureCurrent(payment.RowVersion, expectedRowVersion);

            // FIN-VAL-124: Deposit hanya ditambah/dilepas selama draf
            if (payment.Status != FinPaymentStatuses.Draft)
                throw new PaymentValidationException("Pembayaran ini sudah diajukan, sehingga sumber dananya tidak dapat diubah.");

            // FIN-VAL-123: Deposit hanya untuk pembayaran supplier
            if (payment.PaymentType != FinPaymentTypes.Supplier)
                throw new PaymentValidationException("Deposit Retur hanya dapat dipakai pada pembayaran supplier.");

            // FIN-VAL-125: Deposit yang sama tidak boleh aktif dua kali dalam satu pembayaran
            var existingActiveUsage = await _dbContext.FinSupplierReturnDepositUsages
                .AnyAsync(x => x.PaymentId == paymentId
                    && x.SupplierReturnDepositId == supplierReturnDepositId
                    && x.Status != FinSupplierReturnDepositUsageStatuses.Released
                    && !x.IsDelete, cancellationToken);
            if (existingActiveUsage)
                throw new PaymentConflictException("Deposit Retur ini sudah dipakai di pembayaran ini.");

            // FIN-VAL-126: Nilai transfer tidak boleh negatif karena deposit
            var maxAllowedDeposit = payment.TotalAmount - payment.DeductionAmount + payment.AdditionAmount - payment.DepositAppliedAmount;
            if (usedAmount > maxAllowedDeposit)
            {
                var sisa = payment.TotalAmount - payment.DeductionAmount + payment.AdditionAmount - payment.DepositAppliedAmount;
                throw new PaymentValidationException($"Nilai deposit melebihi yang perlu dibayar. Maksimum Rp {sisa:N0}.");
            }

            // Panggil FinanceSupplierReturnService untuk mencadangkan deposit (ikut transaksi ini)
            await _supplierReturnService.ReserveAsync(
                supplierReturnDepositId, usedAmount, payment.Id, payment.PayeeReferenceId, actorUserId, cancellationToken);

            payment.DepositAppliedAmount += usedAmount;
            payment.NetTransferAmount = payment.TotalAmount - payment.DeductionAmount + payment.AdditionAmount - payment.DepositAppliedAmount;
            payment.UpdateDateTime = DateTime.UtcNow;
            payment.UpdateBy = actorUserId;
            payment.RowVersion = Guid.NewGuid();

            await _dbContext.SaveChangesAsync(cancellationToken);
            await CommitAsync(transaction, cancellationToken);
            await AuditAsync("AddReturnDeposit", payment.Id, actorUserId);
            return payment;
        }
        catch (DbUpdateConcurrencyException ex)
        {
            await RollbackAsync(transaction);
            throw Stale(ex);
        }
        catch
        {
            await RollbackAsync(transaction);
            throw;
        }
        finally
        {
            if (transaction is not null) await transaction.DisposeAsync();
        }
    }

    public async Task<FinPayment> ReleaseReturnDepositAsync(
        Guid paymentId,
        Guid usageId,
        Guid expectedRowVersion,
        Guid actorUserId,
        CancellationToken cancellationToken)
    {
        IDbContextTransaction? transaction = null;
        try
        {
            transaction = await BeginTransactionAsync(cancellationToken);
            await AcquireLockAsync($"FIN_PAYMENT_{paymentId:N}", cancellationToken);

            var payment = await _dbContext.FinPayments
                .SingleOrDefaultAsync(x => x.Id == paymentId && !x.IsDelete, cancellationToken)
                ?? throw new KeyNotFoundException("Pembayaran tidak ditemukan.");

            EnsureCurrent(payment.RowVersion, expectedRowVersion);

            // FIN-VAL-124: Deposit hanya ditambah/dilepas selama draf
            if (payment.Status != FinPaymentStatuses.Draft)
                throw new PaymentValidationException("Pembayaran ini sudah diajukan, sehingga sumber dananya tidak dapat diubah.");

            var releasedUsage = await _supplierReturnService.ReleaseUsageAsync(usageId, payment.Id, actorUserId, cancellationToken);

            payment.DepositAppliedAmount = Math.Max(0m, payment.DepositAppliedAmount - releasedUsage.UsedAmount);
            payment.NetTransferAmount = payment.TotalAmount - payment.DeductionAmount + payment.AdditionAmount - payment.DepositAppliedAmount;
            payment.UpdateDateTime = DateTime.UtcNow;
            payment.UpdateBy = actorUserId;
            payment.RowVersion = Guid.NewGuid();

            await _dbContext.SaveChangesAsync(cancellationToken);
            await CommitAsync(transaction, cancellationToken);
            await AuditAsync("ReleaseReturnDeposit", payment.Id, actorUserId);
            return payment;
        }
        catch (DbUpdateConcurrencyException ex)
        {
            await RollbackAsync(transaction);
            throw Stale(ex);
        }
        catch
        {
            await RollbackAsync(transaction);
            throw;
        }
        finally
        {
            if (transaction is not null) await transaction.DisposeAsync();
        }
    }

    public async Task<List<PaymentReturnDepositResponse>> GetReturnDepositsByPaymentIdAsync(Guid paymentId, CancellationToken cancellationToken)
    {
        var usages = await _dbContext.FinSupplierReturnDepositUsages
            .Include(x => x.SupplierReturnDeposit)
                .ThenInclude(d => d!.SourceReturn)
            .Where(x => x.PaymentId == paymentId && !x.IsDelete)
            .OrderBy(x => x.CreateDateTime)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return usages.Select(u => new PaymentReturnDepositResponse
        {
            Id = u.Id,
            SupplierReturnDepositId = u.SupplierReturnDepositId,
            ReturnNumber = u.SupplierReturnDeposit?.SourceReturn?.ReturnNumber ?? string.Empty,
            UsedAmount = u.UsedAmount,
            Status = u.Status,
            UsedAt = u.UsedAt,
            ReleasedAt = u.ReleasedAt
        }).ToList();
    }


    // ------------------------------------------------------------------------------------
    // Query Helpers
    // ------------------------------------------------------------------------------------

    public async Task<FinPayment?> GetByIdAsync(Guid paymentId, CancellationToken cancellationToken) =>
        await _dbContext.FinPayments
            .Include(x => x.BankAccount)
            .Include(x => x.Allocations)
                .ThenInclude(a => a.SupplierPayable)
            .Include(x => x.Deductions)
            .AsNoTracking()
            .SingleOrDefaultAsync(x => x.Id == paymentId && !x.IsDelete, cancellationToken);

    // ------------------------------------------------------------------------------------
    // Daftar Pembayaran — GET /, disaring jenis/penerima/status (api-contract.md FIN-API-1.0, BE-FIN-122)
    // ------------------------------------------------------------------------------------

    public async Task<PagedResult<FinPayment>> GetPagedAsync(PaymentQuery query, CancellationToken cancellationToken)
    {
        var q = _dbContext.FinPayments.AsNoTracking().Where(x => !x.IsDelete);

        if (!string.IsNullOrWhiteSpace(query.PaymentType))
            q = q.Where(x => x.PaymentType == query.PaymentType.Trim().ToUpperInvariant());

        if (query.PayeeReferenceId.HasValue && query.PayeeReferenceId.Value != Guid.Empty)
            q = q.Where(x => x.PayeeReferenceId == query.PayeeReferenceId.Value);

        if (!string.IsNullOrWhiteSpace(query.Status))
            q = q.Where(x => x.Status == query.Status.Trim().ToUpperInvariant());

        var totalCount = await q.CountAsync(cancellationToken);

        var items = await q.OrderByDescending(x => x.CreateDateTime)
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<FinPayment>
        {
            Items = items,
            PageNumber = query.PageNumber,
            PageSize = query.PageSize,
            TotalData = totalCount,
            TotalPage = (int)Math.Ceiling(totalCount / (double)query.PageSize)
        };
    }

    // ------------------------------------------------------------------------------------
    // Internal Resolvers & Validators
    // ------------------------------------------------------------------------------------
    //
    // FIN-DEC-022: Approval pembayaran AP memakai approval berjenjang berdasarkan total nominal.
    // Ambang nominalnya sudah diratifikasi (FIN-DEC-052) dan resolvernya diekstrak ke
    // FinanceApprovalTierResolver (BE-FIN-028) supaya dipakai bersama oleh PO dan Purchasing
    // Invoice — lihat FinanceApprovalTierResolver.cs.

    private static string ValidatePaymentType(string? paymentType)
    {
        var normalized = (paymentType ?? string.Empty).Trim().ToUpperInvariant();
        if (normalized is not (FinPaymentTypes.Supplier or FinPaymentTypes.MedicalService))
            throw new PaymentBadRequestException("PaymentType harus SUPPLIER atau MEDICAL_SERVICE.");
        return normalized;
    }

    private static string ValidatePaymentMethod(string? paymentMethod)
    {
        var normalized = (paymentMethod ?? string.Empty).Trim().ToUpperInvariant();
        if (normalized is not (FinPaymentMethods.Transfer or FinPaymentMethods.Cash or FinPaymentMethods.Cheque))
            throw new PaymentBadRequestException("PaymentMethod harus TRANSFER, CASH, atau CHEQUE.");
        return normalized;
    }

    /// <summary>
    /// FIN-VAL-096 (400) dan AP-UAT-14 (422): utang supplier hanya boleh dilunasi lewat pembayaran
    /// bertipe SUPPLIER yang ditujukan kepada supplier pemilik utang itu sendiri. Pada pembayaran
    /// SUPPLIER, PayeeReferenceId adalah SupplierId — nilai yang sama dipakai ReserveAsync untuk
    /// mencocokkan Deposit Retur (FIN-VAL-113), jadi pemeriksaan ini tidak menambah arti baru.
    /// </summary>
    private static void EnsureSupplierAllocationMatchesPayee(string paymentType, Guid payeeReferenceId, FinSupplierPayable payable)
    {
        if (paymentType != FinPaymentTypes.Supplier)
            throw new PaymentBadRequestException("Jenis pembayaran tidak cocok dengan utang yang dipilih.");

        if (payable.SupplierId != payeeReferenceId)
            throw new PaymentValidationException(
                $"Utang {payable.PayableNumber} milik supplier lain dan tidak dapat dibayarkan kepada penerima pembayaran ini.");
    }

    // ------------------------------------------------------------------------------------
    // BE-FIN-154: pembayaran utang jasa medis (FIN-DES-146, FIN-DES-147)
    // ------------------------------------------------------------------------------------

    /// <summary>
    /// Alokasi ke utang jasa medis: jenis pembayaran harus MEDICAL_SERVICE, utang milik penerima pembayaran (FIN-VAL-317),
    /// berstatus OUTSTANDING/PARTIAL, nominal ≤ sisa (FIN-VAL-318). Pembayaran sebagian diperbolehkan (FIN-DEC-304).
    /// Mengembalikan jenis penerima utang untuk perhitungan PPh 21.
    /// </summary>
    private async Task<(FinPaymentAllocation Allocation, string PayeeType)> BuildMedicalServiceAllocationAsync(
        string paymentType, Guid payeeReferenceId, PaymentAllocationRequest alloc, Guid actorUserId, CancellationToken cancellationToken)
    {
        if (paymentType != FinPaymentTypes.MedicalService)
            throw new PaymentBadRequestException("Jenis pembayaran tidak cocok dengan utang yang dipilih.");

        var payable = await _dbContext.FinMedicalServicePayables.AsNoTracking()
            .Where(x => x.Id == alloc.PayableId && !x.IsDelete)
            .Select(x => new { x.Id, x.PayableNumber, x.PayeeType, x.PayeeReferenceId, x.OutstandingAmount, x.Status })
            .SingleOrDefaultAsync(cancellationToken)
            ?? throw new KeyNotFoundException($"Utang jasa medis {alloc.PayableId} tidak ditemukan.");

        if (payable.PayeeReferenceId != payeeReferenceId)
            throw new PaymentValidationException("Utang jasa medis ini bukan milik penerima pembayaran.");

        if (payable.Status is not (FinMedicalServicePayableStatuses.Outstanding or FinMedicalServicePayableStatuses.Partial))
            throw new PaymentValidationException(
                $"Utang {payable.PayableNumber} berstatus {payable.Status} sehingga tidak dapat dibayar.");

        if (alloc.Amount > payable.OutstandingAmount)
            throw new PaymentValidationException(
                $"Nilai pembayaran melebihi sisa utang {payable.PayableNumber}. Sisa Rp {payable.OutstandingAmount:N0}.");

        // BE-FIN-ADJ-003 (R-1): peringatan dini — utang yang masih berselisih dari nilai jasa tidak boleh masuk pembayaran.
        // Gerbang kerasnya di MarkPaidAsync (di dalam kunci utang).
        await MedicalServicePayableDifferenceReader.EnsureNoUnresolvedDifferenceAsync(_dbContext, payable.Id, cancellationToken);

        return (new FinPaymentAllocation
        {
            PayableType = FinPaymentAllocationPayableTypes.MedicalService,
            SupplierPayableId = null,
            MedicalServicePayableId = payable.Id,
            Amount = alloc.Amount,
            IsReversal = false,
            CreateDateTime = DateTime.UtcNow,
            CreateBy = actorUserId
        }, payable.PayeeType);
    }

    /// <summary>
    /// BE-FIN-ADJ-003 (R-1): peringatan dini untuk Submit/Approve — setiap alokasi utang jasa medis (bukan pembalik) diperiksa
    /// selisihnya. Tidak menggantikan gerbang keras di <see cref="MarkPaidAsync"/>.
    /// </summary>
    private async Task EnsureMedicalServiceAllocationsHaveNoDifferenceAsync(FinPayment payment, CancellationToken cancellationToken)
    {
        if (payment.PaymentType != FinPaymentTypes.MedicalService) return;

        var payableIds = payment.Allocations
            .Where(a => !a.IsDelete && !a.IsReversal && a.MedicalServicePayableId.HasValue)
            .Select(a => a.MedicalServicePayableId!.Value)
            .Distinct()
            .ToList();
        if (payableIds.Count == 0) return;

        var differences = await MedicalServicePayableDifferenceReader.ReadAsync(_dbContext, payableIds, cancellationToken);
        var blocked = differences.Values
            .Where(d => d.HasUnresolvedDifference)
            .OrderBy(d => d.PayableNumber, StringComparer.Ordinal)
            .FirstOrDefault();
        if (blocked is not null)
            throw new PaymentUnresolvedDifferenceException(blocked.BuildPaymentBlockedMessage(), blocked.PayableId, blocked.Reason!);
    }

    /// <summary>Seluruh utang jasa medis dalam satu pembayaran wajib satu jenis penerima (satu orang, satu perhitungan PPh).</summary>
    private static string SingleMedicalServicePayeeType(IEnumerable<string> payeeTypes)
    {
        var distinct = payeeTypes.Distinct().ToList();
        if (distinct.Count != 1)
            throw new PaymentBadRequestException("Seluruh utang jasa medis dalam satu pembayaran harus milik penerima yang sama.");
        return distinct[0];
    }

    /// <summary>PPh 21 jasa medis dihitung sistem, tidak diketik (FIN-DES-147; "yang sengaja tidak dibuat" X.7).</summary>
    private static void EnsureNoTypedPph21(IEnumerable<FinPaymentDeduction> typedDeductions)
    {
        if (typedDeductions.Any(d => d.DeductionType == FinPaymentDeductionTypes.Pph21))
            throw new PaymentBadRequestException("PPh 21 jasa medis dihitung sistem dan tidak dapat diketik pada pembayaran jasa medis.");
    }

    /// <summary>
    /// Satu baris PPh 21 bertanda IsSystemCalculated dari FinanceMedicalServiceTaxService (tanggal hitung = hari ini WIB).
    /// Null bila PPh 21 bernilai nol (baris potongan wajib bernilai positif). Data pajak penerima/kebijakan tidak ada →
    /// MedicalServiceTaxException (422 berkode); penahan lain dari mesin → 422.
    /// </summary>
    private async Task<FinPaymentDeduction?> BuildMedicalServiceTaxLineAsync(
        string payeeType, Guid payeeReferenceId, IReadOnlyList<(Guid PayableId, decimal Amount)> allocations, Guid? paymentId,
        Guid actorUserId, CancellationToken cancellationToken)
    {
        var tax = await CalculateMedicalServiceTaxAsync(payeeType, payeeReferenceId, allocations, paymentId, cancellationToken);
        if (tax.TaxAmount!.Value <= 0m) return null;

        var line = new FinPaymentDeduction
        {
            DeductionType = FinPaymentDeductionTypes.Pph21,
            Direction = FinPaymentDeductionDirections.Deduction,
            Reason = MedicalServiceTaxReason,
            CreateDateTime = DateTime.UtcNow,
            CreateBy = actorUserId
        };
        ApplyMedicalServiceTax(line, tax);
        return line;
    }

    private const string MedicalServiceTaxReason = "PPh 21 jasa medis bukan pegawai (dihitung sistem)";

    private static List<(Guid PayableId, decimal Amount)> MedicalAllocationPairs(IEnumerable<FinPaymentAllocation> allocations) =>
        allocations
            .Where(a => !a.IsDelete && !a.IsReversal && a.MedicalServicePayableId.HasValue)
            .Select(a => (a.MedicalServicePayableId!.Value, a.Amount))
            .ToList();

    private async Task<MedicalServiceTaxResult> CalculateMedicalServiceTaxAsync(
        string payeeType, Guid payeeReferenceId, IReadOnlyList<(Guid PayableId, decimal Amount)> allocations, Guid? paymentId,
        CancellationToken cancellationToken)
    {
        // K-18: dasar pajak dokter adalah komponen jasa dokter, bukan nominal yang dibayar.
        var grossAmount = await _medicalServiceTaxService.ResolveTaxableGrossAsync(payeeType, allocations, cancellationToken);
        var tax = await _medicalServiceTaxService.CalculateAsync(
            payeeType, payeeReferenceId, grossAmount, FinanceBusinessDate.Today(), paymentId,
            includeUnpaidApproved: true, cancellationToken);
        if (!tax.IsValid)
            throw new PaymentValidationException("PPh 21 jasa medis belum dapat dihitung: " + string.Join(" ", tax.Issues));
        return tax;
    }

    private static void ApplyMedicalServiceTax(FinPaymentDeduction line, MedicalServiceTaxResult tax)
    {
        line.Amount = tax.TaxAmount!.Value;
        line.TaxableGrossAmount = tax.GrossAmount;
        line.TaxBaseAmount = tax.TaxBaseAmount;
        line.TaxRatePercent = tax.EffectiveRatePercent;
        line.TaxPolicyVersion = tax.PolicyVersion;
        line.TaxCalculationJson = tax.CalculationJson;
        line.IsSystemCalculated = true;
    }

    /// <summary>
    /// Menghitung ulang baris PPh 21 sistem pembayaran jasa medis (saat diajukan dan saat disetujui) dan memperbarui total
    /// potongan serta transfer bersih. Tidak berbuat apa-apa untuk pembayaran supplier.
    /// </summary>
    private async Task RecalculateMedicalServiceTaxAsync(FinPayment payment, Guid actorUserId, CancellationToken cancellationToken)
    {
        if (payment.PaymentType != FinPaymentTypes.MedicalService) return;

        var medicalAllocations = payment.Allocations
            .Where(a => !a.IsDelete && !a.IsReversal && a.MedicalServicePayableId.HasValue)
            .ToList();
        if (medicalAllocations.Count == 0)
            throw new PaymentValidationException("Pembayaran jasa medis tidak memiliki alokasi utang jasa medis.");

        var payableIds = medicalAllocations.Select(a => a.MedicalServicePayableId!.Value).ToList();
        var payeeTypes = await _dbContext.FinMedicalServicePayables.AsNoTracking()
            .Where(p => payableIds.Contains(p.Id))
            .Select(p => p.PayeeType)
            .ToListAsync(cancellationToken);

        var tax = await CalculateMedicalServiceTaxAsync(
            SingleMedicalServicePayeeType(payeeTypes), payment.PayeeReferenceId, MedicalAllocationPairs(medicalAllocations),
            payment.Id, cancellationToken);

        var systemLine = payment.Deductions.FirstOrDefault(d =>
            !d.IsDelete && d.IsSystemCalculated && !d.IsReversal && d.DeductionType == FinPaymentDeductionTypes.Pph21);

        if (tax.TaxAmount!.Value > 0m)
        {
            if (systemLine is null)
            {
                systemLine = new FinPaymentDeduction
                {
                    PaymentId = payment.Id,
                    DeductionType = FinPaymentDeductionTypes.Pph21,
                    Direction = FinPaymentDeductionDirections.Deduction,
                    Reason = MedicalServiceTaxReason,
                    CreateDateTime = DateTime.UtcNow,
                    CreateBy = actorUserId
                };
                payment.Deductions.Add(systemLine);
            }
            else
            {
                systemLine.UpdateDateTime = DateTime.UtcNow;
                systemLine.UpdateBy = actorUserId;
            }

            ApplyMedicalServiceTax(systemLine, tax);
        }
        else if (systemLine is not null)
        {
            payment.Deductions.Remove(systemLine);
            _dbContext.FinPaymentDeductions.Remove(systemLine);
        }

        var activeDeductions = payment.Deductions.Where(d => !d.IsDelete).ToList();
        payment.DeductionAmount = activeDeductions.Where(d => d.Direction == FinPaymentDeductionDirections.Deduction).Sum(d => d.Amount);
        payment.AdditionAmount = activeDeductions.Where(d => d.Direction == FinPaymentDeductionDirections.Addition).Sum(d => d.Amount);
        payment.NetTransferAmount = payment.TotalAmount - payment.DeductionAmount + payment.AdditionAmount - payment.DepositAppliedAmount;
        if (payment.NetTransferAmount < 0)
            throw new PaymentValidationException(
                $"Nilai transfer bersih tidak boleh kurang dari nol. Total utang Rp {payment.TotalAmount:N0}, potongan Rp {payment.DeductionAmount:N0}.");
    }

    private static string ValidatePayableType(string? payableType)
    {
        var normalized = (payableType ?? string.Empty).Trim().ToUpperInvariant();
        if (normalized is not (FinPaymentAllocationPayableTypes.Supplier or FinPaymentAllocationPayableTypes.MedicalService))
            throw new PaymentBadRequestException("PayableType harus SUPPLIER atau MEDICAL_SERVICE.");
        return normalized;
    }

    private static string ValidateDeductionType(string? deductionType)
    {
        var normalized = (deductionType ?? string.Empty).Trim().ToUpperInvariant();
        // BE-FIN-153 (FIN-DES-148): PPH23 dan PPH4_2 diterima.
        if (normalized is not (FinPaymentDeductionTypes.Pph21 or FinPaymentDeductionTypes.Pph23 or FinPaymentDeductionTypes.Pph4_2
            or FinPaymentDeductionTypes.Kasbon
            or FinPaymentDeductionTypes.PatientDebt or FinPaymentDeductionTypes.SittingFee
            or FinPaymentDeductionTypes.Kso or FinPaymentDeductionTypes.Iuran or FinPaymentDeductionTypes.Other))
            throw new PaymentBadRequestException($"DeductionType '{deductionType}' tidak valid.");
        return normalized;
    }

    /// <summary>Jenis potongan pajak (FIN-DES-148): baris jenis ini wajib ber-DPP dan bertarif.</summary>
    internal static bool IsTaxDeductionType(string deductionType) =>
        deductionType is FinPaymentDeductionTypes.Pph21 or FinPaymentDeductionTypes.Pph23 or FinPaymentDeductionTypes.Pph4_2;

    /// <summary>
    /// Memvalidasi dan menyusun satu baris potongan/tambahan yang DIKETIK petugas (BE-FIN-153, FIN-DES-148, FIN-DEC-296).
    /// <list type="bullet">
    /// <item>FIN-VAL-321: baris bertanda dihitung sistem tidak boleh dikirim klien → 400. Baris PPh 21 sistem hanya dibuat server
    /// (BE-FIN-154).</item>
    /// <item>FIN-VAL-322: baris pajak (PPH21, PPH23, PPH4_2) wajib DPP &gt; 0 dan tarif 0–100; nilai = DPP × tarif / 100 dibulatkan
    /// ke rupiah. Nilai yang dikirim berbeda → 400. Nilai tidak dikirim (0) → diisi hasil hitung (JM-UAT-07).</item>
    /// <item>DPP, tarif, dan bruto hanya berlaku untuk baris pajak; dikirim pada jenis lain → 400.</item>
    /// </list>
    /// Contoh: PPh 23 jasa kebersihan DPP Rp 50.000.000 tarif 2% → nilai Rp 1.000.000; dikirim Rp 900.000 → 400 (JM-UAT-08).
    /// </summary>
    /// <remarks>internal (BE-FIN-155): dipakai ulang FinancePaymentTaxCorrectionService untuk baris pengganti mode MANUAL.</remarks>
    internal static FinPaymentDeduction BuildDeduction(PaymentDeductionRequest ded, Guid actorUserId)
    {
        if (ded.IsSystemCalculated)
            throw new PaymentBadRequestException("Baris potongan yang dihitung sistem tidak dapat dikirim atau diubah dari layar.");

        var dedType = ValidateDeductionType(ded.DeductionType);
        var dedDirection = ValidateDeductionDirection(ded.Direction);

        string? reason = null;
        if (!string.IsNullOrWhiteSpace(ded.Reason))
            reason = ValidateText(ded.Reason, "Alasan", maxLength: 500);

        // CK_FinPaymentDeduction_OtherReason: pos lain-lain wajib menyebut alasan.
        if (dedType == FinPaymentDeductionTypes.Other && string.IsNullOrWhiteSpace(reason))
            throw new PaymentBadRequestException("Alasan wajib diisi untuk jenis potongan/tambahan OTHER.");

        string? refNum = null;
        if (!string.IsNullOrWhiteSpace(ded.ReferenceNumber))
            refNum = ValidateText(ded.ReferenceNumber, "Nomor referensi potongan", maxLength: 100);

        var amount = ded.Amount;
        decimal? taxableGross = null, taxBase = null, taxRate = null;

        if (IsTaxDeductionType(dedType))
        {
            // FIN-VAL-322
            if (ded.TaxBaseAmount is not { } baseValue || baseValue <= 0m)
                throw new PaymentBadRequestException("DPP potongan pajak wajib diisi dan lebih dari nol.");
            if (decimal.Round(baseValue, 2) != baseValue)
                throw new PaymentBadRequestException("DPP potongan pajak maksimal dua angka desimal.");
            if (ded.TaxRatePercent is not { } rateValue || rateValue < 0m || rateValue > 100m)
                throw new PaymentBadRequestException("Tarif potongan pajak wajib diisi antara 0 sampai 100 persen.");
            if (decimal.Round(rateValue, 4) != rateValue)
                throw new PaymentBadRequestException("Tarif potongan pajak maksimal empat angka desimal.");
            if (ded.TaxableGrossAmount is { } grossValue && (grossValue <= 0m || decimal.Round(grossValue, 2) != grossValue))
                throw new PaymentBadRequestException("Bruto dasar pajak harus lebih dari nol dengan maksimal dua angka desimal.");

            var expected = Math.Round(baseValue * rateValue / 100m, 0, MidpointRounding.AwayFromZero);
            if (amount == 0m)
                amount = expected;
            else if (amount != expected)
                throw new PaymentBadRequestException("Nilai potongan pajak harus sama dengan DPP × tarif.");

            taxableGross = ded.TaxableGrossAmount;
            taxBase = baseValue;
            taxRate = rateValue;
        }
        else if (ded.TaxBaseAmount.HasValue || ded.TaxRatePercent.HasValue || ded.TaxableGrossAmount.HasValue)
        {
            throw new PaymentBadRequestException("DPP, tarif, dan bruto dasar pajak hanya berlaku untuk potongan pajak (PPH21, PPH23, PPH4_2).");
        }

        if (amount <= 0m)
            throw new PaymentBadRequestException("Nilai potongan/tambahan harus lebih dari nol.");

        return new FinPaymentDeduction
        {
            DeductionType = dedType,
            Direction = dedDirection,
            Amount = amount,
            Reason = reason,
            ReferenceNumber = refNum,
            TaxableGrossAmount = taxableGross,
            TaxBaseAmount = taxBase,
            TaxRatePercent = taxRate,
            IsSystemCalculated = false,
            CreateDateTime = DateTime.UtcNow,
            CreateBy = actorUserId
        };
    }

    private static string ValidateDeductionDirection(string? direction)
    {
        var normalized = (direction ?? string.Empty).Trim().ToUpperInvariant();
        if (normalized is not (FinPaymentDeductionDirections.Deduction or FinPaymentDeductionDirections.Addition))
            throw new PaymentBadRequestException("Direction potongan/tambahan harus DEDUCTION atau ADDITION.");
        return normalized;
    }

    private static string ValidateText(string? value, string label, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new PaymentBadRequestException($"{label} wajib diisi.");
        var trimmed = value.Trim();
        if (trimmed.Length > maxLength)
            throw new PaymentBadRequestException($"{label} maksimal {maxLength} karakter.");
        return trimmed;
    }

    private static string GeneratePaymentNumber()
    {
        var candidate = $"PAY-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid():N}";
        return candidate.Length <= 50 ? candidate : candidate[..50];
    }

    private static void EnsureCurrent(Guid actualRowVersion, Guid expectedRowVersion)
    {
        if (expectedRowVersion == Guid.Empty || actualRowVersion != expectedRowVersion) throw Stale();
    }

    private static PaymentConflictException Stale(Exception? inner = null) =>
        new("Data telah berubah. Muat ulang sebelum melanjutkan.", inner);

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

    private static Task RollbackAsync(IDbContextTransaction? transaction) =>
        transaction is null ? Task.CompletedTask : transaction.RollbackAsync(CancellationToken.None);

    private Task AuditAsync(string action, Guid paymentId, Guid actorUserId) =>
        _loggerService.AuditAsync(LogCategory, $"FinancePayment.{action}",
            $"Perubahan pembayaran keluar dicatat. PaymentId={paymentId}",
            new { PaymentId = paymentId, ActorUserId = actorUserId });
}

public sealed record PaymentAllocationRequest(string PayableType, Guid PayableId, decimal Amount);

/// <summary>
/// Satu baris potongan/tambahan dari klien. Tiga kolom pajak dan penanda sistem ditambahkan BE-FIN-153 sebagai parameter opsional
/// di akhir supaya pemanggil lama tetap sah. <paramref name="Amount"/> 0 pada baris pajak berarti "hitung dari DPP × tarif".
/// </summary>
public sealed record PaymentDeductionRequest(
    string DeductionType,
    string Direction,
    decimal Amount,
    string? Reason,
    string? ReferenceNumber,
    decimal? TaxableGrossAmount = null,
    decimal? TaxBaseAmount = null,
    decimal? TaxRatePercent = null,
    bool IsSystemCalculated = false);

public sealed class PaymentBadRequestException(string message) : Exception(message);
public sealed class PaymentValidationException(string message) : Exception(message);
public sealed class PaymentConflictException(string message, Exception? innerException = null) : Exception(message, innerException);
public sealed class PaymentForbiddenException(string message) : Exception(message);

/// <summary>
/// Pembayaran utang jasa medis ditahan karena nilai jasa di Medical Fee berbeda dari nilai utang, atau ada penyesuaian utang yang
/// belum diputuskan (BE-FIN-ADJ-003, R-1). Dipetakan controller ke 422 dengan <c>errors.code = PAYABLE_DIFFERENCE_UNRESOLVED</c>.
/// </summary>
public sealed class PaymentUnresolvedDifferenceException(string message, Guid payableId, string reason) : Exception(message)
{
    public const string ErrorCode = "PAYABLE_DIFFERENCE_UNRESOLVED";

    public Guid PayableId { get; } = payableId;

    /// <summary>Salah satu <see cref="MedicalServicePayableDifferenceReasons"/>.</summary>
    public string Reason { get; } = reason;
}
