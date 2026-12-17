using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Models;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Services
{
    /// <summary>
    /// Pesangon menurut UU No. 27 Tahun 2026 (berlaku 28 Oktober 2026), PLAN-REPAIR-045. Pasal 310: PP 35/2021 hanya
    /// berlaku sepanjang tidak bertentangan, sehingga pengali pensiun dan SP 3 mengikuti undang-undang.
    /// </summary>
    public class SeveranceCalculationEngine : ISeveranceCalculationEngine
    {
        /// <summary>Nilai <c>TrxRetirement.RetirementType</c> untuk pensiun karena tidak mampu bekerja lebih dari 12 bulan.</summary>
        private const string MedicalRetirementType = "Sakit/Medis";

        private const string LegalReferenceText =
            "UU No. 27 Tahun 2026 Pasal 88 dan Pasal 232 s.d. 249; PP No. 35 Tahun 2021 sepanjang tidak bertentangan; PP No. 68 Tahun 2009 (PPh 21 Final)";

        private readonly IEmployeeRelationUnitOfWork _uow;

        public SeveranceCalculationEngine(IEmployeeRelationUnitOfWork uow)
        {
            _uow = uow ?? throw new ArgumentNullException(nameof(uow));
        }

        public async Task<SeveranceCalculationResponseDto> CalculateSeveranceAsync(CalculateSeveranceRequestDto request, string actorEmail, CancellationToken cancellationToken = default)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));

            var separation = await _uow.Separations.FirstOrDefaultAsync(x => x.Id == request.SeparationId, cancellationToken);
            if (separation == null)
            {
                throw new KeyNotFoundException($"Proses terminasi dengan ID {request.SeparationId} tidak ditemukan.");
            }

            // PLAN-REPAIR-044 M6: pemberhentian dari keputusan kontrak/masa percobaan bisa hanya menyimpan profil; tanpa ini
            // masa kerja jatuh ke perkiraan 3 tahun.
            var employee = await _uow.Employees.FirstOrDefaultAsync(
                x => x.Id == separation.EmployeeId ||
                     (separation.EmployeeId == null && x.WorkforceProfileId == separation.WorkforceProfileId && !x.IsDelete),
                cancellationToken);

            // VR-EMP-20: Masa kerja dihitung dari HireDate sah ke EffectiveDate
            var hireDate = employee?.JoinDate ?? separation.RequestDate.AddYears(-3);
            var effectiveDate = separation.EffectiveSeparationDate;

            var totalMonths = Math.Max(0, ((effectiveDate.Year - hireDate.Year) * 12) + effectiveDate.Month - hireDate.Month);
            var serviceYears = totalMonths / 12;
            var serviceMonths = totalMonths % 12;

            decimal upAmount = 0m;
            decimal upmkAmount = 0m;
            decimal uphAmount = 0m;
            decimal uangPisahAmount = 0m;

            var wage = request.BaseMonthlyWage;
            var reason = separation.SeparationType;

            // UP dasar (UU 27/2026 Pasal 232 ayat 2)
            decimal baseUpFactor = serviceYears switch
            {
                < 1 => 1m,
                1 => 2m,
                2 => 3m,
                3 => 4m,
                4 => 5m,
                5 => 6m,
                6 => 7m,
                7 => 8m,
                _ => 9m // Maksimal 9 bulan upah
            };

            // UPMK dasar (UU 27/2026 Pasal 232 ayat 3)
            decimal baseUpmkFactor = serviceYears switch
            {
                < 3 => 0m,
                < 6 => 2m,
                < 9 => 3m,
                < 12 => 4m,
                < 15 => 5m,
                < 18 => 6m,
                < 21 => 7m,
                < 24 => 8m,
                _ => 10m // 24 tahun ke atas = 10 bulan upah
            };

            // Pengali per alasan (UU 27/2026 Pasal 242 s.d. 249)
            // PLAN-REPAIR-044 M7: pemberhentian yang lahir otomatis memakai kode sendiri
            // ("Resignation" dari Pengunduran Diri, "ContractNonRenewal" dari Keputusan Kontrak) dengan hak yang sama.
            bool Is(params string[] codes) => codes.Contains(reason, StringComparer.OrdinalIgnoreCase);

            if (Is("VoluntaryResign", "Resignation"))
            {
                // Mengundurkan diri (Pasal 242): UPH + uang pisah
                upAmount = 0m;
                upmkAmount = 0m;
                uangPisahAmount = wage * 1m; // Paling sedikit 1 bulan upah (Pasal 233 ayat 2)
            }
            else if (Is("Retirement"))
            {
                // Usia pensiun (Pasal 247): 2x UP + 1x UPMK. Pensiun Dini dan Khusus tidak diatur undang-undang dan
                // disamakan (keputusan pengguna 15 Des 2026). Pensiun Medis mengikuti Pasal 246: 2x UP + 2x UPMK.
                var isMedical = await _uow.Retirements.AnyAsync(
                    r => r.EmployeeSeparationId == separation.Id && !r.IsDelete && r.RetirementType == MedicalRetirementType,
                    cancellationToken);
                upAmount = 2m * baseUpFactor * wage;
                upmkAmount = (isMedical ? 2m : 1m) * baseUpmkFactor * wage;
            }
            else if (Is("ContractEnd", "ContractNonRenewal"))
            {
                // Kompensasi PKWT (UU 27/2026 Pasal 88; rumus PP 35/2021 Pasal 15-17, VR-EMP-21): (bulan kerja / 12) x upah
                upAmount = 0m;
                upmkAmount = 0m;
                uangPisahAmount = Math.Round(((decimal)totalMonths / 12m) * wage, 2);
            }
            else if (Is("SevereMisconduct"))
            {
                // Pelanggaran mendesak/berat (HRD-DEC-174, PP 35/2021 Pasal 52 ayat 2): UPH + uang pisah
                upAmount = 0m;
                upmkAmount = 0m;
                uangPisahAmount = wage * 1m; // Paling sedikit 1 bulan upah (Pasal 233 ayat 2)
            }
            else if (Is("Deceased"))
            {
                // Meninggal dunia (Pasal 249): 2x UP + 1x UPMK, dibayarkan ke ahli waris
                upAmount = 2m * baseUpFactor * wage;
                upmkAmount = 1m * baseUpmkFactor * wage;
            }
            else if (Is("ProbationFailed"))
            {
                // Tidak lulus masa percobaan: tanpa UP, UPMK, dan Uang Pisah; hanya UPH cuti bila ada
                upAmount = 0m;
                upmkAmount = 0m;
            }
            else
            {
                // PHK setelah SP 3 (Pasal 244) dan alasan lain: 1x UP + 1x UPMK
                upAmount = 1m * baseUpFactor * wage;
                upmkAmount = 1m * baseUpmkFactor * wage;
            }

            // VR-EMP-22: UPH Cuti Tahunan = (UnusedLeaveDays * (BaseMonthlyWage / 21))
            if (request.UnusedLeaveDays > 0)
            {
                uphAmount = Math.Round(request.UnusedLeaveDays * (wage / 21m), 2);
            }

            var grossTotal = upAmount + upmkAmount + uphAmount + uangPisahAmount;

            // Hitung Pajak PPh 21 Final atas Pesangon (PP 68/2009)
            // 0 s.d 50 jt = 0%
            // 50 s.d 100 jt = 5%
            // 100 s.d 500 jt = 15%
            // > 500 jt = 25%
            decimal tax = 0m;
            if (grossTotal > 500_000_000m)
            {
                tax = (50_000_000m * 0.05m) + (400_000_000m * 0.15m) + ((grossTotal - 500_000_000m) * 0.25m);
            }
            else if (grossTotal > 100_000_000m)
            {
                tax = (50_000_000m * 0.05m) + ((grossTotal - 100_000_000m) * 0.15m);
            }
            else if (grossTotal > 50_000_000m)
            {
                tax = (grossTotal - 50_000_000m) * 0.05m;
            }

            var netTotal = grossTotal - tax;
            var actorUserId = await _uow.FindUserIdByEmailAsync(actorEmail, cancellationToken) ?? Guid.Empty;

            var existingCalc = await _uow.SeveranceCalculations.FirstOrDefaultAsync(x => x.SeparationId == request.SeparationId, cancellationToken);
            if (existingCalc == null)
            {
                existingCalc = new HrdSeveranceCalculation
                {
                    CalculationId = Guid.NewGuid(),
                    SeparationId = request.SeparationId,
                    CreateDateTime = DateTime.UtcNow,
                    CreateBy = actorUserId
                };
                await _uow.AddSeveranceCalculationAsync(existingCalc, cancellationToken);
            }

            else if (existingCalc.IsApprovedByFinanceDirector &&
                     string.Equals(separation.SeparationStatus, "Initiated", StringComparison.OrdinalIgnoreCase))
            {
                // Dihitung ulang sesudah disahkan: pengesahan lama gugur, jadi persetujuan terminasinya kembali menunggu.
                separation.ApprovalStatus = "Pending";
                separation.UpdateDateTime = DateTime.UtcNow;
            }

            existingCalc.BaseMonthlyWage = wage;
            existingCalc.ServiceYears = serviceYears;
            existingCalc.ServiceMonths = serviceMonths;
            existingCalc.SeverancePayAmount = Math.Round(upAmount, 2);
            existingCalc.ServiceAwardAmount = Math.Round(upmkAmount, 2);
            existingCalc.RightsCompensationAmount = Math.Round(uphAmount, 2);
            existingCalc.SeparationAllowanceAmount = Math.Round(uangPisahAmount, 2);
            existingCalc.TotalSeveranceGross = Math.Round(grossTotal, 2);
            existingCalc.TaxDeduction = Math.Round(tax, 2);
            existingCalc.TotalSeveranceNet = Math.Round(netTotal, 2);
            existingCalc.Status = "Draft";
            existingCalc.IsApprovedByFinanceDirector = false;
            existingCalc.ApprovedAt = null;
            existingCalc.FinanceApprovalNotes = null;
            existingCalc.UpdateDateTime = DateTime.UtcNow;
            existingCalc.UpdateBy = actorUserId; // Penghitung terakhir; pembanding pemisahan tugas saat pengesahan.

            await _uow.SaveChangesAsync(cancellationToken);

            return MapToDto(existingCalc);
        }

        public async Task<SeveranceCalculationDetailDto?> GetSeveranceBreakdownAsync(Guid separationId, CancellationToken cancellationToken = default)
        {
            var calc = await _uow.SeveranceCalculations
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.SeparationId == separationId, cancellationToken);

            if (calc == null) return null;

            var separation = await _uow.Separations.AsNoTracking().FirstOrDefaultAsync(x => x.Id == separationId, cancellationToken);

            return new SeveranceCalculationDetailDto
            {
                CalculationId = calc.CalculationId,
                SeparationId = calc.SeparationId,
                BaseMonthlyWage = calc.BaseMonthlyWage,
                ServiceYears = calc.ServiceYears,
                ServiceMonths = calc.ServiceMonths,
                SeverancePayAmount = calc.SeverancePayAmount,
                ServiceAwardAmount = calc.ServiceAwardAmount,
                RightsCompensationAmount = calc.RightsCompensationAmount,
                SeparationAllowanceAmount = calc.SeparationAllowanceAmount,
                TotalSeveranceGross = calc.TotalSeveranceGross,
                TaxDeduction = calc.TaxDeduction,
                TotalSeveranceNet = calc.TotalSeveranceNet,
                Status = calc.Status,
                IsApprovedByFinanceDirector = calc.IsApprovedByFinanceDirector,
                SeparationReason = separation?.SeparationType ?? "Unknown",
                LegalReference = LegalReferenceText,
                CalculationFormulaNotes = $"Masa kerja sah {calc.ServiceYears} tahun {calc.ServiceMonths} bulan. UP: Rp {calc.SeverancePayAmount:N0}, UPMK: Rp {calc.ServiceAwardAmount:N0}, UPH: Rp {calc.RightsCompensationAmount:N0}, Uang Pisah: Rp {calc.SeparationAllowanceAmount:N0}.",
                FinanceApprovalNotes = calc.FinanceApprovalNotes,
                ApprovedAt = calc.ApprovedAt,
                CreatedAt = calc.CreateDateTime
            };
        }

        public async Task<SeveranceCalculationResponseDto> ApproveSeveranceAsync(Guid separationId, ApproveSeveranceRequestDto request, string actorEmail, CancellationToken cancellationToken = default)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));

            var calc = await _uow.SeveranceCalculations.FirstOrDefaultAsync(x => x.SeparationId == separationId, cancellationToken);
            if (calc == null)
            {
                throw new KeyNotFoundException($"Lembar hitung pesangon untuk proses terminasi {separationId} tidak ditemukan.");
            }

            // VR-EMP-23 (PLAN-REPAIR-045): SDM menghitung, Manajer Finance mengesahkan; orangnya wajib berbeda.
            // UpdateBy hanya diisi saat menghitung, sehingga selalu menunjuk penghitung terakhir.
            var actorUserId = await _uow.FindUserIdByEmailAsync(actorEmail, cancellationToken) ?? Guid.Empty;
            if (calc.UpdateBy == Guid.Empty || actorUserId == Guid.Empty)
            {
                throw new InvalidOperationException("Penghitung pesangon ini tidak tercatat. Minta SDM menghitung ulang sebelum disahkan.");
            }

            if (calc.UpdateBy == actorUserId)
            {
                throw new InvalidOperationException("Anda yang menghitung pesangon ini, jadi pengesahannya harus dilakukan orang lain (Manajer Finance).");
            }

            if (!request.IsApproved)
            {
                calc.Status = "RejectedByFinanceDirector";
                calc.IsApprovedByFinanceDirector = false;
            }
            else
            {
                calc.Status = "ApprovedByFinanceDirector";
                calc.IsApprovedByFinanceDirector = true;
                calc.ApprovedAt = DateTime.UtcNow;

                // PLAN-REPAIR-037 FIX-HRD-037-16: sinkronkan status persetujuan pada induk terminasi agar tidak menggantung di "Pending".
                var separation = await _uow.Separations.FirstOrDefaultAsync(x => x.Id == separationId, cancellationToken);
                if (separation != null &&
                    (string.Equals(separation.ApprovalStatus, "Pending", StringComparison.OrdinalIgnoreCase) ||
                     string.Equals(separation.ApprovalStatus, "PendingApproval", StringComparison.OrdinalIgnoreCase)))
                {
                    separation.ApprovalStatus = "Approved";
                    separation.UpdateDateTime = DateTime.UtcNow;
                }
            }

            calc.FinanceApprovalNotes = request.Notes?.Trim();
            calc.UpdateDateTime = DateTime.UtcNow;

            await _uow.SaveChangesAsync(cancellationToken);
            return MapToDto(calc);
        }

        private static SeveranceCalculationResponseDto MapToDto(HrdSeveranceCalculation entity)
        {
            return new SeveranceCalculationResponseDto
            {
                CalculationId = entity.CalculationId,
                SeparationId = entity.SeparationId,
                BaseMonthlyWage = entity.BaseMonthlyWage,
                ServiceYears = entity.ServiceYears,
                ServiceMonths = entity.ServiceMonths,
                SeverancePayAmount = entity.SeverancePayAmount,
                ServiceAwardAmount = entity.ServiceAwardAmount,
                RightsCompensationAmount = entity.RightsCompensationAmount,
                SeparationAllowanceAmount = entity.SeparationAllowanceAmount,
                TotalSeveranceGross = entity.TotalSeveranceGross,
                TaxDeduction = entity.TaxDeduction,
                TotalSeveranceNet = entity.TotalSeveranceNet,
                Status = entity.Status,
                IsApprovedByFinanceDirector = entity.IsApprovedByFinanceDirector,
                CreatedAt = entity.CreateDateTime
            };
        }
    }
}
