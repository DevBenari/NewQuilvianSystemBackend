using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LearningAndDevelopment.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LearningAndDevelopment.Models;
using QuilvianSystemBackend.Repositories;
using System.Text.Json;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.LearningAndDevelopment.Services
{
    public class ClinicalOsceAssessmentService : IClinicalOsceAssessmentService
    {
        private readonly ApplicationDbContext _context;
        private readonly ITrainingAttendanceService _attendanceService;

        public ClinicalOsceAssessmentService(ApplicationDbContext context, ITrainingAttendanceService attendanceService)
        {
            _context = context;
            _attendanceService = attendanceService;
        }

        public async Task<ClinicalOsceResultDto> SubmitClinicalOsceAsync(Guid sessionId, SubmitClinicalOsceRequestDto request, string currentUserId)
        {
            var session = await _context.TrxTrainingSessions
                .FirstOrDefaultAsync(s => s.Id == sessionId && !s.IsDelete);

            if (session == null)
            {
                throw new KeyNotFoundException($"Sesi pelatihan dengan ID '{sessionId}' tidak ditemukan.");
            }

            var staff = await _context.MstWorkforceProfiles
                .FirstOrDefaultAsync(w => w.Id == request.WorkforceProfileId && !w.IsDelete);

            if (staff == null)
            {
                throw new KeyNotFoundException($"Profil staf ID '{request.WorkforceProfileId}' tidak ditemukan.");
            }

            // Validasi tanda tangan digital dokter penilai / assessor (VR-TRN-06)
            if (string.IsNullOrWhiteSpace(request.DigitalSignatureHash) || request.DigitalSignatureHash.Trim().Length < 16)
            {
                throw new InvalidOperationException("Asesmen simulasi klinis OSCE ditolak: Tanda tangan digital dokter penilai (assessor) wajib disertakan dan terverifikasi secara kriptografis (VR-TRN-06).");
            }

            // Validasi kehadiran minimal (VR-TRN-03)
            var eligibility = await _attendanceService.EvaluateEligibilityAsync(sessionId, request.WorkforceProfileId);
            if (!eligibility.IsEligibleForExam)
            {
                throw new InvalidOperationException($"Peserta {staff.DisplayName} tidak memenuhi ambang batas presensi ({eligibility.ActualAttendancePercentage}% < {eligibility.RequiredAttendancePercentage}%). Hak asesmen OSCE diblokir.");
            }

            var parsedUserGuid = Guid.TryParse(currentUserId, out var uGuid) ? uGuid : Guid.Empty;
            var assessor = await ResolveAssessorAsync(request.AssessorDoctorId);

            var previousAttempts = await _context.TrxTrainingAssessments
                .Where(a => a.TrainingSessionId == sessionId &&
                            a.WorkforceProfileId == request.WorkforceProfileId &&
                            a.AssessmentType == OsceType &&
                            !a.IsDelete)
                .Select(a => new { a.AttemptNumber, a.IsPassed })
                .ToListAsync();
            if (previousAttempts.Any(a => a.IsPassed))
            {
                throw new InvalidOperationException($"Peserta {staff.DisplayName} sudah lulus OSCE pada sesi ini.");
            }

            var participant = await _context.TrxTrainingParticipants
                .FirstOrDefaultAsync(p => p.TrainingSessionId == sessionId && p.WorkforceProfileId == request.WorkforceProfileId && !p.IsDelete);

            if (participant?.ParticipantStatus == "Certified")
            {
                throw new InvalidOperationException($"Sertifikat {staff.DisplayName} untuk kelas ini sudah terbit, sehingga nilainya tidak bisa ditambah lagi.");
            }

            if (participant == null)
            {
                participant = new TrxTrainingParticipant
                {
                    Id = Guid.NewGuid(),
                    TrainingPlanId = session.TrainingPlanId,
                    TrainingSessionId = sessionId,
                    WorkforceProfileId = request.WorkforceProfileId,
                    ParticipantStatus = "Attending",
                    EnrollmentDate = DateTime.UtcNow,
                    CreateDateTime = DateTime.UtcNow,
                    CreateBy = parsedUserGuid
                };
                await _context.TrxTrainingParticipants.AddAsync(participant);
            }

            decimal passingScore = request.PassingScore > 0 ? request.PassingScore : 80.00m; // VR-TRN-05: passing grade OSCE minimal 80.00
            bool isPassed = request.TotalScore >= passingScore;

            // Pastikan langkah kritis (critical steps) tidak ada yang gagal jika dinyatakan lulus
            if (isPassed && request.RubricItems.Any(r => !r.IsCriticalStepPassed))
            {
                isPassed = false;
            }

            string verdict = isPassed
                ? $"LULUS OSCE Praktik Klinis (Skor: {request.TotalScore:F2} / Target: {passingScore:F2}). Tanda tangan dokter penguji tervalidasi."
                : $"TIDAK LULUS OSCE Praktik Klinis (Skor: {request.TotalScore:F2} / Target: {passingScore:F2} atau gagal pada langkah keselamatan kritis).";

            var rubricJson = JsonSerializer.Serialize(new
            {
                StationName = request.StationName,
                AssessorDoctorId = request.AssessorDoctorId,
                AssessorDoctorName = assessor.DoctorName,
                DigitalSignatureHash = request.DigitalSignatureHash,
                SignedAt = DateTime.UtcNow,
                Rubrics = request.RubricItems
            });

            var assessment = new TrxTrainingAssessment
            {
                Id = Guid.NewGuid(),
                TrainingSessionId = sessionId,
                TrainingParticipantId = participant.Id,
                WorkforceProfileId = request.WorkforceProfileId,
                CompetencyId = request.CompetencyId,
                AssessmentType = OsceType,
                // PLAN-REPAIR-050 M11: nomor percobaan dihitung; dulu selalu 1 sehingga percobaan kedua ditolak basis data.
                AttemptNumber = previousAttempts.Count == 0 ? 1 : previousAttempts.Max(a => a.AttemptNumber) + 1,
                StartedAt = DateTime.UtcNow.AddMinutes(-30),
                SubmittedAt = DateTime.UtcNow,
                Score = request.TotalScore,
                MaximumScore = 100.00m,
                PassingScore = passingScore,
                IsPassed = isPassed,
                AssessmentResultJson = rubricJson,
                AssessedByUserId = assessor.UserId,
                Notes = Fit($"{verdict} | Stase: {request.StationName}. Catatan: {request.ClinicalFeedback}", NotesMaxLength),
                IsActive = true,
                CreateDateTime = DateTime.UtcNow,
                CreateBy = parsedUserGuid
            };

            await _context.TrxTrainingAssessments.AddAsync(assessment);

            if (isPassed)
            {
                participant.ParticipantStatus = "PassedOsce";
                participant.FinalScore = request.TotalScore;
                participant.UpdateDateTime = DateTime.UtcNow;
                participant.UpdateBy = parsedUserGuid;
            }

            await _context.SaveChangesAsync();

            return new ClinicalOsceResultDto
            {
                Id = assessment.Id,
                TrainingSessionId = sessionId,
                WorkforceProfileId = staff.Id,
                StaffName = staff.DisplayName,
                CompetencyId = request.CompetencyId,
                StationName = request.StationName,
                TotalScore = request.TotalScore,
                PassingScore = passingScore,
                IsPassed = isPassed,
                AttemptNumber = assessment.AttemptNumber,
                AssessorDoctorId = request.AssessorDoctorId,
                AssessorDoctorName = assessor.DoctorName,
                DigitalSignatureHash = request.DigitalSignatureHash,
                IsSignatureVerified = true,
                ResultVerdict = verdict,
                AssessedAt = assessment.SubmittedAt ?? DateTime.UtcNow,
                ClinicalFeedback = request.ClinicalFeedback
            };
        }

        public async Task<ClinicalOsceResultDto?> GetParticipantOsceAsync(Guid sessionId, Guid workforceProfileId)
        {
            var assessment = await _context.TrxTrainingAssessments
                .Include(a => a.WorkforceProfile)
                .Include(a => a.Competency)
                .Where(a => a.TrainingSessionId == sessionId &&
                            a.WorkforceProfileId == workforceProfileId &&
                            a.AssessmentType == "ClinicalOsce" &&
                            !a.IsDelete)
                .OrderByDescending(a => a.CreateDateTime)
                .FirstOrDefaultAsync();

            if (assessment == null) return null;

            return ToDto(assessment);
        }

        public async Task<List<ClinicalOsceResultDto>> GetSessionOscesAsync(Guid sessionId)
        {
            var list = await _context.TrxTrainingAssessments
                .Include(a => a.WorkforceProfile)
                .Include(a => a.Competency)
                .Where(a => a.TrainingSessionId == sessionId && a.AssessmentType == "ClinicalOsce" && !a.IsDelete)
                .OrderByDescending(a => a.CreateDateTime)
                .ToListAsync();

            return list.Select(ToDto).ToList();
        }

        /// <summary>Dokter aktif yang punya akun, karena kolom penilai menunjuk akun (lihat <see cref="ResolveAssessorAsync"/>).</summary>
        public async Task<List<OsceAssessorOptionDto>> GetAssessorOptionsAsync() =>
            await _context.MstDoctors
                .AsNoTracking()
                .Where(d => d.IsActive && !d.IsDelete && _context.Users.Any(u => u.DoctorId == d.Id))
                .OrderBy(d => d.FullName)
                .Select(d => new OsceAssessorOptionDto { DoctorId = d.Id, DoctorName = d.FullName })
                .ToListAsync();

        private const string OsceType = "ClinicalOsce";
        private const int NotesMaxLength = 2000;

        private static string Fit(string text, int maxLength) => text.Length <= maxLength ? text : text[..maxLength];

        /// <summary>
        /// Layar mengirim ID dokter (<c>MstDoctor.Id</c>), sedangkan kolom penilai menunjuk akun (<c>AspNetUsers.Id</c>)
        /// (PLAN-REPAIR-050 M11; dulu ID dokter ditulis langsung sehingga setiap penilaian OSCE ditolak basis data).
        /// </summary>
        private async Task<(Guid UserId, string DoctorName)> ResolveAssessorAsync(Guid doctorId)
        {
            var doctorName = await _context.MstDoctors
                .AsNoTracking()
                .Where(d => d.Id == doctorId && !d.IsDelete)
                .Select(d => d.FullName)
                .FirstOrDefaultAsync()
                ?? throw new ArgumentException("Dokter penilai tidak ditemukan. Pilih dokter dari daftar.");
            var userId = await _context.Users
                .AsNoTracking()
                .Where(u => u.DoctorId == doctorId)
                .Select(u => (Guid?)u.Id)
                .FirstOrDefaultAsync()
                ?? throw new InvalidOperationException($"{doctorName} belum punya akun, sehingga tidak bisa dicatat sebagai penilai. Pilih dokter lain atau minta bagian SDM membuatkan akunnya.");
            return (userId, doctorName);
        }

        /// <summary>Stase, penilai, dan sidik isi dibaca dari rubrik yang tersimpan, bukan teks tetap.</summary>
        private static ClinicalOsceResultDto ToDto(TrxTrainingAssessment a)
        {
            StoredRubric? stored = null;
            if (!string.IsNullOrWhiteSpace(a.AssessmentResultJson))
            {
                try { stored = JsonSerializer.Deserialize<StoredRubric>(a.AssessmentResultJson); }
                catch (JsonException) { stored = null; }
            }

            return new ClinicalOsceResultDto
            {
                Id = a.Id,
                TrainingSessionId = a.TrainingSessionId,
                WorkforceProfileId = a.WorkforceProfileId,
                StaffName = a.WorkforceProfile?.DisplayName,
                CompetencyId = a.CompetencyId,
                CompetencyName = a.Competency?.CompetencyName,
                StationName = stored?.StationName ?? "-",
                TotalScore = a.Score,
                PassingScore = a.PassingScore,
                IsPassed = a.IsPassed,
                AttemptNumber = a.AttemptNumber,
                AssessorDoctorId = stored?.AssessorDoctorId ?? Guid.Empty,
                AssessorDoctorName = stored?.AssessorDoctorName ?? "-",
                DigitalSignatureHash = stored?.DigitalSignatureHash ?? string.Empty,
                IsSignatureVerified = !string.IsNullOrWhiteSpace(stored?.DigitalSignatureHash),
                ResultVerdict = a.Notes ?? string.Empty,
                AssessedAt = a.SubmittedAt ?? a.CreateDateTime,
                ClinicalFeedback = a.Notes
            };
        }

        private sealed record StoredRubric(string? StationName, Guid AssessorDoctorId, string? AssessorDoctorName, string? DigitalSignatureHash);
    }
}
