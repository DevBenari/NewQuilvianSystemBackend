using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.PayrollAndBenefit.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.RecruitmentManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.RecruitmentManagement.Enums;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.RecruitmentManagement.Models;
using QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Services;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.RecruitmentManagement.Services
{
    public class JobOfferService : IJobOfferService
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly NumberSeriesAllocator? _numberSeriesAllocator;

        public JobOfferService(
            ApplicationDbContext dbContext,
            NumberSeriesAllocator? numberSeriesAllocator = null)
        {
            _dbContext = dbContext;
            _numberSeriesAllocator = numberSeriesAllocator;
        }

        public async Task<RecruitmentResult<PagedResult<JobOfferListItemResponse>>> GetPagedAsync(
            JobOfferQuery query,
            CancellationToken cancellationToken = default)
        {
            var dbQuery = _dbContext.HrdJobOffers
                .AsNoTracking()
                .Include(o => o.Application)
                    .ThenInclude(a => a!.Candidate)
                .Include(o => o.ContractType)
                .Where(o => !o.IsDelete);

            if (query.Status.HasValue)
            {
                dbQuery = dbQuery.Where(o => o.Status == query.Status.Value);
            }

            if (query.ApprovalTier.HasValue)
            {
                dbQuery = dbQuery.Where(o => o.ApprovalTier == query.ApprovalTier.Value);
            }

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var term = query.Search.Trim().ToLower();
                dbQuery = dbQuery.Where(o =>
                    o.OfferNumber.ToLower().Contains(term) ||
                    o.OfferedPositionTitle.ToLower().Contains(term) ||
                    (o.Application != null && o.Application.Candidate != null && o.Application.Candidate.FullName.ToLower().Contains(term)));
            }

            var totalData = await dbQuery.CountAsync(cancellationToken);
            var pageNumber = query.PageNumber > 0 ? query.PageNumber : 1;
            var pageSize = query.PageSize > 0 ? query.PageSize : 10;

            var items = await dbQuery
                .OrderByDescending(o => o.OfferDate)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(o => new JobOfferListItemResponse
                {
                    Id = o.Id,
                    OfferNumber = o.OfferNumber,
                    ApplicationNumber = o.Application != null ? o.Application.ApplicationNumber : string.Empty,
                    CandidateName = o.Application != null && o.Application.Candidate != null ? o.Application.Candidate.FullName : string.Empty,
                    OfferedPositionTitle = o.OfferedPositionTitle,
                    // PLAN-REPAIR-012 M2: tanpa ini daftar menampilkan tanggal masuk "01 Jan 1" (DateOnly bawaan)
                    // dan ContractEndDate ikut dihitung dari tahun 1.
                    ProposedJoinDate = o.ProposedJoinDate,
                    ContractTypeId = o.ContractTypeId,
                    ContractTypeName = o.ContractType != null ? o.ContractType.ContractTypeName : string.Empty,
                    ContractDurationMonths = o.ContractDurationMonths,
                    OfferedBasicSalary = o.OfferedBasicSalary,
                    ApprovalTier = o.ApprovalTier,
                    Status = o.Status,
                    OfferDate = o.OfferDate,
                    ExpiryDate = o.ExpiryDate
                })
                .ToListAsync(cancellationToken);

            var result = new PagedResult<JobOfferListItemResponse>
            {
                Items = items,
                TotalData = totalData,
                TotalPage = pageSize > 0 ? (int)Math.Ceiling((double)totalData / pageSize) : 0,
                PageNumber = pageNumber,
                PageSize = pageSize
            };

            return RecruitmentResult<PagedResult<JobOfferListItemResponse>>.Ok(result, "Daftar penawaran kerja berhasil diambil.");
        }

        public async Task<RecruitmentResult<List<EligibleOfferApplicationResponse>>> GetEligibleApplicationsAsync(
            string? search,
            CancellationToken cancellationToken = default)
        {
            var dbQuery = _dbContext.HrdCandidateApplications
                .AsNoTracking()
                .Include(a => a.Candidate)
                .Include(a => a.Vacancy)
                .Include(a => a.Screening)
                .Include(a => a.Evaluations)
                .Include(a => a.Offers)
                .Where(a => !a.IsDelete
                            && a.Candidate != null && !a.Candidate.IsDelete && a.Candidate.Status != CandidateStatus.Blacklisted
                            && a.Vacancy != null && !a.Vacancy.IsDelete
                            && a.Vacancy.Status != JobVacancyStatus.Draft
                            && a.Vacancy.Status != JobVacancyStatus.Cancelled
                            && a.Screening != null && !a.Screening.IsDelete && a.Screening.Status == ScreeningStatus.Passed);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                dbQuery = dbQuery.Where(a =>
                    a.ApplicationNumber.ToLower().Contains(term) ||
                    (a.Candidate != null && (a.Candidate.FullName.ToLower().Contains(term) || a.Candidate.CandidateCode.ToLower().Contains(term))) ||
                    (a.Vacancy != null && a.Vacancy.Title.ToLower().Contains(term)));
            }

            var apps = await dbQuery.OrderByDescending(a => a.ApplicationDate).ToListAsync(cancellationToken);

            var vacancyIds = apps.Select(a => a.VacancyId).Distinct().ToList();
            var filledByVacancy = vacancyIds.Count == 0
                ? new Dictionary<Guid, int>()
                : await _dbContext.HrdCandidateHiringHandoffs
                    .AsNoTracking()
                    .Include(h => h.Offer)
                        .ThenInclude(o => o!.Application)
                    .Where(h => !h.IsDelete
                                && h.Status != HandoffStatus.Cancelled
                                && h.Offer != null
                                && h.Offer.Application != null
                                && vacancyIds.Contains(h.Offer.Application.VacancyId))
                    .GroupBy(h => h.Offer!.Application!.VacancyId)
                    .Select(g => new { VacancyId = g.Key, Count = g.Count() })
                    .ToDictionaryAsync(x => x.VacancyId, x => x.Count, cancellationToken);

            var eligible = new List<EligibleOfferApplicationResponse>();
            foreach (var app in apps)
            {
                var hasActiveOffer = app.Offers.Any(o => !o.IsDelete
                    && o.Status != JobOfferStatus.RejectedByApprover
                    && o.Status != JobOfferStatus.ConditionalRejected
                    && o.Status != JobOfferStatus.FinalRejected
                    && o.Status != JobOfferStatus.Revoked
                    && o.Status != JobOfferStatus.Expired);
                if (hasActiveOffer)
                {
                    continue;
                }

                if (app.Vacancy != null && app.Vacancy.QuotaSeats > 0
                    && filledByVacancy.TryGetValue(app.VacancyId, out var filled)
                    && filled >= app.Vacancy.QuotaSeats)
                {
                    continue;
                }

                var evals = app.Evaluations.Where(e => !e.IsDelete).ToList();
                var prereq = RecruitmentJourneyPolicy.EvaluateOfferPrerequisites(app, app.Vacancy, app.Screening, evals, app.Candidate);
                if (!prereq.CanCreateOffer)
                {
                    continue;
                }

                var latestHr = evals
                    .Where(e => e.EvaluationType == EvaluationType.HrInterview && RecruitmentJourneyPolicy.IsEvaluationSubmitted(e))
                    .OrderByDescending(e => e.UpdateDateTime)
                    .FirstOrDefault();
                var latestClin = evals
                    .Where(e => (e.EvaluationType == EvaluationType.ClinicalAssessment || e.EvaluationType == EvaluationType.UserInterview)
                                && RecruitmentJourneyPolicy.IsEvaluationSubmitted(e))
                    .OrderByDescending(e => e.UpdateDateTime)
                    .FirstOrDefault();

                eligible.Add(new EligibleOfferApplicationResponse
                {
                    ApplicationId = app.Id,
                    ApplicationNumber = app.ApplicationNumber,
                    CandidateId = app.CandidateId,
                    CandidateCode = app.Candidate?.CandidateCode ?? string.Empty,
                    CandidateName = app.Candidate?.FullName ?? string.Empty,
                    VacancyId = app.VacancyId,
                    VacancyTitle = app.Vacancy?.Title ?? string.Empty,
                    IsClinical = app.Vacancy?.IsClinical ?? false,
                    HrScore = latestHr?.Score,
                    ClinicalScore = latestClin?.Score,
                    StageStatus = app.StageStatus
                });
            }

            return RecruitmentResult<List<EligibleOfferApplicationResponse>>.Ok(eligible, "Daftar lamaran layak penawaran berhasil diambil.");
        }

        public async Task<RecruitmentResult<JobOfferResponse>> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            var o = await _dbContext.HrdJobOffers
                .AsNoTracking()
                .Include(x => x.Application)
                    .ThenInclude(a => a!.Candidate)
                .Include(x => x.SalaryGrade)
                .Include(x => x.ContractType)
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete, cancellationToken);

            if (o == null)
            {
                return RecruitmentResult<JobOfferResponse>.NotFound("Surat penawaran kerja tidak ditemukan.");
            }

            var response = MapToResponse(o);
            return RecruitmentResult<JobOfferResponse>.Ok(response, "Detail surat penawaran kerja berhasil diambil.");
        }

        public async Task<RecruitmentResult<JobOfferResponse>> CreateAsync(
            CreateJobOfferRequest request,
            ClaimsPrincipal user,
            CancellationToken cancellationToken = default)
        {
            var userId = GetUserId(user);

            var application = await _dbContext.HrdCandidateApplications
                .Include(a => a.Candidate)
                .Include(a => a.Vacancy)
                    .ThenInclude(v => v!.Requisition)
                .Include(a => a.Screening)
                .Include(a => a.Evaluations)
                .FirstOrDefaultAsync(a => a.Id == request.ApplicationId && !a.IsDelete, cancellationToken);

            if (application == null)
            {
                return RecruitmentResult<JobOfferResponse>.NotFound("Lamaran tidak ditemukan.");
            }

            if (application.Vacancy == null || application.Vacancy.IsDelete
                || application.Vacancy.Status == JobVacancyStatus.Draft
                || application.Vacancy.Status == JobVacancyStatus.Cancelled)
            {
                return RecruitmentResult<JobOfferResponse>.Unprocessable(
                    "Pembuatan penawaran ditolak: lowongan terkait tidak aktif atau masih berstatus draf/dibatalkan.");
            }

            // Validasi menyeluruh urutan seleksi administrasi + HR/Klinis + bebas veto klinis (VR-REC-12, VR-REC-13, HRD-DEC-077)
            var prereq = RecruitmentJourneyPolicy.EvaluateOfferPrerequisites(
                application,
                application.Vacancy,
                application.Screening,
                application.Evaluations,
                application.Candidate);

            if (!prereq.CanCreateOffer)
            {
                return RecruitmentResult<JobOfferResponse>.Unprocessable(prereq.BlockingMessage!);
            }

            if (application.Vacancy.QuotaSeats > 0)
            {
                var filledSeats = await _dbContext.HrdCandidateHiringHandoffs
                    .Include(h => h.Offer)
                        .ThenInclude(o => o!.Application)
                    .CountAsync(h => !h.IsDelete
                                     && h.Status != HandoffStatus.Cancelled
                                     && h.Offer != null
                                     && h.Offer.Application != null
                                     && h.Offer.Application.VacancyId == application.VacancyId, cancellationToken);

                if (filledSeats >= application.Vacancy.QuotaSeats)
                {
                    return RecruitmentResult<JobOfferResponse>.Unprocessable(
                        $"Kuota kursi lowongan ({application.Vacancy.QuotaSeats}) telah terpenuhi penuh.");
                }
            }

            // Cek apakah sudah ada offer aktif untuk lamaran ini
            var existingOffer = await _dbContext.HrdJobOffers
                .FirstOrDefaultAsync(o => o.ApplicationId == request.ApplicationId &&
                    o.Status != JobOfferStatus.RejectedByApprover &&
                    o.Status != JobOfferStatus.ConditionalRejected &&
                    o.Status != JobOfferStatus.FinalRejected &&
                    o.Status != JobOfferStatus.Revoked &&
                    o.Status != JobOfferStatus.Expired &&
                    !o.IsDelete, cancellationToken);

            if (existingOffer != null)
            {
                return RecruitmentResult<JobOfferResponse>.Conflict("Sudah ada penawaran kerja aktif untuk lamaran ini.");
            }

            // Validasi Kontrak VR-ONB-50 & VR-ONB-51
            var contractTerms = await RecruitmentJourneyPolicy.EvaluateContractTermsAsync(
                _dbContext, request.ContractTypeId, request.ContractDurationMonths, cancellationToken);
            if (!contractTerms.IsValid)
            {
                return RecruitmentResult<JobOfferResponse>.Fail(contractTerms.BlockingMessage!, contractTerms.HttpStatusCode);
            }

            // Ambil master skala upah untuk evaluasi plafon gaji
            var salaryGrade = await _dbContext.MstSalaryGrades
                .FirstOrDefaultAsync(g => g.Id == request.SalaryGradeId && !g.IsDelete, cancellationToken);

            if (salaryGrade == null)
            {
                return RecruitmentResult<JobOfferResponse>.NotFound("Master Skala Upah (Salary Grade) tidak ditemukan.");
            }

            // Aturan Bisnis VR-REC-14, HRD-DEC-079: Evaluasi Plafon Upah & Penentuan Tier Persetujuan
            var maximumSalary = salaryGrade.MaximumSalary;
            var approvalTier = request.OfferedBasicSalary > maximumSalary
                ? JobOfferApprovalTier.Tier14Exceptional
                : JobOfferApprovalTier.Tier13Standard;

            // Auto-numbering OfferNumber atomik melalui NumberSeriesAllocator
            var dateCode = TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, RecruitmentJourneyPolicy.JakartaTimeZone)
                .ToString("yyyyMMdd", CultureInfo.InvariantCulture);
            var offerPrefix = $"OFR-{dateCode}-";
            var existingOfferNumbers = await _dbContext.HrdJobOffers
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(o => o.OfferNumber.StartsWith(offerPrefix))
                .Select(o => o.OfferNumber)
                .ToListAsync(cancellationToken);

            var offerNumber = await RecruitmentJourneyPolicy.AllocateSequenceAsync(
                _numberSeriesAllocator,
                existingOfferNumbers,
                "HRD_JOB_OFFER",
                "OFR",
                userId,
                cancellationToken);

            var offer = new HrdJobOffer
            {
                Id = Guid.NewGuid(),
                OfferNumber = offerNumber,
                ApplicationId = request.ApplicationId,
                SalaryGradeId = request.SalaryGradeId,
                ContractTypeId = request.ContractTypeId,
                ContractDurationMonths = request.ContractDurationMonths,
                OfferedBasicSalary = request.OfferedBasicSalary,
                MaximumGradeSalary = maximumSalary,
                ApprovalTier = approvalTier,
                OfferedPositionTitle = request.OfferedPositionTitle.Trim(),
                ProposedJoinDate = request.ProposedJoinDate,
                OfferDate = DateTime.UtcNow,
                ExpiryDate = request.ExpiryDate > DateTime.UtcNow ? request.ExpiryDate : DateTime.UtcNow.AddDays(7),
                Status = JobOfferStatus.Draft,
                RowVersion = Guid.NewGuid(),
                CreateDateTime = DateTime.UtcNow,
                CreateBy = userId
            };

            await _dbContext.HrdJobOffers.AddAsync(offer, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return await GetByIdAsync(offer.Id, cancellationToken);
        }

        public async Task<RecruitmentResult<JobOfferResponse>> UpdateAsync(
            Guid id,
            UpdateJobOfferRequest request,
            ClaimsPrincipal user,
            CancellationToken cancellationToken = default)
        {
            var userId = GetUserId(user);

            var offer = await _dbContext.HrdJobOffers
                .FirstOrDefaultAsync(o => o.Id == id && !o.IsDelete, cancellationToken);

            if (offer == null)
            {
                return RecruitmentResult<JobOfferResponse>.NotFound("Surat penawaran kerja tidak ditemukan.");
            }

            if (offer.Status != JobOfferStatus.Draft)
            {
                return RecruitmentResult<JobOfferResponse>.Unprocessable("Hanya penawaran berstatus Draft yang dapat diperbarui.");
            }

            if (offer.RowVersion != request.RowVersion)
            {
                return RecruitmentResult<JobOfferResponse>.Conflict("Data penawaran kerja telah diperbarui oleh pengguna lain.");
            }

            // Validasi Kontrak VR-ONB-50 & VR-ONB-51
            var contractTerms = await RecruitmentJourneyPolicy.EvaluateContractTermsAsync(
                _dbContext, request.ContractTypeId, request.ContractDurationMonths, cancellationToken);
            if (!contractTerms.IsValid)
            {
                return RecruitmentResult<JobOfferResponse>.Fail(contractTerms.BlockingMessage!, contractTerms.HttpStatusCode);
            }

            var salaryGrade = await _dbContext.MstSalaryGrades
                .FirstOrDefaultAsync(g => g.Id == request.SalaryGradeId && !g.IsDelete, cancellationToken);

            if (salaryGrade == null)
            {
                return RecruitmentResult<JobOfferResponse>.NotFound("Master Skala Upah (Salary Grade) tidak ditemukan.");
            }

            var maximumSalary = salaryGrade.MaximumSalary;
            var approvalTier = request.OfferedBasicSalary > maximumSalary
                ? JobOfferApprovalTier.Tier14Exceptional
                : JobOfferApprovalTier.Tier13Standard;

            offer.SalaryGradeId = request.SalaryGradeId;
            offer.ContractTypeId = request.ContractTypeId;
            offer.ContractDurationMonths = request.ContractDurationMonths;
            offer.OfferedBasicSalary = request.OfferedBasicSalary;
            offer.MaximumGradeSalary = maximumSalary;
            offer.ApprovalTier = approvalTier;
            offer.OfferedPositionTitle = request.OfferedPositionTitle.Trim();
            offer.ProposedJoinDate = request.ProposedJoinDate;
            offer.ExpiryDate = request.ExpiryDate;
            offer.RowVersion = Guid.NewGuid();
            offer.UpdateDateTime = DateTime.UtcNow;
            offer.UpdateBy = userId;

            await _dbContext.SaveChangesAsync(cancellationToken);
            return await GetByIdAsync(offer.Id, cancellationToken);
        }

        public async Task<RecruitmentResult<JobOfferResponse>> SendConditionalOfferAsync(
            Guid id,
            SendConditionalOfferRequest request,
            ClaimsPrincipal user,
            CancellationToken cancellationToken = default)
        {
            var userId = GetUserId(user);

            var offer = await _dbContext.HrdJobOffers
                .Include(o => o.Approvals)
                .Include(o => o.Application)
                    .ThenInclude(a => a!.Candidate)
                .FirstOrDefaultAsync(o => o.Id == id && !o.IsDelete, cancellationToken);

            if (offer == null)
            {
                return RecruitmentResult<JobOfferResponse>.NotFound("Surat penawaran kerja tidak ditemukan.");
            }

            if (offer.Application != null && RecruitmentJourneyPolicy.IsTerminalApplication(offer.Application, offer.Application.Candidate))
            {
                return RecruitmentResult<JobOfferResponse>.Unprocessable(
                    "Penawaran kerja tidak dapat dikirim karena lamaran atau kandidat berada pada status terminal/gugur.");
            }

            // Aturan Bisnis VR-REC-15, HRD-DEC-079: Penawaran hanya dapat dikirim jika telah disetujui penuh oleh seluruh penyetuju
            if (offer.Status != JobOfferStatus.Approved)
            {
                return RecruitmentResult<JobOfferResponse>.Unprocessable(
                    $"Penawaran kerja belum dapat dikirimkan kepada kandidat karena status saat ini adalah '{offer.Status}'. Surat penawaran wajib disetujui penuh sebelum pengiriman (VR-REC-15).");
            }

            var effectiveExpiry = (request.ExpiryDate.HasValue && request.ExpiryDate.Value > DateTime.UtcNow)
                ? request.ExpiryDate.Value
                : offer.ExpiryDate;

            if (DateTime.UtcNow > effectiveExpiry)
            {
                return RecruitmentResult<JobOfferResponse>.Unprocessable(
                    "Masa berlaku penawaran sudah kedaluwarsa. Perpanjang ExpiryDate terlebih dahulu sebelum mengirim penawaran.");
            }

            offer.Status = JobOfferStatus.SentConditional;
            offer.ExpiryDate = effectiveExpiry;
            offer.RowVersion = Guid.NewGuid();
            offer.UpdateDateTime = DateTime.UtcNow;
            offer.UpdateBy = userId;

            // Perbarui stage pada lamaran
            if (offer.Application != null)
            {
                offer.Application.CurrentStage = ApplicationStage.Offering;
                offer.Application.StageStatus = "OFFER_SENT";
                offer.Application.UpdateDateTime = DateTime.UtcNow;
                offer.Application.UpdateBy = userId;
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
            return await GetByIdAsync(offer.Id, cancellationToken);
        }

        public async Task<RecruitmentResult<JobOfferResponse>> CandidateRespondAsync(
            Guid id,
            CandidateOfferResponseRequest request,
            ClaimsPrincipal user,
            CancellationToken cancellationToken = default)
        {
            var userId = GetUserId(user);

            var offer = await _dbContext.HrdJobOffers
                .Include(o => o.Application)
                .FirstOrDefaultAsync(o => o.Id == id && !o.IsDelete, cancellationToken);

            if (offer == null)
            {
                return RecruitmentResult<JobOfferResponse>.NotFound("Surat penawaran kerja tidak ditemukan.");
            }

            if (offer.Status != JobOfferStatus.SentConditional && offer.Status != JobOfferStatus.FinalOfferSent)
            {
                return RecruitmentResult<JobOfferResponse>.Unprocessable(
                    $"Respons kandidat hanya dapat dicatat setelah penawaran dikirimkan kepada kandidat (SentConditional atau FinalOfferSent). Status saat ini: '{offer.Status}'.");
            }

            if (DateTime.UtcNow > offer.ExpiryDate)
            {
                offer.Status = JobOfferStatus.Expired;
                offer.RowVersion = Guid.NewGuid();
                offer.UpdateDateTime = DateTime.UtcNow;
                offer.UpdateBy = userId;

                await _dbContext.SaveChangesAsync(cancellationToken);
                return RecruitmentResult<JobOfferResponse>.Unprocessable("Masa berlaku surat penawaran telah kedaluwarsa (Expired). Respons kandidat tidak dapat diterima.");
            }

            if (offer.Status == JobOfferStatus.SentConditional &&
                request.ResponseStatus != JobOfferStatus.ConditionalAccepted &&
                request.ResponseStatus != JobOfferStatus.ConditionalRejected)
            {
                return RecruitmentResult<JobOfferResponse>.Unprocessable(
                    "Untuk penawaran bersyarat terkirim (SentConditional), respons yang sah hanya ConditionalAccepted atau ConditionalRejected.");
            }

            if (offer.Status == JobOfferStatus.FinalOfferSent &&
                request.ResponseStatus != JobOfferStatus.FinalAccepted &&
                request.ResponseStatus != JobOfferStatus.FinalRejected)
            {
                return RecruitmentResult<JobOfferResponse>.Unprocessable(
                    "Untuk penawaran final terkirim (FinalOfferSent), respons yang sah hanya FinalAccepted atau FinalRejected.");
            }

            if (request.ResponseStatus == JobOfferStatus.ConditionalAccepted || request.ResponseStatus == JobOfferStatus.FinalAccepted)
            {
                offer.Status = request.ResponseStatus;
                if (offer.Application != null)
                {
                    offer.Application.CurrentStage = request.ResponseStatus == JobOfferStatus.ConditionalAccepted
                        ? ApplicationStage.MedicalCheckup
                        : ApplicationStage.Handoff;
                    offer.Application.StageStatus = "OFFER_ACCEPTED";
                    offer.Application.UpdateDateTime = DateTime.UtcNow;
                    offer.Application.UpdateBy = userId;
                }
            }
            else if (request.ResponseStatus == JobOfferStatus.ConditionalRejected || request.ResponseStatus == JobOfferStatus.FinalRejected)
            {
                offer.Status = request.ResponseStatus;
                if (offer.Application != null)
                {
                    offer.Application.StageStatus = "OFFER_DECLINED";
                    offer.Application.UpdateDateTime = DateTime.UtcNow;
                    offer.Application.UpdateBy = userId;
                }
            }
            else
            {
                return RecruitmentResult<JobOfferResponse>.Fail("Nilai status respons tidak valid. Gunakan ConditionalAccepted atau FinalAccepted / Rejected.", 400);
            }

            offer.CandidateResponseDate = DateTime.UtcNow;
            offer.CandidateResponseNotes = request.Notes;
            offer.RowVersion = Guid.NewGuid();
            offer.UpdateDateTime = DateTime.UtcNow;
            offer.UpdateBy = userId;

            await _dbContext.SaveChangesAsync(cancellationToken);
            return await GetByIdAsync(offer.Id, cancellationToken);
        }

        /// <summary>
        /// Konfirmasi SDM atas hasil MCU "Laik dengan Catatan" (HRD-DEC-078): penyesuaian tugas atau kontrak dicatat,
        /// lalu penawaran menjadi final sehingga kandidat bisa diserahterimakan ke onboarding.
        /// </summary>
        public async Task<RecruitmentResult<JobOfferResponse>> ConfirmMcuRestrictionsAsync(
            Guid id,
            ConfirmMcuRestrictionsRequest request,
            ClaimsPrincipal user,
            CancellationToken cancellationToken = default)
        {
            var userId = GetUserId(user);
            if (userId == Guid.Empty)
            {
                return RecruitmentResult<JobOfferResponse>.Fail("Identitas user pada token tidak valid.", 401);
            }

            var adjustmentNotes = request.AdjustmentNotes?.Trim() ?? string.Empty;
            if (adjustmentNotes.Length < ConfirmMcuRestrictionsRequest.MinimumNotesLength)
            {
                return RecruitmentResult<JobOfferResponse>.Fail(
                    $"Catatan penyesuaian kerja wajib diisi minimal {ConfirmMcuRestrictionsRequest.MinimumNotesLength} karakter.", 400);
            }

            var offer = await _dbContext.HrdJobOffers
                .Include(o => o.Application)
                .Include(o => o.MedicalCheck)
                .FirstOrDefaultAsync(o => o.Id == id && !o.IsDelete, cancellationToken);

            if (offer == null)
            {
                return RecruitmentResult<JobOfferResponse>.NotFound("Surat penawaran kerja tidak ditemukan.");
            }

            if (offer.MedicalCheck == null || offer.MedicalCheck.IsDelete || offer.MedicalCheck.ClearanceResult != McuClearanceResult.FitWithRestrictions)
            {
                return RecruitmentResult<JobOfferResponse>.Unprocessable(
                    "Konfirmasi penyesuaian kerja hanya untuk kandidat dengan hasil MCU Laik dengan Catatan.");
            }

            if (offer.Status == JobOfferStatus.FinalAccepted)
            {
                return RecruitmentResult<JobOfferResponse>.Conflict("Penyesuaian kerja kandidat ini sudah dikonfirmasi.");
            }

            if (offer.Status != JobOfferStatus.ConditionalAccepted || offer.Application == null || offer.Application.IsDelete)
            {
                return RecruitmentResult<JobOfferResponse>.Unprocessable(
                    "Penyesuaian kerja belum bisa dikonfirmasi karena penawaran kandidat tidak lagi aktif.");
            }

            var now = DateTime.UtcNow;
            offer.Status = JobOfferStatus.FinalAccepted;
            offer.RowVersion = Guid.NewGuid();
            offer.UpdateDateTime = now;
            offer.UpdateBy = userId;

            offer.Application.CurrentStage = ApplicationStage.Handoff;
            offer.Application.StageStatus = "McuRestrictionsConfirmedReadyForHandoff";
            offer.Application.Notes = ConfirmMcuRestrictionsRequest.ApplicationNotePrefix + adjustmentNotes;
            offer.Application.RowVersion = Guid.NewGuid();
            offer.Application.UpdateDateTime = now;
            offer.Application.UpdateBy = userId;

            try
            {
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                return RecruitmentResult<JobOfferResponse>.Conflict("Data penawaran kerja telah diperbarui oleh pengguna lain.");
            }

            return await GetByIdAsync(offer.Id, cancellationToken);
        }

        public async Task<RecruitmentResult<JobOfferResponse>> RevokeAsync(
            Guid id,
            string? reason,
            ClaimsPrincipal user,
            CancellationToken cancellationToken = default)
        {
            var userId = GetUserId(user);

            var offer = await _dbContext.HrdJobOffers
                .Include(o => o.Application)
                .FirstOrDefaultAsync(o => o.Id == id && !o.IsDelete, cancellationToken);

            if (offer == null)
            {
                return RecruitmentResult<JobOfferResponse>.NotFound("Surat penawaran kerja tidak ditemukan.");
            }

            if (offer.Status == JobOfferStatus.FinalAccepted || offer.Status == JobOfferStatus.Revoked)
            {
                return RecruitmentResult<JobOfferResponse>.Unprocessable($"Penawaran tidak dapat ditarik kembali pada status '{offer.Status}'.");
            }

            offer.Status = JobOfferStatus.Revoked;
            offer.CandidateResponseNotes = $"[PENARIKAN RESMI] {reason}";
            offer.RowVersion = Guid.NewGuid();
            offer.UpdateDateTime = DateTime.UtcNow;
            offer.UpdateBy = userId;

            if (offer.Application != null)
            {
                offer.Application.StageStatus = "OFFER_REVOKED";
                offer.Application.UpdateDateTime = DateTime.UtcNow;
                offer.Application.UpdateBy = userId;
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
            return await GetByIdAsync(offer.Id, cancellationToken);
        }

        private static JobOfferResponse MapToResponse(HrdJobOffer o)
        {
            return new JobOfferResponse
            {
                Id = o.Id,
                OfferNumber = o.OfferNumber,
                ApplicationId = o.ApplicationId,
                ApplicationNumber = o.Application?.ApplicationNumber ?? string.Empty,
                CandidateId = o.Application?.CandidateId ?? Guid.Empty,
                CandidateCode = o.Application?.Candidate?.CandidateCode ?? string.Empty,
                CandidateName = o.Application?.Candidate?.FullName ?? string.Empty,
                SalaryGradeId = o.SalaryGradeId,
                SalaryGradeCode = o.SalaryGrade?.SalaryGradeCode ?? string.Empty,
                SalaryGradeName = o.SalaryGrade?.SalaryGradeName ?? string.Empty,
                ContractTypeId = o.ContractTypeId,
                ContractTypeName = o.ContractType?.ContractTypeName ?? string.Empty,
                ContractDurationMonths = o.ContractDurationMonths,
                OfferedBasicSalary = o.OfferedBasicSalary,
                MaximumGradeSalary = o.MaximumGradeSalary,
                ApprovalTier = o.ApprovalTier,
                OfferedPositionTitle = o.OfferedPositionTitle,
                ProposedJoinDate = o.ProposedJoinDate,
                OfferDate = o.OfferDate,
                ExpiryDate = o.ExpiryDate,
                Status = o.Status,
                CandidateResponseDate = o.CandidateResponseDate,
                CandidateResponseNotes = o.CandidateResponseNotes,
                RowVersion = o.RowVersion,
                CreateBy = o.CreateBy,
                CreateDateTime = o.CreateDateTime,
                UpdateDateTime = o.UpdateDateTime
            };
        }

        private static Guid GetUserId(ClaimsPrincipal user)
        {
            var sub = user.FindFirst(ClaimTypes.NameIdentifier)?.Value
                   ?? user.FindFirst("sub")?.Value;
            return Guid.TryParse(sub, out var guid) ? guid : Guid.Empty;
        }
    }
}
