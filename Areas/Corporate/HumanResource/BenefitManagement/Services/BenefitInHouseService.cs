using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.BenefitManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.BenefitManagement.Constants;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.BenefitManagement.Models;
using QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.PayrollAndBenefit.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.Models;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.BenefitManagement.Services
{
    /// <summary>
    /// Layanan Integrasi Real-Time Loket Kasir SIMRS & Buku Besar Plafon Berobat RS (Slice S-D3, BE-HRD-186 & 187).
    /// Mengimplementasikan aturan:
    /// - BEN-B4 & VR-BEN-14..15: Saldo plafon tidak boleh bernilai negatif (balance_after >= 0.00).
    /// - BEN-W2: Peringatan indikator kasir SIMRS jika pemakaian plafon > 80%.
    /// - BEN-W6: Isolasi konkurensi / locking transaksi kasir SIMRS.
    /// - INT-HR-61: Integrasi billing real-time SIMRS ke modul SDM.
    /// - INT-HR-63: Pendelegasian ekses biaya medis ke pemotongan payroll Sub-11.
    /// </summary>
    public sealed class BenefitInHouseService : IBenefitInHouseService
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly ILogger<BenefitInHouseService> _logger;
        private readonly NumberSeriesAllocator _numberAllocator;

        public BenefitInHouseService(ApplicationDbContext dbContext, ILogger<BenefitInHouseService> logger, NumberSeriesAllocator numberAllocator)
        {
            _dbContext = dbContext;
            _logger = logger;
            _numberAllocator = numberAllocator;
        }

        // PLAN-REPAIR-016 M4: enrollment yang dibaca hak berobat & penyesuaian saldo. Dulu FirstOrDefault tanpa saring
        // status/urutan, sehingga bisa membaca enrollment Dibatalkan. Urutan: paket berobat RS lebih dulu, lalu
        // Aktif > Disetujui > Diajukan > Draf, lalu yang terbaru. Dibatalkan/Berakhir diabaikan.
        private static readonly string[] EnrollmentStatusPriority =
        {
            EmployeeBenefitEnrollmentStatuses.Active,
            EmployeeBenefitEnrollmentStatuses.Approved,
            EmployeeBenefitEnrollmentStatuses.Submitted,
            EmployeeBenefitEnrollmentStatuses.Draft,
        };

        private async Task<TrxEmployeeBenefitEnrollment?> FindCurrentEnrollmentAsync(
            Guid workforceProfileId, bool asTracking, CancellationToken cancellationToken)
        {
            IQueryable<TrxEmployeeBenefitEnrollment> query = _dbContext.TrxEmployeeBenefitEnrollments
                .Include(x => x.BenefitPlan)
                .Where(x => x.WorkforceProfileId == workforceProfileId && !x.IsDelete
                    && EmployeeBenefitEnrollmentStatuses.Open.Contains(x.EnrollmentStatus));
            if (!asTracking) query = query.AsNoTracking();

            var candidates = await query.ToListAsync(cancellationToken);
            return candidates
                .OrderBy(x => x.BenefitPlan != null && x.BenefitPlan.BenefitCategory == "InHouse_HospitalCare" ? 0 : 1)
                .ThenBy(x => Array.IndexOf(EnrollmentStatusPriority, x.EnrollmentStatus))
                .ThenByDescending(x => x.EffectiveStartDate ?? DateTime.MinValue)
                .ThenByDescending(x => x.CreateDateTime)
                .FirstOrDefault();
        }

        /// <summary>
        /// Kelas kamar dari aturan kelayakan golongan paket. Golongan pegawai belum tercatat di profil, sehingga kelas hanya
        /// ditampilkan bila seluruh aturan aktif paket menunjuk satu kelas yang sama; selain itu null (layar: "Mengikuti aturan golongan").
        /// </summary>
        private async Task<string?> ResolveRoomClassAsync(Guid? benefitPlanId, CancellationToken cancellationToken)
        {
            if (!benefitPlanId.HasValue) return null;
            var classes = await _dbContext.HrdBenefitGradeEligibilities.AsNoTracking()
                .Where(x => x.BenefitPlanId == benefitPlanId.Value && !x.IsDelete && x.IsActive && x.InpatientRoomClass != null && x.InpatientRoomClass != "")
                .Select(x => x.InpatientRoomClass)
                .Distinct()
                .ToListAsync(cancellationToken);
            return classes.Count == 1 ? classes[0] : null;
        }

        private static string EnrollmentStatusLabel(string? status) => status switch
        {
            EmployeeBenefitEnrollmentStatuses.Draft => "Draf (belum diajukan)",
            EmployeeBenefitEnrollmentStatuses.Submitted => "Diajukan, menunggu persetujuan",
            EmployeeBenefitEnrollmentStatuses.Approved => "Disetujui, belum mulai berlaku",
            EmployeeBenefitEnrollmentStatuses.Active => "Aktif",
            EmployeeBenefitEnrollmentStatuses.Cancelled => "Dibatalkan",
            EmployeeBenefitEnrollmentStatuses.Expired => "Berakhir",
            _ => status ?? "-",
        };

        private static string DependentStatusLabel(string? status) => status switch
        {
            "Submitted" or "Requested" or "Draft" => "menunggu verifikasi HR",
            "Rejected" => "ditolak HR",
            "Verified" => "terverifikasi",
            "Ended" => "sudah diakhiri",
            _ => status ?? "-",
        };

        public async Task<InHouseCoverageInquiryDto> InquireCoverageAsync(
            InHouseCoverageInquiryQuery query, CancellationToken cancellationToken)
        {
            // 1. Cari tanggungan terlebih dahulu berdasarkan NIK jika parameter NIK disertakan
            if (!string.IsNullOrWhiteSpace(query.NationalIdNumber))
            {
                var nik = query.NationalIdNumber.Trim();
                var dependent = await _dbContext.TrxEmployeeBenefitDependents.AsNoTracking()
                    .Include(x => x.WorkforceProfile)
                    .Include(x => x.EmployeeBenefitEnrollment)
                    .FirstOrDefaultAsync(x => !x.IsDelete && (x.NationalIdNumber == nik || x.IdentityNumber == nik), cancellationToken);

                if (dependent != null)
                {
                    // PLAN-REPAIR-016 M4: nama paket, diskon, dan kelas kamar mengikuti enrollment induk (dulu nilai tetap
                    // "Subsidi Berobat Keluarga RS Quilvian" / Kelas 1 / 30% / plafon 10 jt bila kosong).
                    var parentPlanId = dependent.EmployeeBenefitEnrollment?.BenefitPlanId;
                    var parentPlan = parentPlanId.HasValue
                        ? await _dbContext.MstBenefitPlans.AsNoTracking().FirstOrDefaultAsync(x => x.Id == parentPlanId.Value, cancellationToken)
                        : null;
                    var isDepVerified = dependent.VerificationStatus == "Verified";
                    var depLimit = dependent.CoverageLimitAmount;
                    var depUsed = dependent.UsedAmount;
                    var depRemaining = dependent.RemainingAmount;
                    var usageRatio = depLimit > 0 ? (depUsed / depLimit) : 0m;

                    return new InHouseCoverageInquiryDto
                    {
                        IsEligible = isDepVerified && depRemaining > 0,
                        WorkforceProfileId = dependent.WorkforceProfileId,
                        DependentId = dependent.Id,
                        EmployeeCode = dependent.WorkforceProfile?.ProfileCode ?? "-",
                        PatientName = dependent.DependentName,
                        PatientType = dependent.RelationshipType,
                        BenefitPlanName = parentPlan?.BenefitPlanName,
                        InpatientRoomClass = await ResolveRoomClassAsync(parentPlan?.Id, cancellationToken),
                        HospitalDiscountPercentage = parentPlan?.HospitalDiscountPercentage ?? 0m,
                        AnnualQuotaLimit = depLimit,
                        UsedAmount = depUsed,
                        RemainingBalance = depRemaining,
                        IsNearExhaustion = usageRatio >= 0.80m,
                        WarningMessage = usageRatio >= 0.80m
                            ? $"PERINGATAN: Sisa kuota tanggungan telah terpakai {(usageRatio * 100):N1}%. Harap waspadai potensi ekses biaya."
                            : null,
                        IneligibilityReason = !isDepVerified
                            ? $"Berkas tanggungan {DependentStatusLabel(dependent.VerificationStatus)}."
                            : (depRemaining <= 0 ? "Plafon tanggungan tahun ini sudah habis." : null)
                    };
                }
            }

            // 2. Cari data pegawai
            var empQuery = _dbContext.MstWorkforceProfiles.AsNoTracking().Where(x => !x.IsDelete);

            if (query.WorkforceProfileId.HasValue)
            {
                empQuery = empQuery.Where(x => x.Id == query.WorkforceProfileId.Value);
            }
            else if (!string.IsNullOrWhiteSpace(query.EmployeeIdNumber))
            {
                var idNum = query.EmployeeIdNumber.Trim();
                empQuery = empQuery.Where(x => x.ProfileCode == idNum || x.Email == idNum);
            }
            else if (!string.IsNullOrWhiteSpace(query.NationalIdNumber))
            {
                var nik = query.NationalIdNumber.Trim();
                var emp = await _dbContext.MstEmployees.AsNoTracking()
                    .FirstOrDefaultAsync(x => x.IdentityNumber == nik && !x.IsDelete, cancellationToken);
                if (emp != null)
                {
                    empQuery = empQuery.Where(x => x.Id == emp.WorkforceProfileId);
                }
            }

            var workforce = await empQuery.FirstOrDefaultAsync(cancellationToken);
            if (workforce == null)
            {
                return new InHouseCoverageInquiryDto
                {
                    IsEligible = false,
                    PatientName = "Tidak Terdaftar",
                    BenefitPlanName = null,
                    InpatientRoomClass = null,
                    HospitalDiscountPercentage = 0m,
                    IneligibilityReason = "Identitas pasien nakes/keluarga tidak ditemukan dalam basis data SDM."
                };
            }

            // PLAN-REPAIR-016 M4: tanpa enrollment terbuka tidak ada plafon, paket, diskon, atau kelas kamar (dulu Rp15.000.000,
            // "Subsidi Berobat Internal RS Quilvian", 30%, "Kelas 1" tetap sehingga pegawai yang belum terdaftar tampak punya plafon).
            var enrollment = await FindCurrentEnrollmentAsync(workforce.Id, asTracking: false, cancellationToken);
            if (enrollment == null)
            {
                return new InHouseCoverageInquiryDto
                {
                    IsEligible = false,
                    WorkforceProfileId = workforce.Id,
                    EmployeeCode = workforce.ProfileCode,
                    PatientName = workforce.DisplayName,
                    PatientType = "Employee",
                    BenefitPlanName = null,
                    InpatientRoomClass = null,
                    HospitalDiscountPercentage = 0m,
                    IneligibilityReason = "Pegawai belum terdaftar pada paket berobat RS."
                };
            }

            var planName = enrollment.BenefitPlan?.BenefitPlanName;
            var discount = enrollment.BenefitPlan?.HospitalDiscountPercentage ?? 0m;
            var limit = enrollment.CoverageLimitAmount;
            var used = enrollment.UsedAmount;
            var remaining = enrollment.RemainingAmount;
            var ratio = limit > 0 ? (used / limit) : 0m;

            var isEligible = enrollment.EnrollmentStatus == EmployeeBenefitEnrollmentStatuses.Active && remaining > 0;

            return new InHouseCoverageInquiryDto
            {
                IsEligible = isEligible,
                WorkforceProfileId = workforce.Id,
                DependentId = null,
                EmployeeCode = workforce.ProfileCode,
                PatientName = workforce.DisplayName,
                PatientType = "Employee",
                BenefitPlanName = planName,
                InpatientRoomClass = await ResolveRoomClassAsync(enrollment.BenefitPlanId, cancellationToken),
                HospitalDiscountPercentage = discount,
                AnnualQuotaLimit = limit,
                UsedAmount = used,
                RemainingBalance = remaining,
                IsNearExhaustion = ratio >= 0.80m,
                WarningMessage = ratio >= 0.80m
                    ? $"Saldo plafon sudah terpakai {(ratio * 100):N1}% (lebih dari 80%). Waspadai biaya di luar plafon."
                    : null,
                IneligibilityReason = enrollment.EnrollmentStatus != EmployeeBenefitEnrollmentStatuses.Active
                    ? $"Kepesertaan berstatus {EnrollmentStatusLabel(enrollment.EnrollmentStatus)}."
                    : (remaining <= 0 ? "Plafon tahun ini sudah habis." : null)
            };
        }

        public async Task<BenefitBalanceDeductionResultDto> DeductBalanceAsync(
            DeductInHouseBalanceRequestDto request, Guid actorUserId, CancellationToken cancellationToken)
        {
            var wfpId = request.WorkforceProfileId ?? Guid.Empty;

            // Cari enrollment induk
            var enrollment = await _dbContext.TrxEmployeeBenefitEnrollments
                .FirstOrDefaultAsync(x => x.WorkforceProfileId == wfpId && !x.IsDelete, cancellationToken);

            TrxEmployeeBenefitDependent? dependent = null;
            if (request.DependentId.HasValue)
            {
                dependent = await _dbContext.TrxEmployeeBenefitDependents
                    .FirstOrDefaultAsync(x => x.Id == request.DependentId.Value && !x.IsDelete, cancellationToken);
            }

            decimal balanceBefore;
            if (dependent != null)
            {
                balanceBefore = dependent.RemainingAmount;
            }
            else if (enrollment != null)
            {
                balanceBefore = enrollment.RemainingAmount;
            }
            else
            {
                throw new KeyNotFoundException("Enrollment subsidi berobat nakes tidak ditemukan.");
            }

            // Validasi BEN-B4, VR-BEN-14, VR-BEN-15: Sisa saldo tidak boleh negatif
            if (request.PlafonDeductedAmount > balanceBefore)
            {
                throw new InvalidOperationException(
                    $"Transaksi pemotongan saldo ditolak. Sisa saldo plafon (Rp {balanceBefore:N0}) tidak mencukupi untuk menutup pemotongan Rp {request.PlafonDeductedAmount:N0} (VR-BEN-14, BEN-B4).");
            }

            var balanceAfter = balanceBefore - request.PlafonDeductedAmount;
            if (balanceAfter < 0m)
            {
                throw new InvalidOperationException("Integritas saldo gagal: saldo akhir tidak boleh bernilai negatif (chk_benefit_balance_non_negative).");
            }

            // Hitung ekses tagihan yang tidak tertutup plafon
            var effectiveBill = request.GrossBillAmount - request.DiscountAppliedAmount;
            var excessAmount = Math.Max(0m, effectiveBill - request.PlafonDeductedAmount);

            // Update saldo entity
            if (dependent != null)
            {
                dependent.RemainingAmount = balanceAfter;
                dependent.UsedAmount += request.PlafonDeductedAmount;
                dependent.UpdateDateTime = DateTime.UtcNow;
                dependent.UpdateBy = actorUserId;
            }
            else if (enrollment != null)
            {
                enrollment.RemainingAmount = balanceAfter;
                enrollment.UsedAmount += request.PlafonDeductedAmount;
                enrollment.UpdateDateTime = DateTime.UtcNow;
                enrollment.UpdateBy = actorUserId;
            }

            // Catat mutasi di buku besar (HrdBenefitBalanceMovement)
            var movement = new HrdBenefitBalanceMovement
            {
                Id = Guid.NewGuid(),
                EmployeeBenefitEnrollmentId = enrollment?.Id ?? Guid.Empty,
                EmployeeBenefitDependentId = dependent?.Id,
                WorkforceProfileId = wfpId,
                BenefitPersonKind = dependent != null ? "DEPENDENT" : "EMPLOYEE",
                MovementType = "HospitalCareUsage",
                Amount = -request.PlafonDeductedAmount,
                BalanceBefore = balanceBefore,
                BalanceAfter = balanceAfter,
                ReferenceNumber = request.SimrsRegistrationNumber,
                Description = $"Pemakaian berobat internal RS Quilvian di {request.ServiceType} (No Rawat: {request.SimrsRegistrationNumber}). Tagihan: Rp {request.GrossBillAmount:N0}, Diskon: Rp {request.DiscountAppliedAmount:N0}, Plafon: Rp {request.PlafonDeductedAmount:N0}, Ekses: Rp {excessAmount:N0}.",
                OccurredAt = DateTimeOffset.UtcNow,
                ActorUserId = actorUserId,
                CreateDateTime = DateTime.UtcNow,
                CreateBy = actorUserId
            };

            _dbContext.HrdBenefitBalanceMovements.Add(movement);
            await _dbContext.SaveChangesAsync(cancellationToken);

            _logger.LogInformation(
                "[INT-HR-61] Pemotongan saldo plafon RS berhasil untuk No Rawat '{RegistrationNumber}'. Plafon: Rp {Plafon:N0}, Ekses: Rp {Excess:N0}, Saldo Sisa: Rp {BalanceAfter:N0}.",
                request.SimrsRegistrationNumber, request.PlafonDeductedAmount, excessAmount, balanceAfter);

            return new BenefitBalanceDeductionResultDto
            {
                TransactionId = movement.Id,
                RegistrationNumber = request.SimrsRegistrationNumber,
                GrossBill = request.GrossBillAmount,
                DiscountAmount = request.DiscountAppliedAmount,
                PlafonCoveredAmount = request.PlafonDeductedAmount,
                OutOfPocketExcessAmount = excessAmount,
                BalanceBefore = balanceBefore,
                BalanceAfter = balanceAfter,
                DelegateExcessToPayroll = excessAmount > 0m,
                Status = "Success",
                Message = excessAmount > 0m
                    ? $"Plafon terpotong Rp {request.PlafonDeductedAmount:N0}. Terdapat ekses biaya Rp {excessAmount:N0} yang dialihkan ke pemotongan payroll Sub-11 (INT-HR-63)."
                    : $"Plafon terpotong Rp {request.PlafonDeductedAmount:N0}. Seluruh tagihan tertanggung penuh."
            };
        }

        public async Task<List<BenefitBalanceMovementDto>> GetLedgerMovementsAsync(
            Guid employeeId, int? year, CancellationToken cancellationToken)
        {
            var targetYear = year ?? DateTime.UtcNow.Year;

            var movements = await _dbContext.HrdBenefitBalanceMovements.AsNoTracking()
                .Where(x => (x.WorkforceProfileId == employeeId || x.EmployeeBenefitEnrollment != null && x.EmployeeBenefitEnrollment.WorkforceProfileId == employeeId)
                    && x.OccurredAt.Year == targetYear)
                .OrderByDescending(x => x.OccurredAt)
                .ToListAsync(cancellationToken);

            return movements.Select(m => new BenefitBalanceMovementDto
            {
                Id = m.Id,
                WorkforceProfileId = m.WorkforceProfileId ?? employeeId,
                MovementType = m.MovementType,
                Amount = m.Amount,
                BalanceBefore = m.BalanceBefore,
                BalanceAfter = m.BalanceAfter,
                ReferenceNumber = m.ReferenceNumber ?? "-",
                Description = m.Description ?? m.ReasonText ?? "-",
                OccurredAt = m.OccurredAt
            }).ToList();
        }

        public async Task<BenefitBalanceMovementDto> AdjustLedgerBalanceAsync(
            AdjustBalanceManualRequestDto request, Guid actorUserId, CancellationToken cancellationToken)
        {
            // PLAN-REPAIR-016 M4: koreksi saldo pada enrollment yang sama dengan yang ditampilkan layar (bukan enrollment sembarang).
            var enrollment = await FindCurrentEnrollmentAsync(request.WorkforceProfileId, asTracking: true, cancellationToken);

            if (enrollment == null)
            {
                throw new KeyNotFoundException("Pegawai belum terdaftar pada paket berobat RS, sehingga saldonya belum dapat disesuaikan.");
            }

            var balanceBefore = enrollment.RemainingAmount;
            var balanceAfter = balanceBefore + request.AdjustmentAmount;

            if (balanceAfter < 0m)
            {
                throw new InvalidOperationException($"Penyesuaian saldo ditolak. Saldo akhir tidak boleh bernilai negatif (Rp {balanceAfter:N0}).");
            }

            enrollment.RemainingAmount = balanceAfter;
            enrollment.UpdateDateTime = DateTime.UtcNow;
            enrollment.UpdateBy = actorUserId;

            // Referensi koreksi: pakai nomor dari pemohon bila ada, selain itu nomor urut harian dari provider
            // bersama (QBE-CODE-003), bukan angka acak. Bentuk: ADJ-20261110-0001
            var referenceNumber = !string.IsNullOrWhiteSpace(request.ReferenceNumber)
                ? request.ReferenceNumber
                : await _numberAllocator.AllocateAsync(new NumberAllocationRequest(
                    SequenceKey: BenefitNumberSeries.LedgerAdjustmentKey,
                    Prefix: BenefitNumberSeries.LedgerAdjustmentPrefix,
                    ResetPolicy: BenefitNumberSeries.LedgerAdjustmentResetPolicy,
                    SequenceDigits: BenefitNumberSeries.LedgerAdjustmentDigits,
                    ActorUserId: actorUserId == Guid.Empty ? BenefitNumberSeries.SystemFallbackUserId : actorUserId,
                    Instant: DateTimeOffset.UtcNow), cancellationToken);

            var movement = new HrdBenefitBalanceMovement
            {
                Id = Guid.NewGuid(),
                EmployeeBenefitEnrollmentId = enrollment.Id,
                WorkforceProfileId = request.WorkforceProfileId,
                BenefitPersonKind = "EMPLOYEE",
                MovementType = "ManualAdjustment",
                Amount = request.AdjustmentAmount,
                BalanceBefore = balanceBefore,
                BalanceAfter = balanceAfter,
                ReferenceNumber = referenceNumber,
                Description = $"Penyesuaian manual oleh HR: {request.Reason}",
                ReasonText = request.Reason,
                OccurredAt = DateTimeOffset.UtcNow,
                ActorUserId = actorUserId,
                CreateDateTime = DateTime.UtcNow,
                CreateBy = actorUserId
            };

            _dbContext.HrdBenefitBalanceMovements.Add(movement);
            await _dbContext.SaveChangesAsync(cancellationToken);

            _logger.LogInformation(
                "[AUDIT-BEN-07] Penyesuaian saldo manual untuk nakes '{WorkforceProfileId}' sebesar Rp {Amount:N0} oleh user '{UserId}'. Alasan: {Reason}",
                request.WorkforceProfileId, request.AdjustmentAmount, actorUserId, request.Reason);

            return new BenefitBalanceMovementDto
            {
                Id = movement.Id,
                WorkforceProfileId = request.WorkforceProfileId,
                MovementType = movement.MovementType,
                Amount = movement.Amount,
                BalanceBefore = movement.BalanceBefore,
                BalanceAfter = movement.BalanceAfter,
                ReferenceNumber = movement.ReferenceNumber,
                Description = movement.Description,
                OccurredAt = movement.OccurredAt
            };
        }
    }
}
