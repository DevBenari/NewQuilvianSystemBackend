using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.MasterData.DTOs;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.MasterData.Enums;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.MasterData.Models;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Enums;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.AttendanceAndSchedule.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Services.Logging;
using QuilvianSystemBackend.Services.Notification;

namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.MasterData.Services;

/// <summary>
/// Master data CRM (<c>BE-CRM-103</c>, <c>02-backend-architecture.md</c> 24.1): kategori pengaduan,
/// target tingkat, dan pengaturan CRM beserta peringatan data.
///
/// <para>
/// Setiap perintah ubah satu <c>SaveChangesAsync</c> (satu transaksi), lalu dicatat <c>LoggerService</c>
/// dengan isi perubahan di teks pesan (<c>NFR-017</c>; payload tidak ditulis logger).
/// </para>
///
/// <para>
/// <b>Perubahan target tingkat tidak menyentuh pengaduan yang sudah ada.</b> Target pengaduan disimpan
/// pada pengaduan itu sendiri (<c>ResolutionDueAt</c>) saat diterima atau saat tingkatnya diubah, sehingga
/// target baru hanya berlaku untuk pengaduan sesudahnya (24.1 catatan desain).
/// </para>
/// </summary>
public sealed partial class CrmMasterDataService
{
    private const string LogCategory = "Corporate.CustomerRelationshipManagement.MasterData";

    public const int CategoryCodeMaxLength = 20;
    public const int CategoryNameMaxLength = 100;
    public const int CategoryDescriptionMaxLength = 300;
    public const int LevelDisplayNameMaxLength = 30;
    public const int MaxTargetHours = 8760;
    public const int ClinicalKeywordBlocklistMaxLength = 1000;

    public const string WarningDefaultCalendarMissing = "DEFAULT_CALENDAR_MISSING";
    public const string WarningConfiguredCalendarInactive = "CONFIGURED_CALENDAR_INACTIVE";
    public const string WarningServiceUnitWithoutDepartment = "SERVICE_UNIT_WITHOUT_DEPARTMENT";
    public const string WarningEmailDisabled = "EMAIL_DISABLED";

    /// <summary>Rentang pengaturan dari kamus data <c>MstCrmSetting</c> (<c>VAL-64</c>).</summary>
    private static readonly SettingRange[] SettingRanges =
    [
        new(nameof(UpdateCrmSettingRequest.InitialResponseHours), "Batas tanggapan awal", 1, 168, "jam", r => r.InitialResponseHours),
        new(nameof(UpdateCrmSettingRequest.ComplaintDueSoonHours), "Pengingat mendekati target", 1, 72, "jam", r => r.ComplaintDueSoonHours),
        new(nameof(UpdateCrmSettingRequest.SurveyLinkValidityDays), "Masa berlaku tautan survei", 1, 30, "hari", r => r.SurveyLinkValidityDays),
        new(nameof(UpdateCrmSettingRequest.SurveySendDelayMinutes), "Jeda kirim survei", 0, 1440, "menit", r => r.SurveySendDelayMinutes),
        new(nameof(UpdateCrmSettingRequest.LowNpsMax), "Batas NPS rendah", 0, 10, null, r => r.LowNpsMax),
        new(nameof(UpdateCrmSettingRequest.LowIkmItemMax), "Batas nilai unsur IKM rendah", 1, 4, null, r => r.LowIkmItemMax),
        new(nameof(UpdateCrmSettingRequest.MembershipExpiryReminderDays), "Pengingat membership berakhir", 1, 90, "hari", r => r.MembershipExpiryReminderDays),
        new(nameof(UpdateCrmSettingRequest.LeadUncontactedDays), "Calon pasien belum dihubungi", 1, 30, "hari", r => r.LeadUncontactedDays),
        new(nameof(UpdateCrmSettingRequest.PostDischargeCallDay), "Telepon pasca pulang", 1, 30, "hari", r => r.PostDischargeCallDay),
        new(nameof(UpdateCrmSettingRequest.CampaignEmailBatchSize), "Email kampanye per putaran", 1, 500, null, r => r.CampaignEmailBatchSize)
    ];

    private readonly ApplicationDbContext _context;
    private readonly CrmWorkingDayCalculator _workingDayCalculator;
    private readonly LoggerService _loggerService;
    private readonly IOptions<SmtpEmailOptions> _smtpOptions;

    public CrmMasterDataService(
        ApplicationDbContext context,
        CrmWorkingDayCalculator workingDayCalculator,
        LoggerService loggerService,
        IOptions<SmtpEmailOptions> smtpOptions)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _workingDayCalculator = workingDayCalculator ?? throw new ArgumentNullException(nameof(workingDayCalculator));
        _loggerService = loggerService ?? throw new ArgumentNullException(nameof(loggerService));
        _smtpOptions = smtpOptions ?? throw new ArgumentNullException(nameof(smtpOptions));
    }

    // =================================================================
    // Kategori pengaduan
    // =================================================================

    public async Task<List<CrmComplaintCategoryResponse>> GetComplaintCategoriesAsync(
        bool includeInactive,
        CancellationToken cancellationToken = default)
    {
        var query = _context.MstCrmComplaintCategories.AsNoTracking().Where(x => !x.IsDelete);
        if (!includeInactive)
        {
            query = query.Where(x => x.IsActive);
        }

        var rows = await query.OrderBy(x => x.CategoryName).ThenBy(x => x.CategoryCode).ToListAsync(cancellationToken);
        return rows.Select(MapCategory).ToList();
    }

    public async Task<CrmComplaintCategoryResponse> CreateComplaintCategoryAsync(
        UpsertCrmComplaintCategoryRequest request,
        Guid actorUserId,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var errors = new List<CrmFieldError>();
        var code = ValidateCategoryCode(request.CategoryCode, errors);
        var (name, description) = ValidateCategoryText(request, errors);
        ThrowIfInvalid(errors);

        if (await _context.MstCrmComplaintCategories.AnyAsync(x => x.CategoryCode == code && !x.IsDelete, cancellationToken))
        {
            throw new CrmConflictException($"Kode kategori {code} sudah dipakai.");
        }

        var now = DateTime.UtcNow;
        var category = new MstCrmComplaintCategory
        {
            CategoryCode = code!,
            CategoryName = name!,
            Description = description,
            IsActive = request.IsActive,
            CreateDateTime = now,
            CreateBy = actorUserId
        };
        _context.MstCrmComplaintCategories.Add(category);

        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex)
        {
            // Dua penambahan serentak dengan kode sama ditahan index unik tersaring.
            throw new CrmConflictException($"Kode kategori {code} sudah dipakai.", ex);
        }

        await AuditAsync(
            "ComplaintCategory.Create",
            $"Kategori pengaduan {category.CategoryCode} \"{category.CategoryName}\" ditambahkan, aktif {YesNo(category.IsActive)}.");

        return MapCategory(category);
    }

    public async Task<CrmComplaintCategoryResponse> UpdateComplaintCategoryAsync(
        Guid id,
        UpsertCrmComplaintCategoryRequest request,
        Guid actorUserId,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var category = await _context.MstCrmComplaintCategories.FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete, cancellationToken)
            ?? throw new CrmNotFoundException("Kategori pengaduan tidak ditemukan.");

        var errors = new List<CrmFieldError>();
        if (!string.IsNullOrWhiteSpace(request.CategoryCode) &&
            !string.Equals(request.CategoryCode.Trim(), category.CategoryCode, StringComparison.OrdinalIgnoreCase))
        {
            errors.Add(new CrmFieldError(nameof(request.CategoryCode), "Kode kategori tidak dapat diubah."));
        }

        var (name, description) = ValidateCategoryText(request, errors);
        ThrowIfInvalid(errors);

        var before = $"\"{category.CategoryName}\", aktif {YesNo(category.IsActive)}";
        category.CategoryName = name!;
        category.Description = description;
        category.IsActive = request.IsActive;
        category.UpdateDateTime = DateTime.UtcNow;
        category.UpdateBy = actorUserId;

        await _context.SaveChangesAsync(cancellationToken);
        await AuditAsync(
            "ComplaintCategory.Update",
            $"Kategori pengaduan {category.CategoryCode} diubah: {before} → \"{category.CategoryName}\", aktif {YesNo(category.IsActive)}.");

        return MapCategory(category);
    }

    // =================================================================
    // Target tingkat
    // =================================================================

    public async Task<List<CrmComplaintLevelTargetResponse>> GetComplaintLevelTargetsAsync(CancellationToken cancellationToken = default)
    {
        var rows = await _context.MstCrmComplaintLevelTargets
            .AsNoTracking()
            .Where(x => !x.IsDelete)
            .OrderBy(x => x.Level)
            .ToListAsync(cancellationToken);
        return rows.Select(MapLevelTarget).ToList();
    }

    public async Task<CrmComplaintLevelTargetResponse> UpdateComplaintLevelTargetAsync(
        CrmComplaintLevel level,
        UpdateCrmComplaintLevelTargetRequest request,
        Guid actorUserId,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (!Enum.IsDefined(level))
        {
            throw new CrmNotFoundException("Tingkat pengaduan tidak dikenal.");
        }

        var errors = new List<CrmFieldError>();
        var displayName = request.DisplayName?.Trim();
        if (string.IsNullOrEmpty(displayName) || displayName.Length > LevelDisplayNameMaxLength)
        {
            errors.Add(new CrmFieldError(nameof(request.DisplayName), $"Nama tingkat wajib diisi, paling panjang {LevelDisplayNameMaxLength} karakter."));
        }

        var color = request.ColorHex?.Trim().ToUpperInvariant();
        if (color is null || !ColorHexPattern().IsMatch(color))
        {
            errors.Add(new CrmFieldError(nameof(request.ColorHex), "Warna wajib berformat #RRGGBB, contoh #F9A825."));
        }

        switch (request.ResolutionTargetUnit)
        {
            case CrmTargetUnit.Hours when request.ResolutionTargetValue is < 1 or > MaxTargetHours:
                errors.Add(new CrmFieldError(nameof(request.ResolutionTargetValue), $"Target selesai harus 1–{MaxTargetHours} jam."));
                break;
            case CrmTargetUnit.WorkingDays when request.ResolutionTargetValue is < 1 or > CrmWorkingDayCalculator.MaxWorkingDays:
                errors.Add(new CrmFieldError(nameof(request.ResolutionTargetValue), $"Target selesai harus 1–{CrmWorkingDayCalculator.MaxWorkingDays} hari kerja."));
                break;
            case CrmTargetUnit.Hours:
            case CrmTargetUnit.WorkingDays:
                break;
            default:
                errors.Add(new CrmFieldError(nameof(request.ResolutionTargetUnit), "Satuan target wajib Jam atau Hari kerja."));
                break;
        }

        ThrowIfInvalid(errors);

        var target = await _context.MstCrmComplaintLevelTargets.FirstOrDefaultAsync(x => x.Level == level && !x.IsDelete, cancellationToken)
            ?? throw new CrmNotFoundException("Target tingkat belum tersedia. Jalankan data master awal CRM.");

        if (target.RowVersion != request.ExpectedRowVersion)
        {
            throw new CrmConflictException("Target tingkat sudah diubah pengguna lain. Muat ulang lalu coba lagi.");
        }

        var before = DescribeTarget(target);
        target.DisplayName = displayName!;
        target.ColorHex = color!;
        target.ResolutionTargetValue = request.ResolutionTargetValue;
        target.ResolutionTargetUnit = request.ResolutionTargetUnit;
        target.EscalateToManagement = request.EscalateToManagement;
        target.RowVersion = Guid.NewGuid();
        target.UpdateDateTime = DateTime.UtcNow;
        target.UpdateBy = actorUserId;

        await _context.SaveChangesAsync(cancellationToken);
        await AuditAsync(
            "ComplaintLevelTarget.Update",
            $"Target tingkat {level} diubah: {before} → {DescribeTarget(target)}. Berlaku untuk pengaduan yang diterima sesudahnya.");

        return MapLevelTarget(target);
    }

    // =================================================================
    // Pengaturan
    // =================================================================

    public async Task<CrmSettingResponse> GetSettingAsync(CancellationToken cancellationToken = default)
    {
        var setting = await _context.MstCrmSettings
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.SettingCode == MstCrmSetting.DefaultSettingCode && !x.IsDelete, cancellationToken);

        return await BuildSettingResponseAsync(setting, cancellationToken);
    }

    public async Task<CrmSettingResponse> UpdateSettingAsync(
        UpdateCrmSettingRequest request,
        Guid actorUserId,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var errors = new List<CrmFieldError>();
        foreach (var range in SettingRanges)
        {
            var value = range.Read(request);
            if (value < range.Min || value > range.Max)
            {
                var unit = range.Unit is null ? string.Empty : " " + range.Unit;
                errors.Add(new CrmFieldError(range.Field, $"{range.Label} harus {range.Min}–{range.Max}{unit}."));
            }
        }

        if (request.SurveySendWindowStart >= request.SurveySendWindowEnd)
        {
            errors.Add(new CrmFieldError(
                nameof(request.SurveySendWindowStart),
                "Jam mulai jendela kirim survei harus sebelum jam akhir."));
        }

        var blocklist = NormalizeBlocklist(request.ClinicalKeywordBlocklist);
        if (blocklist is { Length: > ClinicalKeywordBlocklistMaxLength })
        {
            errors.Add(new CrmFieldError(
                nameof(request.ClinicalKeywordBlocklist),
                $"Daftar kata klinis paling panjang {ClinicalKeywordBlocklistMaxLength} karakter."));
        }

        if (request.WorkCalendarId is Guid calendarId &&
            !await _context.Set<MstWorkCalendar>().AnyAsync(x => x.Id == calendarId && x.IsActive && !x.IsDelete && !x.IsCancel, cancellationToken))
        {
            errors.Add(new CrmFieldError(nameof(request.WorkCalendarId), "Kalender kerja tidak ditemukan atau sudah nonaktif."));
        }

        ThrowIfInvalid(errors);

        var now = DateTime.UtcNow;
        var setting = await _context.MstCrmSettings
            .FirstOrDefaultAsync(x => x.SettingCode == MstCrmSetting.DefaultSettingCode && !x.IsDelete, cancellationToken);

        string before;
        if (setting is null)
        {
            setting = new MstCrmSetting { CreateDateTime = now, CreateBy = actorUserId };
            _context.MstCrmSettings.Add(setting);
            before = "(belum ada)";
        }
        else
        {
            if (request.ExpectedRowVersion != setting.RowVersion)
            {
                throw new CrmConflictException("Pengaturan sudah diubah pengguna lain. Muat ulang lalu coba lagi.");
            }

            before = DescribeSetting(setting);
            setting.UpdateDateTime = now;
            setting.UpdateBy = actorUserId;
        }

        setting.InitialResponseHours = request.InitialResponseHours;
        setting.ComplaintDueSoonHours = request.ComplaintDueSoonHours;
        setting.SurveyLinkValidityDays = request.SurveyLinkValidityDays;
        setting.SurveySendDelayMinutes = request.SurveySendDelayMinutes;
        setting.SurveySendWindowStart = request.SurveySendWindowStart;
        setting.SurveySendWindowEnd = request.SurveySendWindowEnd;
        setting.LowNpsMax = request.LowNpsMax;
        setting.LowIkmItemMax = request.LowIkmItemMax;
        setting.MembershipExpiryReminderDays = request.MembershipExpiryReminderDays;
        setting.LeadUncontactedDays = request.LeadUncontactedDays;
        setting.PostDischargeCallDay = request.PostDischargeCallDay;
        setting.CampaignEmailBatchSize = request.CampaignEmailBatchSize;
        setting.WorkCalendarId = request.WorkCalendarId;
        setting.ClinicalKeywordBlocklist = blocklist;
        setting.RowVersion = Guid.NewGuid();

        await _context.SaveChangesAsync(cancellationToken);
        await AuditAsync("Setting.Update", $"Pengaturan CRM diubah: {before} → {DescribeSetting(setting)}.");

        return await BuildSettingResponseAsync(setting, cancellationToken);
    }

    /// <summary>Peringatan data di halaman pengaturan (<c>DSN-CRM-17</c>, <c>INT-15</c>, <c>INT-19</c>, 30 butir pemetaan unit).</summary>
    public async Task<List<CrmDataWarningResponse>> GetDataWarningsAsync(Guid? configuredCalendarId, CancellationToken cancellationToken = default)
    {
        var warnings = new List<CrmDataWarningResponse>();

        if (configuredCalendarId is Guid calendarId &&
            !await _context.Set<MstWorkCalendar>().AnyAsync(x => x.Id == calendarId && x.IsActive && !x.IsDelete && !x.IsCancel, cancellationToken))
        {
            warnings.Add(new CrmDataWarningResponse
            {
                Code = WarningConfiguredCalendarInactive,
                Message = "Kalender kerja pilihan sudah nonaktif. Target hari kerja memakai kalender bawaan."
            });
        }

        if (!await _workingDayCalculator.HasUsableCalendarAsync(cancellationToken))
        {
            warnings.Add(new CrmDataWarningResponse
            {
                Code = WarningDefaultCalendarMissing,
                Message = "Kalender kerja bawaan tidak ada. Target hari kerja hanya mengecualikan Sabtu dan Minggu."
            });
        }

        var unmapped = await CountServiceUnitsWithoutDepartmentAsync(cancellationToken);
        if (unmapped > 0)
        {
            warnings.Add(new CrmDataWarningResponse
            {
                Code = WarningServiceUnitWithoutDepartment,
                Message = $"{unmapped} unit layanan aktif belum dipetakan ke departemen. Kedatangannya tidak muncul di tablet survei mana pun.",
                Count = unmapped
            });
        }

        if (!_smtpOptions.Value.Enabled)
        {
            warnings.Add(new CrmDataWarningResponse
            {
                Code = WarningEmailDisabled,
                Message = "Email dimatikan. Undangan survei dan email kampanye tidak dikirim."
            });
        }

        return warnings;
    }

    /// <summary>
    /// Unit layanan aktif yang tidak berujung ke departemen lewat
    /// <c>MstServiceUnit.OrganizationUnitId</c> → <c>MstOrganizationUnit.DepartmentId</c> (unit organisasi aktif).
    /// </summary>
    private Task<int> CountServiceUnitsWithoutDepartmentAsync(CancellationToken cancellationToken)
    {
        var mappedOrganizationUnits = _context.Set<MstOrganizationUnit>()
            .Where(o => o.IsActive && !o.IsDelete && o.DepartmentId != null)
            .Select(o => o.Id);

        return _context.Set<MstServiceUnit>()
            .AsNoTracking()
            .Where(x => x.IsActive && !x.IsDelete)
            .CountAsync(
                x => x.OrganizationUnitId == null || !mappedOrganizationUnits.Contains(x.OrganizationUnitId.Value),
                cancellationToken);
    }

    private async Task<CrmSettingResponse> BuildSettingResponseAsync(MstCrmSetting? setting, CancellationToken cancellationToken)
    {
        var values = setting ?? new MstCrmSetting();

        string? calendarName = null;
        if (values.WorkCalendarId is Guid calendarId)
        {
            calendarName = await _context.Set<MstWorkCalendar>()
                .AsNoTracking()
                .Where(x => x.Id == calendarId)
                .Select(x => x.WorkCalendarName)
                .FirstOrDefaultAsync(cancellationToken);
        }

        return new CrmSettingResponse
        {
            IsSaved = setting is not null,
            InitialResponseHours = values.InitialResponseHours,
            ComplaintDueSoonHours = values.ComplaintDueSoonHours,
            SurveyLinkValidityDays = values.SurveyLinkValidityDays,
            SurveySendDelayMinutes = values.SurveySendDelayMinutes,
            SurveySendWindowStart = values.SurveySendWindowStart,
            SurveySendWindowEnd = values.SurveySendWindowEnd,
            LowNpsMax = values.LowNpsMax,
            LowIkmItemMax = values.LowIkmItemMax,
            MembershipExpiryReminderDays = values.MembershipExpiryReminderDays,
            LeadUncontactedDays = values.LeadUncontactedDays,
            PostDischargeCallDay = values.PostDischargeCallDay,
            CampaignEmailBatchSize = values.CampaignEmailBatchSize,
            WorkCalendarId = values.WorkCalendarId,
            WorkCalendarName = calendarName,
            ClinicalKeywordBlocklist = values.ClinicalKeywordBlocklist,
            RowVersion = setting?.RowVersion,
            Warnings = await GetDataWarningsAsync(values.WorkCalendarId, cancellationToken)
        };
    }

    // =================================================================
    // Bantuan
    // =================================================================

    private static string? ValidateCategoryCode(string? value, List<CrmFieldError> errors)
    {
        var code = value?.Trim().ToUpperInvariant();
        if (string.IsNullOrEmpty(code) || !CategoryCodePattern().IsMatch(code))
        {
            errors.Add(new CrmFieldError(
                nameof(UpsertCrmComplaintCategoryRequest.CategoryCode),
                $"Kode kategori wajib 1–{CategoryCodeMaxLength} huruf besar, angka, garis bawah, atau tanda hubung."));
            return null;
        }

        return code;
    }

    private static (string? Name, string? Description) ValidateCategoryText(UpsertCrmComplaintCategoryRequest request, List<CrmFieldError> errors)
    {
        var name = request.CategoryName?.Trim();
        if (string.IsNullOrEmpty(name) || name.Length > CategoryNameMaxLength)
        {
            errors.Add(new CrmFieldError(nameof(request.CategoryName), $"Nama kategori wajib diisi, paling panjang {CategoryNameMaxLength} karakter."));
        }

        var description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
        if (description is { Length: > CategoryDescriptionMaxLength })
        {
            errors.Add(new CrmFieldError(nameof(request.Description), $"Keterangan paling panjang {CategoryDescriptionMaxLength} karakter."));
        }

        return (name, description);
    }

    private static void ThrowIfInvalid(List<CrmFieldError> errors)
    {
        if (errors.Count > 0)
        {
            throw new CrmValidationException("VAL-64", errors[0].Message, errors);
        }
    }

    /// <summary>Rapikan daftar kata: potong spasi, buang yang kosong dan ganda, gabung dengan ", ".</summary>
    public static string? NormalizeBlocklist(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var words = value
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        return words.Count == 0 ? null : string.Join(", ", words);
    }

    private static CrmComplaintCategoryResponse MapCategory(MstCrmComplaintCategory x) => new()
    {
        Id = x.Id,
        CategoryCode = x.CategoryCode,
        CategoryName = x.CategoryName,
        Description = x.Description,
        IsActive = x.IsActive
    };

    private static CrmComplaintLevelTargetResponse MapLevelTarget(MstCrmComplaintLevelTarget x) => new()
    {
        Id = x.Id,
        Level = x.Level,
        DisplayName = x.DisplayName,
        ColorHex = x.ColorHex,
        ResolutionTargetValue = x.ResolutionTargetValue,
        ResolutionTargetUnit = x.ResolutionTargetUnit,
        EscalateToManagement = x.EscalateToManagement,
        RowVersion = x.RowVersion
    };

    private static string DescribeTarget(MstCrmComplaintLevelTarget x) =>
        $"\"{x.DisplayName}\" {x.ColorHex} {x.ResolutionTargetValue} {(x.ResolutionTargetUnit == CrmTargetUnit.Hours ? "jam" : "hari kerja")}, eskalasi {YesNo(x.EscalateToManagement)}";

    private static string DescribeSetting(MstCrmSetting x) =>
        $"tanggapan awal {x.InitialResponseHours} jam, mendekati target {x.ComplaintDueSoonHours} jam, " +
        $"tautan survei {x.SurveyLinkValidityDays} hari, jeda {x.SurveySendDelayMinutes} menit, " +
        $"jendela {x.SurveySendWindowStart:HH\\:mm}–{x.SurveySendWindowEnd:HH\\:mm}, NPS rendah ≤{x.LowNpsMax}, " +
        $"IKM rendah ≤{x.LowIkmItemMax}, membership {x.MembershipExpiryReminderDays} hari, calon pasien {x.LeadUncontactedDays} hari, " +
        $"pasca pulang hari ke-{x.PostDischargeCallDay}, batch email {x.CampaignEmailBatchSize}, " +
        $"kalender {(x.WorkCalendarId?.ToString("D") ?? "bawaan")}, kata klinis {(x.ClinicalKeywordBlocklist is null ? 0 : x.ClinicalKeywordBlocklist.Split(',').Length)}";

    private static string YesNo(bool value) => value ? "ya" : "tidak";

    private Task AuditAsync(string action, string message) =>
        _loggerService.AuditAsync(LogCategory, action, message);

    [GeneratedRegex("^[A-Z0-9_-]{1,20}$", RegexOptions.CultureInvariant)]
    private static partial Regex CategoryCodePattern();

    [GeneratedRegex("^#[0-9A-F]{6}$", RegexOptions.CultureInvariant)]
    private static partial Regex ColorHexPattern();

    private sealed record SettingRange(string Field, string Label, int Min, int Max, string? Unit, Func<UpdateCrmSettingRequest, int> Read);
}
