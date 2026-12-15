using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.Models;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.MasterData.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.MasterData.Models;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Services;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;

namespace QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.MasterData.Services
{
    /// <summary>
    /// Service pengelola kesepakatan tarif sharing (MdfSharingAgreement) dan baris aturan tarif berversi (MdfSharingRule)
    /// sesuai spesifikasi MDF-DES-008, MDF-DES-009, MF-DEC-004, MF-DEC-012, dan matriks validasi MDF-VAL-1.0 §2-3.
    /// </summary>
    public class MedicalFeeSharingService
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly MedicalFeeSharingRuleMatcher _ruleMatcher;

        public MedicalFeeSharingService(ApplicationDbContext dbContext, MedicalFeeSharingRuleMatcher ruleMatcher)
        {
            _dbContext = dbContext;
            _ruleMatcher = ruleMatcher;
        }

        // =====================================================================
        // Query Operations
        // =====================================================================

        /// <summary>
        /// Mengambil daftar kesepakatan tarif sharing terpaginasi.
        /// </summary>
        public async Task<PagedResult<SharingAgreementHeaderResponse>> GetPagedAsync(
            SharingAgreementPagedQuery query,
            MedicalFeeActorContext? actorContext = null,
            CancellationToken ct = default)
        {
            var pageNumber = query.PageNumber < 1 ? 1 : query.PageNumber;
            var pageSize = query.PageSize < 1 ? 25 : (query.PageSize > 200 ? 200 : query.PageSize);

            Guid? effectivePayeeRefId = query.PayeeReferenceId;
            if (MedicalFeeDataRestrictionPolicy.ApplyListFilter(actorContext, ref effectivePayeeRefId, out bool shouldReturnEmpty))
            {
                if (shouldReturnEmpty)
                {
                    return new PagedResult<SharingAgreementHeaderResponse>
                    {
                        PageNumber = pageNumber,
                        PageSize = pageSize,
                        TotalData = 0,
                        TotalPage = 0,
                        Items = new List<SharingAgreementHeaderResponse>()
                    };
                }
            }

            var q = _dbContext.MdfSharingAgreements
                .AsNoTracking()
                .Include(x => x.SourceContractHistory)
                .Where(x => !x.IsDelete);

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var keyword = query.Search.Trim().ToLower();
                q = q.Where(x =>
                    x.AgreementNumber.ToLower().Contains(keyword) ||
                    (x.Notes != null && x.Notes.ToLower().Contains(keyword)) ||
                    (x.SourceContractHistory != null && x.SourceContractHistory.ContractNumber.ToLower().Contains(keyword)));
            }

            if (!string.IsNullOrWhiteSpace(query.PayeeType))
            {
                q = q.Where(x => x.PayeeType == query.PayeeType);
            }

            if (effectivePayeeRefId.HasValue)
            {
                q = q.Where(x => x.PayeeReferenceId == effectivePayeeRefId.Value);
            }

            if (!string.IsNullOrWhiteSpace(query.Status))
            {
                q = q.Where(x => x.Status == query.Status);
            }

            if (query.EffectiveOn.HasValue)
            {
                var d = query.EffectiveOn.Value;
                q = q.Where(x => x.EffectiveStart <= d && (x.EffectiveEnd == null || x.EffectiveEnd >= d));
            }

            var totalData = await q.CountAsync(ct);

            var sortDirDesc = string.Equals(query.SortDirection, "desc", StringComparison.OrdinalIgnoreCase);
            q = (query.SortBy?.ToLowerInvariant()) switch
            {
                "status" => sortDirDesc ? q.OrderByDescending(x => x.Status) : q.OrderBy(x => x.Status),
                "effectivestart" => sortDirDesc ? q.OrderByDescending(x => x.EffectiveStart) : q.OrderBy(x => x.EffectiveStart),
                "effectiveend" => sortDirDesc ? q.OrderByDescending(x => x.EffectiveEnd) : q.OrderBy(x => x.EffectiveEnd),
                "createdatetime" => sortDirDesc ? q.OrderByDescending(x => x.CreateDateTime) : q.OrderBy(x => x.CreateDateTime),
                _ => sortDirDesc ? q.OrderByDescending(x => x.AgreementNumber) : q.OrderBy(x => x.AgreementNumber),
            };

            var rawItems = await q
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new
                {
                    x.Id,
                    x.AgreementNumber,
                    x.SourceContractHistoryId,
                    ContractNumber = x.SourceContractHistory != null ? x.SourceContractHistory.ContractNumber : string.Empty,
                    x.PayeeType,
                    x.PayeeReferenceId,
                    x.EffectiveStart,
                    x.EffectiveEnd,
                    x.Status,
                    x.Notes,
                    RulesCount = x.SharingRules.Count(r => !r.IsDelete),
                    x.RowVersion,
                    x.CreateDateTime,
                    x.CreateBy,
                    x.UpdateDateTime,
                    x.UpdateBy
                })
                .ToListAsync(ct);

            // Resolve Payee Names efficiently
            var doctorIds = rawItems.Where(x => x.PayeeType == MdfPayeeTypes.Doctor).Select(x => x.PayeeReferenceId).Distinct().ToList();
            var workforceIds = rawItems.Where(x => x.PayeeType == MdfPayeeTypes.Workforce).Select(x => x.PayeeReferenceId).Distinct().ToList();

            var doctorNames = doctorIds.Count > 0
                ? await _dbContext.MstDoctors.AsNoTracking().Where(d => doctorIds.Contains(d.Id)).ToDictionaryAsync(d => d.Id, d => (d.FullName, d.DoctorCode), ct)
                : new();

            var workforceNames = workforceIds.Count > 0
                ? await _dbContext.MstWorkforceProfiles.AsNoTracking().Where(w => workforceIds.Contains(w.Id)).ToDictionaryAsync(w => w.Id, w => (w.DisplayName, w.ProfileCode), ct)
                : new();

            var items = rawItems.Select(x =>
            {
                string payeeName = string.Empty;
                string? payeeCode = null;

                if (x.PayeeType == MdfPayeeTypes.Doctor && doctorNames.TryGetValue(x.PayeeReferenceId, out var docInfo))
                {
                    payeeName = docInfo.FullName;
                    payeeCode = docInfo.DoctorCode;
                }
                else if (x.PayeeType == MdfPayeeTypes.Workforce && workforceNames.TryGetValue(x.PayeeReferenceId, out var wfInfo))
                {
                    payeeName = wfInfo.DisplayName;
                    payeeCode = wfInfo.ProfileCode;
                }

                return new SharingAgreementHeaderResponse
                {
                    Id = x.Id,
                    AgreementNumber = x.AgreementNumber,
                    SourceContractHistoryId = x.SourceContractHistoryId,
                    ContractNumber = x.ContractNumber,
                    PayeeType = x.PayeeType,
                    PayeeReferenceId = x.PayeeReferenceId,
                    PayeeName = payeeName,
                    PayeeCode = payeeCode,
                    EffectiveStart = x.EffectiveStart,
                    EffectiveEnd = x.EffectiveEnd,
                    Status = x.Status,
                    Notes = x.Notes,
                    RulesCount = x.RulesCount,
                    RowVersion = x.RowVersion,
                    CreateDateTime = x.CreateDateTime,
                    CreateBy = x.CreateBy,
                    UpdateDateTime = x.UpdateDateTime,
                    UpdateBy = x.UpdateBy
                };
            }).ToList();

            return new PagedResult<SharingAgreementHeaderResponse>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalData = totalData,
                TotalPage = (int)Math.Ceiling(totalData / (double)pageSize),
                Items = items
            };
        }

        /// <summary>
        /// Mengambil detail satu kesepakatan beserta seluruh baris aturan tarifnya.
        /// </summary>
        public Task<SharingAgreementDetailResponse?> GetByIdAsync(
            Guid id,
            CancellationToken ct)
            => GetByIdAsync(id, null, ct);

        public async Task<SharingAgreementDetailResponse?> GetByIdAsync(
            Guid id,
            MedicalFeeActorContext? actorContext = null,
            CancellationToken ct = default)
        {
            var entity = await _dbContext.MdfSharingAgreements
                .AsNoTracking()
                .Include(x => x.SourceContractHistory)
                .Include(x => x.SharingRules)
                    .ThenInclude(r => r.Role)
                .Include(x => x.SharingRules)
                    .ThenInclude(r => r.Tariff)
                .Include(x => x.SharingRules)
                    .ThenInclude(r => r.TariffCategory)
                .Include(x => x.SharingRules)
                    .ThenInclude(r => r.InsuranceProvider)
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete, ct);

            if (entity == null) return null;

            // BE-MDF-017: Pembatasan data kesepakatan tarif untuk tenaga medis
            MedicalFeeDataRestrictionPolicy.AssertCanAccessSharingAgreement(actorContext, entity.PayeeReferenceId, id);

            string payeeName = string.Empty;
            string? payeeCode = null;

            if (entity.PayeeType == MdfPayeeTypes.Doctor)
            {
                var doc = await _dbContext.MstDoctors.AsNoTracking().FirstOrDefaultAsync(d => d.Id == entity.PayeeReferenceId, ct);
                if (doc != null) { payeeName = doc.FullName; payeeCode = doc.DoctorCode; }
            }
            else
            {
                var wf = await _dbContext.MstWorkforceProfiles.AsNoTracking().FirstOrDefaultAsync(w => w.Id == entity.PayeeReferenceId, ct);
                if (wf != null) { payeeName = wf.DisplayName; payeeCode = wf.ProfileCode; }
            }

            var rules = entity.SharingRules
                .Where(r => !r.IsDelete)
                .OrderByDescending(r => r.EffectiveStart)
                .ThenBy(r => r.SupersededByRuleId.HasValue)
                .Select(r => new SharingRuleResponse
                {
                    Id = r.Id,
                    AgreementId = r.AgreementId,
                    TariffId = r.TariffId,
                    TariffCode = r.Tariff?.TariffCode,
                    TariffName = r.Tariff?.TariffName,
                    TariffCategoryId = r.TariffCategoryId,
                    TariffCategoryName = r.TariffCategory?.TariffCategoryName,
                    PayerKind = r.PayerKind,
                    InsuranceProviderId = r.InsuranceProviderId,
                    InsuranceProviderName = r.InsuranceProvider?.InsuranceProviderName,
                    RoleId = r.RoleId,
                    RoleCode = r.Role?.RoleCode ?? string.Empty,
                    RoleName = r.Role?.RoleName ?? string.Empty,
                    SharingPercentage = r.SharingPercentage,
                    EffectiveStart = r.EffectiveStart,
                    EffectiveEnd = r.EffectiveEnd,
                    SupersededByRuleId = r.SupersededByRuleId,
                    Notes = r.Notes
                }).ToList();

            return new SharingAgreementDetailResponse
            {
                Id = entity.Id,
                AgreementNumber = entity.AgreementNumber,
                SourceContractHistoryId = entity.SourceContractHistoryId,
                ContractNumber = entity.SourceContractHistory?.ContractNumber ?? string.Empty,
                ContractStartDate = entity.SourceContractHistory?.StartDate,
                ContractEndDate = entity.SourceContractHistory?.EndDate,
                ContractStatus = entity.SourceContractHistory?.ContractStatus,
                PayeeType = entity.PayeeType,
                PayeeReferenceId = entity.PayeeReferenceId,
                PayeeName = payeeName,
                PayeeCode = payeeCode,
                EffectiveStart = entity.EffectiveStart,
                EffectiveEnd = entity.EffectiveEnd,
                Status = entity.Status,
                Notes = entity.Notes,
                RulesCount = rules.Count,
                RowVersion = entity.RowVersion,
                CreateDateTime = entity.CreateDateTime,
                CreateBy = entity.CreateBy,
                UpdateDateTime = entity.UpdateDateTime,
                UpdateBy = entity.UpdateBy,
                Rules = rules
            };
        }

        /// <summary>
        /// Mengambil baris aturan tarif dari kesepakatan, opsional disaring pada tanggal tertentu.
        /// </summary>
        public async Task<List<SharingRuleResponse>> GetRulesAsync(
            Guid agreementId,
            DateOnly? effectiveOn = null,
            CancellationToken ct = default)
        {
            var q = _dbContext.MdfSharingRules
                .AsNoTracking()
                .Include(r => r.Role)
                .Include(r => r.Tariff)
                .Include(r => r.TariffCategory)
                .Where(r => r.AgreementId == agreementId && !r.IsDelete);

            if (effectiveOn.HasValue)
            {
                var d = effectiveOn.Value;
                q = q.Where(r => r.EffectiveStart <= d && (r.EffectiveEnd == null || r.EffectiveEnd >= d));
            }

            return await q
                .OrderByDescending(r => r.EffectiveStart)
                .Select(r => new SharingRuleResponse
                {
                    Id = r.Id,
                    AgreementId = r.AgreementId,
                    TariffId = r.TariffId,
                    TariffCode = r.Tariff != null ? r.Tariff.TariffCode : null,
                    TariffName = r.Tariff != null ? r.Tariff.TariffName : null,
                    TariffCategoryId = r.TariffCategoryId,
                    TariffCategoryName = r.TariffCategory != null ? r.TariffCategory.TariffCategoryName : null,
                    PayerKind = r.PayerKind,
                    InsuranceProviderId = r.InsuranceProviderId,
                    InsuranceProviderName = r.InsuranceProvider != null ? r.InsuranceProvider.InsuranceProviderName : null,
                    RoleId = r.RoleId,
                    RoleCode = r.Role != null ? r.Role.RoleCode : string.Empty,
                    RoleName = r.Role != null ? r.Role.RoleName : string.Empty,
                    SharingPercentage = r.SharingPercentage,
                    EffectiveStart = r.EffectiveStart,
                    EffectiveEnd = r.EffectiveEnd,
                    SupersededByRuleId = r.SupersededByRuleId,
                    Notes = r.Notes
                })
                .ToListAsync(ct);
        }

        /// <summary>
        /// Mengambil ringkasan statistik kesepakatan tarif sharing.
        /// </summary>
        public async Task<SharingAgreementSummaryResponse> GetSummaryAsync(CancellationToken ct = default)
        {
            var rows = await _dbContext.MdfSharingAgreements
                .AsNoTracking()
                .Where(x => !x.IsDelete)
                .Select(x => new { x.Status, x.PayeeType })
                .ToListAsync(ct);

            return new SharingAgreementSummaryResponse
            {
                TotalAgreements = rows.Count,
                ActiveAgreements = rows.Count(x => x.Status == MdfSharingAgreementStatuses.Active),
                DraftAgreements = rows.Count(x => x.Status == MdfSharingAgreementStatuses.Draft),
                TerminatedAgreements = rows.Count(x => x.Status == MdfSharingAgreementStatuses.Terminated),
                ExpiredAgreements = rows.Count(x => x.Status == MdfSharingAgreementStatuses.Expired),
                DoctorAgreements = rows.Count(x => x.PayeeType == MdfPayeeTypes.Doctor),
                WorkforceAgreements = rows.Count(x => x.PayeeType == MdfPayeeTypes.Workforce)
            };
        }

        /// <summary>
        /// Opsi ringan kesepakatan untuk dropdown.
        /// </summary>
        public async Task<List<SharingAgreementOptionResponse>> GetOptionsAsync(CancellationToken ct = default)
        {
            var agreements = await _dbContext.MdfSharingAgreements
                .AsNoTracking()
                .Where(x => !x.IsDelete && x.Status == MdfSharingAgreementStatuses.Active)
                .OrderBy(x => x.AgreementNumber)
                .Select(x => new { x.Id, x.AgreementNumber, x.PayeeType, x.PayeeReferenceId, x.Status })
                .ToListAsync(ct);

            var doctorIds = agreements.Where(x => x.PayeeType == MdfPayeeTypes.Doctor).Select(x => x.PayeeReferenceId).Distinct().ToList();
            var workforceIds = agreements.Where(x => x.PayeeType == MdfPayeeTypes.Workforce).Select(x => x.PayeeReferenceId).Distinct().ToList();

            var doctorNames = doctorIds.Count > 0
                ? await _dbContext.MstDoctors.AsNoTracking().Where(d => doctorIds.Contains(d.Id)).ToDictionaryAsync(d => d.Id, d => d.FullName, ct)
                : new();

            var workforceNames = workforceIds.Count > 0
                ? await _dbContext.MstWorkforceProfiles.AsNoTracking().Where(w => workforceIds.Contains(w.Id)).ToDictionaryAsync(w => w.Id, w => w.DisplayName, ct)
                : new();

            return agreements.Select(x =>
            {
                var payeeName = x.PayeeType == MdfPayeeTypes.Doctor
                    ? (doctorNames.TryGetValue(x.PayeeReferenceId, out var doc) ? doc : "Dokter")
                    : (workforceNames.TryGetValue(x.PayeeReferenceId, out var wf) ? wf : "Tenaga Kerja");

                return new SharingAgreementOptionResponse
                {
                    Id = x.Id,
                    AgreementNumber = x.AgreementNumber,
                    PayeeType = x.PayeeType,
                    PayeeName = payeeName,
                    Status = x.Status
                };
            }).ToList();
        }

        /// <summary>
        /// Metadata filter untuk antarmuka pengguna.
        /// </summary>
        public SharingAgreementFilterMetadataResponse GetFilterMetadata()
            => new();

        // =====================================================================
        // Command Operations — Kesepakatan
        // =====================================================================

        /// <summary>
        /// Menyusun kesepakatan tarif sharing baru — aturan MDF-VAL-1.0 §2.
        /// </summary>
        public async Task<MedicalFeeServiceResult<SharingAgreementDetailResponse>> CreateAsync(
            CreateSharingAgreementRequest request,
            Guid actorUserId,
            CancellationToken ct = default)
        {
            var agreementNumber = request.AgreementNumber.Trim();

            // Aturan 2.1: AgreementNumber unik di antara baris yang belum dihapus
            var isDuplicate = await _dbContext.MdfSharingAgreements
                .AnyAsync(x => !x.IsDelete && x.AgreementNumber == agreementNumber, ct);

            if (isDuplicate)
            {
                return MedicalFeeServiceResult<SharingAgreementDetailResponse>.Fail(
                    StatusCodes.Status409Conflict,
                    $"Nomor kesepakatan '{agreementNumber}' sudah digunakan.",
                    "MDF_AGREEMENT_NUMBER_DUPLICATE");
            }

            // Aturan 2.2: Rujukan kontrak HR wajib ada
            var contract = await _dbContext.WfpContractHistories
                .FirstOrDefaultAsync(x => x.Id == request.SourceContractHistoryId && !x.IsDelete, ct);

            if (contract == null)
            {
                return MedicalFeeServiceResult<SharingAgreementDetailResponse>.Fail(
                    StatusCodes.Status404NotFound,
                    "Data riwayat kontrak HR yang ditunjuk tidak ditemukan atau sudah dihapus.");
            }

            // Aturan 2.3 - 2.5: Validasi kecocokan payeeReferenceId dengan kontrak HR
            string payeeName = string.Empty;
            if (request.PayeeType == MdfPayeeTypes.Doctor)
            {
                var doctor = await _dbContext.MstDoctors
                    .FirstOrDefaultAsync(d => d.Id == request.PayeeReferenceId && !d.IsDelete, ct);

                if (doctor == null)
                {
                    return MedicalFeeServiceResult<SharingAgreementDetailResponse>.Fail(
                        StatusCodes.Status404NotFound,
                        "Data dokter penerima hak tidak ditemukan.");
                }

                // Aturan 2.5: Wajib cocok dengan tenaga kerja pada kontrak yang ditunjuk
                if (doctor.WorkforceProfileId != contract.WorkforceProfileId)
                {
                    return MedicalFeeServiceResult<SharingAgreementDetailResponse>.Fail(
                        StatusCodes.Status422UnprocessableEntity,
                        "Dokter yang dipilih tidak cocok dengan pemilik kontrak HR yang ditunjuk.");
                }
                payeeName = doctor.FullName;
            }
            else if (request.PayeeType == MdfPayeeTypes.Workforce)
            {
                var wf = await _dbContext.MstWorkforceProfiles
                    .FirstOrDefaultAsync(w => w.Id == request.PayeeReferenceId && !w.IsDelete, ct);

                if (wf == null)
                {
                    return MedicalFeeServiceResult<SharingAgreementDetailResponse>.Fail(
                        StatusCodes.Status404NotFound,
                        "Data tenaga kerja penerima hak tidak ditemukan.");
                }

                if (wf.Id != contract.WorkforceProfileId)
                {
                    return MedicalFeeServiceResult<SharingAgreementDetailResponse>.Fail(
                        StatusCodes.Status422UnprocessableEntity,
                        "Tenaga kerja yang dipilih tidak cocok dengan pemilik kontrak HR yang ditunjuk.");
                }
                payeeName = wf.DisplayName;
            }

            // Aturan 2.8: EffectiveEnd >= EffectiveStart
            if (request.EffectiveEnd.HasValue && request.EffectiveEnd.Value < request.EffectiveStart)
            {
                return MedicalFeeServiceResult<SharingAgreementDetailResponse>.Fail(
                    StatusCodes.Status400BadRequest,
                    "Tanggal akhir kesepakatan tidak boleh mendahului tanggal awal.");
            }

            // Aturan 2.6: EffectiveStart tidak boleh mendahului StartDate kontrak HR
            var contractStart = DateOnly.FromDateTime(contract.StartDate);
            if (request.EffectiveStart < contractStart)
            {
                return MedicalFeeServiceResult<SharingAgreementDetailResponse>.Fail(
                    StatusCodes.Status422UnprocessableEntity,
                    $"Tanggal awal kesepakatan ({request.EffectiveStart:yyyy-MM-dd}) tidak boleh mendahului tanggal awal kontrak HR ({contractStart:yyyy-MM-dd}).",
                    "MDF_AGREEMENT_CONTRACT_MISMATCH");
            }

            // Aturan 2.7: EffectiveEnd tidak boleh melewati EndDate kontrak HR (bila kontrak punya akhir)
            if (contract.EndDate.HasValue && request.EffectiveEnd.HasValue)
            {
                var contractEnd = DateOnly.FromDateTime(contract.EndDate.Value);
                if (request.EffectiveEnd.Value > contractEnd)
                {
                    return MedicalFeeServiceResult<SharingAgreementDetailResponse>.Fail(
                        StatusCodes.Status422UnprocessableEntity,
                        $"Tanggal akhir kesepakatan ({request.EffectiveEnd.Value:yyyy-MM-dd}) tidak boleh melewati tanggal akhir kontrak HR ({contractEnd:yyyy-MM-dd}).",
                        "MDF_AGREEMENT_CONTRACT_MISMATCH");
                }
            }

            var agreementId = Guid.NewGuid();
            var agreement = new MdfSharingAgreement
            {
                Id = agreementId,
                AgreementNumber = agreementNumber,
                SourceContractHistoryId = request.SourceContractHistoryId,
                PayeeType = request.PayeeType,
                PayeeReferenceId = request.PayeeReferenceId,
                EffectiveStart = request.EffectiveStart,
                EffectiveEnd = request.EffectiveEnd,
                Status = MdfSharingAgreementStatuses.Draft,
                Notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim(),
                RowVersion = Guid.NewGuid(),
                CreateDateTime = DateTime.UtcNow,
                CreateBy = actorUserId
            };

            // Validasi dan persiapkan initial rules bila disertakan
            var rulesToInsert = new List<MdfSharingRule>();
            if (request.Rules.Count > 0)
            {
                foreach (var item in request.Rules)
                {
                    var (itemPayerKind, itemInsuranceProviderId) = NormalizePayerScope(item.PayerKind, item.InsuranceProviderId);

                    var ruleValidation = await ValidateRuleAsync(
                        agreementId,
                        item.TariffId,
                        item.TariffCategoryId,
                        itemPayerKind,
                        itemInsuranceProviderId,
                        item.RoleId,
                        item.SharingPercentage,
                        item.EffectiveStart,
                        item.EffectiveEnd,
                        request.EffectiveStart,
                        request.EffectiveEnd,
                        excludeRuleId: null,
                        ct);

                    if (!ruleValidation.Success)
                    {
                        return MedicalFeeServiceResult<SharingAgreementDetailResponse>.Fail(
                            ruleValidation.StatusCode,
                            ruleValidation.Message,
                            ruleValidation.ErrorCode);
                    }

                    // Aturan 3.5 dan 3.6 antar baris baru: ValidateRuleAsync hanya membandingkan dengan baris tersimpan,
                    // sedangkan baris lain pada permintaan ini belum tersimpan.
                    var sameScopeRules = rulesToInsert
                        .Where(r => r.TariffId == item.TariffId &&
                                    r.TariffCategoryId == item.TariffCategoryId &&
                                    r.PayerKind == itemPayerKind &&
                                    r.InsuranceProviderId == itemInsuranceProviderId &&
                                    (item.EffectiveEnd == null || r.EffectiveStart <= item.EffectiveEnd.Value) &&
                                    (r.EffectiveEnd == null || r.EffectiveEnd.Value >= item.EffectiveStart))
                        .ToList();

                    if (sameScopeRules.Any(r => r.RoleId == item.RoleId))
                    {
                        return MedicalFeeServiceResult<SharingAgreementDetailResponse>.Fail(
                            StatusCodes.Status422UnprocessableEntity,
                            "Terdapat baris aturan tarif lain dengan lingkup dan peran yang sama yang masa berlakunya tumpang-tindih.",
                            "MDF_RULE_OVERLAP");
                    }

                    var exceededAmongNewRules = FindExceededDay(
                        sameScopeRules.Select(r => (r.SharingPercentage, r.EffectiveStart, r.EffectiveEnd)).ToList(),
                        item.SharingPercentage,
                        item.EffectiveStart);

                    if (exceededAmongNewRules.HasValue)
                    {
                        return MedicalFeeServiceResult<SharingAgreementDetailResponse>.Fail(
                            StatusCodes.Status422UnprocessableEntity,
                            $"Jumlah persentase seluruh peran pada lingkup ini per {exceededAmongNewRules.Value.Day:yyyy-MM-dd} ({exceededAmongNewRules.Value.Total:F2}%) melebihi batas 100%.",
                            "MDF_RULE_PERCENTAGE_EXCEEDED");
                    }

                    rulesToInsert.Add(new MdfSharingRule
                    {
                        Id = Guid.NewGuid(),
                        AgreementId = agreementId,
                        TariffId = item.TariffId,
                        TariffCategoryId = item.TariffCategoryId,
                        PayerKind = itemPayerKind,
                        InsuranceProviderId = itemInsuranceProviderId,
                        RoleId = item.RoleId,
                        SharingPercentage = item.SharingPercentage,
                        EffectiveStart = item.EffectiveStart,
                        EffectiveEnd = item.EffectiveEnd,
                        Notes = string.IsNullOrWhiteSpace(item.Notes) ? null : item.Notes.Trim(),
                        CreateDateTime = DateTime.UtcNow,
                        CreateBy = actorUserId
                    });
                }
            }

            using var tx = await _dbContext.Database.BeginTransactionAsync(ct);
            try
            {
                _dbContext.MdfSharingAgreements.Add(agreement);
                if (rulesToInsert.Count > 0)
                {
                    _dbContext.MdfSharingRules.AddRange(rulesToInsert);
                }
                await _dbContext.SaveChangesAsync(ct);
                await tx.CommitAsync(ct);
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync(ct);
                return MedicalFeeServiceResult<SharingAgreementDetailResponse>.Fail(
                    StatusCodes.Status500InternalServerError,
                    $"Gagal menyimpan kesepakatan tarif sharing: {ex.Message}");
            }

            var detail = await GetByIdAsync(agreementId, ct: ct);
            return MedicalFeeServiceResult<SharingAgreementDetailResponse>.Ok(
                detail!,
                "Kesepakatan tarif sharing berhasil dibuat.",
                StatusCodes.Status201Created);
        }

        /// <summary>
        /// Mengubah kepala kesepakatan tarif sharing — PUT /master-data/sharing-agreements/{id}.
        /// </summary>
        public async Task<MedicalFeeServiceResult<SharingAgreementDetailResponse>> UpdateAsync(
            Guid id,
            UpdateSharingAgreementRequest request,
            Guid actorUserId,
            CancellationToken ct = default)
        {
            var entity = await _dbContext.MdfSharingAgreements
                .Include(x => x.SourceContractHistory)
                .Include(x => x.SharingRules)
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete, ct);

            if (entity == null)
            {
                return MedicalFeeServiceResult<SharingAgreementDetailResponse>.Fail(
                    StatusCodes.Status404NotFound,
                    "Kesepakatan tarif sharing tidak ditemukan atau sudah dihapus.");
            }

            if (entity.Status == MdfSharingAgreementStatuses.Terminated || entity.Status == MdfSharingAgreementStatuses.Expired)
            {
                return MedicalFeeServiceResult<SharingAgreementDetailResponse>.Fail(
                    StatusCodes.Status422UnprocessableEntity,
                    $"Kesepakatan berstatus {entity.Status} tidak dapat diubah.");
            }

            // Concurrency check
            if (request.ExpectedRowVersion.HasValue && entity.RowVersion != request.ExpectedRowVersion.Value)
            {
                return MedicalFeeServiceResult<SharingAgreementDetailResponse>.Fail(
                    StatusCodes.Status409Conflict,
                    "Data kesepakatan telah diperbarui oleh pengguna lain. Silakan muat ulang halaman.",
                    "MDF_ROWVERSION_MISMATCH");
            }

            var agreementNumber = request.AgreementNumber.Trim();
            var isDuplicate = await _dbContext.MdfSharingAgreements
                .AnyAsync(x => x.Id != id && !x.IsDelete && x.AgreementNumber == agreementNumber, ct);

            if (isDuplicate)
            {
                return MedicalFeeServiceResult<SharingAgreementDetailResponse>.Fail(
                    StatusCodes.Status409Conflict,
                    $"Nomor kesepakatan '{agreementNumber}' sudah digunakan oleh kesepakatan lain.",
                    "MDF_AGREEMENT_NUMBER_DUPLICATE");
            }

            if (request.EffectiveEnd.HasValue && request.EffectiveEnd.Value < request.EffectiveStart)
            {
                return MedicalFeeServiceResult<SharingAgreementDetailResponse>.Fail(
                    StatusCodes.Status400BadRequest,
                    "Tanggal akhir kesepakatan tidak boleh mendahului tanggal awal.");
            }

            // Validasi terhadap kontrak HR
            if (entity.SourceContractHistory != null)
            {
                var contractStart = DateOnly.FromDateTime(entity.SourceContractHistory.StartDate);
                if (request.EffectiveStart < contractStart)
                {
                    return MedicalFeeServiceResult<SharingAgreementDetailResponse>.Fail(
                        StatusCodes.Status422UnprocessableEntity,
                        $"Tanggal awal kesepakatan ({request.EffectiveStart:yyyy-MM-dd}) tidak boleh mendahului tanggal awal kontrak HR ({contractStart:yyyy-MM-dd}).",
                        "MDF_AGREEMENT_CONTRACT_MISMATCH");
                }

                if (entity.SourceContractHistory.EndDate.HasValue && request.EffectiveEnd.HasValue)
                {
                    var contractEnd = DateOnly.FromDateTime(entity.SourceContractHistory.EndDate.Value);
                    if (request.EffectiveEnd.Value > contractEnd)
                    {
                        return MedicalFeeServiceResult<SharingAgreementDetailResponse>.Fail(
                            StatusCodes.Status422UnprocessableEntity,
                            $"Tanggal akhir kesepakatan ({request.EffectiveEnd.Value:yyyy-MM-dd}) tidak boleh melewati tanggal akhir kontrak HR ({contractEnd:yyyy-MM-dd}).",
                            "MDF_AGREEMENT_CONTRACT_MISMATCH");
                    }
                }
            }

            // Aturan 3.9: Seluruh baris aturan aktif harus tetap berada dalam masa berlaku baru
            var invalidRule = entity.SharingRules.FirstOrDefault(r =>
                !r.IsDelete &&
                (r.EffectiveStart < request.EffectiveStart ||
                (request.EffectiveEnd.HasValue &&
                 (r.EffectiveStart > request.EffectiveEnd.Value ||
                  (r.EffectiveEnd.HasValue && r.EffectiveEnd.Value > request.EffectiveEnd.Value)))));

            if (invalidRule != null)
            {
                return MedicalFeeServiceResult<SharingAgreementDetailResponse>.Fail(
                    StatusCodes.Status422UnprocessableEntity,
                    "Terdapat baris aturan tarif yang berada di luar rentang tanggal kesepakatan yang baru. Sesuaikan aturan tarif terlebih dahulu.",
                    "MDF_RULE_OUT_OF_BOUNDS");
            }

            entity.AgreementNumber = agreementNumber;
            entity.EffectiveStart = request.EffectiveStart;
            entity.EffectiveEnd = request.EffectiveEnd;
            entity.Notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim();
            entity.RowVersion = Guid.NewGuid();
            entity.UpdateDateTime = DateTime.UtcNow;
            entity.UpdateBy = actorUserId;

            await _dbContext.SaveChangesAsync(ct);

            var detail = await GetByIdAsync(id, ct: ct);
            return MedicalFeeServiceResult<SharingAgreementDetailResponse>.Ok(
                detail!,
                "Kepala kesepakatan tarif sharing berhasil diperbarui.");
        }

        /// <summary>
        /// Mengaktifkan kesepakatan tarif sharing — POST /master-data/sharing-agreements/{id}/activation.
        /// </summary>
        public async Task<MedicalFeeServiceResult<SharingAgreementDetailResponse>> ActivateAsync(
            Guid id,
            ActivateSharingAgreementRequest request,
            Guid actorUserId,
            CancellationToken ct = default)
        {
            var entity = await _dbContext.MdfSharingAgreements
                .Include(x => x.SourceContractHistory)
                .Include(x => x.SharingRules)
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete, ct);

            if (entity == null)
            {
                return MedicalFeeServiceResult<SharingAgreementDetailResponse>.Fail(
                    StatusCodes.Status404NotFound,
                    "Kesepakatan tarif sharing tidak ditemukan atau sudah dihapus.");
            }

            if (entity.Status != MdfSharingAgreementStatuses.Draft)
            {
                return MedicalFeeServiceResult<SharingAgreementDetailResponse>.Fail(
                    StatusCodes.Status422UnprocessableEntity,
                    $"Hanya kesepakatan berstatus Draft yang dapat diaktifkan. Status saat ini: {entity.Status}.");
            }

            if (request.ExpectedRowVersion.HasValue && entity.RowVersion != request.ExpectedRowVersion.Value)
            {
                return MedicalFeeServiceResult<SharingAgreementDetailResponse>.Fail(
                    StatusCodes.Status409Conflict,
                    "Data kesepakatan telah diperbarui oleh pengguna lain.",
                    "MDF_ROWVERSION_MISMATCH");
            }

            // Periksa status kontrak HR
            if (entity.SourceContractHistory != null)
            {
                var invalidStatuses = new[] { "Ended", "Expired", "Terminated", "Cancelled" };
                if (invalidStatuses.Contains(entity.SourceContractHistory.ContractStatus))
                {
                    return MedicalFeeServiceResult<SharingAgreementDetailResponse>.Fail(
                        StatusCodes.Status422UnprocessableEntity,
                        $"Kontrak HR yang dirujuk berstatus '{entity.SourceContractHistory.ContractStatus}' dan tidak lagi berlaku.");
                }
            }

            // Aturan 2.10: Menuntut sekurang-kurangnya satu baris tarif aktif
            var activeRules = entity.SharingRules.Where(r => !r.IsDelete).ToList();
            if (activeRules.Count == 0)
            {
                return MedicalFeeServiceResult<SharingAgreementDetailResponse>.Fail(
                    StatusCodes.Status422UnprocessableEntity,
                    "Kesepakatan harus memiliki sekurang-kurangnya satu baris aturan tarif sebelum diaktifkan.",
                    "MDF_AGREEMENT_NO_RULES");
            }

            // Aturan 2.9: Satu penerima tidak boleh punya dua kesepakatan Active yang tumpang-tindih
            var hasOverlap = await _dbContext.MdfSharingAgreements.AnyAsync(x =>
                x.Id != id &&
                !x.IsDelete &&
                x.PayeeType == entity.PayeeType &&
                x.PayeeReferenceId == entity.PayeeReferenceId &&
                x.Status == MdfSharingAgreementStatuses.Active &&
                (entity.EffectiveEnd == null || x.EffectiveStart <= entity.EffectiveEnd.Value) &&
                (x.EffectiveEnd == null || x.EffectiveEnd.Value >= entity.EffectiveStart), ct);

            if (hasOverlap)
            {
                return MedicalFeeServiceResult<SharingAgreementDetailResponse>.Fail(
                    StatusCodes.Status422UnprocessableEntity,
                    "Terdapat kesepakatan aktif lain untuk penerima ini yang masa berlakunya tumpang-tindih.",
                    "MDF_AGREEMENT_OVERLAP");
            }

            entity.Status = MdfSharingAgreementStatuses.Active;
            entity.RowVersion = Guid.NewGuid();
            entity.UpdateDateTime = DateTime.UtcNow;
            entity.UpdateBy = actorUserId;

            await _dbContext.SaveChangesAsync(ct);

            var detail = await GetByIdAsync(id, ct: ct);
            return MedicalFeeServiceResult<SharingAgreementDetailResponse>.Ok(
                detail!,
                "Kesepakatan tarif sharing berhasil diaktifkan.");
        }

        /// <summary>
        /// Menghentikan kesepakatan tarif sharing — POST /master-data/sharing-agreements/{id}/termination.
        /// </summary>
        public async Task<MedicalFeeServiceResult<SharingAgreementDetailResponse>> TerminateAsync(
            Guid id,
            TerminateSharingAgreementRequest request,
            Guid actorUserId,
            CancellationToken ct = default)
        {
            var entity = await _dbContext.MdfSharingAgreements
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete, ct);

            if (entity == null)
            {
                return MedicalFeeServiceResult<SharingAgreementDetailResponse>.Fail(
                    StatusCodes.Status404NotFound,
                    "Kesepakatan tarif sharing tidak ditemukan atau sudah dihapus.");
            }

            if (entity.Status != MdfSharingAgreementStatuses.Active)
            {
                return MedicalFeeServiceResult<SharingAgreementDetailResponse>.Fail(
                    StatusCodes.Status422UnprocessableEntity,
                    $"Hanya kesepakatan berstatus Active yang dapat dihentikan. Status saat ini: {entity.Status}.");
            }

            if (request.ExpectedRowVersion.HasValue && entity.RowVersion != request.ExpectedRowVersion.Value)
            {
                return MedicalFeeServiceResult<SharingAgreementDetailResponse>.Fail(
                    StatusCodes.Status409Conflict,
                    "Data kesepakatan telah diperbarui oleh pengguna lain.",
                    "MDF_ROWVERSION_MISMATCH");
            }

            var termDate = request.TerminationDate ?? DateOnly.FromDateTime(DateTime.UtcNow);
            if (termDate < entity.EffectiveStart)
            {
                return MedicalFeeServiceResult<SharingAgreementDetailResponse>.Fail(
                    StatusCodes.Status400BadRequest,
                    "Tanggal penghentian tidak boleh mendahului tanggal awal kesepakatan.");
            }

            entity.Status = MdfSharingAgreementStatuses.Terminated;
            entity.EffectiveEnd = termDate;
            entity.Notes = string.IsNullOrWhiteSpace(entity.Notes)
                ? $"Dihentikan ({termDate:yyyy-MM-dd}): {request.Reason.Trim()}"
                : $"{entity.Notes}\nDihentikan ({termDate:yyyy-MM-dd}): {request.Reason.Trim()}";

            entity.RowVersion = Guid.NewGuid();
            entity.UpdateDateTime = DateTime.UtcNow;
            entity.UpdateBy = actorUserId;

            await _dbContext.SaveChangesAsync(ct);

            var detail = await GetByIdAsync(id, ct: ct);
            return MedicalFeeServiceResult<SharingAgreementDetailResponse>.Ok(
                detail!,
                "Kesepakatan tarif sharing berhasil dihentikan.");
        }

        // =====================================================================
        // Command Operations — Baris Aturan Tarif
        // =====================================================================

        /// <summary>
        /// Menambahkan satu baris aturan tarif baru ke kesepakatan — POST /master-data/sharing-agreements/{id}/rules.
        /// </summary>
        public async Task<MedicalFeeServiceResult<SharingRuleResponse>> AddRuleAsync(
            Guid agreementId,
            AddSharingRuleRequest request,
            Guid actorUserId,
            CancellationToken ct = default)
        {
            var agreement = await _dbContext.MdfSharingAgreements
                .FirstOrDefaultAsync(x => x.Id == agreementId && !x.IsDelete, ct);

            if (agreement == null)
            {
                return MedicalFeeServiceResult<SharingRuleResponse>.Fail(
                    StatusCodes.Status404NotFound,
                    "Kesepakatan tarif sharing tidak ditemukan atau sudah dihapus.");
            }

            if (agreement.Status == MdfSharingAgreementStatuses.Terminated || agreement.Status == MdfSharingAgreementStatuses.Expired)
            {
                return MedicalFeeServiceResult<SharingRuleResponse>.Fail(
                    StatusCodes.Status422UnprocessableEntity,
                    $"Tidak dapat menambahkan aturan pada kesepakatan berstatus {agreement.Status}.");
            }

            if (request.ExpectedRowVersion.HasValue && agreement.RowVersion != request.ExpectedRowVersion.Value)
            {
                return MedicalFeeServiceResult<SharingRuleResponse>.Fail(
                    StatusCodes.Status409Conflict,
                    "Data kesepakatan telah diperbarui oleh pengguna lain.",
                    "MDF_ROWVERSION_MISMATCH");
            }

            var (payerKind, insuranceProviderId) = NormalizePayerScope(request.PayerKind, request.InsuranceProviderId);

            var validation = await ValidateRuleAsync(
                agreementId,
                request.TariffId,
                request.TariffCategoryId,
                payerKind,
                insuranceProviderId,
                request.RoleId,
                request.SharingPercentage,
                request.EffectiveStart,
                request.EffectiveEnd,
                agreement.EffectiveStart,
                agreement.EffectiveEnd,
                excludeRuleId: null,
                ct);

            if (!validation.Success)
            {
                return MedicalFeeServiceResult<SharingRuleResponse>.Fail(
                    validation.StatusCode,
                    validation.Message,
                    validation.ErrorCode);
            }

            var ruleId = Guid.NewGuid();
            var newRule = new MdfSharingRule
            {
                Id = ruleId,
                AgreementId = agreementId,
                TariffId = request.TariffId,
                TariffCategoryId = request.TariffCategoryId,
                PayerKind = payerKind,
                InsuranceProviderId = insuranceProviderId,
                RoleId = request.RoleId,
                SharingPercentage = request.SharingPercentage,
                EffectiveStart = request.EffectiveStart,
                EffectiveEnd = request.EffectiveEnd,
                Notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim(),
                CreateDateTime = DateTime.UtcNow,
                CreateBy = actorUserId
            };

            agreement.RowVersion = Guid.NewGuid();
            agreement.UpdateDateTime = DateTime.UtcNow;
            agreement.UpdateBy = actorUserId;

            _dbContext.MdfSharingRules.Add(newRule);
            await _dbContext.SaveChangesAsync(ct);

            var createdRule = await _dbContext.MdfSharingRules
                .AsNoTracking()
                .Include(r => r.Role)
                .Include(r => r.Tariff)
                .Include(r => r.TariffCategory)
                .Include(r => r.InsuranceProvider)
                .FirstOrDefaultAsync(r => r.Id == ruleId, ct);

            return MedicalFeeServiceResult<SharingRuleResponse>.Ok(
                MapToRuleResponse(createdRule!),
                "Baris aturan tarif berhasil ditambahkan.",
                StatusCodes.Status201Created);
        }

        /// <summary>
        /// Mengganti baris aturan tarif dengan versi baru — MDF-DES-009, MDF-API-1.0 §3.
        /// Menutup baris lama pada (effectiveStart - 1 hari), membuat baris baru, dan menautkan SupersededByRuleId.
        /// </summary>
        public async Task<MedicalFeeServiceResult<SharingRuleResponse>> SupersedeRuleAsync(
            Guid agreementId,
            Guid ruleId,
            SupersedeSharingRuleRequest request,
            Guid actorUserId,
            CancellationToken ct = default)
        {
            var agreement = await _dbContext.MdfSharingAgreements
                .FirstOrDefaultAsync(x => x.Id == agreementId && !x.IsDelete, ct);

            if (agreement == null)
            {
                return MedicalFeeServiceResult<SharingRuleResponse>.Fail(
                    StatusCodes.Status404NotFound,
                    "Kesepakatan tarif sharing tidak ditemukan atau sudah dihapus.");
            }

            if (agreement.Status == MdfSharingAgreementStatuses.Terminated || agreement.Status == MdfSharingAgreementStatuses.Expired)
            {
                return MedicalFeeServiceResult<SharingRuleResponse>.Fail(
                    StatusCodes.Status422UnprocessableEntity,
                    $"Tidak dapat mengganti aturan pada kesepakatan berstatus {agreement.Status}.");
            }

            var oldRule = await _dbContext.MdfSharingRules
                .FirstOrDefaultAsync(r => r.Id == ruleId && r.AgreementId == agreementId && !r.IsDelete, ct);

            if (oldRule == null)
            {
                return MedicalFeeServiceResult<SharingRuleResponse>.Fail(
                    StatusCodes.Status404NotFound,
                    "Baris aturan tarif yang akan diganti tidak ditemukan.");
            }

            if (oldRule.SupersededByRuleId.HasValue)
            {
                return MedicalFeeServiceResult<SharingRuleResponse>.Fail(
                    StatusCodes.Status422UnprocessableEntity,
                    "Baris aturan tarif ini sudah pernah digantikan oleh versi yang lebih baru.");
            }

            // Aturan 3.7: effectiveStart baris pengganti MUST setelah effectiveStart baris lama
            if (request.EffectiveStart <= oldRule.EffectiveStart)
            {
                return MedicalFeeServiceResult<SharingRuleResponse>.Fail(
                    StatusCodes.Status422UnprocessableEntity,
                    $"Tanggal awal berlakunya tarif baru ({request.EffectiveStart:yyyy-MM-dd}) harus lebih besar dari tanggal awal aturan lama ({oldRule.EffectiveStart:yyyy-MM-dd}).",
                    "MDF_RULE_SUPERSEDE_DATE_INVALID");
            }

            // Aturan 3.9: Tanggal mulai berada dalam masa berlaku kesepakatan
            if (request.EffectiveStart < agreement.EffectiveStart ||
                (agreement.EffectiveEnd.HasValue && request.EffectiveStart > agreement.EffectiveEnd.Value))
            {
                return MedicalFeeServiceResult<SharingRuleResponse>.Fail(
                    StatusCodes.Status422UnprocessableEntity,
                    "Tanggal awal berlakunya tarif baru berada di luar masa berlaku kesepakatan induk.",
                    "MDF_RULE_OUT_OF_BOUNDS");
            }

            // Aturan 3.6: Jumlah persentase seluruh peran tidak melebihi 100% pada hari mana pun di rentang aturan pengganti
            // (dari tanggal mulai baru sampai akhir aturan lama), bukan hanya pada tanggal mulai barunya.
            var exceeded = await FindPercentageExceededAsync(
                agreementId, oldRule.TariffId, oldRule.TariffCategoryId, oldRule.PayerKind, oldRule.InsuranceProviderId, oldRule.Id,
                request.SharingPercentage, request.EffectiveStart, oldRule.EffectiveEnd, ct);

            if (exceeded.HasValue)
            {
                return MedicalFeeServiceResult<SharingRuleResponse>.Fail(
                    StatusCodes.Status422UnprocessableEntity,
                    $"Jumlah persentase seluruh peran pada tanggal {exceeded.Value.Day:yyyy-MM-dd} ({exceeded.Value.Total:F2}%) melebihi batas 100%.",
                    "MDF_RULE_PERCENTAGE_EXCEEDED");
            }

            var newRuleId = Guid.NewGuid();
            var newRule = new MdfSharingRule
            {
                Id = newRuleId,
                AgreementId = agreementId,
                TariffId = oldRule.TariffId,
                TariffCategoryId = oldRule.TariffCategoryId,
                PayerKind = oldRule.PayerKind,
                InsuranceProviderId = oldRule.InsuranceProviderId,
                RoleId = oldRule.RoleId,
                SharingPercentage = request.SharingPercentage,
                EffectiveStart = request.EffectiveStart,
                EffectiveEnd = oldRule.EffectiveEnd,
                Notes = string.IsNullOrWhiteSpace(request.Reason) ? oldRule.Notes : request.Reason.Trim(),
                CreateDateTime = DateTime.UtcNow,
                CreateBy = actorUserId
            };

            // Tutup baris lama pada (EffectiveStart baru - 1 hari)
            oldRule.EffectiveEnd = request.EffectiveStart.AddDays(-1);
            oldRule.SupersededByRuleId = newRuleId;
            oldRule.UpdateDateTime = DateTime.UtcNow;
            oldRule.UpdateBy = actorUserId;

            agreement.RowVersion = Guid.NewGuid();
            agreement.UpdateDateTime = DateTime.UtcNow;
            agreement.UpdateBy = actorUserId;

            using var tx = await _dbContext.Database.BeginTransactionAsync(ct);
            try
            {
                _dbContext.MdfSharingRules.Add(newRule);
                await _dbContext.SaveChangesAsync(ct);
                await tx.CommitAsync(ct);
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync(ct);
                return MedicalFeeServiceResult<SharingRuleResponse>.Fail(
                    StatusCodes.Status500InternalServerError,
                    $"Gagal mengganti baris aturan tarif: {ex.Message}");
            }

            var createdRule = await _dbContext.MdfSharingRules
                .AsNoTracking()
                .Include(r => r.Role)
                .Include(r => r.Tariff)
                .Include(r => r.TariffCategory)
                .Include(r => r.InsuranceProvider)
                .FirstOrDefaultAsync(r => r.Id == newRuleId, ct);

            return MedicalFeeServiceResult<SharingRuleResponse>.Ok(
                MapToRuleResponse(createdRule!),
                "Baris aturan tarif berhasil digantikan dengan versi baru.");
        }

        /// <summary>
        /// Menghapus satu baris aturan tarif (soft delete) — DELETE /master-data/sharing-agreements/{id}/rules/{ruleId}.
        /// Baris riwayat yang sudah digantikan dan baris yang sudah dipakai perhitungan jasa atau tagihan ditolak.
        /// Bila yang dihapus adalah versi pengganti, versi sebelumnya dibuka kembali sehingga cakupannya tidak kosong.
        /// </summary>
        public async Task<MedicalFeeServiceResult<bool>> DeleteRuleAsync(
            Guid agreementId,
            Guid ruleId,
            Guid? expectedRowVersion,
            Guid actorUserId,
            CancellationToken ct = default)
        {
            var agreement = await _dbContext.MdfSharingAgreements
                .FirstOrDefaultAsync(x => x.Id == agreementId && !x.IsDelete, ct);

            if (agreement == null)
            {
                return MedicalFeeServiceResult<bool>.Fail(
                    StatusCodes.Status404NotFound,
                    "Kesepakatan tarif sharing tidak ditemukan atau sudah dihapus.");
            }

            if (agreement.Status == MdfSharingAgreementStatuses.Terminated || agreement.Status == MdfSharingAgreementStatuses.Expired)
            {
                return MedicalFeeServiceResult<bool>.Fail(
                    StatusCodes.Status422UnprocessableEntity,
                    $"Tidak dapat menghapus aturan pada kesepakatan berstatus {agreement.Status}.");
            }

            if (expectedRowVersion.HasValue && agreement.RowVersion != expectedRowVersion.Value)
            {
                return MedicalFeeServiceResult<bool>.Fail(
                    StatusCodes.Status409Conflict,
                    "Data kesepakatan telah diperbarui oleh pengguna lain.",
                    "MDF_ROWVERSION_MISMATCH");
            }

            var rule = await _dbContext.MdfSharingRules
                .FirstOrDefaultAsync(r => r.Id == ruleId && r.AgreementId == agreementId && !r.IsDelete, ct);

            if (rule == null)
            {
                return MedicalFeeServiceResult<bool>.Fail(
                    StatusCodes.Status404NotFound,
                    "Baris aturan tarif tidak ditemukan atau sudah dihapus.");
            }

            if (rule.SupersededByRuleId.HasValue)
            {
                return MedicalFeeServiceResult<bool>.Fail(
                    StatusCodes.Status422UnprocessableEntity,
                    "Baris aturan tarif ini sudah digantikan versi yang lebih baru dan disimpan sebagai riwayat, sehingga tidak dapat dihapus.",
                    "MDF_RULE_SUPERSEDED");
            }

            // Baris yang sudah menghasilkan angka jasa harus tetap ada agar setiap rupiah dapat ditelusuri.
            var isUsed =
                await _dbContext.MdfServiceFeeDetails.AnyAsync(d => d.SharingRuleId == ruleId && !d.IsDelete, ct) ||
                await _dbContext.BilInvoiceItems.AnyAsync(i => i.DoctorShareSharingRuleId == ruleId && !i.IsDelete, ct);

            if (isUsed)
            {
                return MedicalFeeServiceResult<bool>.Fail(
                    StatusCodes.Status422UnprocessableEntity,
                    "Baris aturan tarif ini sudah dipakai pada perhitungan jasa atau tagihan, sehingga tidak dapat dihapus. Gunakan Ganti Versi Tarif untuk mengubah persentasenya.",
                    "MDF_RULE_IN_USE");
            }

            var previousRule = await _dbContext.MdfSharingRules
                .FirstOrDefaultAsync(r => r.AgreementId == agreementId && r.SupersededByRuleId == ruleId && !r.IsDelete, ct);

            // Kesepakatan aktif tidak boleh kehilangan seluruh aturannya (syarat yang sama dengan aktivasi).
            if (previousRule == null && agreement.Status == MdfSharingAgreementStatuses.Active)
            {
                var hasOtherRule = await _dbContext.MdfSharingRules
                    .AnyAsync(r => r.AgreementId == agreementId && r.Id != ruleId && !r.IsDelete, ct);

                if (!hasOtherRule)
                {
                    return MedicalFeeServiceResult<bool>.Fail(
                        StatusCodes.Status422UnprocessableEntity,
                        "Kesepakatan aktif harus memiliki sekurang-kurangnya satu baris aturan tarif.",
                        "MDF_AGREEMENT_NO_RULES");
                }
            }

            var now = DateTime.UtcNow;

            if (previousRule != null)
            {
                // Versi sebelumnya kembali menutupi rentang baris yang dihapus; batas 100% diperiksa ulang pada rentang itu.
                var exceeded = await FindPercentageExceededAsync(
                    agreementId, previousRule.TariffId, previousRule.TariffCategoryId, previousRule.PayerKind, previousRule.InsuranceProviderId, previousRule.Id,
                    previousRule.SharingPercentage, rule.EffectiveStart, rule.EffectiveEnd, ct,
                    alsoExcludeRuleId: rule.Id);

                if (exceeded.HasValue)
                {
                    return MedicalFeeServiceResult<bool>.Fail(
                        StatusCodes.Status422UnprocessableEntity,
                        $"Versi sebelumnya tidak dapat diberlakukan kembali: jumlah persentase seluruh peran pada tanggal {exceeded.Value.Day:yyyy-MM-dd} menjadi {exceeded.Value.Total:F2}% (melebihi 100%).",
                        "MDF_RULE_PERCENTAGE_EXCEEDED");
                }

                // Saat digantikan, akhir berlaku versi lama dipindahkan ke baris pengganti; di sini dikembalikan.
                previousRule.EffectiveEnd = rule.EffectiveEnd;
                previousRule.SupersededByRuleId = null;
                previousRule.UpdateDateTime = now;
                previousRule.UpdateBy = actorUserId;
            }

            rule.IsDelete = true;
            rule.DeleteDateTime = now;
            rule.DeleteBy = actorUserId;

            agreement.RowVersion = Guid.NewGuid();
            agreement.UpdateDateTime = now;
            agreement.UpdateBy = actorUserId;

            await _dbContext.SaveChangesAsync(ct);

            return MedicalFeeServiceResult<bool>.Ok(
                true,
                previousRule != null
                    ? "Versi aturan tarif dihapus. Versi sebelumnya berlaku kembali."
                    : "Baris aturan tarif berhasil dihapus.");
        }

        /// <summary>
        /// Menghapus kesepakatan secara soft delete (hanya diperbolehkan bila status masih Draft).
        /// </summary>
        public async Task<MedicalFeeServiceResult<bool>> DeleteAsync(
            Guid id,
            Guid actorUserId,
            CancellationToken ct = default)
        {
            var entity = await _dbContext.MdfSharingAgreements
                .Include(x => x.SharingRules)
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete, ct);

            if (entity == null)
            {
                return MedicalFeeServiceResult<bool>.Fail(
                    StatusCodes.Status404NotFound,
                    "Kesepakatan tarif sharing tidak ditemukan atau sudah dihapus.");
            }

            if (entity.Status != MdfSharingAgreementStatuses.Draft)
            {
                return MedicalFeeServiceResult<bool>.Fail(
                    StatusCodes.Status422UnprocessableEntity,
                    $"Hanya kesepakatan berstatus Draft yang dapat dihapus. Status saat ini: {entity.Status}.");
            }

            var now = DateTime.UtcNow;
            entity.IsDelete = true;
            entity.DeleteDateTime = now;
            entity.DeleteBy = actorUserId;

            foreach (var rule in entity.SharingRules.Where(r => !r.IsDelete))
            {
                rule.IsDelete = true;
                rule.DeleteDateTime = now;
                rule.DeleteBy = actorUserId;
            }

            await _dbContext.SaveChangesAsync(ct);
            return MedicalFeeServiceResult<bool>.Ok(true, "Kesepakatan tarif sharing berhasil dihapus.");
        }

        // =====================================================================
        // Opsi penerima, opsi kontrak HR, dan pratinjau perhitungan (baca-saja)
        // =====================================================================

        private static readonly string[] NonSelectableContractStatuses = { "Ended", "Expired", "Terminated", "Cancelled" };

        /// <summary>
        /// Mencari penerima jasa untuk form kesepakatan berdasarkan jenis penerima, terpaginasi di sisi server.
        /// Id yang dikembalikan adalah MstDoctor.Id (Doctor) atau MstWorkforceProfile.Id (Workforce) — identitas yang sama dengan
        /// MdfSharingAgreement.PayeeReferenceId, sehingga dokter dan tenaga kerja tidak tertukar. Profil tenaga kerja milik dokter
        /// tidak ditawarkan pada jenis Workforce karena pelaksana dokter selalu dicocokkan sebagai Doctor.
        /// </summary>
        public async Task<PagedResult<SharingPayeeOptionResponse>> GetPayeeOptionsAsync(
            string payeeType,
            SharingPayeeOptionQuery query,
            MedicalFeeActorContext? actorContext = null,
            CancellationToken ct = default)
        {
            var pageNumber = query.PageNumber < 1 ? 1 : query.PageNumber;
            var pageSize = query.PageSize < 1 ? 25 : (query.PageSize > 100 ? 100 : query.PageSize);

            var empty = new PagedResult<SharingPayeeOptionResponse>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalData = 0,
                TotalPage = 0,
                Items = new List<SharingPayeeOptionResponse>()
            };

            // Pembatasan data lapis service: tenaga medis hanya melihat dirinya sendiri (MF-DEC-010).
            Guid? onlyPayeeId = null;
            if (MedicalFeeDataRestrictionPolicy.ApplyListFilter(actorContext, ref onlyPayeeId, out bool shouldReturnEmpty))
            {
                if (shouldReturnEmpty) return empty;
                if (!string.Equals(actorContext?.RestrictedPayeeType, payeeType, StringComparison.Ordinal)) return empty;
            }

            var keyword = string.IsNullOrWhiteSpace(query.Search) ? null : query.Search.Trim().ToLower();
            List<SharingPayeeOptionResponse> items;
            int total;

            if (payeeType == MdfPayeeTypes.Doctor)
            {
                var q = _dbContext.MstDoctors.AsNoTracking().Where(d => !d.IsDelete && d.IsActive);
                if (onlyPayeeId.HasValue) q = q.Where(d => d.Id == onlyPayeeId.Value);
                if (keyword != null)
                {
                    q = q.Where(d => d.FullName.ToLower().Contains(keyword) || d.DoctorCode.ToLower().Contains(keyword));
                }

                total = await q.CountAsync(ct);
                items = await q
                    .OrderBy(d => d.FullName).ThenBy(d => d.Id)
                    .Skip((pageNumber - 1) * pageSize).Take(pageSize)
                    .Select(d => new SharingPayeeOptionResponse
                    {
                        Id = d.Id,
                        PayeeType = MdfPayeeTypes.Doctor,
                        Code = d.DoctorCode,
                        Name = d.FullName
                    })
                    .ToListAsync(ct);
            }
            else
            {
                var q = _dbContext.MstWorkforceProfiles.AsNoTracking()
                    .Where(w => !w.IsDelete && w.IsActive &&
                                !_dbContext.MstDoctors.Any(d => !d.IsDelete && d.WorkforceProfileId == w.Id));
                if (onlyPayeeId.HasValue) q = q.Where(w => w.Id == onlyPayeeId.Value);
                if (keyword != null)
                {
                    q = q.Where(w => w.DisplayName.ToLower().Contains(keyword) || w.ProfileCode.ToLower().Contains(keyword));
                }

                total = await q.CountAsync(ct);
                items = await q
                    .OrderBy(w => w.DisplayName).ThenBy(w => w.Id)
                    .Skip((pageNumber - 1) * pageSize).Take(pageSize)
                    .Select(w => new SharingPayeeOptionResponse
                    {
                        Id = w.Id,
                        PayeeType = MdfPayeeTypes.Workforce,
                        Code = w.ProfileCode,
                        Name = w.DisplayName
                    })
                    .ToListAsync(ct);
            }

            return new PagedResult<SharingPayeeOptionResponse>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalData = total,
                TotalPage = (int)Math.Ceiling(total / (double)pageSize),
                Items = items
            };
        }

        /// <summary>
        /// Mengambil riwayat kontrak HR milik penerima terpilih. Kontrak dokter dicari lewat MstDoctor.WorkforceProfileId, kontrak
        /// tenaga kerja lewat MstWorkforceProfile.Id — sama dengan pemeriksaan pemilik kontrak pada <see cref="CreateAsync"/>.
        /// Kontrak milik penerima lain tidak pernah muncul. Pemeriksaan di CreateAsync tetap menjadi penegak akhir.
        /// </summary>
        public async Task<List<SharingContractOptionResponse>> GetContractOptionsAsync(
            string payeeType,
            Guid payeeReferenceId,
            MedicalFeeActorContext? actorContext = null,
            CancellationToken ct = default)
        {
            Guid? requested = payeeReferenceId;
            if (MedicalFeeDataRestrictionPolicy.ApplyListFilter(actorContext, ref requested, out bool shouldReturnEmpty) && shouldReturnEmpty)
            {
                return new List<SharingContractOptionResponse>();
            }

            Guid? workforceProfileId = payeeType == MdfPayeeTypes.Doctor
                ? await _dbContext.MstDoctors.AsNoTracking()
                    .Where(d => d.Id == payeeReferenceId && !d.IsDelete)
                    .Select(d => (Guid?)d.WorkforceProfileId)
                    .FirstOrDefaultAsync(ct)
                : await _dbContext.MstWorkforceProfiles.AsNoTracking()
                    .Where(w => w.Id == payeeReferenceId && !w.IsDelete)
                    .Select(w => (Guid?)w.Id)
                    .FirstOrDefaultAsync(ct);

            if (!workforceProfileId.HasValue) return new List<SharingContractOptionResponse>();

            var rows = await _dbContext.WfpContractHistories.AsNoTracking()
                .Where(c => !c.IsDelete && c.WorkforceProfileId == workforceProfileId.Value)
                .OrderByDescending(c => c.StartDate).ThenByDescending(c => c.RenewalSequence)
                .Take(100)
                .Select(c => new
                {
                    c.Id,
                    c.ContractNumber,
                    c.ContractStatus,
                    c.HistoryType,
                    c.StartDate,
                    c.EndDate,
                    c.IsCurrent
                })
                .ToListAsync(ct);

            return rows.Select(c =>
            {
                var start = DateOnly.FromDateTime(c.StartDate);
                DateOnly? end = c.EndDate.HasValue ? DateOnly.FromDateTime(c.EndDate.Value) : null;
                var selectable = !NonSelectableContractStatuses.Contains(c.ContractStatus);

                return new SharingContractOptionResponse
                {
                    Id = c.Id,
                    ContractNumber = c.ContractNumber,
                    ContractStatus = c.ContractStatus,
                    HistoryType = c.HistoryType,
                    StartDate = start,
                    EndDate = end,
                    IsCurrent = c.IsCurrent,
                    IsSelectable = selectable,
                    UnselectableReason = selectable ? null : $"Kontrak berstatus '{c.ContractStatus}' tidak lagi berlaku.",
                    Label = $"{c.ContractNumber} · {start:yyyy-MM-dd} s.d. {(end.HasValue ? end.Value.ToString("yyyy-MM-dd") : "berjalan")} · {c.ContractStatus}"
                };
            }).ToList();
        }

        /// <summary>
        /// Pratinjau jasa (simulasi BACA-SAJA). Memakai langkah yang sama dengan <see cref="MedicalFeeDoctorShareResolver"/>
        /// (kesepakatan Active pada tanggal layanan → masa berlaku kontrak → kategori tarif → <see cref="MedicalFeeSharingRuleMatcher"/>)
        /// dan rumus kalkulasi yang sama: Round(BaseAmount × SharingPercentage / 100, 2, AwayFromZero).
        /// Tidak menulis apa pun ke database: bukan MdfServiceFee, bukan MdfServiceFeeDetail, bukan handoff Finance, bukan input Payroll.
        /// </summary>
        public async Task<SharingRulePreviewResponse> PreviewAsync(
            string payeeType,
            SharingRulePreviewQuery query,
            DateOnly serviceDate,
            MedicalFeeActorContext? actorContext = null,
            CancellationToken ct = default)
        {
            var response = new SharingRulePreviewResponse
            {
                ServiceDate = serviceDate,
                BaseAmount = query.BaseAmount
            };

            // Tenaga medis yang dibatasi tidak boleh mensimulasikan penerima lain (tanpa membocorkan keberadaannya).
            Guid? requested = query.PayeeReferenceId;
            if (MedicalFeeDataRestrictionPolicy.ApplyListFilter(actorContext, ref requested, out bool shouldReturnEmpty) && shouldReturnEmpty)
            {
                response.OutcomeCode = "AGREEMENT_MISSING";
                response.Message = "Tidak ada kesepakatan tarif Active untuk penerima ini pada tanggal layanan.";
                return response;
            }

            var role = await _dbContext.MstMedicalFeeRoles.AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == query.RoleId && !r.IsDelete, ct);
            if (role == null || !role.IsActive)
            {
                response.OutcomeCode = "ROLE_UNMAPPED";
                response.Message = "Peran pelaksana tidak ditemukan atau tidak aktif.";
                return response;
            }
            response.RoleCode = role.RoleCode;
            response.RoleName = role.RoleName;

            var tariff = await _dbContext.MstTariffs.AsNoTracking()
                .Where(t => t.Id == query.TariffId && !t.IsDelete)
                .Select(t => new { t.TariffCode, t.TariffName, t.TariffCategoryId })
                .FirstOrDefaultAsync(ct);
            if (tariff == null)
            {
                response.OutcomeCode = "TARIFF_NOT_FOUND";
                response.Message = "Tarif/tindakan yang dipilih tidak ditemukan.";
                return response;
            }
            response.TariffCode = tariff.TariffCode;
            response.TariffName = tariff.TariffName;
            response.TariffCategoryId = tariff.TariffCategoryId;

            var agreement = await _dbContext.MdfSharingAgreements
                .AsNoTracking()
                .Include(a => a.SharingRules.Where(sr => !sr.IsDelete &&
                                                         sr.RoleId == role.Id &&
                                                         sr.EffectiveStart <= serviceDate &&
                                                         (sr.EffectiveEnd == null || sr.EffectiveEnd >= serviceDate)))
                .Include(a => a.SourceContractHistory)
                .FirstOrDefaultAsync(a => !a.IsDelete &&
                                          a.PayeeType == payeeType &&
                                          a.PayeeReferenceId == query.PayeeReferenceId &&
                                          a.Status == MdfSharingAgreementStatuses.Active &&
                                          a.EffectiveStart <= serviceDate &&
                                          (a.EffectiveEnd == null || a.EffectiveEnd >= serviceDate), ct);

            if (agreement == null)
            {
                response.OutcomeCode = "AGREEMENT_MISSING";
                response.Message = $"Tidak ada kesepakatan tarif berstatus Active untuk penerima ini yang berlaku pada {serviceDate:yyyy-MM-dd}.";
                return response;
            }

            response.AgreementId = agreement.Id;
            response.AgreementNumber = agreement.AgreementNumber;

            var contract = agreement.SourceContractHistory;
            if (contract != null)
            {
                response.ContractHistoryId = contract.Id;
                response.ContractNumber = contract.ContractNumber;
                response.ContractStatus = contract.ContractStatus;
                response.ContractEndDate = contract.EndDate.HasValue ? DateOnly.FromDateTime(contract.EndDate.Value) : null;

                if (contract.EndDate.HasValue && serviceDate > DateOnly.FromDateTime(contract.EndDate.Value))
                {
                    response.OutcomeCode = "CONTRACT_EXPIRED";
                    response.Message = $"Kontrak HR {contract.ContractNumber} telah berakhir sebelum tanggal layanan {serviceDate:yyyy-MM-dd}.";
                    return response;
                }
            }

            var (previewPayerKind, previewInsuranceProviderId) = NormalizePayerScope(query.PayerKind, query.InsuranceProviderId);

            var match = _ruleMatcher.MatchRule(
                agreement.SharingRules,
                role.Id,
                serviceDate,
                query.TariffId,
                tariff.TariffCategoryId,
                role.RoleCode,
                agreementNumber: agreement.AgreementNumber,
                payerKind: previewPayerKind,
                insuranceProviderId: previewInsuranceProviderId);

            if (match.Status == MedicalFeeSharingRuleMatchStatus.NoRule)
            {
                response.OutcomeCode = "RULE_MISSING";
                response.Message = match.Message ?? "Tidak ditemukan aturan tarif yang berlaku.";
                return response;
            }

            if (match.Status == MedicalFeeSharingRuleMatchStatus.Overlap)
            {
                response.OutcomeCode = "MDF_RULE_OVERLAP";
                response.Message = match.Message ?? "Ditemukan aturan tarif yang bertabrakan.";
                return response;
            }

            var rule = match.Rule!;
            response.OutcomeCode = "MATCHED";
            response.Message = "Aturan tarif ditemukan. Nominal di bawah hanya estimasi, bukan hasil jasa final.";
            response.RuleId = rule.Id;
            response.RuleScope = rule.TariffId.HasValue && rule.TariffId == query.TariffId ? "TARIFF"
                : rule.TariffCategoryId.HasValue ? "CATEGORY"
                : "ROLE_DEFAULT";
            response.RulePayerScope = rule.InsuranceProviderId.HasValue
                ? "INSURANCE_PROVIDER"
                : (MdfSharingPayerKinds.Normalize(rule.PayerKind) ?? "ALL");
            response.SharingPercentage = rule.SharingPercentage;
            response.RuleEffectiveStart = rule.EffectiveStart;
            response.RuleEffectiveEnd = rule.EffectiveEnd;
            response.EstimatedAmount = Math.Round(query.BaseAmount * rule.SharingPercentage / 100.00m, 2, MidpointRounding.AwayFromZero);
            return response;
        }

        // =====================================================================
        // Internal Validation Helpers
        // =====================================================================

        private async Task<(bool Success, int StatusCode, string Message, string? ErrorCode)> ValidateRuleAsync(
            Guid agreementId,
            Guid? tariffId,
            Guid? tariffCategoryId,
            string? payerKind,
            Guid? insuranceProviderId,
            Guid roleId,
            decimal sharingPercentage,
            DateOnly effectiveStart,
            DateOnly? effectiveEnd,
            DateOnly agreementStart,
            DateOnly? agreementEnd,
            Guid? excludeRuleId,
            CancellationToken ct)
        {
            // Aturan 3.1: Persentase antara 0 dan 100
            if (sharingPercentage < 0.00m || sharingPercentage > 100.00m)
            {
                return (false, StatusCodes.Status400BadRequest, "Persentase tarif sharing harus berada di antara 0.00 dan 100.00.", null);
            }

            if (effectiveEnd.HasValue && effectiveEnd.Value < effectiveStart)
            {
                return (false, StatusCodes.Status400BadRequest, "Tanggal akhir aturan tidak boleh mendahului tanggal awal.", null);
            }

            // Aturan 3.2: Peran wajib ada dan aktif
            var role = await _dbContext.MstMedicalFeeRoles
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == roleId && !x.IsDelete, ct);

            if (role == null)
            {
                return (false, StatusCodes.Status404NotFound, "Peran pelaksana jasa medis tidak ditemukan.", null);
            }

            if (!role.IsActive)
            {
                return (false, StatusCodes.Status422UnprocessableEntity, $"Peran '{role.RoleCode}' sedang tidak aktif dan tidak dapat dipilih pada aturan baru.", "MDF_ROLE_INACTIVE");
            }

            // Aturan 3.3: Tarif jika diisi harus ada
            if (tariffId.HasValue)
            {
                var tariffExists = await _dbContext.MstTariffs
                    .AnyAsync(t => t.Id == tariffId.Value && !t.IsDelete, ct);

                if (!tariffExists)
                {
                    return (false, StatusCodes.Status400BadRequest, "Tarif tindakan yang dipilih tidak ditemukan.", null);
                }
            }

            // Aturan 3.4: Kategori tarif jika diisi harus ada
            if (tariffCategoryId.HasValue)
            {
                var categoryExists = await _dbContext.MstTariffCategories
                    .AnyAsync(c => c.Id == tariffCategoryId.Value && !c.IsDelete, ct);

                if (!categoryExists)
                {
                    return (false, StatusCodes.Status400BadRequest, "Kategori tarif yang dipilih tidak ditemukan.", null);
                }
            }

            // Aturan 3.10: Jenis penjamin dikenal; perusahaan asuransi hanya untuk jenis INSURANCE dan harus ada
            if (payerKind != null && !MdfSharingPayerKinds.All.Contains(payerKind))
            {
                return (false, StatusCodes.Status400BadRequest, "Jenis penjamin tidak dikenal. Pilih Pasien Umum (Tunai), Asuransi, atau Perusahaan Penjamin.", "MDF_RULE_PAYER_KIND_INVALID");
            }

            if (insuranceProviderId.HasValue)
            {
                if (payerKind != MdfSharingPayerKinds.Insurance)
                {
                    return (false, StatusCodes.Status400BadRequest, "Perusahaan asuransi hanya dapat dipilih bila jenis penjamin adalah Asuransi.", "MDF_RULE_PAYER_KIND_INVALID");
                }

                var providerExists = await _dbContext.MstInsuranceProviders
                    .AnyAsync(p => p.Id == insuranceProviderId.Value && !p.IsDelete, ct);

                if (!providerExists)
                {
                    return (false, StatusCodes.Status400BadRequest, "Perusahaan asuransi yang dipilih tidak ditemukan.", "MDF_RULE_INSURER_NOT_FOUND");
                }
            }

            // Aturan 3.9: Masa berlaku aturan harus berada di dalam masa berlaku kesepakatan
            if (effectiveStart < agreementStart ||
                (agreementEnd.HasValue && (effectiveStart > agreementEnd.Value || (effectiveEnd.HasValue && effectiveEnd.Value > agreementEnd.Value))))
            {
                return (false, StatusCodes.Status422UnprocessableEntity, "Masa berlaku baris aturan tarif harus berada di dalam masa berlaku kesepakatan induknya.", "MDF_RULE_OUT_OF_BOUNDS");
            }

            // Aturan 3.5: Dua baris lingkup dan peran sama tidak boleh tumpang-tindih
            var hasOverlap = await _dbContext.MdfSharingRules.AnyAsync(r =>
                r.AgreementId == agreementId &&
                !r.IsDelete &&
                (excludeRuleId == null || r.Id != excludeRuleId.Value) &&
                r.RoleId == roleId &&
                r.TariffId == tariffId &&
                r.TariffCategoryId == tariffCategoryId &&
                r.PayerKind == payerKind &&
                r.InsuranceProviderId == insuranceProviderId &&
                (effectiveEnd == null || r.EffectiveStart <= effectiveEnd.Value) &&
                (r.EffectiveEnd == null || r.EffectiveEnd.Value >= effectiveStart), ct);

            if (hasOverlap)
            {
                return (false, StatusCodes.Status422UnprocessableEntity, "Terdapat baris aturan tarif lain dengan lingkup, penjamin, dan peran yang sama yang masa berlakunya tumpang-tindih.", "MDF_RULE_OVERLAP");
            }

            // Aturan 3.6: Jumlah persentase seluruh peran pada satu lingkup tidak melebihi 100% pada hari mana pun di dalam
            // masa berlaku aturan ini. Sebelumnya hanya tanggal mulai aturan baru yang diperiksa, sehingga aturan peran lain yang
            // baru mulai SESUDAH tanggal itu (tetapi masih di dalam rentang aturan baru) lolos dan jumlahnya dapat melebihi 100%.
            var exceeded = await FindPercentageExceededAsync(
                agreementId, tariffId, tariffCategoryId, payerKind, insuranceProviderId, excludeRuleId, sharingPercentage, effectiveStart, effectiveEnd, ct);

            if (exceeded.HasValue)
            {
                return (false, StatusCodes.Status422UnprocessableEntity, $"Jumlah persentase seluruh peran pada lingkup ini per {exceeded.Value.Day:yyyy-MM-dd} ({exceeded.Value.Total:F2}%) melebihi batas 100%.", "MDF_RULE_PERCENTAGE_EXCEEDED");
            }

            return (true, StatusCodes.Status200OK, string.Empty, null);
        }

        /// <summary>
        /// Mencari hari pertama pada masa berlaku sebuah aturan di mana jumlah persentase seluruh peran pada lingkup yang sama
        /// (TariffId + TariffCategoryId + penjamin identik) melebihi 100%. Jumlah hanya berubah pada tanggal mulai aturan itu atau pada tanggal
        /// mulai tiap aturan lain di dalam rentangnya, sehingga hanya titik-titik itu yang diperiksa. Mengembalikan null bila aman.
        /// Dipakai bersama oleh penambahan aturan dan penggantian versi agar keduanya tidak menyimpang.
        /// </summary>
        private async Task<(DateOnly Day, decimal Total)?> FindPercentageExceededAsync(
            Guid agreementId,
            Guid? tariffId,
            Guid? tariffCategoryId,
            string? payerKind,
            Guid? insuranceProviderId,
            Guid? excludeRuleId,
            decimal sharingPercentage,
            DateOnly effectiveStart,
            DateOnly? effectiveEnd,
            CancellationToken ct,
            Guid? alsoExcludeRuleId = null)
        {
            var scopeRules = await _dbContext.MdfSharingRules
                .AsNoTracking()
                .Where(r =>
                    r.AgreementId == agreementId &&
                    !r.IsDelete &&
                    (excludeRuleId == null || r.Id != excludeRuleId.Value) &&
                    (alsoExcludeRuleId == null || r.Id != alsoExcludeRuleId.Value) &&
                    r.TariffId == tariffId &&
                    r.TariffCategoryId == tariffCategoryId &&
                    r.PayerKind == payerKind &&
                    r.InsuranceProviderId == insuranceProviderId &&
                    (effectiveEnd == null || r.EffectiveStart <= effectiveEnd.Value) &&
                    (r.EffectiveEnd == null || r.EffectiveEnd.Value >= effectiveStart))
                .Select(r => new { r.SharingPercentage, r.EffectiveStart, r.EffectiveEnd })
                .ToListAsync(ct);

            return FindExceededDay(
                scopeRules.Select(r => (r.SharingPercentage, r.EffectiveStart, r.EffectiveEnd)).ToList(),
                sharingPercentage,
                effectiveStart);
        }

        // Hari pertama ketika jumlah persentase melebihi 100%. Jumlahnya hanya naik pada tanggal mulai sebuah aturan, jadi
        // cukup tanggal mulai aturan yang diperiksa dan tanggal mulai aturan lain sesudahnya. `others` sudah disaring ke
        // aturan selingkup yang masa berlakunya beririsan.
        private static (DateOnly Day, decimal Total)? FindExceededDay(
            IReadOnlyCollection<(decimal SharingPercentage, DateOnly EffectiveStart, DateOnly? EffectiveEnd)> others,
            decimal sharingPercentage,
            DateOnly effectiveStart)
        {
            var checkpoints = new List<DateOnly> { effectiveStart };
            checkpoints.AddRange(others.Where(r => r.EffectiveStart > effectiveStart).Select(r => r.EffectiveStart));

            foreach (var day in checkpoints.Distinct().OrderBy(d => d))
            {
                var existingSum = others
                    .Where(r => r.EffectiveStart <= day && (r.EffectiveEnd == null || r.EffectiveEnd.Value >= day))
                    .Sum(r => r.SharingPercentage);

                if (existingSum + sharingPercentage > 100.00m)
                {
                    return (day, existingSum + sharingPercentage);
                }
            }

            return null;
        }

        private static SharingRuleResponse MapToRuleResponse(MdfSharingRule r)
        {
            return new SharingRuleResponse
            {
                Id = r.Id,
                AgreementId = r.AgreementId,
                TariffId = r.TariffId,
                TariffCode = r.Tariff?.TariffCode,
                TariffName = r.Tariff?.TariffName,
                TariffCategoryId = r.TariffCategoryId,
                TariffCategoryName = r.TariffCategory?.TariffCategoryName,
                PayerKind = r.PayerKind,
                InsuranceProviderId = r.InsuranceProviderId,
                InsuranceProviderName = r.InsuranceProvider?.InsuranceProviderName,
                RoleId = r.RoleId,
                RoleCode = r.Role?.RoleCode ?? string.Empty,
                RoleName = r.Role?.RoleName ?? string.Empty,
                SharingPercentage = r.SharingPercentage,
                EffectiveStart = r.EffectiveStart,
                EffectiveEnd = r.EffectiveEnd,
                SupersededByRuleId = r.SupersededByRuleId,
                Notes = r.Notes
            };
        }

        /// <summary>
        /// Merapikan isian penjamin: jenis dinormalkan ke huruf besar; memilih perusahaan asuransi tanpa jenis dianggap
        /// jenis Asuransi. Nilai yang tidak sah dibiarkan apa adanya agar ditolak oleh <see cref="ValidateRuleAsync"/>.
        /// </summary>
        private static (string? PayerKind, Guid? InsuranceProviderId) NormalizePayerScope(string? payerKind, Guid? insuranceProviderId)
        {
            var kind = MdfSharingPayerKinds.Normalize(payerKind);
            if (insuranceProviderId == Guid.Empty) insuranceProviderId = null;
            if (kind == null && insuranceProviderId.HasValue) kind = MdfSharingPayerKinds.Insurance;
            return (kind, insuranceProviderId);
        }
    }
}
