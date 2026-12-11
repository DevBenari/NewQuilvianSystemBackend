using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LeaveManagement.Constants;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LeaveManagement.Models;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.LeaveManagement.Services
{
    /// <summary>
    /// PLAN-REPAIR-028 M13 (opsi A, disetujui pengguna 9 Des 2026): panggilan kembali cuti dibuat & disetujui di layar SDM
    /// (<see cref="TrxLeaveRecallRequest"/>, <c>LeaveRecallWorkflowService</c>), sedangkan menu pegawai "Panggilan Kembali Cuti"
    /// membaca dan mengonfirmasi <see cref="TrxLeaveRecall"/>. Kelas ini menurunkan setiap tiket SDM yang sudah disetujui menjadi
    /// satu baris <see cref="TrxLeaveRecall"/> bernomor sama, berstatus Applied (saldo sudah dipulihkan & shift diaktifkan
    /// saat persetujuan SDM), sehingga pegawai dapat mengonfirmasi tanggal masuk kembali tanpa memproses saldo dua kali.
    /// Idempoten: tiket yang nomornya sudah punya baris tidak diturunkan lagi.
    /// </summary>
    public static class LeaveRecallEmployeeProjection
    {
        public const string ApprovedRequestStatus = "ApprovedByHrManager";

        public static async Task<int> EnsureAsync(
            ApplicationDbContext dbContext,
            Guid? workforceProfileId,
            Guid? recallRequestId,
            Guid actorUserId,
            CancellationToken cancellationToken = default)
        {
            var query = dbContext.Set<TrxLeaveRecallRequest>()
                .AsNoTracking()
                .Include(x => x.LeaveRequest)
                .Where(x => !x.IsDelete && x.Status == ApprovedRequestStatus);

            if (workforceProfileId.HasValue)
            {
                query = query.Where(x => x.WorkforceProfileId == workforceProfileId.Value);
            }

            if (recallRequestId.HasValue)
            {
                query = query.Where(x => x.Id == recallRequestId.Value);
            }

            var requests = await query.ToListAsync(cancellationToken);
            if (requests.Count == 0)
            {
                return 0;
            }

            var numbers = requests.Select(x => x.RecallNumber).ToList();
            var projected = await dbContext.Set<TrxLeaveRecall>()
                .AsNoTracking()
                .Where(x => !x.IsDelete && numbers.Contains(x.RecallNumber))
                .Select(x => x.RecallNumber)
                .ToListAsync(cancellationToken);

            var now = DateTime.UtcNow;
            var created = 0;
            foreach (var request in requests.Where(x => x.LeaveRequest != null && !projected.Contains(x.RecallNumber)))
            {
                await dbContext.Set<TrxLeaveRecall>().AddAsync(new TrxLeaveRecall
                {
                    Id = Guid.NewGuid(),
                    RecallNumber = request.RecallNumber,
                    LeaveRequestId = request.LeaveRequestId,
                    WorkforceProfileId = request.WorkforceProfileId,
                    OriginalLeaveEndDate = request.LeaveRequest!.EndDate,
                    RecallEffectiveDate = request.EffectiveRecallDate,
                    RecalledLeaveDays = request.RestoredDays,
                    RestoredBalanceDays = request.RestoredDays,
                    RecallReason = request.RecallReason,
                    RecallStatus = LeaveLifecycleValueConstants.RecallStatus.Applied,
                    InitiatedByUserId = request.CreateBy == Guid.Empty ? null : request.CreateBy,
                    ApprovedByUserId = request.UpdateBy == Guid.Empty ? null : request.UpdateBy,
                    ApprovedAt = request.ApprovedAt,
                    AppliedAt = request.ApprovedAt ?? now,
                    Notes = $"Dari tiket panggilan SDM {request.RecallNumber}; saldo dipulihkan dan shift diaktifkan saat persetujuan SDM.",
                    IsActive = true,
                    CreateBy = actorUserId,
                    CreateDateTime = now,
                    UpdateBy = actorUserId
                }, cancellationToken);
                created++;
            }

            if (created > 0)
            {
                await dbContext.SaveChangesAsync(cancellationToken);
            }

            return created;
        }
    }
}
