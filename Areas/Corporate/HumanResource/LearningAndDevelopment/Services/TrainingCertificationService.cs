using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LearningAndDevelopment.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LearningAndDevelopment.Models;
using QuilvianSystemBackend.Repositories;
using System.Security.Cryptography;
using System.Text;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.LearningAndDevelopment.Services
{
    public class TrainingCertificationService : ITrainingCertificationService
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public TrainingCertificationService(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        /// <summary>Nama rumah sakit dari situs utama master organisasi (kop sertifikat & penerbit bawaan).</summary>
        private async Task<string> ResolveHospitalNameAsync()
        {
            var name = await _context.MstHospitalSites
                .AsNoTracking()
                .Where(s => !s.IsDelete && s.IsActive)
                .OrderByDescending(s => s.IsMainSite)
                .Select(s => s.SiteName)
                .FirstOrDefaultAsync();
            return string.IsNullOrWhiteSpace(name) ? "Rumah Sakit" : name;
        }

        public async Task<TrainingCertificateDto> IssueCertificateAsync(IssueCertificateRequestDto request, string currentUserId)
        {
            var participant = await _context.TrxTrainingParticipants
                .Include(p => p.TrainingSession)
                .Include(p => p.WorkforceProfile)
                .FirstOrDefaultAsync(p => p.Id == request.TrainingParticipantId && !p.IsDelete);

            if (participant == null)
            {
                throw new KeyNotFoundException($"Peserta pelatihan dengan ID '{request.TrainingParticipantId}' tidak ditemukan.");
            }

            // Pastikan peserta telah lulus asesmen (post-test atau OSCE)
            var assessments = await _context.TrxTrainingAssessments
                .Where(a => a.TrainingSessionId == participant.TrainingSessionId &&
                            a.WorkforceProfileId == participant.WorkforceProfileId &&
                            !a.IsDelete)
                .Select(a => new { a.AssessmentType, a.IsPassed })
                .ToListAsync();
            var hasPassed = assessments.Any(a => a.IsPassed);

            // Lulus teori tetapi gagal OSCE (atau sebaliknya) belum lulus pelatihan.
            var failedType = assessments.GroupBy(a => a.AssessmentType).Where(g => !g.Any(a => a.IsPassed)).Select(g => g.Key).FirstOrDefault();
            if (hasPassed && failedType != null)
            {
                throw new InvalidOperationException($"Penerbitan sertifikat ditolak: {participant.WorkforceProfile?.DisplayName} belum lulus {(failedType == "ClinicalOsce" ? "OSCE" : "ujian teori")}.");
            }

            if (!hasPassed && participant.ParticipantStatus != "PassedExam" && participant.ParticipantStatus != "PassedOsce")
            {
                throw new InvalidOperationException($"Penerbitan sertifikat ditolak: Peserta {participant.WorkforceProfile?.DisplayName} belum memenuhi syarat kelulusan ujian / OSCE.");
            }

            // PLAN-REPAIR-014 M17: satu peserta satu sertifikat per sesi (sebelumnya terbit ganda bila tombol ditekan lagi).
            var existingNumber = await _context.TrxTrainingCertificates
                .Where(c => c.TrainingParticipantId == participant.Id && !c.IsDelete)
                .Select(c => c.CertificateNumber)
                .FirstOrDefaultAsync();
            if (!string.IsNullOrEmpty(existingNumber))
            {
                throw new InvalidOperationException($"Sertifikat untuk peserta ini sudah diterbitkan dengan nomor {existingNumber}.");
            }

            if (request.ValidityYears < 1 || request.ValidityYears > 10)
            {
                throw new InvalidOperationException("Masa berlaku sertifikat 1 sampai 10 tahun.");
            }

            var parsedUserGuid = Guid.TryParse(currentUserId, out var uGuid) ? uGuid : Guid.Empty;
            var currentYear = DateTime.UtcNow.Year;

            // Generate nomor seri sertifikat: CERT-{TypeCode}-{Year}-{Sequence:D6}
            var typeCode = !string.IsNullOrWhiteSpace(participant.TrainingSession?.SessionCode)
                ? participant.TrainingSession.SessionCode.Split('-')[0]
                : "TRN";

            var currentYearCount = await _context.TrxTrainingCertificates
                .CountAsync(c => c.IssuedDate.Year == currentYear);

            var sequence = currentYearCount + 1;
            var certNumber = $"CERT-{typeCode}-{currentYear}-{sequence:D6}";

            // Hitung checksum sertifikat
            var rawChecksumInput = $"{certNumber}:{participant.WorkforceProfileId}:{DateTime.UtcNow:O}";
            string checksumHex;
            using (var sha256 = SHA256.Create())
            {
                var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(rawChecksumInput));
                checksumHex = BitConverter.ToString(hashBytes).Replace("-", "").ToUpperInvariant();
            }

            var filePath = !string.IsNullOrWhiteSpace(request.CertificateFilePath)
                ? request.CertificateFilePath
                : $"/storage/certificates/{currentYear}/{certNumber}.pdf";

            // PLANNING sisa S2: alamat verifikasi dari konfigurasi (HumanResource:Learning:CertificateVerificationBaseUrl);
            // kosong = tidak dicetak. Sebelumnya tertulis tetap "hospital.quilvian.id".
            var verificationBaseUrl = _configuration["HumanResource:Learning:CertificateVerificationBaseUrl"]?.Trim();
            string? verificationUrl = string.IsNullOrWhiteSpace(verificationBaseUrl)
                ? null
                : $"{verificationBaseUrl.TrimEnd('?', '&')}{(verificationBaseUrl.Contains('?') ? "&" : "?")}no={Uri.EscapeDataString(certNumber)}&hash={checksumHex.Substring(0, 8)}";
            var issuerName = string.IsNullOrWhiteSpace(request.IssuerName)
                ? $"Bagian Pendidikan dan Pelatihan {await ResolveHospitalNameAsync()}"
                : request.IssuerName.Trim();

            // 1. Buat atau update TrxTrainingResult
            var trainingResult = await _context.TrxTrainingResults
                .FirstOrDefaultAsync(r => r.TrainingParticipantId == participant.Id && !r.IsDelete);

            if (trainingResult == null)
            {
                trainingResult = new TrxTrainingResult
                {
                    Id = Guid.NewGuid(),
                    TrainingParticipantId = participant.Id,
                    TrainingSessionId = participant.TrainingSessionId,
                    WorkforceProfileId = participant.WorkforceProfileId,
                    ResultDate = DateTime.UtcNow,
                    ResultStatus = "Passed",
                    FinalScore = participant.FinalScore ?? 85.00m,
                    AttendancePercentage = participant.AttendancePercentage,
                    IsPassed = true,
                    IsCompleted = true,
                    CreditPointEarned = request.CreditPointEarned,
                    Notes = $"Lulus diklat & evaluasi. Sertifikat diterbitkan dengan nomor: {certNumber}",
                    IsActive = true,
                    CreateDateTime = DateTime.UtcNow,
                    CreateBy = parsedUserGuid
                };
                await _context.TrxTrainingResults.AddAsync(trainingResult);
            }
            else
            {
                trainingResult.ResultStatus = "Passed";
                trainingResult.IsPassed = true;
                trainingResult.IsCompleted = true;
                trainingResult.CreditPointEarned = request.CreditPointEarned;
                trainingResult.UpdateDateTime = DateTime.UtcNow;
                trainingResult.UpdateBy = parsedUserGuid;
            }

            // 2. Sinkronisasi ke portofolio e-Dossier Sub-02 Workforce Profile (WfpTrainingRecord, VR-TRN-19)
            var trainingRecord = new WfpTrainingRecord
            {
                Id = Guid.NewGuid(),
                WorkforceProfileId = participant.WorkforceProfileId,
                TrainingParticipantId = participant.Id,
                TrainingType = "InternalHospital",
                TrainingName = participant.TrainingSession?.SessionName ?? "Pelatihan Kompetensi Rumah Sakit",
                Organizer = issuerName,
                Location = participant.TrainingSession?.Venue ?? "RS Quilvian",
                StartDate = participant.TrainingSession?.StartDateTime ?? DateTime.UtcNow,
                EndDate = participant.TrainingSession?.EndDateTime ?? DateTime.UtcNow,
                CertificateNumber = certNumber,
                CreditPoint = request.CreditPointEarned,
                FilePath = filePath,
                FileContentType = "application/pdf",
                IsVerified = true,
                VerifiedAt = DateTime.UtcNow,
                VerifiedByUserId = parsedUserGuid,
                IsMandatory = participant.IsMandatory,
                IsActive = true,
                Description = $"Sinkronisasi otomatis e-Dossier dari Diklat Sesi {participant.TrainingSession?.SessionCode}",
                CreateDateTime = DateTime.UtcNow,
                CreateBy = parsedUserGuid
            };
            await _context.WfpTrainingRecords.AddAsync(trainingRecord);

            // 3. Buat entitas TrxTrainingCertificate
            var certificate = new TrxTrainingCertificate
            {
                Id = Guid.NewGuid(),
                TrainingParticipantId = participant.Id,
                TrainingResultId = trainingResult.Id,
                WorkforceProfileId = participant.WorkforceProfileId,
                CertificationTypeId = request.CertificationTypeId,
                TrainingRecordId = trainingRecord.Id,
                CertificateNumber = certNumber,
                IssuedDate = DateTime.UtcNow,
                ExpiredDate = DateTime.UtcNow.AddYears(request.ValidityYears > 0 ? request.ValidityYears : 3),
                IssuerName = issuerName,
                CertificateFilePath = filePath,
                FileContentType = "application/pdf",
                FileChecksum = checksumHex,
                VerificationUrl = verificationUrl,
                IsVerified = true,
                VerifiedByUserId = parsedUserGuid,
                VerifiedAt = DateTime.UtcNow,
                IsActive = true,
                CreateDateTime = DateTime.UtcNow,
                CreateBy = parsedUserGuid
            };
            await _context.TrxTrainingCertificates.AddAsync(certificate);

            // Perbarui status peserta menjadi Certified
            participant.ParticipantStatus = "Certified";
            participant.CompletedAt = DateTime.UtcNow;
            participant.UpdateDateTime = DateTime.UtcNow;
            participant.UpdateBy = parsedUserGuid;

            await _context.SaveChangesAsync();

            return new TrainingCertificateDto
            {
                Id = certificate.Id,
                TrainingParticipantId = certificate.TrainingParticipantId,
                WorkforceProfileId = certificate.WorkforceProfileId,
                StaffName = participant.WorkforceProfile?.DisplayName,
                TrainingSessionName = participant.TrainingSession?.SessionName ?? string.Empty,
                CertificateNumber = certificate.CertificateNumber,
                IssuedDate = certificate.IssuedDate,
                ExpiredDate = certificate.ExpiredDate,
                IssuerName = certificate.IssuerName,
                CertificateFilePath = certificate.CertificateFilePath,
                FileChecksum = certificate.FileChecksum,
                VerificationUrl = certificate.VerificationUrl,
                IsVerified = certificate.IsVerified,
                TrainingRecordId = certificate.TrainingRecordId,
                IsSyncedToEdossier = true,
                CreatedAt = certificate.CreateDateTime
            };
        }

        public async Task<TrainingCertificateDto?> GetCertificateByNumberAsync(string certificateNumber)
        {
            var cert = await _context.TrxTrainingCertificates
                .Include(c => c.WorkforceProfile)
                .Include(c => c.TrainingParticipant)
                    .ThenInclude(p => p != null ? p.TrainingSession : null)
                .FirstOrDefaultAsync(c => c.CertificateNumber == certificateNumber && !c.IsDelete);

            if (cert == null) return null;

            return new TrainingCertificateDto
            {
                Id = cert.Id,
                TrainingParticipantId = cert.TrainingParticipantId,
                WorkforceProfileId = cert.WorkforceProfileId,
                StaffName = cert.WorkforceProfile?.DisplayName,
                TrainingSessionName = cert.TrainingParticipant?.TrainingSession?.SessionName ?? string.Empty,
                CertificateNumber = cert.CertificateNumber,
                IssuedDate = cert.IssuedDate,
                ExpiredDate = cert.ExpiredDate,
                IssuerName = cert.IssuerName,
                CertificateFilePath = cert.CertificateFilePath,
                FileChecksum = cert.FileChecksum,
                VerificationUrl = cert.VerificationUrl,
                IsVerified = cert.IsVerified,
                TrainingRecordId = cert.TrainingRecordId,
                IsSyncedToEdossier = cert.TrainingRecordId.HasValue,
                CreatedAt = cert.CreateDateTime
            };
        }

        public async Task<List<TrainingCertificateDto>> GetCertificatesByParticipantAsync(Guid participantId)
        {
            var certs = await _context.TrxTrainingCertificates
                .Include(c => c.WorkforceProfile)
                .Include(c => c.TrainingParticipant)
                    .ThenInclude(p => p != null ? p.TrainingSession : null)
                .Where(c => c.TrainingParticipantId == participantId && !c.IsDelete)
                .OrderByDescending(c => c.IssuedDate)
                .ToListAsync();

            return certs.Select(c => new TrainingCertificateDto
            {
                Id = c.Id,
                TrainingParticipantId = c.TrainingParticipantId,
                WorkforceProfileId = c.WorkforceProfileId,
                StaffName = c.WorkforceProfile?.DisplayName,
                TrainingSessionName = c.TrainingParticipant?.TrainingSession?.SessionName ?? string.Empty,
                CertificateNumber = c.CertificateNumber,
                IssuedDate = c.IssuedDate,
                ExpiredDate = c.ExpiredDate,
                IssuerName = c.IssuerName,
                CertificateFilePath = c.CertificateFilePath,
                FileChecksum = c.FileChecksum,
                VerificationUrl = c.VerificationUrl,
                IsVerified = c.IsVerified,
                TrainingRecordId = c.TrainingRecordId,
                IsSyncedToEdossier = c.TrainingRecordId.HasValue,
                CreatedAt = c.CreateDateTime
            }).ToList();
        }

        public async Task<List<TrainingCertificateDto>> GetCertificatesByStaffAsync(Guid workforceProfileId)
        {
            var certs = await _context.TrxTrainingCertificates
                .Include(c => c.WorkforceProfile)
                .Include(c => c.TrainingParticipant)
                    .ThenInclude(p => p != null ? p.TrainingSession : null)
                .Where(c => c.WorkforceProfileId == workforceProfileId && !c.IsDelete)
                .OrderByDescending(c => c.IssuedDate)
                .ToListAsync();

            return certs.Select(c => new TrainingCertificateDto
            {
                Id = c.Id,
                TrainingParticipantId = c.TrainingParticipantId,
                WorkforceProfileId = c.WorkforceProfileId,
                StaffName = c.WorkforceProfile?.DisplayName,
                TrainingSessionName = c.TrainingParticipant?.TrainingSession?.SessionName ?? string.Empty,
                CertificateNumber = c.CertificateNumber,
                IssuedDate = c.IssuedDate,
                ExpiredDate = c.ExpiredDate,
                IssuerName = c.IssuerName,
                CertificateFilePath = c.CertificateFilePath,
                FileChecksum = c.FileChecksum,
                VerificationUrl = c.VerificationUrl,
                IsVerified = c.IsVerified,
                TrainingRecordId = c.TrainingRecordId,
                IsSyncedToEdossier = c.TrainingRecordId.HasValue,
                CreatedAt = c.CreateDateTime
            }).ToList();
        }

        /// <summary>
        /// PLANNING sisa S2: PDF e-sertifikat dibuat dari data sertifikat yang sudah terbit. Null bila tidak ditemukan.
        /// </summary>
        public async Task<(string FileName, byte[] Content)?> GetCertificatePdfAsync(Guid certificateId)
        {
            var certificate = await _context.TrxTrainingCertificates
                .AsNoTracking()
                .Include(c => c.WorkforceProfile)
                .Include(c => c.TrainingResult)
                .Include(c => c.TrainingParticipant)
                    .ThenInclude(p => p!.TrainingSession)
                        .ThenInclude(s => s!.TrainingPlan)
                .FirstOrDefaultAsync(c => c.Id == certificateId && !c.IsDelete);
            if (certificate == null) return null;

            var session = certificate.TrainingParticipant?.TrainingSession;
            var trainingName = !string.IsNullOrWhiteSpace(session?.TrainingPlan?.TrainingPlanName)
                ? session!.TrainingPlan!.TrainingPlanName
                : session?.SessionName ?? "Pelatihan";
            var hospitalName = await ResolveHospitalNameAsync();
            var model = new TrainingCertificatePdfModel(
                hospitalName,
                certificate.CertificateNumber,
                certificate.WorkforceProfile?.DisplayName ?? "Pegawai",
                certificate.WorkforceProfile?.ProfileCode,
                trainingName,
                session?.SessionCode,
                session?.StartDateTime,
                session?.EndDateTime,
                certificate.IssuedDate,
                certificate.ExpiredDate,
                certificate.TrainingResult?.CreditPointEarned,
                certificate.TrainingResult?.FinalScore,
                string.IsNullOrWhiteSpace(certificate.IssuerName) ? $"Bagian Pendidikan dan Pelatihan {hospitalName}" : certificate.IssuerName!,
                certificate.FileChecksum,
                certificate.VerificationUrl);
            return ($"{certificate.CertificateNumber}.pdf", TrainingCertificateDocument.BuildPdf(model));
        }

        /// <summary>
        /// PLAN-REPAIR-014 M17: peserta satu sesi dengan status lulus (aturan sama dengan IssueCertificateAsync)
        /// dan sertifikat yang sudah terbit, untuk tombol "Terbitkan Sertifikat" di layar Asesmen.
        /// </summary>
        public async Task<List<TrainingCertificateCandidateDto>> GetSessionCertificateCandidatesAsync(Guid sessionId)
        {
            var participants = await _context.TrxTrainingParticipants
                .AsNoTracking()
                .Where(p => p.TrainingSessionId == sessionId && !p.IsDelete)
                .Select(p => new
                {
                    p.Id,
                    p.WorkforceProfileId,
                    StaffName = p.WorkforceProfile != null ? p.WorkforceProfile.DisplayName : string.Empty,
                    p.ParticipantStatus
                })
                .ToListAsync();

            var assessments = await _context.TrxTrainingAssessments
                .AsNoTracking()
                .Where(a => a.TrainingSessionId == sessionId && !a.IsDelete)
                .Select(a => new { a.WorkforceProfileId, a.AssessmentType, a.IsPassed, a.Score })
                .ToListAsync();
            // Lulus berarti setiap jenis ujian yang diikuti sudah punya hasil lulus, sama dengan IssueCertificateAsync.
            var passedScores = assessments
                .GroupBy(a => a.WorkforceProfileId)
                .Where(g => g.GroupBy(a => a.AssessmentType).All(t => t.Any(a => a.IsPassed)))
                .ToDictionary(g => g.Key, g => g.Where(a => a.IsPassed).Max(a => a.Score));
            var assessedIds = assessments.Select(a => a.WorkforceProfileId).ToHashSet();

            var participantIds = participants.Select(p => p.Id).ToList();
            var certificates = await _context.TrxTrainingCertificates
                .AsNoTracking()
                .Where(c => participantIds.Contains(c.TrainingParticipantId) && !c.IsDelete)
                .Select(c => new { c.Id, c.TrainingParticipantId, c.CertificateNumber, c.IssuedDate, c.ExpiredDate })
                .ToListAsync();
            var certificateByParticipant = certificates
                .GroupBy(c => c.TrainingParticipantId)
                .ToDictionary(g => g.Key, g => g.OrderByDescending(c => c.IssuedDate).First());

            return participants
                .Select(p =>
                {
                    var hasScore = passedScores.TryGetValue(p.WorkforceProfileId, out var score);
                    certificateByParticipant.TryGetValue(p.Id, out var certificate);
                    return new TrainingCertificateCandidateDto
                    {
                        TrainingParticipantId = p.Id,
                        WorkforceProfileId = p.WorkforceProfileId,
                        StaffName = string.IsNullOrWhiteSpace(p.StaffName) ? "Pegawai" : p.StaffName,
                        ParticipantStatus = p.ParticipantStatus,
                        IsPassed = hasScore || (!assessedIds.Contains(p.WorkforceProfileId) && p.ParticipantStatus is ("PassedExam" or "PassedOsce")),
                        BestScore = hasScore ? score : null,
                        CertificateId = certificate?.Id,
                        CertificateNumber = certificate?.CertificateNumber,
                        IssuedDate = certificate?.IssuedDate,
                        ExpiredDate = certificate?.ExpiredDate
                    };
                })
                .OrderBy(x => x.StaffName)
                .ToList();
        }
    }
}
