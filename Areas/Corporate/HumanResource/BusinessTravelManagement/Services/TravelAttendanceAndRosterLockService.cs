using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.AttendanceManagement.Constants;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.AttendanceManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.BusinessTravelManagement.Models;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.BusinessTravelManagement.Services
{
    public interface ITravelAttendanceAndRosterLockService
    {
        /// <summary>Presensi "Hadir Dinas Luar" per hari dinas dan gembok roster; <paramref name="actorUserId"/> dicatat sebagai pembuat/pengubah.</summary>
        Task SyncAttendanceAndLockRosterAsync(Guid travelRequestId, Guid actorUserId);

        /// <summary>Melepas gembok roster dan membatalkan tautan presensi Dinas Luar.</summary>
        Task ReleaseRosterLockAsync(Guid travelRequestId, Guid actorUserId);

        /// <summary>
        /// Melepas gembok roster sesudah dinas berakhir. Tautan presensi tetap berlaku karena pegawainya memang bertugas
        /// (PLAN-REPAIR-048 M5).
        /// </summary>
        Task ExpireRosterLockAsync(Guid travelRequestId, Guid actorUserId);
    }

    public class TravelAttendanceAndRosterLockService : ITravelAttendanceAndRosterLockService
    {
        // Status rekap yang berarti "belum terbukti hadir". Cuti, tugas belajar, hari libur, dan rekap yang punya absen tidak diubah.
        private static readonly string[] StatusesWithoutPresence =
        {
            AttendanceValueConstants.AttendanceStatus.Unprocessed,
            AttendanceValueConstants.AttendanceStatus.NotYetPresent,
            AttendanceValueConstants.AttendanceStatus.NoScan,
            AttendanceValueConstants.AttendanceStatus.Absent
        };

        private readonly ApplicationDbContext _context;

        public TravelAttendanceAndRosterLockService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task SyncAttendanceAndLockRosterAsync(Guid travelRequestId, Guid actorUserId)
        {
            var travel = await _context.TrxBusinessTravelRequests
                .Include(r => r.AttendanceLinks)
                .FirstOrDefaultAsync(r => r.Id == travelRequestId);

            if (travel == null) throw new KeyNotFoundException("Permohonan perjalanan dinas tidak ditemukan");

            var now = DateTime.UtcNow;

            // HRD-DEC-193 & INT-HR-97: Sinkronisasi presensi "Hadir Dinas Luar" per hari penugasan dinas
            var currentDay = travel.StartDate;
            while (currentDay <= travel.EndDate)
            {
                var existingLink = travel.AttendanceLinks.FirstOrDefault(l => l.AttendanceDate == currentDay);
                if (existingLink == null)
                {
                    var link = new TrxTravelAttendanceLink
                    {
                        Id = Guid.NewGuid(),
                        BusinessTravelRequestId = travel.Id,
                        WorkforceProfileId = travel.WorkforceProfileId,
                        EmployeeId = travel.EmployeeId,
                        AttendanceDate = currentDay,
                        AttendanceLinkStatus = "Synced",
                        IsPayrollEligible = true,
                        IsAttendanceGenerated = true,
                        SyncedAt = now,
                        SyncMessage = "Otomasi sinkronisasi presensi Hadir Dinas Luar (INT-HR-97)",
                        IsActive = true,
                        CreateBy = actorUserId,
                        CreateDateTime = now
                    };
                    _context.TrxTravelAttendanceLinks.Add(link);
                }
                else
                {
                    existingLink.AttendanceLinkStatus = "Synced";
                    existingLink.SyncedAt = now;
                    existingLink.SyncMessage = "Diperbarui otomatis Hadir Dinas Luar (INT-HR-97)";
                    existingLink.UpdateBy = actorUserId;
                    existingLink.UpdateDateTime = now;
                }

                currentDay = currentDay.AddDays(1);
            }

            // PLAN-REPAIR-048 M5: rekap yang sudah terbentuk ikut ditandai. Rekap hari berikutnya ditandai saat diproses
            // (AttendanceProcessingService membaca tautan presensi di atas).
            foreach (var daily in await LoadOpenDailiesAsync(travel))
            {
                daily.IsBusinessTrip = true;
                if (!daily.IsPresent && StatusesWithoutPresence.Contains(daily.AttendanceStatus))
                {
                    daily.AttendanceStatus = AttendanceValueConstants.AttendanceStatus.BusinessTrip;
                    daily.IsAbsent = false;
                    daily.HasMissingPunch = false;
                    daily.IncompletePunchReason = null;
                    foreach (var exception in daily.Exceptions.Where(e => !e.IsDelete && e.ExceptionStatus != "Closed" &&
                        (e.ExceptionType == AttendanceValueConstants.AttendanceExceptionType.MissingCheckIn ||
                         e.ExceptionType == AttendanceValueConstants.AttendanceExceptionType.MissingCheckOut ||
                         e.ExceptionType == "Absent")))
                    {
                        exception.ExceptionStatus = "Waived";
                        exception.IsPayrollBlocking = false;
                        exception.ResolvedAt = now;
                        exception.ResolvedByUserId = actorUserId;
                        exception.ResolutionNote = $"Perjalanan dinas disetujui: {travel.TravelRequestNumber} ({travel.Destination})";
                    }
                }

                daily.UpdateBy = actorUserId;
                daily.UpdateDateTime = now;
            }

            // VR-TRV-06 & HRD-DEC-193: Pasang gembok validasi jadwal (Roster Lock)
            // Memastikan penanda flag conflict di SPPD aktif untuk mencegah roster bangsal
            travel.HasScheduleConflict = true; // Penanda gembok aktif
            travel.UpdateBy = actorUserId;
            travel.UpdateDateTime = now;

            await _context.SaveChangesAsync();
        }

        public async Task ReleaseRosterLockAsync(Guid travelRequestId, Guid actorUserId)
        {
            var travel = await _context.TrxBusinessTravelRequests
                .Include(r => r.AttendanceLinks)
                .FirstOrDefaultAsync(r => r.Id == travelRequestId);

            if (travel == null) return;

            var now = DateTime.UtcNow;
            foreach (var link in travel.AttendanceLinks)
            {
                link.AttendanceLinkStatus = "Cancelled";
                link.UpdateBy = actorUserId;
                link.UpdateDateTime = now;
            }

            // PLAN-REPAIR-048 M5: dinas yang batal mengembalikan rekapnya ke keadaan tanpa dinas.
            var today = DateOnly.FromDateTime(now.AddHours(7));
            foreach (var daily in (await LoadOpenDailiesAsync(travel)).Where(d => d.IsBusinessTrip))
            {
                daily.IsBusinessTrip = false;
                if (daily.AttendanceStatus == AttendanceValueConstants.AttendanceStatus.BusinessTrip)
                {
                    daily.AttendanceStatus = daily.AttendanceDate < today
                        ? AttendanceValueConstants.AttendanceStatus.NoScan
                        : AttendanceValueConstants.AttendanceStatus.NotYetPresent;
                }

                daily.UpdateBy = actorUserId;
                daily.UpdateDateTime = now;
            }

            travel.HasScheduleConflict = false; // Gembok dilepas
            travel.UpdateBy = actorUserId;
            travel.UpdateDateTime = now;

            await _context.SaveChangesAsync();
        }

        public async Task ExpireRosterLockAsync(Guid travelRequestId, Guid actorUserId)
        {
            var travel = await _context.TrxBusinessTravelRequests.FirstOrDefaultAsync(r => r.Id == travelRequestId);
            if (travel == null || !travel.HasScheduleConflict) return;

            travel.HasScheduleConflict = false;
            travel.UpdateBy = actorUserId;
            travel.UpdateDateTime = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }

        private Task<List<HrdAttendanceDaily>> LoadOpenDailiesAsync(TrxBusinessTravelRequest travel) =>
            _context.Set<HrdAttendanceDaily>()
                .Include(d => d.Exceptions)
                .Where(d => d.WorkforceProfileId == travel.WorkforceProfileId && !d.IsDelete && !d.IsLocked &&
                            d.AttendanceDate >= travel.StartDate && d.AttendanceDate <= travel.EndDate)
                .ToListAsync();
    }
}
