using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Constants;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Constants;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Enums;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Models;
using QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Constants;
using QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Services;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services
{
    /// <summary>
    /// Layanan bisnis pengelolaan batch formasi awal rumah sakit (BE-HRD-033).
    /// Memenuhi HRD-DEC-070, HRD-DEC-064 (T10), FR-HRD-101, VR-WFP-11 s.d. VR-WFP-14, NFR-011, dan NFR-012.
    /// </summary>
    public sealed class HrdInitialFormationBatchService : IHrdInitialFormationBatchService
    {
        private static readonly HashSet<string> AllowedFileExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".pdf", ".jpg", ".jpeg", ".png"
        };

        private static readonly HashSet<string> AllowedImportExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".xlsx"
        };

        private const long MaxFileSizeBytes = 10 * 1024 * 1024; // 10 MB (VR-WFP-14)
        private const long MaxUncompressedImportBytes = 50 * 1024 * 1024; // 50 MB anti zip-bomb
        private const int MaxImportDataRows = 1000;
        private const string SampleRowMarker = "[CONTOH - JANGAN DIIMPOR]";

        private readonly ApplicationDbContext _dbContext;
        private readonly NumberSeriesAllocator _numberAllocator;
        private readonly IHrdWorkforcePlanningWorkflowIntegrationService _workflowIntegrationService;
        private readonly ILogger<HrdInitialFormationBatchService> _logger;

        public HrdInitialFormationBatchService(
            ApplicationDbContext dbContext,
            NumberSeriesAllocator numberAllocator,
            IHrdWorkforcePlanningWorkflowIntegrationService workflowIntegrationService,
            ILogger<HrdInitialFormationBatchService> logger)
        {
            _dbContext = dbContext;
            _numberAllocator = numberAllocator;
            _workflowIntegrationService = workflowIntegrationService;
            _logger = logger;
        }

        public byte[] GenerateTemplate()
        {
            return BuildTemplateWorkbook(
                Array.Empty<TemplateUnitOption>(),
                Array.Empty<TemplatePositionOption>(),
                null);
        }

        public async Task<byte[]> GenerateTemplateAsync(
            Guid? hospitalSiteId,
            Guid currentUserId,
            CancellationToken cancellationToken = default)
        {
            var scopedUnitIds = await GetScopedOrganizationUnitIdsAsync(currentUserId, cancellationToken);

            var unitQuery = _dbContext.MstOrganizationUnits
                .AsNoTracking()
                .Include(u => u.HospitalSite)
                .Where(u => !u.IsDelete && u.IsActive);

            if (hospitalSiteId.HasValue && hospitalSiteId.Value != Guid.Empty)
            {
                unitQuery = unitQuery.Where(u => !u.HospitalSiteId.HasValue || u.HospitalSiteId.Value == hospitalSiteId.Value);
            }

            if (scopedUnitIds != null)
            {
                unitQuery = unitQuery.Where(u => scopedUnitIds.Contains(u.Id));
            }

            var rawUnits = await unitQuery
                .OrderBy(u => u.UnitCode)
                .ThenBy(u => u.UnitName)
                .Select(u => new
                {
                    u.Id,
                    u.UnitCode,
                    u.UnitName,
                    u.UnitType,
                    SiteName = u.HospitalSite != null ? u.HospitalSite.SiteName : null
                })
                .ToListAsync(cancellationToken);

            var duplicateUnitPairs = rawUnits
                .GroupBy(u => $"{u.UnitCode.Trim()}|{u.UnitName.Trim()}", StringComparer.OrdinalIgnoreCase)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            var unitOptions = rawUnits.Select(u =>
            {
                var key = $"{u.UnitCode.Trim()}|{u.UnitName.Trim()}";
                var baseLabel = $"{u.UnitCode.Trim()} — {u.UnitName.Trim()}";
                var label = duplicateUnitPairs.Contains(key) && !string.IsNullOrWhiteSpace(u.SiteName)
                    ? $"{baseLabel} ({u.SiteName.Trim()})"
                    : baseLabel;

                return new TemplateUnitOption(u.Id, u.UnitCode.Trim(), u.UnitName.Trim(), u.UnitType, u.SiteName, label);
            }).ToList();

            var rawPositions = await _dbContext.MstPositions
                .AsNoTracking()
                .Include(p => p.Department)
                .Where(p => !p.IsDelete && p.IsActive)
                .OrderBy(p => p.PositionCode)
                .ThenBy(p => p.PositionName)
                .Select(p => new
                {
                    p.Id,
                    p.PositionCode,
                    p.PositionName,
                    DepartmentName = p.Department != null ? p.Department.DepartmentName : null
                })
                .ToListAsync(cancellationToken);

            var duplicatePosPairs = rawPositions
                .GroupBy(p => $"{p.PositionCode.Trim()}|{p.PositionName.Trim()}", StringComparer.OrdinalIgnoreCase)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            var positionOptions = rawPositions.Select(p =>
            {
                var key = $"{p.PositionCode.Trim()}|{p.PositionName.Trim()}";
                var baseLabel = $"{p.PositionCode.Trim()} — {p.PositionName.Trim()}";
                var label = duplicatePosPairs.Contains(key) && !string.IsNullOrWhiteSpace(p.DepartmentName)
                    ? $"{baseLabel} ({p.DepartmentName.Trim()})"
                    : baseLabel;

                return new TemplatePositionOption(p.Id, p.PositionCode.Trim(), p.PositionName.Trim(), p.DepartmentName, label);
            }).ToList();

            string? siteName = null;
            if (hospitalSiteId.HasValue && hospitalSiteId.Value != Guid.Empty)
            {
                siteName = await _dbContext.MstHospitalSites.AsNoTracking()
                    .Where(s => s.Id == hospitalSiteId.Value && !s.IsDelete)
                    .Select(s => s.SiteName)
                    .FirstOrDefaultAsync(cancellationToken);
            }

            return BuildTemplateWorkbook(unitOptions, positionOptions, siteName);
        }

        public async Task<WorkforcePlanningResult<InitialFormationBatchImportPreviewResponse>> PreviewImportAsync(
            IFormFile file,
            Guid? hospitalSiteId,
            Guid? batchId,
            Guid currentUserId,
            CancellationToken cancellationToken = default)
        {
            if (file == null || file.Length == 0)
            {
                return WorkforcePlanningResult<InitialFormationBatchImportPreviewResponse>.Fail(
                    StatusCodes.Status400BadRequest,
                    "Berkas Excel wajib dipilih dan tidak boleh kosong.");
            }

            var extension = Path.GetExtension(file.FileName);
            if (string.IsNullOrWhiteSpace(extension) || !AllowedImportExtensions.Contains(extension))
            {
                return WorkforcePlanningResult<InitialFormationBatchImportPreviewResponse>.Fail(
                    StatusCodes.Status400BadRequest,
                    "Format berkas impor harus berakhiran .xlsx.");
            }

            if (file.Length > MaxFileSizeBytes)
            {
                return WorkforcePlanningResult<InitialFormationBatchImportPreviewResponse>.Fail(
                    StatusCodes.Status400BadRequest,
                    "Ukuran berkas Excel melebihi batas maksimal 10 MB.");
            }

            Guid? effectiveHospitalSiteId = hospitalSiteId.HasValue && hospitalSiteId.Value != Guid.Empty
                ? hospitalSiteId.Value
                : null;

            if (batchId.HasValue && batchId.Value != Guid.Empty)
            {
                var batch = await _dbContext.HrdInitialFormationBatches
                    .AsNoTracking()
                    .FirstOrDefaultAsync(b => b.Id == batchId.Value && !b.IsDelete, cancellationToken);

                if (batch == null)
                {
                    return WorkforcePlanningResult<InitialFormationBatchImportPreviewResponse>.Fail(
                        StatusCodes.Status404NotFound,
                        "Batch formasi awal tidak ditemukan.");
                }

                if (batch.BatchStatus != InitialFormationBatchStatus.Draft &&
                    batch.BatchStatus != InitialFormationBatchStatus.Returned)
                {
                    return WorkforcePlanningResult<InitialFormationBatchImportPreviewResponse>.Fail(
                        StatusCodes.Status400BadRequest,
                        $"Batch berstatus {batch.BatchStatus} tidak dapat diimpor ulang.");
                }

                if (effectiveHospitalSiteId.HasValue && effectiveHospitalSiteId.Value != batch.HospitalSiteId)
                {
                    return WorkforcePlanningResult<InitialFormationBatchImportPreviewResponse>.Fail(
                        StatusCodes.Status400BadRequest,
                        "Rumah sakit pada parameter impor tidak sesuai dengan rumah sakit batch tujuan.");
                }

                effectiveHospitalSiteId = batch.HospitalSiteId;
            }

            using var memoryStream = new MemoryStream();
            await file.CopyToAsync(memoryStream, cancellationToken);
            memoryStream.Position = 0;

            var securityError = ValidateWorkbookZipSecurity(memoryStream);
            if (securityError != null)
            {
                return WorkforcePlanningResult<InitialFormationBatchImportPreviewResponse>.Fail(
                    StatusCodes.Status400BadRequest,
                    securityError);
            }

            memoryStream.Position = 0;
            XLWorkbook workbook;
            try
            {
                workbook = new XLWorkbook(memoryStream);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Gagal membaca berkas Excel impor batch formasi awal.");
                return WorkforcePlanningResult<InitialFormationBatchImportPreviewResponse>.Fail(
                    StatusCodes.Status400BadRequest,
                    "Berkas Excel tidak dapat dibaca. Pastikan Anda mengunggah berkas .xlsx yang valid sesuai template.");
            }

            using (workbook)
            {
                var worksheet = ResolveImportDataWorksheet(workbook);
                if (worksheet == null)
                {
                    return WorkforcePlanningResult<InitialFormationBatchImportPreviewResponse>.Fail(
                        StatusCodes.Status400BadRequest,
                        "Header berkas Excel tidak dikenali. Gunakan template resmi 'Template_Formasi_Awal.xlsx' dengan kolom Unit Organisasi, Jabatan, Jumlah Formasi, dan Tanggal Mulai Berlaku.");
                }

                var lastRowNumber = worksheet.LastRowUsed()?.RowNumber() ?? 1;
                if (lastRowNumber - 1 > MaxImportDataRows)
                {
                    return WorkforcePlanningResult<InitialFormationBatchImportPreviewResponse>.Fail(
                        StatusCodes.Status400BadRequest,
                        $"Jumlah baris melebihi batas maksimal {MaxImportDataRows} baris per unggahan.");
                }

                var lookupContext = await BuildImportLookupContextAsync(currentUserId, cancellationToken);
                var candidates = new List<ParsedImportCandidate>();
                var errors = new List<InitialFormationBatchImportRowErrorResponse>();
                var skippedSampleRowCount = 0;
                var totalDataRows = 0;

                for (var rowNumber = 2; rowNumber <= lastRowNumber; rowNumber++)
                {
                    var unitCell = worksheet.Cell(rowNumber, 1);
                    var posCell = worksheet.Cell(rowNumber, 2);
                    var qtyCell = worksheet.Cell(rowNumber, 3);
                    var dateCell = worksheet.Cell(rowNumber, 4);

                    var rawUnit = ReadRawExcelCell(unitCell);
                    var rawPos = ReadRawExcelCell(posCell);
                    var rawQty = ReadRawExcelCell(qtyCell);
                    var rawDate = ReadRawExcelCell(dateCell);

                    if (string.IsNullOrWhiteSpace(rawUnit) &&
                        string.IsNullOrWhiteSpace(rawPos) &&
                        string.IsNullOrWhiteSpace(rawQty) &&
                        string.IsNullOrWhiteSpace(rawDate))
                    {
                        continue;
                    }

                    if (IsSampleImportRow(rawUnit, rawPos))
                    {
                        skippedSampleRowCount++;
                        continue;
                    }

                    totalDataRows++;

                    if (HasDangerousFormula(unitCell, rawUnit, isTextField: true) ||
                        HasDangerousFormula(posCell, rawPos, isTextField: true) ||
                        HasDangerousFormula(qtyCell, rawQty, isTextField: false) ||
                        HasDangerousFormula(dateCell, rawDate, isTextField: true))
                    {
                        errors.Add(new InitialFormationBatchImportRowErrorResponse
                        {
                            ExcelRowNumber = rowNumber,
                            RawOrganizationUnit = rawUnit,
                            RawPosition = rawPos,
                            RawFormationQuantity = rawQty,
                            RawEffectiveStartDate = rawDate,
                            Message = "Sel mengandung formula Excel (=) atau karakter awal berisiko yang tidak diizinkan."
                        });
                        continue;
                    }

                    var rowParseIssues = new List<string>();
                    var unitResolution = ResolveOrganizationUnit(rawUnit, effectiveHospitalSiteId, lookupContext);
                    if (unitResolution.ErrorMessage != null)
                    {
                        rowParseIssues.Add(unitResolution.ErrorMessage);
                    }

                    var posResolution = ResolvePosition(rawPos, lookupContext);
                    if (posResolution.ErrorMessage != null)
                    {
                        rowParseIssues.Add(posResolution.ErrorMessage);
                    }

                    if (!TryParseImportQuantity(qtyCell, rawQty, out var quantity))
                    {
                        rowParseIssues.Add("Jumlah formasi harus berupa angka lebih besar dari 0 (misal 5 atau 2.5).");
                    }

                    if (!TryParseImportDate(dateCell, rawDate, out var effectiveStartDate))
                    {
                        rowParseIssues.Add("Tanggal mulai berlaku tidak valid. Gunakan format YYYY-MM-DD (misal 2026-12-01) atau sel tanggal Excel.");
                    }

                    if (rowParseIssues.Count > 0)
                    {
                        errors.Add(new InitialFormationBatchImportRowErrorResponse
                        {
                            ExcelRowNumber = rowNumber,
                            RawOrganizationUnit = rawUnit,
                            RawPosition = rawPos,
                            RawFormationQuantity = rawQty,
                            RawEffectiveStartDate = rawDate,
                            Message = string.Join(" ", rowParseIssues)
                        });
                        continue;
                    }

                    candidates.Add(new ParsedImportCandidate(
                        rowNumber,
                        rawUnit,
                        rawPos,
                        rawQty,
                        rawDate,
                        unitResolution.Unit!,
                        posResolution.Position!,
                        new InitialFormationBatchRowRequest
                        {
                            OrganizationUnitId = unitResolution.Unit!.Id,
                            PositionId = posResolution.Position!.Id,
                            FormationQuantity = quantity,
                            EffectiveStartDate = effectiveStartDate
                        }));
                }

                var rowValidations = await ValidateRowsInternalAsync(
                    candidates.Select(c => c.RowRequest).ToList(),
                    batchId.HasValue && batchId.Value != Guid.Empty ? batchId.Value : null,
                    effectiveHospitalSiteId,
                    cancellationToken);

                var validRows = new List<InitialFormationBatchImportRowPreviewResponse>();
                for (var i = 0; i < candidates.Count; i++)
                {
                    var candidate = candidates[i];
                    var validation = rowValidations[i];
                    if (validation.IsValid)
                    {
                        validRows.Add(new InitialFormationBatchImportRowPreviewResponse
                        {
                            ExcelRowNumber = candidate.ExcelRowNumber,
                            OrganizationUnitId = candidate.Unit.Id,
                            OrganizationUnitCode = candidate.Unit.UnitCode,
                            OrganizationUnitName = candidate.Unit.UnitName,
                            PositionId = candidate.Position.Id,
                            PositionCode = candidate.Position.PositionCode,
                            PositionName = candidate.Position.PositionName,
                            FormationQuantity = candidate.RowRequest.FormationQuantity,
                            EffectiveStartDate = candidate.RowRequest.EffectiveStartDate,
                            IsValid = true
                        });
                    }
                    else
                    {
                        errors.Add(new InitialFormationBatchImportRowErrorResponse
                        {
                            ExcelRowNumber = candidate.ExcelRowNumber,
                            RawOrganizationUnit = candidate.RawUnit,
                            RawPosition = candidate.RawPosition,
                            RawFormationQuantity = candidate.RawQuantity,
                            RawEffectiveStartDate = candidate.RawEffectiveStartDate,
                            Message = validation.ValidationMessage ?? "Baris gagal validasi aturan formasi awal."
                        });
                    }
                }

                var sortedErrors = errors.OrderBy(e => e.ExcelRowNumber).ToList();
                var response = new InitialFormationBatchImportPreviewResponse
                {
                    FileName = Path.GetFileName(file.FileName),
                    HospitalSiteId = effectiveHospitalSiteId,
                    TotalDataRows = totalDataRows,
                    ValidRowCount = validRows.Count,
                    InvalidRowCount = sortedErrors.Count,
                    SkippedSampleRowCount = skippedSampleRowCount,
                    Rows = validRows,
                    Errors = sortedErrors
                };

                var message = totalDataRows == 0
                    ? "Berkas Excel tidak memiliki baris data baru untuk diimpor."
                    : $"Pratinjau impor selesai: {response.ValidRowCount} baris valid dan {response.InvalidRowCount} baris bermasalah.";

                return WorkforcePlanningResult<InitialFormationBatchImportPreviewResponse>.Ok(response, message);
            }
        }

        public Task<List<InitialFormationBatchRowValidationResponse>> ValidateRowsAsync(
            List<InitialFormationBatchRowRequest> rows,
            Guid? currentBatchId = null,
            CancellationToken cancellationToken = default)
        {
            return ValidateRowsInternalAsync(rows, currentBatchId, null, cancellationToken);
        }

        private async Task<List<InitialFormationBatchRowValidationResponse>> ValidateRowsInternalAsync(
            List<InitialFormationBatchRowRequest> rows,
            Guid? currentBatchId,
            Guid? expectedHospitalSiteId,
            CancellationToken cancellationToken)
        {
            if (rows == null || rows.Count == 0)
            {
                return new List<InitialFormationBatchRowValidationResponse>();
            }

            var unitIds = rows.Select(r => r.OrganizationUnitId).Where(id => id != Guid.Empty).Distinct().ToList();
            var positionIds = rows.Select(r => r.PositionId).Where(id => id != Guid.Empty).Distinct().ToList();

            var unitMap = await _dbContext.MstOrganizationUnits.AsNoTracking()
                .Where(u => unitIds.Contains(u.Id) && !u.IsDelete && u.IsActive)
                .ToDictionaryAsync(u => u.Id, u => new { u.UnitName, u.HospitalSiteId }, cancellationToken);

            var positionMap = await _dbContext.MstPositions.AsNoTracking()
                .Where(p => positionIds.Contains(p.Id) && !p.IsDelete && p.IsActive)
                .ToDictionaryAsync(p => p.Id, p => p.PositionName, cancellationToken);

            // Formasi existing di buku formasi (VR-WFP-11)
            var existingFormations = await _dbContext.HrdPositionFormations.AsNoTracking()
                .Where(f => !f.IsDelete && unitIds.Contains(f.OrganizationUnitId) && positionIds.Contains(f.PositionId))
                .Select(f => new { f.OrganizationUnitId, f.PositionId })
                .Distinct()
                .ToListAsync(cancellationToken);

            var existingFormationSet = new HashSet<string>(
                existingFormations.Select(f => $"{f.OrganizationUnitId}:{f.PositionId}"),
                StringComparer.OrdinalIgnoreCase);

            // Formasi pada batch lain yang sedang aktif (Draft, Submitted, Approved, Applied)
            var otherBatchRowsQuery = _dbContext.HrdInitialFormationBatchRows.AsNoTracking()
                .Where(r => !r.IsDelete &&
                            unitIds.Contains(r.OrganizationUnitId) &&
                            positionIds.Contains(r.PositionId) &&
                            r.Batch!.BatchStatus != InitialFormationBatchStatus.Rejected &&
                            r.Batch.BatchStatus != InitialFormationBatchStatus.Cancelled);

            if (currentBatchId.HasValue && currentBatchId.Value != Guid.Empty)
            {
                otherBatchRowsQuery = otherBatchRowsQuery.Where(r => r.BatchId != currentBatchId.Value);
            }

            var otherBatchRows = await otherBatchRowsQuery
                .Select(r => new { r.OrganizationUnitId, r.PositionId })
                .Distinct()
                .ToListAsync(cancellationToken);

            var otherBatchSet = new HashSet<string>(
                otherBatchRows.Select(r => $"{r.OrganizationUnitId}:{r.PositionId}"),
                StringComparer.OrdinalIgnoreCase);

            var seenInCurrentBatch = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var results = new List<InitialFormationBatchRowValidationResponse>();

            foreach (var row in rows)
            {
                var pairKey = $"{row.OrganizationUnitId}:{row.PositionId}";
                var unitInfo = unitMap.TryGetValue(row.OrganizationUnitId, out var uInfo) ? uInfo : null;
                var unitName = unitInfo?.UnitName;
                var posName = positionMap.TryGetValue(row.PositionId, out var pName) ? pName : null;

                bool isValid = true;
                string? validationMessage = null;

                if (row.OrganizationUnitId == Guid.Empty || unitInfo == null)
                {
                    isValid = false;
                    validationMessage = "Unit organisasi tidak ditemukan atau tidak aktif.";
                }
                else if (expectedHospitalSiteId.HasValue &&
                         expectedHospitalSiteId.Value != Guid.Empty &&
                         unitInfo.HospitalSiteId.HasValue &&
                         unitInfo.HospitalSiteId.Value != expectedHospitalSiteId.Value)
                {
                    isValid = false;
                    validationMessage = $"Unit organisasi {unitName} bukan milik rumah sakit yang dipilih pada batch.";
                }
                else if (row.PositionId == Guid.Empty || posName == null)
                {
                    isValid = false;
                    validationMessage = "Jabatan tidak ditemukan atau tidak aktif.";
                }
                else if (row.FormationQuantity <= 0)
                {
                    isValid = false;
                    validationMessage = "Jumlah formasi harus lebih besar dari 0.";
                }
                else if (row.EffectiveStartDate == default)
                {
                    isValid = false;
                    validationMessage = "Tanggal mulai berlaku wajib diisi.";
                }
                else if (seenInCurrentBatch.Contains(pairKey))
                {
                    isValid = false;
                    validationMessage = "Duplikasi pasangan unit organisasi dan jabatan dalam satu batch.";
                }
                else if (existingFormationSet.Contains(pairKey))
                {
                    isValid = false;
                    validationMessage = "Pasangan unit dan jabatan ini sudah memiliki formasi di sistem (VR-WFP-11).";
                }
                else if (otherBatchSet.Contains(pairKey))
                {
                    isValid = false;
                    validationMessage = "Pasangan unit dan jabatan sudah terdapat dalam batch lain yang sedang aktif (VR-WFP-11).";
                }

                if (row.OrganizationUnitId != Guid.Empty && row.PositionId != Guid.Empty)
                {
                    seenInCurrentBatch.Add(pairKey);
                }

                results.Add(new InitialFormationBatchRowValidationResponse
                {
                    OrganizationUnitId = row.OrganizationUnitId,
                    OrganizationUnitName = unitName,
                    PositionId = row.PositionId,
                    PositionName = posName,
                    FormationQuantity = row.FormationQuantity,
                    EffectiveStartDate = row.EffectiveStartDate,
                    IsValid = isValid,
                    ValidationMessage = validationMessage
                });
            }

            return results;
        }

        public async Task<PagedResult<InitialFormationBatchListItemResponse>> GetPagedListAsync(
            InitialFormationBatchPagedQuery query,
            CancellationToken cancellationToken = default)
        {
            var baseQuery = _dbContext.HrdInitialFormationBatches.AsNoTracking()
                .Where(b => !b.IsDelete);

            if (query.HospitalSiteId.HasValue && query.HospitalSiteId.Value != Guid.Empty)
            {
                baseQuery = baseQuery.Where(b => b.HospitalSiteId == query.HospitalSiteId.Value);
            }

            if (query.Status.HasValue)
            {
                baseQuery = baseQuery.Where(b => b.BatchStatus == query.Status.Value);
            }

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var search = query.Search.Trim().ToLower();
                baseQuery = baseQuery.Where(b =>
                    b.BatchNumber.ToLower().Contains(search) ||
                    b.SourceDocumentReference.ToLower().Contains(search) ||
                    (b.Notes != null && b.Notes.ToLower().Contains(search)));
            }

            var totalData = await baseQuery.CountAsync(cancellationToken);
            var pageNumber = query.PageNumber < 1 ? 1 : query.PageNumber;
            var pageSize = query.PageSize < 1 ? 25 : Math.Min(query.PageSize, 100);

            var batches = await baseQuery
                .OrderByDescending(b => b.CreateDateTime)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            var siteIds = batches.Select(b => b.HospitalSiteId).Distinct().ToList();
            var sites = await _dbContext.MstHospitalSites.AsNoTracking()
                .Where(s => siteIds.Contains(s.Id))
                .ToDictionaryAsync(s => s.Id, s => s.SiteName, cancellationToken);

            var userIds = batches.Where(b => b.SubmittedByUserId.HasValue)
                .Select(b => b.SubmittedByUserId!.Value)
                .Distinct()
                .ToList();

            var users = userIds.Count > 0
                ? await _dbContext.Users.AsNoTracking()
                    .Where(u => userIds.Contains(u.Id))
                    .ToDictionaryAsync(u => u.Id, u => !string.IsNullOrWhiteSpace(u.DisplayName) ? u.DisplayName : u.UserName ?? string.Empty, cancellationToken)
                : new Dictionary<Guid, string>();

            var batchIds = batches.Select(b => b.Id).ToList();
            var workflowLookup = batchIds.Count > 0
                ? (await _dbContext.Set<TrxWorkflowInstance>().AsNoTracking()
                    .Where(w => !w.IsDelete &&
                                w.ReferenceType == WorkforcePlanningValueConstants.WorkflowReferenceTypes.WorkforceInitialFormationBatch &&
                                batchIds.Contains(w.ReferenceId))
                    .OrderByDescending(w => w.CreateDateTime)
                    .ToListAsync(cancellationToken))
                    .GroupBy(w => w.ReferenceId)
                    .ToDictionary(g => g.Key, g => g.First())
                : new Dictionary<Guid, TrxWorkflowInstance>();

            var items = batches.Select(b =>
            {
                workflowLookup.TryGetValue(b.Id, out var wf);
                var integrityIssue = b.BatchStatus == InitialFormationBatchStatus.Submitted &&
                    (!b.WorkflowInstanceId.HasValue || wf == null || wf.Id != b.WorkflowInstanceId.Value);

                return new InitialFormationBatchListItemResponse
                {
                    Id = b.Id,
                    BatchNumber = b.BatchNumber,
                    HospitalSiteId = b.HospitalSiteId,
                    HospitalSiteName = sites.TryGetValue(b.HospitalSiteId, out var sName) ? sName : null,
                    SourceDocumentReference = b.SourceDocumentReference,
                    SourceDocumentFileName = b.SourceDocumentFileName,
                    BatchStatus = b.BatchStatus,
                    TotalRows = b.TotalRows,
                    ValidRows = b.ValidRows,
                    InvalidRows = b.InvalidRows,
                    SubmittedAt = b.SubmittedAt,
                    SubmittedByUserName = b.SubmittedByUserId.HasValue && users.TryGetValue(b.SubmittedByUserId.Value, out var uName) ? uName : null,
                    AppliedAt = b.AppliedAt,
                    WorkflowInstanceId = b.WorkflowInstanceId ?? wf?.Id,
                    WorkflowNumber = wf?.RequestNumber,
                    WorkflowStatus = wf?.WorkflowStatus,
                    HasWorkflowIntegrityIssue = integrityIssue,
                    CreatedAt = b.CreateDateTime,
                    RowVersion = b.RowVersion
                };
            }).ToList();

            return new PagedResult<InitialFormationBatchListItemResponse>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalData = totalData,
                TotalPage = (int)Math.Ceiling(totalData / (double)pageSize),
                Items = items
            };
        }

        public async Task<InitialFormationBatchResponse?> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            var batch = await _dbContext.HrdInitialFormationBatches.AsNoTracking()
                .Include(b => b.HospitalSite)
                .Include(b => b.Rows)
                    .ThenInclude(r => r.OrganizationUnit)
                .Include(b => b.Rows)
                    .ThenInclude(r => r.Position)
                .FirstOrDefaultAsync(b => b.Id == id && !b.IsDelete, cancellationToken);

            if (batch == null)
            {
                return null;
            }

            var userIds = new List<Guid>();
            if (batch.SubmittedByUserId.HasValue) userIds.Add(batch.SubmittedByUserId.Value);
            if (batch.ApprovedByUserId.HasValue) userIds.Add(batch.ApprovedByUserId.Value);

            var users = userIds.Count > 0
                ? await _dbContext.Users.AsNoTracking()
                    .Where(u => userIds.Contains(u.Id))
                    .ToDictionaryAsync(u => u.Id, u => !string.IsNullOrWhiteSpace(u.DisplayName) ? u.DisplayName : u.UserName ?? string.Empty, cancellationToken)
                : new Dictionary<Guid, string>();

            TrxWorkflowInstance? workflow = null;
            if (batch.WorkflowInstanceId.HasValue)
            {
                workflow = await LoadTrackedWorkflowDetailAsync(
                    w => w.Id == batch.WorkflowInstanceId.Value && !w.IsDelete,
                    cancellationToken);
            }

            if (workflow == null)
            {
                workflow = await LoadTrackedWorkflowDetailAsync(
                    w => !w.IsDelete &&
                         w.ReferenceType == WorkforcePlanningValueConstants.WorkflowReferenceTypes.WorkforceInitialFormationBatch &&
                         w.ReferenceId == batch.Id,
                    cancellationToken);
            }

            var activeSteps = workflow?.StepInstances
                .Where(s => !s.IsDelete)
                .OrderBy(s => s.StepOrder)
                .ToList() ?? new List<TrxWorkflowStepInstance>();

            var currentStep = activeSteps.FirstOrDefault(s => s.IsCurrentStep)
                ?? activeSteps.FirstOrDefault(s => string.Equals(s.StepStatus, WorkflowValueConstants.StepStatus.InProgress, StringComparison.OrdinalIgnoreCase));

            var approverList = await MapApproversAsync(activeSteps, cancellationToken);
            var historyList = MapWorkflowHistories(workflow, activeSteps);

            var (hasIntegrityIssue, integrityMessage) = EvaluateWorkflowIntegrity(batch, workflow, currentStep);

            return new InitialFormationBatchResponse
            {
                Id = batch.Id,
                BatchNumber = batch.BatchNumber,
                HospitalSiteId = batch.HospitalSiteId,
                HospitalSiteName = batch.HospitalSite?.SiteName,
                SourceDocumentReference = batch.SourceDocumentReference,
                SourceDocumentPath = batch.SourceDocumentPath,
                SourceDocumentFileName = batch.SourceDocumentFileName,
                BatchStatus = batch.BatchStatus,
                TotalRows = batch.TotalRows,
                ValidRows = batch.ValidRows,
                InvalidRows = batch.InvalidRows,
                Notes = batch.Notes,
                WorkflowInstanceId = batch.WorkflowInstanceId,
                WorkflowDefinitionId = batch.WorkflowDefinitionId ?? workflow?.WorkflowDefinitionId,
                WorkflowNumber = workflow?.RequestNumber,
                WorkflowStatus = workflow?.WorkflowStatus,
                CurrentStepOrder = currentStep?.StepOrder ?? (workflow != null && workflow.CurrentStepOrder > 0 ? workflow.CurrentStepOrder : null),
                CurrentStepCode = currentStep?.StepCodeSnapshot ?? workflow?.CurrentStepCode,
                CurrentStepName = currentStep?.StepNameSnapshot,
                CurrentStepStatus = currentStep?.StepStatus,
                HasWorkflowIntegrityIssue = hasIntegrityIssue,
                WorkflowIntegrityMessage = integrityMessage,
                SubmittedAt = batch.SubmittedAt,
                SubmittedByUserName = batch.SubmittedByUserId.HasValue && users.TryGetValue(batch.SubmittedByUserId.Value, out var sUser) ? sUser : null,
                ApprovedAt = batch.ApprovedAt,
                ApprovedByUserName = batch.ApprovedByUserId.HasValue && users.TryGetValue(batch.ApprovedByUserId.Value, out var aUser) ? aUser : null,
                AppliedAt = batch.AppliedAt,
                CreatedAt = batch.CreateDateTime,
                RowVersion = batch.RowVersion,
                Rows = batch.Rows.Where(r => !r.IsDelete).Select(r => new InitialFormationBatchRowResponse
                {
                    Id = r.Id,
                    OrganizationUnitId = r.OrganizationUnitId,
                    OrganizationUnitCode = r.OrganizationUnit?.UnitCode,
                    OrganizationUnitName = r.OrganizationUnit?.UnitName,
                    PositionId = r.PositionId,
                    PositionCode = r.Position?.PositionCode,
                    PositionName = r.Position?.PositionName,
                    FormationQuantity = r.FormationQuantity,
                    EffectiveStartDate = r.EffectiveStartDate,
                    IsValid = r.IsValid,
                    ValidationMessage = r.ValidationMessage,
                    CreatedFormationId = r.CreatedFormationId
                }).ToList(),
                AssignedApprovers = approverList,
                WorkflowHistories = historyList
            };
        }

        private Task<TrxWorkflowInstance?> LoadTrackedWorkflowDetailAsync(
            System.Linq.Expressions.Expression<Func<TrxWorkflowInstance, bool>> predicate,
            CancellationToken cancellationToken)
        {
            return _dbContext.Set<TrxWorkflowInstance>()
                .AsNoTracking()
                .Include(w => w.StepInstances)
                    .ThenInclude(s => s.ApproverAssignments)
                        .ThenInclude(a => a.AssignedApproverUser)
                .Include(w => w.StepInstances)
                    .ThenInclude(s => s.ApproverAssignments)
                        .ThenInclude(a => a.AssignedApproverWorkforceProfile)
                .Include(w => w.StepInstances)
                    .ThenInclude(s => s.ApproverAssignments)
                        .ThenInclude(a => a.OriginalApproverUser)
                .Include(w => w.StepInstances)
                    .ThenInclude(s => s.ApproverAssignments)
                        .ThenInclude(a => a.OriginalApproverWorkforceProfile)
                .Include(w => w.StatusHistories)
                    .ThenInclude(h => h.ChangedByUser)
                .Include(w => w.StatusHistories)
                    .ThenInclude(h => h.ChangedByWorkforceProfile)
                .OrderByDescending(w => w.CreateDateTime)
                .FirstOrDefaultAsync(predicate, cancellationToken);
        }

        private async Task<List<InitialFormationBatchWorkflowApproverDto>> MapApproversAsync(
            List<TrxWorkflowStepInstance> steps,
            CancellationToken cancellationToken)
        {
            var profileIds = steps
                .SelectMany(s => s.ApproverAssignments)
                .Where(a => !a.IsDelete && a.AssignedApproverWorkforceProfileId.HasValue)
                .Select(a => a.AssignedApproverWorkforceProfileId!.Value)
                .Distinct()
                .ToList();

            var positionNamesByProfileId = profileIds.Count > 0
                ? await _dbContext.MstWorkforceProfiles
                    .AsNoTracking()
                    .Where(wp => profileIds.Contains(wp.Id) && wp.PrimaryPositionId.HasValue)
                    .Join(
                        _dbContext.MstPositions.AsNoTracking(),
                        wp => wp.PrimaryPositionId!.Value,
                        p => p.Id,
                        (wp, p) => new { wp.Id, p.PositionName })
                    .ToDictionaryAsync(x => x.Id, x => x.PositionName, cancellationToken)
                : new Dictionary<Guid, string>();

            var result = new List<InitialFormationBatchWorkflowApproverDto>();
            foreach (var step in steps)
            {
                foreach (var assign in step.ApproverAssignments.Where(a => !a.IsDelete && a.IsActive).OrderBy(a => a.AssignmentOrder))
                {
                    var name = !string.IsNullOrWhiteSpace(assign.AssignedApproverWorkforceProfile?.DisplayName)
                        ? assign.AssignedApproverWorkforceProfile.DisplayName
                        : !string.IsNullOrWhiteSpace(assign.AssignedApproverUser?.DisplayName)
                            ? assign.AssignedApproverUser.DisplayName
                            : assign.AssignedApproverUser?.UserName ?? assign.AssignedApproverRoleCode ?? "Approver";

                    var posName = assign.AssignedApproverWorkforceProfileId.HasValue &&
                        positionNamesByProfileId.TryGetValue(assign.AssignedApproverWorkforceProfileId.Value, out var pName)
                        ? pName
                        : null;

                    var fullName = !string.IsNullOrWhiteSpace(posName) && !name.Contains(posName, StringComparison.OrdinalIgnoreCase)
                        ? $"{name} ({posName})"
                        : name;

                    var originalName = assign.IsDelegated
                        ? (!string.IsNullOrWhiteSpace(assign.OriginalApproverWorkforceProfile?.DisplayName)
                            ? assign.OriginalApproverWorkforceProfile.DisplayName
                            : assign.OriginalApproverUser?.DisplayName ?? assign.OriginalApproverUser?.UserName)
                        : null;

                    result.Add(new InitialFormationBatchWorkflowApproverDto
                    {
                        AssignmentId = assign.Id,
                        StepOrder = step.StepOrder,
                        StepCode = step.StepCodeSnapshot,
                        StepName = step.StepNameSnapshot,
                        StepStatus = step.StepStatus,
                        IsCurrentStep = step.IsCurrentStep,
                        ApproverUserId = assign.AssignedApproverUserId,
                        ApproverName = fullName,
                        ApproverRoleCode = assign.AssignedApproverRoleCode ?? posName,
                        AssignmentStatus = assign.AssignmentStatus,
                        IsCurrentAssignment = assign.IsCurrentAssignment,
                        IsDelegated = assign.IsDelegated,
                        OriginalApproverName = originalName,
                        DueAt = assign.DueAt,
                        CompletedAt = assign.CompletedAt
                    });
                }
            }

            return result;
        }

        private static List<InitialFormationBatchWorkflowHistoryDto> MapWorkflowHistories(
            TrxWorkflowInstance? workflow,
            List<TrxWorkflowStepInstance> steps)
        {
            if (workflow == null)
            {
                return new List<InitialFormationBatchWorkflowHistoryDto>();
            }

            var stepNamesById = steps.ToDictionary(s => s.Id, s => s.StepNameSnapshot);
            return workflow.StatusHistories
                .Where(h => !h.IsDelete)
                .OrderBy(h => h.SequenceNumber)
                .ThenBy(h => h.ChangedAt)
                .Select(h => new InitialFormationBatchWorkflowHistoryDto
                {
                    SequenceNumber = h.SequenceNumber,
                    StepName = h.WorkflowStepInstanceId.HasValue && stepNamesById.TryGetValue(h.WorkflowStepInstanceId.Value, out var sName) ? sName : null,
                    ActionType = h.ActionType,
                    ActorName = !string.IsNullOrWhiteSpace(h.ChangedByWorkforceProfile?.DisplayName)
                        ? h.ChangedByWorkforceProfile.DisplayName
                        : !string.IsNullOrWhiteSpace(h.ChangedByUser?.DisplayName)
                            ? h.ChangedByUser.DisplayName
                            : h.ChangedByUser?.UserName,
                    FromStatus = h.FromWorkflowStatus,
                    ToStatus = h.ToWorkflowStatus,
                    Comment = h.Comment,
                    ActionAt = h.ChangedAt,
                    IsSystemGenerated = h.IsSystemGenerated
                })
                .ToList();
        }

        private static (bool HasIssue, string? Message) EvaluateWorkflowIntegrity(
            HrdInitialFormationBatch batch,
            TrxWorkflowInstance? workflow,
            TrxWorkflowStepInstance? currentStep)
        {
            if (batch.BatchStatus != InitialFormationBatchStatus.Submitted)
            {
                return (false, null);
            }

            if (workflow == null)
            {
                // PLAN-REPAIR-011 M6: pesan ini tampil di layar; tanpa nama kolom/kode alur internal.
                return (true, "Batch sudah berstatus Menunggu Persetujuan, tetapi belum masuk ke antrean penyetuju. Gunakan tombol Pulihkan Batch Terputus agar batch kembali ke Draf dan dapat diajukan ulang.");
            }

            if (!batch.WorkflowInstanceId.HasValue || batch.WorkflowInstanceId.Value != workflow.Id)
            {
                return (true, $"Batch belum tertaut pada instans workflow {workflow.RequestNumber} (status engine: {workflow.WorkflowStatus}). Jalankan pemulihan untuk rekonsiliasi atau pengembalian ke Draft.");
            }

            var isEngineActive = string.Equals(workflow.WorkflowStatus, WorkflowValueConstants.WorkflowStatus.Submitted, StringComparison.OrdinalIgnoreCase) ||
                                 string.Equals(workflow.WorkflowStatus, WorkflowValueConstants.WorkflowStatus.InProgress, StringComparison.OrdinalIgnoreCase);

            if (isEngineActive && (currentStep == null || !currentStep.ApproverAssignments.Any(a => !a.IsDelete && a.IsActive)))
            {
                return (true, $"Workflow {workflow.RequestNumber} berstatus {workflow.WorkflowStatus}, tetapi tahap aktif belum memiliki penugasan approver.");
            }

            return (false, null);
        }

        public async Task<WorkforcePlanningResult<InitialFormationBatchResponse>> CreateDraftAsync(
            CreateInitialFormationBatchRequest request,
            Guid currentUserId,
            CancellationToken cancellationToken = default)
        {
            if (request == null)
            {
                return WorkforcePlanningResult<InitialFormationBatchResponse>.Fail(
                    StatusCodes.Status400BadRequest, "Data permintaan pembuatan batch tidak boleh kosong.");
            }

            var siteExists = await _dbContext.MstHospitalSites.AsNoTracking()
                .AnyAsync(s => s.Id == request.HospitalSiteId && !s.IsDelete, cancellationToken);

            if (!siteExists)
            {
                return WorkforcePlanningResult<InitialFormationBatchResponse>.Fail(
                    StatusCodes.Status400BadRequest, "Rumah sakit tidak ditemukan atau tidak aktif.");
            }

            if (string.IsNullOrWhiteSpace(request.SourceDocumentReference))
            {
                return WorkforcePlanningResult<InitialFormationBatchResponse>.Fail(
                    StatusCodes.Status400BadRequest, "Nomor atau rujukan dokumen sumber SK wajib diisi.");
            }

            string batchNumber;
            try
            {
                batchNumber = await _numberAllocator.AllocateAsync(new NumberAllocationRequest(
                    SequenceKey: WorkforcePlanningValueConstants.NumberSeriesKeys.InitialFormationBatch,
                    Prefix: "IFB",
                    ResetPolicy: NumberSeriesResetPolicies.Never,
                    SequenceDigits: 6,
                    ActorUserId: currentUserId,
                    Instant: DateTimeOffset.UtcNow), cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Alokasi nomor bisnis InitialFormationBatch gagal, menggunakan nomor darurat.");
                batchNumber = $"IFB-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..4].ToUpperInvariant()}";
            }

            var validations = await ValidateRowsInternalAsync(request.Rows, null, request.HospitalSiteId, cancellationToken);
            var totalRows = validations.Count;
            var validRows = validations.Count(v => v.IsValid);
            var invalidRows = validations.Count(v => !v.IsValid);

            var batch = new HrdInitialFormationBatch
            {
                Id = Guid.NewGuid(),
                BatchNumber = batchNumber,
                HospitalSiteId = request.HospitalSiteId,
                SourceDocumentReference = request.SourceDocumentReference.Trim(),
                Notes = request.Notes?.Trim(),
                BatchStatus = InitialFormationBatchStatus.Draft,
                TotalRows = totalRows,
                ValidRows = validRows,
                InvalidRows = invalidRows,
                RowVersion = Guid.NewGuid(),
                CreateDateTime = DateTime.UtcNow,
                CreateBy = currentUserId,
                IsDelete = false
            };

            foreach (var val in validations)
            {
                batch.Rows.Add(new HrdInitialFormationBatchRow
                {
                    Id = Guid.NewGuid(),
                    BatchId = batch.Id,
                    OrganizationUnitId = val.OrganizationUnitId,
                    PositionId = val.PositionId,
                    FormationQuantity = val.FormationQuantity,
                    EffectiveStartDate = val.EffectiveStartDate,
                    IsValid = val.IsValid,
                    ValidationMessage = val.ValidationMessage,
                    CreateDateTime = DateTime.UtcNow,
                    CreateBy = currentUserId,
                    IsDelete = false
                });
            }

            _dbContext.HrdInitialFormationBatches.Add(batch);
            await _dbContext.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Batch formasi awal {BatchNumber} berhasil dibuat sebagai Draf dengan {TotalRows} baris.", batch.BatchNumber, totalRows);

            var response = await GetByIdAsync(batch.Id, cancellationToken);
            return WorkforcePlanningResult<InitialFormationBatchResponse>.Ok(
                response!, "Draf batch formasi awal berhasil dibuat.", StatusCodes.Status201Created);
        }

        public async Task<WorkforcePlanningResult<InitialFormationBatchResponse>> UpdateDraftAsync(
            Guid id,
            UpdateInitialFormationBatchRequest request,
            Guid currentUserId,
            CancellationToken cancellationToken = default)
        {
            if (request == null)
            {
                return WorkforcePlanningResult<InitialFormationBatchResponse>.Fail(
                    StatusCodes.Status400BadRequest, "Data permintaan pembaruan batch tidak boleh kosong.");
            }

            var batch = await _dbContext.HrdInitialFormationBatches
                .Include(b => b.Rows)
                .FirstOrDefaultAsync(b => b.Id == id && !b.IsDelete, cancellationToken);

            if (batch == null)
            {
                return WorkforcePlanningResult<InitialFormationBatchResponse>.Fail(
                    StatusCodes.Status404NotFound, "Batch formasi awal tidak ditemukan.");
            }

            // Kriteria 8: Hanya boleh diubah selagi Draft atau Returned
            if (batch.BatchStatus != InitialFormationBatchStatus.Draft &&
                batch.BatchStatus != InitialFormationBatchStatus.Returned)
            {
                return WorkforcePlanningResult<InitialFormationBatchResponse>.Fail(
                    StatusCodes.Status400BadRequest,
                    $"Batch berstatus {batch.BatchStatus} tidak dapat diubah. Hanya draf atau batch yang dikembalikan yang dapat diedit.");
            }

            // Konkurensi token (VR-WFP-409)
            if (batch.RowVersion != request.RowVersion)
            {
                return WorkforcePlanningResult<InitialFormationBatchResponse>.Fail(
                    StatusCodes.Status409Conflict,
                    "Data batch telah diubah oleh pengguna lain. Silakan muat ulang halaman.");
            }

            var validations = await ValidateRowsInternalAsync(request.Rows, id, batch.HospitalSiteId, cancellationToken);
            var totalRows = validations.Count;
            var validRows = validations.Count(v => v.IsValid);
            var invalidRows = validations.Count(v => !v.IsValid);

            var now = DateTime.UtcNow;
            var ownTransaction = _dbContext.Database.IsRelational() && _dbContext.Database.CurrentTransaction == null;
            await using var transaction = ownTransaction
                ? await _dbContext.Database.BeginTransactionAsync(cancellationToken)
                : null;

            try
            {
                batch.SourceDocumentReference = request.SourceDocumentReference.Trim();
                batch.Notes = request.Notes?.Trim();
                batch.TotalRows = totalRows;
                batch.ValidRows = validRows;
                batch.InvalidRows = invalidRows;
                batch.RowVersion = Guid.NewGuid();
                batch.UpdateDateTime = now;
                batch.UpdateBy = currentUserId;

                // PLAN-REPAIR-015 M3: hapus baris lama dan simpan lebih dulu agar index unik
                // (BatchId, OrganizationUnitId, PositionId) tidak berbenturan dengan baris baru untuk unit + jabatan yang sama.
                if (batch.Rows.Count > 0)
                {
                    _dbContext.HrdInitialFormationBatchRows.RemoveRange(batch.Rows);
                    batch.Rows.Clear();
                }

                await _dbContext.SaveChangesAsync(cancellationToken);

                // Baris baru didaftarkan lewat DbSet.AddRange (EntityState.Added -> INSERT). Bila hanya ditambahkan ke
                // koleksi induk yang dilacak dengan Id terisi, EF menganggapnya baris lama (UPDATE 0 baris -> 409).
                var newRows = validations.Select(val => new HrdInitialFormationBatchRow
                {
                    Id = Guid.NewGuid(),
                    BatchId = batch.Id,
                    OrganizationUnitId = val.OrganizationUnitId,
                    PositionId = val.PositionId,
                    FormationQuantity = val.FormationQuantity,
                    EffectiveStartDate = val.EffectiveStartDate,
                    IsValid = val.IsValid,
                    ValidationMessage = val.ValidationMessage,
                    CreateDateTime = now,
                    CreateBy = currentUserId,
                    IsDelete = false
                }).ToList();

                if (newRows.Count > 0)
                {
                    _dbContext.HrdInitialFormationBatchRows.AddRange(newRows);
                    await _dbContext.SaveChangesAsync(cancellationToken);
                }

                if (transaction != null)
                {
                    await transaction.CommitAsync(cancellationToken);
                }
            }
            catch
            {
                if (transaction != null)
                {
                    await transaction.RollbackAsync(CancellationToken.None);
                }

                _dbContext.ChangeTracker.Clear();
                throw;
            }

            _logger.LogInformation("Batch formasi awal {BatchNumber} berhasil diperbarui dengan {TotalRows} baris.", batch.BatchNumber, totalRows);

            var response = await GetByIdAsync(batch.Id, cancellationToken);
            return WorkforcePlanningResult<InitialFormationBatchResponse>.Ok(
                response!, "Draf batch formasi awal berhasil diperbarui.");
        }

        public async Task<WorkforcePlanningResult<InitialFormationBatchResponse>> UploadSourceDocumentAsync(
            Guid id,
            IFormFile file,
            Guid currentUserId,
            CancellationToken cancellationToken = default)
        {
            var batch = await _dbContext.HrdInitialFormationBatches
                .FirstOrDefaultAsync(b => b.Id == id && !b.IsDelete, cancellationToken);

            if (batch == null)
            {
                return WorkforcePlanningResult<InitialFormationBatchResponse>.Fail(
                    StatusCodes.Status404NotFound, "Batch formasi awal tidak ditemukan.");
            }

            if (batch.BatchStatus != InitialFormationBatchStatus.Draft &&
                batch.BatchStatus != InitialFormationBatchStatus.Returned)
            {
                return WorkforcePlanningResult<InitialFormationBatchResponse>.Fail(
                    StatusCodes.Status400BadRequest,
                    $"Unggah scan dokumen hanya diperbolehkan untuk batch berstatus Draft atau Returned (status saat ini: {batch.BatchStatus}).");
            }

            if (file == null || file.Length == 0)
            {
                return WorkforcePlanningResult<InitialFormationBatchResponse>.Fail(
                    StatusCodes.Status400BadRequest, "Berkas scan SK formasi tidak boleh kosong.");
            }

            var extension = Path.GetExtension(file.FileName);
            if (string.IsNullOrWhiteSpace(extension) || !AllowedFileExtensions.Contains(extension))
            {
                return WorkforcePlanningResult<InitialFormationBatchResponse>.Fail(
                    StatusCodes.Status400BadRequest,
                    "Format berkas tidak diizinkan. Hanya format berkas PDF, JPG, JPEG, atau PNG yang diperbolehkan (VR-WFP-14).");
            }

            if (file.Length > MaxFileSizeBytes)
            {
                return WorkforcePlanningResult<InitialFormationBatchResponse>.Fail(
                    StatusCodes.Status400BadRequest,
                    "Ukuran berkas scan SK melebihi batas maksimum 10 MB (VR-WFP-14).");
            }

            var uploadFolder = Path.Combine(AppContext.BaseDirectory, "Uploads", "WorkforcePlanning", "InitialFormationBatches", id.ToString());
            if (!Directory.Exists(uploadFolder))
            {
                Directory.CreateDirectory(uploadFolder);
            }

            var safeOriginalName = Path.GetFileName(file.FileName);
            var uniqueFileName = $"{Guid.NewGuid():N}_{safeOriginalName}";
            var fullPath = Path.Combine(uploadFolder, uniqueFileName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream, cancellationToken);
            }

            batch.SourceDocumentFileName = safeOriginalName;
            batch.SourceDocumentPath = fullPath;
            batch.RowVersion = Guid.NewGuid();
            batch.UpdateDateTime = DateTime.UtcNow;
            batch.UpdateBy = currentUserId;

            await _dbContext.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Scan SK formasi resmi berhasil diunggah untuk batch {BatchNumber}: {FileName}", batch.BatchNumber, safeOriginalName);

            var response = await GetByIdAsync(batch.Id, cancellationToken);
            return WorkforcePlanningResult<InitialFormationBatchResponse>.Ok(
                response!, "Berkas scan SK formasi berhasil diunggah.");
        }

        public async Task<(Stream Stream, string ContentType, string FileName)?> GetSourceDocumentStreamAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            var batch = await _dbContext.HrdInitialFormationBatches.AsNoTracking()
                .FirstOrDefaultAsync(b => b.Id == id && !b.IsDelete, cancellationToken);

            if (batch == null || string.IsNullOrWhiteSpace(batch.SourceDocumentPath) || !File.Exists(batch.SourceDocumentPath))
            {
                return null;
            }

            var extension = Path.GetExtension(batch.SourceDocumentPath).ToLowerInvariant();
            var contentType = extension switch
            {
                ".pdf" => "application/pdf",
                ".png" => "image/png",
                ".jpg" or ".jpeg" => "image/jpeg",
                _ => "application/octet-stream"
            };

            var stream = File.OpenRead(batch.SourceDocumentPath);
            var fileName = batch.SourceDocumentFileName ?? Path.GetFileName(batch.SourceDocumentPath);

            return (stream, contentType, fileName);
        }

        public async Task<WorkforcePlanningResult<InitialFormationBatchResponse>> SubmitAsync(
            Guid id,
            SubmitInitialFormationBatchRequest request,
            Guid currentUserId,
            CancellationToken cancellationToken = default)
        {
            if (request == null)
            {
                return WorkforcePlanningResult<InitialFormationBatchResponse>.Fail(
                    StatusCodes.Status400BadRequest, "Data permintaan pengajuan batch tidak boleh kosong.");
            }

            var batch = await _dbContext.HrdInitialFormationBatches
                .Include(b => b.Rows)
                .FirstOrDefaultAsync(b => b.Id == id && !b.IsDelete, cancellationToken);

            if (batch == null)
            {
                return WorkforcePlanningResult<InitialFormationBatchResponse>.Fail(
                    StatusCodes.Status404NotFound, "Batch formasi awal tidak ditemukan.");
            }

            if (batch.RowVersion != request.RowVersion)
            {
                return WorkforcePlanningResult<InitialFormationBatchResponse>.Fail(
                    StatusCodes.Status409Conflict, "Data batch telah diubah oleh pengguna lain.");
            }

            if (batch.BatchStatus != InitialFormationBatchStatus.Draft &&
                batch.BatchStatus != InitialFormationBatchStatus.Returned)
            {
                return WorkforcePlanningResult<InitialFormationBatchResponse>.Fail(
                    StatusCodes.Status400BadRequest,
                    $"Batch berstatus {batch.BatchStatus} tidak dapat diajukan. Hanya status Draft atau Returned yang sah untuk pengajuan.");
            }

            // Kriteria 4: Validasi scan berkas fisik (VR-WFP-13)
            if (string.IsNullOrWhiteSpace(batch.SourceDocumentPath))
            {
                return WorkforcePlanningResult<InitialFormationBatchResponse>.Fail(
                    StatusCodes.Status422UnprocessableEntity,
                    "Dokumen scan SK formasi resmi wajib diunggah sebelum pengajuan (VR-WFP-13).");
            }

            // Kriteria 4: Validasi baris data (VR-WFP-12)
            if (batch.TotalRows == 0)
            {
                return WorkforcePlanningResult<InitialFormationBatchResponse>.Fail(
                    StatusCodes.Status422UnprocessableEntity,
                    "Batch formasi awal tidak memiliki baris data (VR-WFP-12).");
            }

            if (batch.InvalidRows > 0)
            {
                return WorkforcePlanningResult<InitialFormationBatchResponse>.Fail(
                    StatusCodes.Status422UnprocessableEntity,
                    $"Terdapat {batch.InvalidRows} baris formasi yang tidak valid. Perbaiki seluruh baris sebelum mengajukan (VR-WFP-12).");
            }

            // Kriteria 2: Revalidasi langsung ke database untuk memastikan tidak ada konflik baru (VR-WFP-11)
            var rowRequests = batch.Rows.Where(r => !r.IsDelete).Select(r => new InitialFormationBatchRowRequest
            {
                OrganizationUnitId = r.OrganizationUnitId,
                PositionId = r.PositionId,
                FormationQuantity = r.FormationQuantity,
                EffectiveStartDate = r.EffectiveStartDate
            }).ToList();

            var validations = await ValidateRowsAsync(rowRequests, batch.Id, cancellationToken);
            if (validations.Any(v => !v.IsValid))
            {
                return WorkforcePlanningResult<InitialFormationBatchResponse>.Fail(
                    StatusCodes.Status409Conflict,
                    "Terdapat baris formasi yang bertentangan dengan formasi aktif atau batch lain (VR-WFP-11).");
            }

            // BE-HRD-FIN-WFP-009: Cegah workflow ganda akibat pengajuan berulang atau duplikasi eksekusi.
            var workflowQuery = _dbContext.Set<TrxWorkflowInstance>()
                .Include(w => w.StepInstances)
                    .ThenInclude(s => s.ApproverAssignments)
                .Where(w => !w.IsDelete &&
                            w.ReferenceType == WorkforcePlanningValueConstants.WorkflowReferenceTypes.WorkforceInitialFormationBatch &&
                            w.ReferenceId == batch.Id);

            var existingActiveWorkflow = await workflowQuery
                .OrderByDescending(w => w.CreateDateTime)
                .FirstOrDefaultAsync(w =>
                    w.WorkflowStatus == WorkflowValueConstants.WorkflowStatus.Submitted ||
                    w.WorkflowStatus == WorkflowValueConstants.WorkflowStatus.InProgress,
                    cancellationToken);

            if (existingActiveWorkflow != null)
            {
                return WorkforcePlanningResult<InitialFormationBatchResponse>.Fail(
                    StatusCodes.Status409Conflict,
                    $"Sudah terdapat pengajuan workflow aktif ({existingActiveWorkflow.RequestNumber}) untuk batch {batch.BatchNumber}. Jalankan pemulihan sinkronisasi jika status batch belum selaras.");
            }

            // Pastikan belum ada formasi yang terlanjur terbentuk untuk batch ini.
            var hasCreatedFormation = batch.Rows.Any(r => !r.IsDelete && r.CreatedFormationId.HasValue) ||
                await _dbContext.HrdPositionFormations.AsNoTracking()
                    .AnyAsync(f => !f.IsDelete &&
                                   f.SourceType == PositionFormationSourceType.InitialBatch &&
                                   f.SourceDocumentId == batch.Id,
                              cancellationToken);

            if (hasCreatedFormation)
            {
                return WorkforcePlanningResult<InitialFormationBatchResponse>.Fail(
                    StatusCodes.Status409Conflict,
                    "Batch ini sudah memiliki formasi yang terbentuk di Buku Formasi dan tidak dapat diajukan ulang.");
            }

            var activeRows = batch.Rows.Where(r => !r.IsDelete).ToList();
            var totalFte = activeRows.Sum(r => r.FormationQuantity);
            var siteName = await _dbContext.MstHospitalSites.AsNoTracking()
                .Where(s => s.Id == batch.HospitalSiteId)
                .Select(s => s.SiteName)
                .FirstOrDefaultAsync(cancellationToken);

            var firstRow = activeRows.FirstOrDefault();
            string? firstUnitName = null;
            string? firstPosName = null;
            if (firstRow != null)
            {
                firstUnitName = await _dbContext.MstOrganizationUnits.AsNoTracking()
                    .Where(u => u.Id == firstRow.OrganizationUnitId)
                    .Select(u => u.UnitName)
                    .FirstOrDefaultAsync(cancellationToken);
                firstPosName = await _dbContext.MstPositions.AsNoTracking()
                    .Where(p => p.Id == firstRow.PositionId)
                    .Select(p => p.PositionName)
                    .FirstOrDefaultAsync(cancellationToken);
            }

            var requestContextJson = JsonSerializer.SerializeToElement(new
            {
                summary = new[]
                {
                    new { label = "Nomor Batch", value = batch.BatchNumber },
                    new { label = "Rumah Sakit", value = siteName ?? "-" },
                    new { label = "Nomor SK", value = batch.SourceDocumentReference },
                    new
                    {
                        label = "Unit & Jabatan Utama",
                        value = string.IsNullOrWhiteSpace(firstUnitName)
                            ? "-"
                            : activeRows.Count > 1
                                ? $"{firstUnitName} — {firstPosName ?? "-"} (+{activeRows.Count - 1} posisi lain)"
                                : $"{firstUnitName} — {firstPosName ?? "-"}"
                    },
                    new { label = "Total Formasi", value = $"{activeRows.Count} posisi · {totalFte:0.##} FTE" },
                    new { label = "Tanggal Efektif", value = firstRow?.EffectiveStartDate.ToString("yyyy-MM-dd") ?? "-" }
                },
                source = new
                {
                    batchId = batch.Id,
                    batchNumber = batch.BatchNumber
                },
                batchId = batch.Id,
                batchNumber = batch.BatchNumber,
                hospitalSiteId = batch.HospitalSiteId,
                hospitalSiteName = siteName,
                sourceDocumentReference = batch.SourceDocumentReference,
                organizationUnitName = firstUnitName,
                positionName = firstPosName,
                effectiveStartDate = firstRow?.EffectiveStartDate.ToString("yyyy-MM-dd"),
                totalRows = activeRows.Count,
                totalFte
            });

            var submitComment = string.IsNullOrWhiteSpace(request.Notes)
                ? $"Pengajuan Batch Formasi Awal {batch.BatchNumber}"
                : request.Notes.Trim();

            WorkflowServiceResult<WorkflowManagement.DTOs.WorkflowInstanceDetailResponse> workflowResult;

            // Jika pengajuan ulang dari status Returned yang masih terhubung ke instans workflow Returned/RevisionRequested, ajukan ulang instans yang sama.
            var resumableWorkflow = batch.WorkflowInstanceId.HasValue
                ? await _dbContext.Set<TrxWorkflowInstance>()
                    .AsNoTracking()
                    .FirstOrDefaultAsync(w =>
                        w.Id == batch.WorkflowInstanceId.Value &&
                        !w.IsDelete &&
                        w.ReferenceType == WorkforcePlanningValueConstants.WorkflowReferenceTypes.WorkforceInitialFormationBatch &&
                        w.ReferenceId == batch.Id &&
                        (w.WorkflowStatus == WorkflowValueConstants.WorkflowStatus.RevisionRequested ||
                         w.WorkflowStatus == WorkflowValueConstants.WorkflowStatus.Returned ||
                         w.WorkflowStatus == WorkflowValueConstants.WorkflowStatus.Draft),
                        cancellationToken)
                : null;

            if (resumableWorkflow != null)
            {
                workflowResult = await _workflowIntegrationService.ResubmitWorkflowAsync(
                    resumableWorkflow.Id,
                    submitComment,
                    cancellationToken);
            }
            else
            {
                // BE-HRD-FIN-WFP-008: Gunakan kode definisi workflow T10 existing dan pertahankan ReferenceType WorkforceInitialFormationBatch.
                workflowResult = await _workflowIntegrationService.StartWorkflowAsync(new StartWorkforcePlanningWorkflowRequest
                {
                    WorkflowDefinitionCode = WorkforcePlanningValueConstants.WorkflowDefinitionCodes.ManpowerPlanAndInitialFormation,
                    ReferenceType = WorkforcePlanningValueConstants.WorkflowReferenceTypes.WorkforceInitialFormationBatch,
                    ReferenceId = batch.Id,
                    DocumentNumber = batch.BatchNumber,
                    RequestCorrelationId = batch.Id.ToString("N"),
                    IdempotencyKey = $"ifb-submit:{batch.Id:N}:{batch.RowVersion:N}",
                    RequestContext = requestContextJson,
                    SubmitComment = submitComment,
                    AutoSubmit = true
                }, cancellationToken);
            }

            // BE-HRD-FIN-WFP-009: Hilangkan false success submission. Jangan ubah status menjadi Submitted bila workflow gagal.
            if (!workflowResult.Success || workflowResult.Data == null)
            {
                _dbContext.ChangeTracker.Clear();
                var errorMessage = string.IsNullOrWhiteSpace(workflowResult.Message)
                    ? "Alur persetujuan gagal dibuat atau diajukan. Status batch tetap dipertahankan."
                    : workflowResult.Message;

                _logger.LogWarning(
                    "Pengajuan batch formasi awal {BatchNumber} ditolak karena workflow T10 gagal dimulai/diajukan ({StatusCode}): {Message}",
                    batch.BatchNumber,
                    workflowResult.StatusCode,
                    errorMessage);

                return WorkforcePlanningResult<InitialFormationBatchResponse>.Fail(
                    workflowResult.StatusCode >= 400 ? workflowResult.StatusCode : StatusCodes.Status400BadRequest,
                    errorMessage);
            }

            var hasActiveAssignment = workflowResult.Data.Steps.Any(s =>
                s.IsCurrentStep &&
                s.Assignments.Any(a => a.IsCurrentAssignment ||
                    string.Equals(a.AssignmentStatus, WorkflowValueConstants.AssignmentStatus.Pending, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(a.AssignmentStatus, WorkflowValueConstants.AssignmentStatus.Available, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(a.AssignmentStatus, WorkflowValueConstants.AssignmentStatus.InProgress, StringComparison.OrdinalIgnoreCase)));

            if (!hasActiveAssignment)
            {
                _logger.LogWarning(
                    "Workflow instance {WorkflowInstanceId} untuk batch {BatchNumber} tidak memiliki penugasan approver tahap aktif. Menarik kembali instans workflow.",
                    workflowResult.Data.Id,
                    batch.BatchNumber);

                await _workflowIntegrationService.WithdrawWorkflowAsync(
                    workflowResult.Data.Id,
                    currentUserId,
                    "Penarikan otomatis karena tahap persetujuan yang aktif belum memiliki penyetuju.",
                    cancellationToken);

                _dbContext.ChangeTracker.Clear();
                return WorkforcePlanningResult<InitialFormationBatchResponse>.Fail(
                    StatusCodes.Status400BadRequest,
                    "Tahap persetujuan yang aktif belum memiliki penyetuju yang sah. Minta admin SDM memeriksa pengaturan penyetuju Batch Formasi Awal.");
            }

            // Reload entity batch setelah transaksi WorkflowService selesai agar tidak terjadi nested transaction / tracking stale.
            _dbContext.ChangeTracker.Clear();
            var trackedBatch = await _dbContext.HrdInitialFormationBatches
                .FirstOrDefaultAsync(b => b.Id == batch.Id && !b.IsDelete, cancellationToken);

            if (trackedBatch == null)
            {
                return WorkforcePlanningResult<InitialFormationBatchResponse>.Fail(
                    StatusCodes.Status404NotFound, "Batch formasi awal tidak ditemukan setelah pembuatan workflow.");
            }

            if (trackedBatch.RowVersion != request.RowVersion)
            {
                await _workflowIntegrationService.WithdrawWorkflowAsync(
                    workflowResult.Data.Id,
                    currentUserId,
                    "Penarikan otomatis akibat konflik konkurensi (RowVersion) saat menyimpan pengajuan batch.",
                    cancellationToken);

                return WorkforcePlanningResult<InitialFormationBatchResponse>.Fail(
                    StatusCodes.Status409Conflict,
                    "Data batch telah berubah saat pengajuan berlangsung. Pengajuan dibatalkan agar tidak meninggalkan workflow ganda.");
            }

            trackedBatch.WorkflowInstanceId = workflowResult.Data.Id;
            trackedBatch.WorkflowDefinitionId = workflowResult.Data.WorkflowDefinitionId;
            trackedBatch.BatchStatus = InitialFormationBatchStatus.Submitted;
            trackedBatch.SubmittedAt = workflowResult.Data.SubmittedAt ?? DateTime.UtcNow;
            trackedBatch.SubmittedByUserId = currentUserId;
            trackedBatch.RowVersion = Guid.NewGuid();
            trackedBatch.UpdateDateTime = DateTime.UtcNow;
            trackedBatch.UpdateBy = currentUserId;

            if (!string.IsNullOrWhiteSpace(request.Notes))
            {
                trackedBatch.Notes = request.Notes.Trim();
            }

            try
            {
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Gagal menyimpan status Submitted untuk batch {BatchNumber} setelah workflow T10 dibuat. Menarik kembali workflow {WorkflowId}.", batch.BatchNumber, workflowResult.Data.Id);
                await _workflowIntegrationService.WithdrawWorkflowAsync(
                    workflowResult.Data.Id,
                    currentUserId,
                    "Penarikan otomatis karena penyimpanan pembaruan status batch formasi awal gagal.",
                    cancellationToken);

                return WorkforcePlanningResult<InitialFormationBatchResponse>.Fail(
                    StatusCodes.Status409Conflict,
                    "Gagal menyimpan pengajuan batch ke database. Perubahan workflow telah ditarik kembali.");
            }

            _logger.LogInformation("Batch formasi awal {BatchNumber} berhasil diajukan (Submitted) ke workflow T10 ({RequestNumber}).", trackedBatch.BatchNumber, workflowResult.Data.RequestNumber);

            var response = await GetByIdAsync(trackedBatch.Id, cancellationToken);
            return WorkforcePlanningResult<InitialFormationBatchResponse>.Ok(
                response!, "Batch formasi awal berhasil diajukan untuk persetujuan.");
        }

        public async Task<WorkforcePlanningResult<InitialFormationBatchResponse>> CancelAsync(
            Guid id,
            CancelInitialFormationBatchRequest request,
            Guid currentUserId,
            CancellationToken cancellationToken = default)
        {
            if (request == null)
            {
                return WorkforcePlanningResult<InitialFormationBatchResponse>.Fail(
                    StatusCodes.Status400BadRequest, "Data permintaan pembatalan tidak boleh kosong.");
            }

            var batch = await _dbContext.HrdInitialFormationBatches
                .FirstOrDefaultAsync(b => b.Id == id && !b.IsDelete, cancellationToken);

            if (batch == null)
            {
                return WorkforcePlanningResult<InitialFormationBatchResponse>.Fail(
                    StatusCodes.Status404NotFound, "Batch formasi awal tidak ditemukan.");
            }

            if (batch.RowVersion != request.RowVersion)
            {
                return WorkforcePlanningResult<InitialFormationBatchResponse>.Fail(
                    StatusCodes.Status409Conflict, "Data batch telah diubah oleh pengguna lain.");
            }

            // Kriteria 7: Hanya dari Draft atau Returned yang boleh dibatalkan; Applied tidak dapat diubah apa pun
            if (batch.BatchStatus == InitialFormationBatchStatus.Applied)
            {
                return WorkforcePlanningResult<InitialFormationBatchResponse>.Fail(
                    StatusCodes.Status400BadRequest, "Batch formasi awal yang sudah diterapkan (Applied) tidak dapat dibatalkan.");
            }

            if (batch.BatchStatus != InitialFormationBatchStatus.Draft &&
                batch.BatchStatus != InitialFormationBatchStatus.Returned)
            {
                return WorkforcePlanningResult<InitialFormationBatchResponse>.Fail(
                    StatusCodes.Status400BadRequest,
                    $"Batch berstatus {batch.BatchStatus} tidak dapat dibatalkan. Pembatalan hanya sah untuk status Draft atau Returned.");
            }

            batch.BatchStatus = InitialFormationBatchStatus.Cancelled;
            batch.IsCancel = true;
            batch.CancelDateTime = DateTime.UtcNow;
            batch.CancelBy = currentUserId;
            batch.RowVersion = Guid.NewGuid();
            batch.UpdateDateTime = DateTime.UtcNow;
            batch.UpdateBy = currentUserId;

            if (!string.IsNullOrWhiteSpace(request.Reason))
            {
                batch.Notes = string.IsNullOrWhiteSpace(batch.Notes)
                    ? $"[Dibatalkan]: {request.Reason.Trim()}"
                    : $"{batch.Notes}\n[Dibatalkan]: {request.Reason.Trim()}";
            }

            await _dbContext.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Batch formasi awal {BatchNumber} berhasil dibatalkan.", batch.BatchNumber);

            var response = await GetByIdAsync(batch.Id, cancellationToken);
            return WorkforcePlanningResult<InitialFormationBatchResponse>.Ok(
                response!, "Batch formasi awal berhasil dibatalkan.");
        }

        public async Task<WorkforcePlanningResult<InitialFormationBatchResponse>> RecoverAsync(
            Guid id,
            RecoverInitialFormationBatchRequest request,
            Guid currentUserId,
            CancellationToken cancellationToken = default)
        {
            if (currentUserId == Guid.Empty)
            {
                return WorkforcePlanningResult<InitialFormationBatchResponse>.Fail(
                    StatusCodes.Status401Unauthorized, "Identitas pengguna tidak valid.");
            }

            if (request == null || string.IsNullOrWhiteSpace(request.Reason) || request.Reason.Trim().Length < 10)
            {
                return WorkforcePlanningResult<InitialFormationBatchResponse>.Fail(
                    StatusCodes.Status400BadRequest, "Alasan pemulihan batch wajib diisi minimal 10 karakter.");
            }

            var batch = await _dbContext.HrdInitialFormationBatches
                .Include(b => b.Rows)
                .FirstOrDefaultAsync(b => b.Id == id && !b.IsDelete, cancellationToken);

            if (batch == null)
            {
                return WorkforcePlanningResult<InitialFormationBatchResponse>.Fail(
                    StatusCodes.Status404NotFound, "Batch formasi awal tidak ditemukan.");
            }

            if (batch.RowVersion != request.RowVersion)
            {
                return WorkforcePlanningResult<InitialFormationBatchResponse>.Fail(
                    StatusCodes.Status409Conflict, "Data batch telah diperbarui oleh proses atau pengguna lain.");
            }

            if (batch.BatchStatus == InitialFormationBatchStatus.Applied)
            {
                return WorkforcePlanningResult<InitialFormationBatchResponse>.Fail(
                    StatusCodes.Status409Conflict, "Batch formasi awal sudah diterapkan (Applied) dan tidak perlu dipulihkan.");
            }

            if (batch.BatchStatus != InitialFormationBatchStatus.Submitted)
            {
                return WorkforcePlanningResult<InitialFormationBatchResponse>.Fail(
                    StatusCodes.Status400BadRequest,
                    $"Pemulihan hanya berlaku untuk batch berstatus Submitted (saat ini: {batch.BatchStatus}).");
            }

            // Guard 1: Pastikan batch belum menghasilkan formasi di tabel HrdPositionFormations ataupun pada barisnya
            var hasRowFormation = batch.Rows.Any(r => !r.IsDelete && r.CreatedFormationId.HasValue);
            var hasBookFormation = await _dbContext.HrdPositionFormations.AsNoTracking()
                .AnyAsync(f => !f.IsDelete &&
                               f.SourceType == PositionFormationSourceType.InitialBatch &&
                               f.SourceDocumentId == batch.Id,
                          cancellationToken);

            if (hasRowFormation || hasBookFormation)
            {
                return WorkforcePlanningResult<InitialFormationBatchResponse>.Fail(
                    StatusCodes.Status409Conflict,
                    "Batch ini sudah menghasilkan data formasi pada Buku Formasi sehingga tidak boleh dipulihkan atau dikembalikan ke Draft.");
            }

            // Guard 2: Periksa semua workflow berdasarkan ReferenceType dan ReferenceId (termasuk yang belum selesai dibuat)
            var existingWorkflows = await _dbContext.Set<TrxWorkflowInstance>()
                .Include(w => w.StepInstances)
                    .ThenInclude(s => s.ApproverAssignments)
                .Where(w => !w.IsDelete &&
                            w.ReferenceType == WorkforcePlanningValueConstants.WorkflowReferenceTypes.WorkforceInitialFormationBatch &&
                            w.ReferenceId == batch.Id)
                .OrderByDescending(w => w.CreateDateTime)
                .ToListAsync(cancellationToken);

            var actorName = await _dbContext.Users.AsNoTracking()
                .Where(u => u.Id == currentUserId)
                .Select(u => !string.IsNullOrWhiteSpace(u.DisplayName) ? u.DisplayName : u.UserName ?? currentUserId.ToString())
                .FirstOrDefaultAsync(cancellationToken) ?? currentUserId.ToString();

            var now = DateTime.UtcNow;

            // Pastikan batch belum memperoleh keputusan akhir pada engine workflow
            var finalWorkflow = existingWorkflows.FirstOrDefault(w =>
                string.Equals(w.WorkflowStatus, WorkflowValueConstants.WorkflowStatus.Completed, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(w.WorkflowStatus, WorkflowValueConstants.WorkflowStatus.Approved, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(w.WorkflowStatus, WorkflowValueConstants.WorkflowStatus.Rejected, StringComparison.OrdinalIgnoreCase));

            if (finalWorkflow != null)
            {
                return WorkforcePlanningResult<InitialFormationBatchResponse>.Fail(
                    StatusCodes.Status409Conflict,
                    $"Workflow {finalWorkflow.RequestNumber} untuk batch {batch.BatchNumber} sudah memiliki keputusan akhir ({finalWorkflow.WorkflowStatus}) dan tidak dapat dikembalikan ke Draft.");
            }

            // Cek apakah sudah tersedia workflow aktif yang sah dan mempunyai penugasan approver tahap aktif
            var validActiveWorkflow = existingWorkflows.FirstOrDefault(w =>
                (string.Equals(w.WorkflowStatus, WorkflowValueConstants.WorkflowStatus.Submitted, StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(w.WorkflowStatus, WorkflowValueConstants.WorkflowStatus.InProgress, StringComparison.OrdinalIgnoreCase)) &&
                w.StepInstances.Any(s =>
                    !s.IsDelete &&
                    s.IsCurrentStep &&
                    s.ApproverAssignments.Any(a => !a.IsDelete && a.IsActive)));

            if (validActiveWorkflow != null)
            {
                if (batch.WorkflowInstanceId == validActiveWorkflow.Id &&
                    batch.WorkflowDefinitionId == validActiveWorkflow.WorkflowDefinitionId)
                {
                    return WorkforcePlanningResult<InitialFormationBatchResponse>.Fail(
                        StatusCodes.Status409Conflict,
                        $"Batch {batch.BatchNumber} sudah terhubung secara sah ke workflow {validActiveWorkflow.RequestNumber}.");
                }

                batch.WorkflowInstanceId = validActiveWorkflow.Id;
                batch.WorkflowDefinitionId = validActiveWorkflow.WorkflowDefinitionId;
                batch.RowVersion = Guid.NewGuid();
                batch.UpdateDateTime = now;
                batch.UpdateBy = currentUserId;

                var reconcileNote = $"[{now:yyyy-MM-dd HH:mm:ss} UTC][Pemulihan Rekonsiliasi oleh {actorName}]: Menghubungkan ulang ke workflow {validActiveWorkflow.RequestNumber} ({validActiveWorkflow.WorkflowStatus}). Alasan: {request.Reason.Trim()}";
                batch.Notes = string.IsNullOrWhiteSpace(batch.Notes) ? reconcileNote : $"{batch.Notes}\n{reconcileNote}";

                await _dbContext.SaveChangesAsync(cancellationToken);

                _logger.LogInformation(
                    "Batch {BatchNumber} direkonsiliasi ke workflow sah {RequestNumber} oleh {ActorUserId}.",
                    batch.BatchNumber,
                    validActiveWorkflow.RequestNumber,
                    currentUserId);

                var reconciledResponse = await GetByIdAsync(batch.Id, cancellationToken);
                return WorkforcePlanningResult<InitialFormationBatchResponse>.Ok(
                    reconciledResponse!,
                    $"Referensi batch {batch.BatchNumber} berhasil direkonsiliasi ke workflow {validActiveWorkflow.RequestNumber}.");
            }

            // Tutup / bersihkan workflow yang belum selesai atau tanpa assignment sebelum mengembalikan batch ke Draft
            foreach (var brokenWorkflow in existingWorkflows.Where(w =>
                !string.Equals(w.WorkflowStatus, WorkflowValueConstants.WorkflowStatus.Cancelled, StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(w.WorkflowStatus, WorkflowValueConstants.WorkflowStatus.Withdrawn, StringComparison.OrdinalIgnoreCase)))
            {
                brokenWorkflow.WorkflowStatus = WorkflowValueConstants.WorkflowStatus.Cancelled;
                brokenWorkflow.CancelledAt = now;
                brokenWorkflow.CancellationReason = $"Dibatalkan saat pemulihan batch {batch.BatchNumber} ke Draf oleh {actorName}: {request.Reason.Trim()}";
                brokenWorkflow.IsActive = false;
                brokenWorkflow.UpdateDateTime = now;
                brokenWorkflow.UpdateBy = currentUserId;
            }

            batch.BatchStatus = InitialFormationBatchStatus.Draft;
            batch.WorkflowInstanceId = null;
            batch.WorkflowDefinitionId = null;
            batch.SubmittedAt = null;
            batch.SubmittedByUserId = null;
            batch.ApprovedAt = null;
            batch.ApprovedByUserId = null;
            batch.AppliedAt = null;
            batch.RowVersion = Guid.NewGuid();
            batch.UpdateDateTime = now;
            batch.UpdateBy = currentUserId;

            // PLAN-REPAIR-021 M3: catatan ini tampil apa adanya di layar klien → jam WIB dan istilah Indonesia ("Draf").
            var recoveryNote = $"[{now.AddHours(7):dd-MM-yyyy HH.mm} WIB][Pemulihan ke Draf oleh {actorName}]: Status batch dikembalikan dari Menunggu Persetujuan ke Draf karena alur persetujuan belum terbentuk. Alasan: {request.Reason.Trim()}";
            batch.Notes = string.IsNullOrWhiteSpace(batch.Notes) ? recoveryNote : $"{batch.Notes}\n{recoveryNote}";

            await _dbContext.SaveChangesAsync(cancellationToken);

            _logger.LogInformation(
                "Batch {BatchNumber} berhasil dipulihkan ke Draft oleh {ActorUserId} tanpa mengubah nomor batch, baris formasi, atau dokumen SK.",
                batch.BatchNumber,
                currentUserId);

            var recoveredResponse = await GetByIdAsync(batch.Id, cancellationToken);
            return WorkforcePlanningResult<InitialFormationBatchResponse>.Ok(
                recoveredResponse!,
                $"Batch {batch.BatchNumber} berhasil dipulihkan ke status Draft dan siap diajukan ulang.");
        }

        private static byte[] BuildTemplateWorkbook(
            IReadOnlyList<TemplateUnitOption> units,
            IReadOnlyList<TemplatePositionOption> positions,
            string? hospitalSiteName)
        {
            using var workbook = new XLWorkbook();

            var dataSheet = workbook.Worksheets.Add("Formasi Awal");
            string[] headers =
            [
                "Unit Organisasi",
                "Jabatan",
                "Jumlah Formasi (FTE)",
                "Tanggal Mulai Berlaku"
            ];

            for (var col = 0; col < headers.Length; col++)
            {
                var headerCell = dataSheet.Cell(1, col + 1);
                headerCell.Value = headers[col];
                headerCell.Style.Font.Bold = true;
                headerCell.Style.Fill.BackgroundColor = XLColor.FromHtml("#EEF4FF");
                headerCell.Style.Border.BottomBorder = XLBorderStyleValues.Thin;
            }

            var sampleUnitText = units.Count > 0
                ? $"{SampleRowMarker} {units[0].DropdownLabel}"
                : $"{SampleRowMarker} Pilih Unit dari Referensi Unit";
            var samplePosText = positions.Count > 0
                ? $"{SampleRowMarker} {positions[0].DropdownLabel}"
                : $"{SampleRowMarker} Pilih Jabatan dari Referensi Jabatan";

            dataSheet.Cell(2, 1).Value = sampleUnitText;
            dataSheet.Cell(2, 2).Value = samplePosText;
            dataSheet.Cell(2, 3).Value = 2;
            dataSheet.Cell(2, 4).Value = DateTime.UtcNow.AddDays(14).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            dataSheet.Range("A2:D2").Style.Font.Italic = true;
            dataSheet.Range("A2:D2").Style.Font.FontColor = XLColor.FromHtml("#64748B");
            dataSheet.Range("A2:D2").Style.Fill.BackgroundColor = XLColor.FromHtml("#F8FAFC");
            dataSheet.Range("C2:C500").Style.NumberFormat.Format = "0.##";
            dataSheet.Range("D2:D500").Style.DateFormat.Format = "yyyy-MM-dd";
            dataSheet.SheetView.FreezeRows(1);

            var unitRefSheet = workbook.Worksheets.Add("Referensi Unit");
            unitRefSheet.Cell(1, 1).Value = "Pilihan Unit (Salin / Dropdown)";
            unitRefSheet.Cell(1, 2).Value = "Kode Unit";
            unitRefSheet.Cell(1, 3).Value = "Nama Unit";
            unitRefSheet.Cell(1, 4).Value = "Tipe Unit";
            unitRefSheet.Cell(1, 5).Value = "Rumah Sakit";
            unitRefSheet.Row(1).Style.Font.Bold = true;
            unitRefSheet.Row(1).Style.Fill.BackgroundColor = XLColor.FromHtml("#F1F5F9");

            for (var i = 0; i < units.Count; i++)
            {
                var row = i + 2;
                var u = units[i];
                unitRefSheet.Cell(row, 1).Value = u.DropdownLabel;
                unitRefSheet.Cell(row, 2).Value = u.UnitCode;
                unitRefSheet.Cell(row, 3).Value = u.UnitName;
                unitRefSheet.Cell(row, 4).Value = u.UnitType;
                unitRefSheet.Cell(row, 5).Value = u.SiteName ?? "-";
            }

            var posRefSheet = workbook.Worksheets.Add("Referensi Jabatan");
            posRefSheet.Cell(1, 1).Value = "Pilihan Jabatan (Salin / Dropdown)";
            posRefSheet.Cell(1, 2).Value = "Kode Jabatan";
            posRefSheet.Cell(1, 3).Value = "Nama Jabatan";
            posRefSheet.Cell(1, 4).Value = "Departemen";
            posRefSheet.Row(1).Style.Font.Bold = true;
            posRefSheet.Row(1).Style.Fill.BackgroundColor = XLColor.FromHtml("#F1F5F9");

            for (var i = 0; i < positions.Count; i++)
            {
                var row = i + 2;
                var p = positions[i];
                posRefSheet.Cell(row, 1).Value = p.DropdownLabel;
                posRefSheet.Cell(row, 2).Value = p.PositionCode;
                posRefSheet.Cell(row, 3).Value = p.PositionName;
                posRefSheet.Cell(row, 4).Value = p.DepartmentName ?? "-";
            }

            if (units.Count > 0)
            {
                var unitValidation = dataSheet.Range("A2:A500").CreateDataValidation();
                unitValidation.IgnoreBlanks = true;
                unitValidation.InCellDropdown = true;
                unitValidation.ErrorStyle = XLErrorStyle.Warning;
                unitValidation.InputTitle = "Unit Organisasi";
                unitValidation.InputMessage = "Pilih unit organisasi aktif dari daftar dropdown sheet Referensi Unit.";
                unitValidation.ErrorTitle = "Pilihan Unit Tidak Ada di Daftar";
                unitValidation.ErrorMessage = "Pastikan memilih Unit Organisasi dari daftar Referensi Unit.";
                unitValidation.List($"'Referensi Unit'!$A$2:$A${units.Count + 1}", true);
            }

            if (positions.Count > 0)
            {
                var posValidation = dataSheet.Range("B2:B500").CreateDataValidation();
                posValidation.IgnoreBlanks = true;
                posValidation.InCellDropdown = true;
                posValidation.ErrorStyle = XLErrorStyle.Warning;
                posValidation.InputTitle = "Jabatan";
                posValidation.InputMessage = "Pilih jabatan aktif dari daftar dropdown sheet Referensi Jabatan.";
                posValidation.ErrorTitle = "Pilihan Jabatan Tidak Ada di Daftar";
                posValidation.ErrorMessage = "Pastikan memilih Jabatan dari daftar Referensi Jabatan.";
                posValidation.List($"'Referensi Jabatan'!$A$2:$A${positions.Count + 1}", true);
            }

            var qtyValidation = dataSheet.Range("C2:C500").CreateDataValidation();
            qtyValidation.IgnoreBlanks = true;
            qtyValidation.ErrorStyle = XLErrorStyle.Warning;
            qtyValidation.InputTitle = "Jumlah Formasi (FTE)";
            qtyValidation.InputMessage = "Isi angka lebih besar dari 0 (misal 5 atau 2.5).";
            qtyValidation.ErrorTitle = "Jumlah Formasi Tidak Valid";
            qtyValidation.ErrorMessage = "Jumlah formasi harus angka lebih besar dari 0.";
            qtyValidation.Decimal.GreaterThan(0);

            var guideSheet = workbook.Worksheets.Add("Petunjuk");
            guideSheet.Cell(1, 1).Value = "Bagian";
            guideSheet.Cell(1, 2).Value = "Petunjuk Pengisian Template Formasi Awal";
            guideSheet.Row(1).Style.Font.Bold = true;
            guideSheet.Row(1).Style.Fill.BackgroundColor = XLColor.FromHtml("#EEF4FF");

            var guideRows = new (string Section, string Description)[]
            {
                ("Cakupan Rumah Sakit", string.IsNullOrWhiteSpace(hospitalSiteName)
                    ? "Semua rumah sakit aktif yang sesuai dengan unit pada cakupan Anda."
                    : $"Disediakan khusus untuk rumah sakit: {hospitalSiteName} ({units.Count} unit aktif tersedia)."),
                ("Sheet 'Formasi Awal'", "Isi data formasi pada baris ke-3 ke bawah (atau timpa baris ke-2). Baris bertanda '[CONTOH - JANGAN DIIMPOR]' otomatis dilewati bila dibiarkan."),
                ("Kolom Unit Organisasi", "Pilih dari dropdown (format: Kode — Nama) atau isi kode/nama unik unit yang sesuai sheet 'Referensi Unit'."),
                ("Kolom Jabatan", "Pilih dari dropdown (format: Kode — Nama) atau isi kode/nama jabatan sesuai sheet 'Referensi Jabatan'."),
                ("Kolom Jumlah Formasi", "Masukkan angka formasi > 0 dalam FTE (contoh: 5 atau 2.5)."),
                ("Kolom Tanggal Mulai Berlaku", "Gunakan format tanggal YYYY-MM-DD (contoh: 2026-12-01)."),
                ("Aturan VR-WFP-11", "Setiap pasangan Unit Organisasi + Jabatan tidak boleh ganda dalam satu batch, batch lain yang sedang aktif, maupun Buku Formasi yang sudah terbentuk."),
                ("Batas & Keamanan", $"Unggahan maksimal {MaxImportDataRows} baris per berkas .xlsx. Berkas ber-makro VBA, tautan eksternal, atau sel berisi formula (=) ditolak sistem.")
            };

            for (var i = 0; i < guideRows.Length; i++)
            {
                guideSheet.Cell(i + 2, 1).Value = guideRows[i].Section;
                guideSheet.Cell(i + 2, 1).Style.Font.Bold = true;
                guideSheet.Cell(i + 2, 2).Value = guideRows[i].Description;
            }

            dataSheet.Columns().AdjustToContents();
            dataSheet.Column(1).Width = Math.Max(dataSheet.Column(1).Width, 40);
            dataSheet.Column(2).Width = Math.Max(dataSheet.Column(2).Width, 40);
            dataSheet.Column(3).Width = Math.Max(dataSheet.Column(3).Width, 24);
            dataSheet.Column(4).Width = Math.Max(dataSheet.Column(4).Width, 24);

            unitRefSheet.Columns().AdjustToContents();
            posRefSheet.Columns().AdjustToContents();
            guideSheet.Columns().AdjustToContents();

            unitRefSheet.Protect();
            posRefSheet.Protect();
            guideSheet.Protect();

            using var memoryStream = new MemoryStream();
            workbook.SaveAs(memoryStream);
            return memoryStream.ToArray();
        }

        private static string? ValidateWorkbookZipSecurity(MemoryStream memoryStream)
        {
            var header = new byte[4];
            var read = memoryStream.Read(header, 0, 4);
            if (read < 4 || header[0] != 0x50 || header[1] != 0x4B)
            {
                return "Berkas Excel tidak valid. Pastikan Anda mengunggah berkas .xlsx standar.";
            }

            memoryStream.Position = 0;
            try
            {
                using var archive = new ZipArchive(memoryStream, ZipArchiveMode.Read, leaveOpen: true);
                long totalUncompressed = 0;

                foreach (var entry in archive.Entries)
                {
                    var normalizedName = entry.FullName.Replace('\\', '/');
                    if (normalizedName.EndsWith("/vbaProject.bin", StringComparison.OrdinalIgnoreCase) ||
                        normalizedName.Contains("vbaProject.bin", StringComparison.OrdinalIgnoreCase) ||
                        normalizedName.Contains("externalLinks/", StringComparison.OrdinalIgnoreCase))
                    {
                        return "Berkas Excel mengandung makro VBA atau tautan eksternal yang tidak diizinkan.";
                    }

                    if (entry.Length > MaxUncompressedImportBytes)
                    {
                        return "Ukuran isi berkas Excel yang diekstrak melebihi batas keamanan sistem.";
                    }

                    totalUncompressed += Math.Max(0, entry.Length);
                    if (totalUncompressed > MaxUncompressedImportBytes)
                    {
                        return "Ukuran total isi berkas Excel melebihi batas keamanan 50 MB.";
                    }
                }
            }
            catch (InvalidDataException)
            {
                return "Struktur arsip .xlsx rusak atau tidak dapat dibuka.";
            }

            return null;
        }

        private static IXLWorksheet? ResolveImportDataWorksheet(XLWorkbook workbook)
        {
            IXLWorksheet? candidate = null;
            if (workbook.TryGetWorksheet("Formasi Awal", out var preferred))
            {
                candidate = preferred;
            }
            else if (workbook.TryGetWorksheet("Template Formasi Awal", out var legacy))
            {
                candidate = legacy;
            }
            else
            {
                candidate = workbook.Worksheets.FirstOrDefault();
            }

            if (candidate == null)
            {
                return null;
            }

            var h1 = candidate.Cell(1, 1).GetString().Trim();
            var h2 = candidate.Cell(1, 2).GetString().Trim();
            var h3 = candidate.Cell(1, 3).GetString().Trim();
            var h4 = candidate.Cell(1, 4).GetString().Trim();

            var validH1 = IsHeaderMatch(h1, "Unit Organisasi", "OrganizationUnitId");
            var validH2 = IsHeaderMatch(h2, "Jabatan", "PositionId");
            var validH3 = IsHeaderMatch(h3, "Jumlah Formasi (FTE)", "Jumlah Formasi", "FormationQuantity");
            var validH4 = IsHeaderMatch(h4, "Tanggal Mulai Berlaku", "EffectiveStartDate");

            return validH1 && validH2 && validH3 && validH4 ? candidate : null;
        }

        private static bool IsHeaderMatch(string actual, params string[] expectedAliases)
        {
            return expectedAliases.Any(alias => string.Equals(actual, alias, StringComparison.OrdinalIgnoreCase));
        }

        private async Task<ImportLookupContext> BuildImportLookupContextAsync(
            Guid currentUserId,
            CancellationToken cancellationToken)
        {
            var scopedUnitIds = await GetScopedOrganizationUnitIdsAsync(currentUserId, cancellationToken);

            var units = await _dbContext.MstOrganizationUnits.AsNoTracking()
                .Include(u => u.HospitalSite)
                .Where(u => !u.IsDelete && u.IsActive)
                .Select(u => new LookupUnitItem(
                    u.Id,
                    u.UnitCode.Trim(),
                    u.UnitName.Trim(),
                    u.HospitalSiteId,
                    u.HospitalSite != null ? u.HospitalSite.SiteName : null))
                .ToListAsync(cancellationToken);

            var positions = await _dbContext.MstPositions.AsNoTracking()
                .Include(p => p.Department)
                .Where(p => !p.IsDelete && p.IsActive)
                .Select(p => new LookupPositionItem(
                    p.Id,
                    p.PositionCode.Trim(),
                    p.PositionName.Trim(),
                    p.Department != null ? p.Department.DepartmentName : null))
                .ToListAsync(cancellationToken);

            var unitById = units.ToDictionary(u => u.Id);
            var unitByLabel = new Dictionary<string, List<LookupUnitItem>>(StringComparer.OrdinalIgnoreCase);
            var unitByCode = new Dictionary<string, List<LookupUnitItem>>(StringComparer.OrdinalIgnoreCase);
            var unitByName = new Dictionary<string, List<LookupUnitItem>>(StringComparer.OrdinalIgnoreCase);

            foreach (var u in units)
            {
                AddIndexEntry(unitByCode, u.UnitCode, u);
                AddIndexEntry(unitByName, u.UnitName, u);
                AddIndexEntry(unitByLabel, $"{u.UnitCode} — {u.UnitName}", u);
                AddIndexEntry(unitByLabel, $"{u.UnitCode} - {u.UnitName}", u);
                if (!string.IsNullOrWhiteSpace(u.SiteName))
                {
                    AddIndexEntry(unitByLabel, $"{u.UnitCode} — {u.UnitName} ({u.SiteName.Trim()})", u);
                    AddIndexEntry(unitByLabel, $"{u.UnitCode} - {u.UnitName} ({u.SiteName.Trim()})", u);
                }
            }

            var posById = positions.ToDictionary(p => p.Id);
            var posByLabel = new Dictionary<string, List<LookupPositionItem>>(StringComparer.OrdinalIgnoreCase);
            var posByCode = new Dictionary<string, List<LookupPositionItem>>(StringComparer.OrdinalIgnoreCase);
            var posByName = new Dictionary<string, List<LookupPositionItem>>(StringComparer.OrdinalIgnoreCase);

            foreach (var p in positions)
            {
                AddIndexEntry(posByCode, p.PositionCode, p);
                AddIndexEntry(posByName, p.PositionName, p);
                AddIndexEntry(posByLabel, $"{p.PositionCode} — {p.PositionName}", p);
                AddIndexEntry(posByLabel, $"{p.PositionCode} - {p.PositionName}", p);
                if (!string.IsNullOrWhiteSpace(p.DepartmentName))
                {
                    AddIndexEntry(posByLabel, $"{p.PositionCode} — {p.PositionName} ({p.DepartmentName.Trim()})", p);
                    AddIndexEntry(posByLabel, $"{p.PositionCode} - {p.PositionName} ({p.DepartmentName.Trim()})", p);
                }
            }

            return new ImportLookupContext(
                scopedUnitIds,
                unitById, unitByLabel, unitByCode, unitByName,
                posById, posByLabel, posByCode, posByName);
        }

        private static void AddIndexEntry<T>(Dictionary<string, List<T>> index, string key, T item)
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                return;
            }

            var normalized = key.Trim();
            if (!index.TryGetValue(normalized, out var bucket))
            {
                bucket = new List<T>();
                index[normalized] = bucket;
            }

            bucket.Add(item);
        }

        private static (LookupUnitItem? Unit, string? ErrorMessage) ResolveOrganizationUnit(
            string rawValue,
            Guid? expectedHospitalSiteId,
            ImportLookupContext context)
        {
            var resolved = ResolveLookupEntity(
                rawValue,
                "Unit organisasi",
                context.UnitById,
                context.UnitByLabel,
                context.UnitByCode,
                context.UnitByName);

            if (resolved.ErrorMessage != null || resolved.Item == null)
            {
                return (null, resolved.ErrorMessage);
            }

            if (context.ScopedUnitIds != null && !context.ScopedUnitIds.Contains(resolved.Item.Id))
            {
                return (null, $"Unit organisasi '{resolved.Item.UnitName}' berada di luar cakupan unit kerja Anda (VR-WFP-38).");
            }

            if (expectedHospitalSiteId.HasValue &&
                expectedHospitalSiteId.Value != Guid.Empty &&
                resolved.Item.HospitalSiteId.HasValue &&
                resolved.Item.HospitalSiteId.Value != expectedHospitalSiteId.Value)
            {
                return (null, $"Unit organisasi '{resolved.Item.UnitName}' bukan milik rumah sakit yang dipilih pada batch ini.");
            }

            return (resolved.Item, null);
        }

        private static (LookupPositionItem? Position, string? ErrorMessage) ResolvePosition(
            string rawValue,
            ImportLookupContext context)
        {
            var resolved = ResolveLookupEntity(
                rawValue,
                "Jabatan",
                context.PositionById,
                context.PositionByLabel,
                context.PositionByCode,
                context.PositionByName);

            return (resolved.Item, resolved.ErrorMessage);
        }

        private static (T? Item, string? ErrorMessage) ResolveLookupEntity<T>(
            string rawValue,
            string entityLabel,
            IReadOnlyDictionary<Guid, T> byId,
            IReadOnlyDictionary<string, List<T>> byLabel,
            IReadOnlyDictionary<string, List<T>> byCode,
            IReadOnlyDictionary<string, List<T>> byName) where T : class
        {
            var trimmed = rawValue.Trim();
            if (string.IsNullOrWhiteSpace(trimmed))
            {
                return (null, $"{entityLabel} wajib diisi.");
            }

            if (Guid.TryParse(trimmed, out var parsedId))
            {
                return byId.TryGetValue(parsedId, out var foundById)
                    ? (foundById, null)
                    : (null, $"{entityLabel} dengan ID '{trimmed}' tidak ditemukan atau tidak aktif.");
            }

            if (byLabel.TryGetValue(trimmed, out var byLabelMatches))
            {
                return byLabelMatches.Count == 1
                    ? (byLabelMatches[0], null)
                    : (null, $"{entityLabel} '{trimmed}' cocok dengan {byLabelMatches.Count} master data. Gunakan label disambiguasi pada sheet referensi.");
            }

            if (byCode.TryGetValue(trimmed, out var byCodeMatches))
            {
                return byCodeMatches.Count == 1
                    ? (byCodeMatches[0], null)
                    : (null, $"{entityLabel} berkode '{trimmed}' dimiliki lebih dari satu unit/departemen ({byCodeMatches.Count} hasil). Pilih langsung format 'Kode — Nama (...)' dari dropdown template.");
            }

            if (byName.TryGetValue(trimmed, out var byNameMatches))
            {
                return byNameMatches.Count == 1
                    ? (byNameMatches[0], null)
                    : (null, $"{entityLabel} bernama '{trimmed}' dimiliki lebih dari satu unit/departemen ({byNameMatches.Count} hasil). Pilih langsung format 'Kode — Nama' dari dropdown template.");
            }

            return (null, $"{entityLabel} '{trimmed}' tidak ditemukan atau tidak aktif.");
        }

        private static string ReadRawExcelCell(IXLCell cell)
        {
            if (cell.IsEmpty())
            {
                return string.Empty;
            }

            if (cell.HasFormula)
            {
                return $"={cell.FormulaA1}";
            }

            if (cell.DataType == XLDataType.DateTime)
            {
                return cell.GetDateTime().ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            }

            if (cell.DataType == XLDataType.Number)
            {
                return cell.GetDouble().ToString("0.######", CultureInfo.InvariantCulture);
            }

            return cell.GetString().Trim();
        }

        private static bool IsSampleImportRow(string rawUnit, string rawPos)
        {
            return rawUnit.StartsWith("[CONTOH", StringComparison.OrdinalIgnoreCase) ||
                   rawPos.StartsWith("[CONTOH", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(rawUnit.Trim(), "00000000-0000-0000-0000-000000000000", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(rawPos.Trim(), "00000000-0000-0000-0000-000000000000", StringComparison.OrdinalIgnoreCase);
        }

        private static bool HasDangerousFormula(IXLCell cell, string rawText, bool isTextField)
        {
            if (cell.HasFormula)
            {
                return true;
            }

            if (string.IsNullOrWhiteSpace(rawText))
            {
                return false;
            }

            var trimmed = rawText.TrimStart();
            if (trimmed.StartsWith('=') || trimmed.StartsWith('+') || trimmed.StartsWith('@'))
            {
                return true;
            }

            return isTextField && trimmed.StartsWith('-');
        }

        private static bool TryParseImportQuantity(IXLCell cell, string rawText, out decimal quantity)
        {
            quantity = 0m;
            if (cell.DataType == XLDataType.Number)
            {
                var numericValue = Convert.ToDecimal(cell.GetDouble(), CultureInfo.InvariantCulture);
                if (numericValue > 0m && numericValue <= 999999.99m)
                {
                    quantity = Math.Round(numericValue, 2, MidpointRounding.AwayFromZero);
                    return true;
                }

                return false;
            }

            var text = rawText.Trim();
            if (string.IsNullOrWhiteSpace(text))
            {
                return false;
            }

            var useIdCulture = text.Contains(',');
            if (decimal.TryParse(
                    text,
                    NumberStyles.AllowDecimalPoint,
                    useIdCulture ? CultureInfo.GetCultureInfo("id-ID") : CultureInfo.InvariantCulture,
                    out var parsed) &&
                parsed > 0m &&
                parsed <= 999999.99m)
            {
                quantity = Math.Round(parsed, 2, MidpointRounding.AwayFromZero);
                return true;
            }

            return false;
        }

        private static bool TryParseImportDate(IXLCell cell, string rawText, out DateOnly date)
        {
            date = default;
            if (cell.DataType == XLDataType.DateTime)
            {
                date = DateOnly.FromDateTime(cell.GetDateTime());
                return true;
            }

            var trimmed = rawText.Trim();
            if (string.IsNullOrWhiteSpace(trimmed))
            {
                return false;
            }

            string[] formats = ["yyyy-MM-dd", "dd/MM/yyyy", "d/M/yyyy", "dd-MM-yyyy", "d-M-yyyy"];
            return DateOnly.TryParseExact(trimmed, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out date);
        }

        private async Task<HashSet<Guid>?> GetScopedOrganizationUnitIdsAsync(Guid userId, CancellationToken cancellationToken)
        {
            if (userId == Guid.Empty)
                return null;

            var user = await _dbContext.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

            if (user == null || !user.WorkforceProfileId.HasValue)
                return null;

            var now = DateTime.UtcNow;

            var managerialAssignments = await _dbContext.WfpOrganizationAssignments
                .AsNoTracking()
                .Where(a => a.WorkforceProfileId == user.WorkforceProfileId.Value &&
                            a.IsActive && !a.IsDelete && !a.IsCancel &&
                            a.IsManagerialAssignment &&
                            a.EffectiveStartDate <= now &&
                            (!a.EffectiveEndDate.HasValue || a.EffectiveEndDate.Value >= now))
                .ToListAsync(cancellationToken);

            if (managerialAssignments.Count == 0)
            {
                return null;
            }

            var baseUnitIds = new HashSet<Guid>();
            foreach (var a in managerialAssignments)
            {
                if (a.OrganizationUnitId.HasValue && a.OrganizationUnitId.Value != Guid.Empty)
                {
                    baseUnitIds.Add(a.OrganizationUnitId.Value);
                }
                else if (a.DepartmentId != Guid.Empty)
                {
                    var mappedUnits = await _dbContext.MstOrganizationUnits
                        .AsNoTracking()
                        .Where(u => u.DepartmentId == a.DepartmentId && !u.IsDelete)
                        .Select(u => u.Id)
                        .ToListAsync(cancellationToken);

                    foreach (var mu in mappedUnits) baseUnitIds.Add(mu);
                }
            }

            if (baseUnitIds.Count == 0)
                return null;

            var allScopedUnits = new HashSet<Guid>(baseUnitIds);
            var currentLevel = baseUnitIds.ToList();

            while (currentLevel.Count > 0)
            {
                var childUnits = await _dbContext.MstOrganizationUnits
                    .AsNoTracking()
                    .Where(u => u.ParentOrganizationUnitId.HasValue &&
                                currentLevel.Contains(u.ParentOrganizationUnitId.Value) &&
                                !u.IsDelete)
                    .Select(u => u.Id)
                    .ToListAsync(cancellationToken);

                currentLevel = childUnits.Where(id => allScopedUnits.Add(id)).ToList();
            }

            return allScopedUnits;
        }

        private sealed record TemplateUnitOption(
            Guid Id,
            string UnitCode,
            string UnitName,
            string UnitType,
            string? SiteName,
            string DropdownLabel);

        private sealed record TemplatePositionOption(
            Guid Id,
            string PositionCode,
            string PositionName,
            string? DepartmentName,
            string DropdownLabel);

        private sealed record LookupUnitItem(
            Guid Id,
            string UnitCode,
            string UnitName,
            Guid? HospitalSiteId,
            string? SiteName);

        private sealed record LookupPositionItem(
            Guid Id,
            string PositionCode,
            string PositionName,
            string? DepartmentName);

        private sealed record ImportLookupContext(
            HashSet<Guid>? ScopedUnitIds,
            Dictionary<Guid, LookupUnitItem> UnitById,
            Dictionary<string, List<LookupUnitItem>> UnitByLabel,
            Dictionary<string, List<LookupUnitItem>> UnitByCode,
            Dictionary<string, List<LookupUnitItem>> UnitByName,
            Dictionary<Guid, LookupPositionItem> PositionById,
            Dictionary<string, List<LookupPositionItem>> PositionByLabel,
            Dictionary<string, List<LookupPositionItem>> PositionByCode,
            Dictionary<string, List<LookupPositionItem>> PositionByName);

        private sealed record ParsedImportCandidate(
            int ExcelRowNumber,
            string RawUnit,
            string RawPosition,
            string RawQuantity,
            string RawEffectiveStartDate,
            LookupUnitItem Unit,
            LookupPositionItem Position,
            InitialFormationBatchRowRequest RowRequest);
    }
}
