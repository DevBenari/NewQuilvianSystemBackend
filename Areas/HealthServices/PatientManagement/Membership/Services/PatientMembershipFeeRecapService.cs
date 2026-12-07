using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Administrator.MasterData.Enums;
using QuilvianSystemBackend.Areas.Administrator.MasterData.Models;
using QuilvianSystemBackend.Areas.HealthServices.PatientManagement.MasterData.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.PatientManagement.MasterData.Models;
using QuilvianSystemBackend.Areas.HealthServices.PatientManagement.Membership.Enums;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Services.Logging;

namespace QuilvianSystemBackend.Areas.HealthServices.PatientManagement.Membership.Services
{
    /// <summary>Hasil kueri rekap: data, atau kode HTTP dan pesan bagi pengguna bila filter tidak sah.</summary>
    public sealed record PatientMembershipFeeRecapResult<T>(int StatusCode, string? Message, T? Data)
        where T : class
    {
        public bool IsSuccess => StatusCode == StatusCodes.Status200OK;

        public static PatientMembershipFeeRecapResult<T> Ok(T data) => new(StatusCodes.Status200OK, null, data);

        public static PatientMembershipFeeRecapResult<T> BadRequest(string message) =>
            new(StatusCodes.Status400BadRequest, message, null);

        public static PatientMembershipFeeRecapResult<T> ServerError(string message) =>
            new(StatusCodes.Status500InternalServerError, message, null);
    }

    /// <summary>Filter rekap yang sudah divalidasi dan dinormalkan (dipakai daftar dan unduhan).</summary>
    public sealed class PatientMembershipFeeRecapFilter
    {
        public IReadOnlyList<MembershipRegistrationType> RegistrationTypes { get; init; } = [];
        public MembershipFeeRecapDateBasis DateBasis { get; init; }
        public DateTime StartDate { get; init; }
        public DateTime EndDate { get; init; }
        public string? PaymentStatus { get; init; }
        public MembershipStatus? MembershipStatus { get; init; }
        public Guid? MembershipTierId { get; init; }
        public MembershipFeeRecapFlag? Flag { get; init; }
        public string? Search { get; init; }
        public string SortBy { get; init; } = PatientMembershipFeeRecapService.SortRegistrationDate;
        public bool SortDescending { get; init; } = true;
    }

    /// <summary>Satu baris rekap beserta tanda yang sudah dihitung di dalam kueri (DC-16).</summary>
    public sealed class PatientMembershipFeeRecapRow
    {
        public Guid MembershipId { get; init; }
        public string MemberNumber { get; init; } = string.Empty;
        public Guid PatientId { get; init; }
        public string PatientName { get; init; } = string.Empty;
        public string MedicalRecordNumber { get; init; } = string.Empty;
        public Guid MembershipTierId { get; init; }
        public string TierName { get; init; } = string.Empty;
        public MembershipRegistrationType RegistrationType { get; init; }
        public DateTime RegistrationDate { get; init; }
        public MembershipStatus MembershipStatus { get; init; }
        public MembershipCancellationCategory? CancellationCategory { get; init; }
        public Guid? ChargeId { get; init; }
        public string? ChargeNumber { get; init; }
        public decimal FeeAmount { get; init; }
        public decimal PaidAmount { get; init; }
        public decimal OutstandingAmount { get; init; }
        public DateTimeOffset? PaymentDueAt { get; init; }
        public DateTimeOffset? PaidAt { get; init; }
        public string PaymentStatus { get; init; } = string.Empty;
        public bool IsMismatchPaidNotActive { get; init; }
        public bool IsMismatchRunningNotPaid { get; init; }
        public bool IsRefundPending { get; init; }
        public decimal RefundPendingAmount { get; init; }
        public bool HasReversal { get; init; }
    }

    /// <summary>
    /// Rekap Iuran Membership (crm-membership `BE-CRM-031`, `02-backend-architecture.md` §15.3). Baca saja
    /// (`INV-15`): tidak membuka transaksi dan tidak menulis apa pun. Satu kueri SQL: membership
    /// Baru/Perpanjangan/Upgrade left join baris tagihan dari port Billing (`AG-05`), dengan tanda
    /// dihitung sebagai ekspresi kueri supaya bisa disaring, dijumlah, dan di-paging.
    /// </summary>
    public class PatientMembershipFeeRecapService
    {
        public const string ExportMaxDaysConfigKey = "PatientMembership:FeeRecapExportMaxDays";
        public const int DefaultExportMaxDays = 366;
        public const int DefaultPageSize = 25;
        public const int MaxPageSize = 100;

        public const string NoChargeStatus = "NO_CHARGE";

        public const string SortRegistrationDate = "registrationDate";
        public const string SortPaidAt = "paidAt";
        public const string SortMemberNumber = "memberNumber";
        public const string SortFeeAmount = "feeAmount";

        public const string MismatchPaidNotActiveReason = "Lunas tetapi membership belum aktif";
        public const string MismatchRunningNotPaidReason = "Membership berjalan tetapi iuran tidak lunas";

        public const string RegistrationTypeInvalidMessage =
            "Jenis pendaftaran tidak dikenal. Pilih Baru, Perpanjangan, Upgrade, atau Semua.";
        public const string DateRangeInvalidMessage = "Tanggal awal harus sebelum atau sama dengan tanggal akhir.";
        public const string SearchInvalidMessage =
            "Ketik minimal 3 karakter nomor membership, nomor tagihan, No. RM, atau nama pasien.";
        public const string DateBasisInvalidMessage = "Dasar tanggal tidak dikenal. Pilih Tanggal Daftar atau Tanggal Lunas.";
        public const string PaymentStatusInvalidMessage =
            "Status bayar tidak dikenal. Pilih Belum Dibayar, Dibayar Sebagian, Lunas, Dibatalkan, atau Belum Ada Tagihan.";
        public const string ExportRangeInvalidMessage = "Rentang unduhan paling lama 12 bulan. Persempit tanggal lalu unduh lagi.";
        public const string ExportFailedMessage = "Rekap iuran gagal diunduh. Coba lagi beberapa saat lagi.";
        public const string ExportAuditCategory = "HealthServices.PatientManagement.Membership";
        public const string ExportAuditAction = "PatientMembership.FeeRecapExported";

        public const string FlagInvalidMessage =
            "Tanda tidak dikenal. Pilih Tidak Sesuai, Batal – Perlu Refund, atau Pembayaran Dibalik.";

        private const string AllRegistrationTypes = "All";

        private static readonly MembershipRegistrationType[] FeeRegistrationTypes =
        [
            MembershipRegistrationType.New,
            MembershipRegistrationType.Renewal,
            MembershipRegistrationType.Upgrade
        ];

        private static readonly string[] PaymentStatusCodes =
        [
            MembershipFeeChargeStatusCodes.Unpaid,
            MembershipFeeChargeStatusCodes.PartiallyPaid,
            MembershipFeeChargeStatusCodes.Paid,
            MembershipFeeChargeStatusCodes.Cancelled,
            NoChargeStatus
        ];

        private readonly ApplicationDbContext _dbContext;
        private readonly IMembershipFeeChargePort _feeChargePort;
        private readonly PatientMembershipStatusResolver _statusResolver;
        private readonly LoggerService _loggerService;
        private readonly TimeProvider _timeProvider;
        private readonly int _exportMaxDays;

        public PatientMembershipFeeRecapService(
            ApplicationDbContext dbContext,
            IMembershipFeeChargePort feeChargePort,
            PatientMembershipStatusResolver statusResolver,
            LoggerService loggerService,
            IConfiguration configuration,
            TimeProvider? timeProvider = null)
        {
            _dbContext = dbContext;
            _feeChargePort = feeChargePort;
            _statusResolver = statusResolver;
            _loggerService = loggerService;
            _timeProvider = timeProvider ?? TimeProvider.System;
            _exportMaxDays = int.TryParse(configuration[ExportMaxDaysConfigKey], out var days) && days > 0
                ? days
                : DefaultExportMaxDays;
        }

        public int ExportMaxDays => _exportMaxDays;

        public async Task<PatientMembershipFeeRecapMetadataResponse> GetMetadataAsync(CancellationToken cancellationToken = default)
        {
            var (monthStart, monthEnd) = GetCurrentWibMonth();

            var tiers = await _dbContext.Set<MstMembershipTier>()
                .AsNoTracking()
                .Where(x => !x.IsDelete)
                .OrderBy(x => x.TierName)
                .Select(x => new PatientMembershipFeeRecapTierOptionResponse { Value = x.Id, Label = x.TierName })
                .ToListAsync(cancellationToken);

            return new PatientMembershipFeeRecapMetadataResponse
            {
                DefaultFilter = new PatientMembershipFeeRecapDefaultFilterResponse
                {
                    RegistrationType = nameof(MembershipRegistrationType.New),
                    DateBasis = nameof(MembershipFeeRecapDateBasis.Registration),
                    StartDate = monthStart,
                    EndDate = monthEnd,
                    SortBy = SortRegistrationDate,
                    SortDirection = "desc",
                    PageSize = DefaultPageSize
                },
                RegistrationTypeOptions =
                [
                    Option(nameof(MembershipRegistrationType.New), "Baru"),
                    Option(nameof(MembershipRegistrationType.Renewal), "Perpanjangan"),
                    Option(nameof(MembershipRegistrationType.Upgrade), "Upgrade"),
                    Option(AllRegistrationTypes, "Semua Jenis")
                ],
                DateBasisOptions =
                [
                    Option(nameof(MembershipFeeRecapDateBasis.Registration), "Tanggal Daftar"),
                    Option(nameof(MembershipFeeRecapDateBasis.Paid), "Tanggal Lunas")
                ],
                PaymentStatusOptions = PaymentStatusCodes.Select(x => Option(x, PaymentStatusLabel(x))).ToList(),
                MembershipStatusOptions = Enum.GetValues<MembershipStatus>()
                    .Select(x => new PatientMembershipEnumOptionResponse
                    {
                        Value = (int)x,
                        Name = x.ToString(),
                        Label = MembershipStatusLabel(x)
                    })
                    .ToList(),
                FlagOptions =
                [
                    Option(nameof(MembershipFeeRecapFlag.Mismatch), "Tidak Sesuai"),
                    Option(nameof(MembershipFeeRecapFlag.RefundPending), "Batal – Perlu Refund"),
                    Option(nameof(MembershipFeeRecapFlag.Reversed), "Pembayaran Dibalik")
                ],
                MembershipTierOptions = tiers,
                SortOptions =
                [
                    Option(SortRegistrationDate, "Tanggal Daftar"),
                    Option(SortPaidAt, "Tanggal Lunas"),
                    Option(SortMemberNumber, "Nomor Membership"),
                    Option(SortFeeAmount, "Nominal Iuran")
                ],
                SortDirections = ["asc", "desc"],
                PageSizeOptions = [10, 25, 50, 100],
                ExportMaxDays = _exportMaxDays
            };
        }

        /// <summary>
        /// Memeriksa dan menormalkan filter (`VAL-23`, `VAL-24`, `VAL-26`). Tanggal kosong memakai bulan
        /// berjalan WIB. Batas rentang unduhan (`VAL-25`) diperiksa oleh pemanggil unduhan.
        /// </summary>
        public bool TryBuildFilter(
            PatientMembershipFeeRecapQuery query,
            out PatientMembershipFeeRecapFilter filter,
            out string? error)
        {
            filter = new PatientMembershipFeeRecapFilter();
            error = null;

            var registrationText = query.RegistrationType?.Trim();
            IReadOnlyList<MembershipRegistrationType> registrationTypes;
            if (string.IsNullOrEmpty(registrationText))
            {
                registrationTypes = [MembershipRegistrationType.New];
            }
            else if (string.Equals(registrationText, AllRegistrationTypes, StringComparison.OrdinalIgnoreCase))
            {
                registrationTypes = FeeRegistrationTypes;
            }
            else if (TryParseName<MembershipRegistrationType>(registrationText, out var registrationType) &&
                     FeeRegistrationTypes.Contains(registrationType))
            {
                registrationTypes = [registrationType];
            }
            else
            {
                error = RegistrationTypeInvalidMessage;
                return false;
            }

            var dateBasis = MembershipFeeRecapDateBasis.Registration;
            var dateBasisText = query.DateBasis?.Trim();
            if (!string.IsNullOrEmpty(dateBasisText) && !TryParseName(dateBasisText, out dateBasis))
            {
                error = DateBasisInvalidMessage;
                return false;
            }

            var (monthStart, monthEnd) = GetCurrentWibMonth();
            var startDate = query.StartDate.HasValue ? AsCalendarDate(query.StartDate.Value) : monthStart;
            var endDate = query.EndDate.HasValue ? AsCalendarDate(query.EndDate.Value) : monthEnd;
            if (startDate > endDate)
            {
                error = DateRangeInvalidMessage;
                return false;
            }

            string? paymentStatus = null;
            var paymentStatusText = query.PaymentStatus?.Trim();
            if (!string.IsNullOrEmpty(paymentStatusText))
            {
                paymentStatus = PaymentStatusCodes.FirstOrDefault(x =>
                    string.Equals(x, paymentStatusText, StringComparison.OrdinalIgnoreCase));
                if (paymentStatus == null)
                {
                    error = PaymentStatusInvalidMessage;
                    return false;
                }
            }

            MembershipFeeRecapFlag? flag = null;
            var flagText = query.Flag?.Trim();
            if (!string.IsNullOrEmpty(flagText))
            {
                if (!TryParseName<MembershipFeeRecapFlag>(flagText, out var parsedFlag))
                {
                    error = FlagInvalidMessage;
                    return false;
                }

                flag = parsedFlag;
            }

            var search = query.Search?.Trim();
            if (string.IsNullOrEmpty(search))
            {
                search = null;
            }
            else if (search.Length < 3 || search.Length > 100)
            {
                error = SearchInvalidMessage;
                return false;
            }

            var defaultSort = dateBasis == MembershipFeeRecapDateBasis.Paid ? SortPaidAt : SortRegistrationDate;
            var sortBy = new[] { SortRegistrationDate, SortPaidAt, SortMemberNumber, SortFeeAmount }
                .FirstOrDefault(x => string.Equals(x, query.SortBy?.Trim(), StringComparison.OrdinalIgnoreCase))
                ?? defaultSort;

            filter = new PatientMembershipFeeRecapFilter
            {
                RegistrationTypes = registrationTypes,
                DateBasis = dateBasis,
                StartDate = startDate,
                EndDate = endDate,
                PaymentStatus = paymentStatus,
                MembershipStatus = query.MembershipStatus,
                MembershipTierId = query.MembershipTierId is { } tierId && tierId != Guid.Empty ? tierId : null,
                Flag = flag,
                Search = search,
                SortBy = sortBy,
                SortDescending = !string.Equals(query.SortDirection?.Trim(), "asc", StringComparison.OrdinalIgnoreCase)
            };
            return true;
        }

        public async Task<PatientMembershipFeeRecapResult<PatientMembershipFeeRecapPageResponse>> GetRecapAsync(
            PatientMembershipFeeRecapQuery query,
            CancellationToken cancellationToken = default)
        {
            if (!TryBuildFilter(query, out var filter, out var error))
            {
                return PatientMembershipFeeRecapResult<PatientMembershipFeeRecapPageResponse>.BadRequest(error!);
            }

            var pageNumber = Math.Max(query.PageNumber, 1);
            var pageSize = query.PageSize < 1 ? DefaultPageSize : Math.Min(query.PageSize, MaxPageSize);

            var rows = BuildQuery(filter);

            var totals = await QueryTotals(rows).FirstOrDefaultAsync(cancellationToken)
                ?? new PatientMembershipFeeRecapTotals();

            var pageRows = await ApplySorting(rows, filter)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return PatientMembershipFeeRecapResult<PatientMembershipFeeRecapPageResponse>.Ok(
                new PatientMembershipFeeRecapPageResponse
                {
                    PageNumber = pageNumber,
                    PageSize = pageSize,
                    TotalData = totals.RowCount,
                    TotalPage = (int)Math.Ceiling(totals.RowCount / (double)pageSize),
                    Items = pageRows.Select(MapItem).ToList(),
                    Totals = totals
                });
        }

        /// <summary>
        /// Unduhan Excel rekap (crm-membership `BE-CRM-032`, `CRM-DEC-044`): filter dan urutan sama dengan
        /// rekap, tanpa paging. Rentang paling lama `FeeRecapExportMaxDays` hari (`VAL-25`). Setiap unduhan
        /// dicatat `PatientMembership.FeeRecapExported` di **teks pesan** audit (`LoggerService` mengabaikan
        /// payload): filter, jumlah baris, waktu WIB, dan pelaku; tanpa nama pasien, No. RM, nominal, atau isi
        /// berkas. Kata kunci pencarian ditulis tersamar (tiga huruf pertama + `***`).
        /// </summary>
        public async Task<PatientMembershipFeeRecapResult<PatientMembershipFeeRecapExportFile>> ExportAsync(
            PatientMembershipFeeRecapQuery query,
            Guid actorUserId,
            string? actorName,
            CancellationToken cancellationToken = default)
        {
            if (!TryBuildFilter(query, out var filter, out var error))
            {
                return PatientMembershipFeeRecapResult<PatientMembershipFeeRecapExportFile>.BadRequest(error!);
            }

            if ((filter.EndDate - filter.StartDate).Days + 1 > _exportMaxDays)
            {
                return PatientMembershipFeeRecapResult<PatientMembershipFeeRecapExportFile>.BadRequest(ExportRangeInvalidMessage);
            }

            var rows = await ApplySorting(BuildQuery(filter), filter).ToListAsync(cancellationToken);

            string? tierName = null;
            if (filter.MembershipTierId.HasValue)
            {
                var tierId = filter.MembershipTierId.Value;
                tierName = await _dbContext.Set<MstMembershipTier>()
                    .AsNoTracking()
                    .Where(x => x.Id == tierId)
                    .Select(x => x.TierName)
                    .FirstOrDefaultAsync(cancellationToken);
            }

            var now = _timeProvider.GetUtcNow();
            var fileName = PatientMembershipFeeRecapWorkbook.BuildFileName(filter);
            byte[] content;
            try
            {
                content = PatientMembershipFeeRecapWorkbook.Build(
                    rows,
                    DescribeFilterForFile(filter, tierName),
                    now,
                    _statusResolver.TimeZone);
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                await _loggerService.ErrorAsync(
                    ExportAuditCategory,
                    "PatientMembership.FeeRecapExportFailed",
                    $"Berkas rekap iuran membership gagal dibangun: {DescribeFilterForAudit(filter, tierName)}, {rows.Count} baris.",
                    exception);
                return PatientMembershipFeeRecapResult<PatientMembershipFeeRecapExportFile>.ServerError(ExportFailedMessage);
            }

            var nowWib = TimeZoneInfo.ConvertTime(now, _statusResolver.TimeZone);
            var actor = string.IsNullOrWhiteSpace(actorName) ? "pengguna tanpa nama" : actorName.Trim();
            await _loggerService.AuditAsync(
                ExportAuditCategory,
                ExportAuditAction,
                $"Unduh rekap iuran membership: {DescribeFilterForAudit(filter, tierName)}, {rows.Count} baris, " +
                $"pukul {nowWib:yyyy-MM-dd HH:mm} WIB, oleh {actor} (user {actorUserId}).");

            return PatientMembershipFeeRecapResult<PatientMembershipFeeRecapExportFile>.Ok(
                new PatientMembershipFeeRecapExportFile(content, fileName, rows.Count));
        }

        /// <summary>Kata kunci pencarian untuk audit: tiga huruf pertama diikuti `***` (bisa berisi nama pasien).</summary>
        public static string MaskSearch(string search) =>
            (search.Length <= 3 ? search : search[..3]) + "***";

        /// <summary>Filter untuk teks audit, misalnya "lunas 2026-12-01..2026-12-31, jenis Semua, ...".</summary>
        public static string DescribeFilterForAudit(PatientMembershipFeeRecapFilter filter, string? tierName)
        {
            var basis = filter.DateBasis == MembershipFeeRecapDateBasis.Paid ? "lunas" : "daftar";
            return $"{basis} {filter.StartDate:yyyy-MM-dd}..{filter.EndDate:yyyy-MM-dd}, " +
                   $"jenis {DescribeRegistrationTypes(filter)}, " +
                   $"status bayar {(filter.PaymentStatus == null ? "Semua" : PaymentStatusLabel(filter.PaymentStatus))}, " +
                   $"status membership {(filter.MembershipStatus.HasValue ? MembershipStatusLabel(filter.MembershipStatus.Value) : "Semua")}, " +
                   $"tingkat {(filter.MembershipTierId.HasValue ? tierName ?? filter.MembershipTierId.Value.ToString() : "Semua")}, " +
                   $"tanda {DescribeFlag(filter.Flag)}, " +
                   $"pencarian {(filter.Search == null ? "-" : MaskSearch(filter.Search))}";
        }

        /// <summary>Filter untuk baris 3 berkas (kata kunci ditulis utuh: isi berkas memang memuat nama pasien).</summary>
        public static string DescribeFilterForFile(PatientMembershipFeeRecapFilter filter, string? tierName)
        {
            var basis = filter.DateBasis == MembershipFeeRecapDateBasis.Paid ? "Tanggal Lunas" : "Tanggal Daftar";
            return $"Filter: {basis} {filter.StartDate:dd/MM/yyyy}–{filter.EndDate:dd/MM/yyyy}; " +
                   $"Jenis: {DescribeRegistrationTypes(filter)}; " +
                   $"Status Bayar: {(filter.PaymentStatus == null ? "Semua" : PaymentStatusLabel(filter.PaymentStatus))}; " +
                   $"Status Membership: {(filter.MembershipStatus.HasValue ? MembershipStatusLabel(filter.MembershipStatus.Value) : "Semua")}; " +
                   $"Tingkat: {(filter.MembershipTierId.HasValue ? tierName ?? "-" : "Semua")}; " +
                   $"Tanda: {DescribeFlag(filter.Flag)}; " +
                   $"Pencarian: {filter.Search ?? "-"}";
        }

        private static string DescribeRegistrationTypes(PatientMembershipFeeRecapFilter filter) =>
            filter.RegistrationTypes.Count == FeeRegistrationTypes.Length
                ? "Semua"
                : string.Join(", ", filter.RegistrationTypes.Select(RegistrationTypeLabel));

        private static string DescribeFlag(MembershipFeeRecapFlag? flag) => flag switch
        {
            MembershipFeeRecapFlag.Mismatch => "Tidak Sesuai",
            MembershipFeeRecapFlag.RefundPending => "Batal – Perlu Refund",
            MembershipFeeRecapFlag.Reversed => "Pembayaran Dibalik",
            _ => "Semua"
        };

        /// <summary>
        /// Rincian pembayaran satu pendaftaran beriuran (`CRM-DEC-037`, `048`). <c>null</c> bila membership
        /// tidak ada atau data lama (`LegacyImport`) → 404. Pendaftaran yang belum punya tagihan → daftar kosong.
        /// </summary>
        public async Task<List<PatientMembershipFeePaymentResponse>?> GetPaymentsAsync(
            Guid membershipId,
            CancellationToken cancellationToken = default)
        {
            var exists = await _dbContext.Set<MstPatientMembership>()
                .AsNoTracking()
                .AnyAsync(x =>
                    x.Id == membershipId &&
                    !x.IsDelete &&
                    FeeRegistrationTypes.Contains(x.RegistrationType),
                    cancellationToken);
            if (!exists)
            {
                return null;
            }

            var chargeId = await _feeChargePort.QueryChargeRecapRows()
                .Where(x => x.MembershipId == membershipId)
                .Select(x => (Guid?)x.ChargeId)
                .FirstOrDefaultAsync(cancellationToken);
            if (!chargeId.HasValue)
            {
                return [];
            }

            var lines = await _feeChargePort.GetPaymentLinesAsync(chargeId.Value, cancellationToken);
            return lines
                .Select(x => new PatientMembershipFeePaymentResponse
                {
                    OccurredAt = x.OccurredAt,
                    PaymentMethodName = x.PaymentMethodName,
                    Amount = x.Amount,
                    KwitansiNumber = x.KwitansiNumber,
                    Status = x.Status,
                    StatusName = PaymentLineStatusLabel(x.Status),
                    ReversedAt = x.ReversedAt
                })
                .ToList();
        }

        /// <summary>Kueri rekap tanpa urutan dan paging, dengan seluruh filter sudah diterapkan.</summary>
        public IQueryable<PatientMembershipFeeRecapRow> BuildQuery(PatientMembershipFeeRecapFilter filter)
        {
            var registrationTypes = filter.RegistrationTypes.ToList();

            var memberships = _dbContext.Set<MstPatientMembership>()
                .AsNoTracking()
                .Where(x => !x.IsDelete && registrationTypes.Contains(x.RegistrationType));

            if (filter.MembershipStatus.HasValue)
            {
                var status = filter.MembershipStatus.Value;
                memberships = memberships.Where(x => x.MembershipStatus == status);
            }

            if (filter.MembershipTierId.HasValue)
            {
                var tierId = filter.MembershipTierId.Value;
                memberships = memberships.Where(x => x.MembershipTierId == tierId);
            }

            if (filter.DateBasis == MembershipFeeRecapDateBasis.Registration)
            {
                var start = filter.StartDate;
                var end = filter.EndDate;
                memberships = memberships.Where(x => x.JoinDate >= start && x.JoinDate <= end);
            }

            var sources =
                from m in memberships
                join c in _feeChargePort.QueryChargeRecapRows() on m.Id equals c.MembershipId into charges
                from c in charges.DefaultIfEmpty()
                select new RecapSource
                {
                    MembershipId = m.Id,
                    MemberNumber = m.MemberNumber,
                    PatientId = m.PatientId,
                    PatientName = m.Patient!.FullName,
                    MedicalRecordNumber = m.Patient.MedicalRecordNumber,
                    MembershipTierId = m.MembershipTierId,
                    TierName = m.MembershipTier!.TierName,
                    RegistrationType = m.RegistrationType,
                    RegistrationDate = m.JoinDate,
                    MembershipStatus = m.MembershipStatus,
                    CancellationCategory = m.CancellationCategory,
                    ActivatedAt = m.ActivatedAt,
                    FeeAmountSnapshot = m.FeeAmountSnapshot,
                    MembershipPaymentDueAt = m.PaymentDueAt,
                    ChargeId = (Guid?)c.ChargeId,
                    ChargeNumber = c.ChargeNumber,
                    ChargeFeeAmount = (decimal?)c.FeeAmount,
                    ChargePaidAmount = (decimal?)c.PaidAmount,
                    ChargeStatus = c.Status,
                    ChargePaymentDueAt = (DateTimeOffset?)c.PaymentDueAt,
                    SettledAt = c.SettledAt,
                    HasReversal = (bool?)c.HasReversal
                };

            if (filter.DateBasis == MembershipFeeRecapDateBasis.Paid)
            {
                // Hari WIB [startDate 00.00, endDate + 1 00.00), dikirim sebagai UTC (CRM-DEC-038, AT-43).
                var from = ToUtcInstant(filter.StartDate);
                var until = ToUtcInstant(filter.EndDate.AddDays(1));
                sources = sources.Where(x =>
                    x.ChargeStatus == MembershipFeeChargeStatusCodes.Paid &&
                    x.SettledAt >= from &&
                    x.SettledAt < until);
            }

            if (filter.Search != null)
            {
                var keyword = filter.Search.ToLower();
                sources = sources.Where(x =>
                    x.MemberNumber.ToLower().Contains(keyword) ||
                    (x.ChargeNumber != null && x.ChargeNumber.ToLower().Contains(keyword)) ||
                    x.MedicalRecordNumber.ToLower().Contains(keyword) ||
                    x.PatientName.ToLower().Contains(keyword));
            }

            if (filter.PaymentStatus == NoChargeStatus)
            {
                sources = sources.Where(x => x.ChargeId == null);
            }
            else if (filter.PaymentStatus != null)
            {
                var paymentStatus = filter.PaymentStatus;
                sources = sources.Where(x => x.ChargeStatus == paymentStatus);
            }

            // Aturan tanda DC-16 (dengan penajaman 1b-F, CRM-DEC-053).
            var rows = sources.Select(s => new PatientMembershipFeeRecapRow
            {
                MembershipId = s.MembershipId,
                MemberNumber = s.MemberNumber,
                PatientId = s.PatientId,
                PatientName = s.PatientName,
                MedicalRecordNumber = s.MedicalRecordNumber,
                MembershipTierId = s.MembershipTierId,
                TierName = s.TierName,
                RegistrationType = s.RegistrationType,
                RegistrationDate = s.RegistrationDate,
                MembershipStatus = s.MembershipStatus,
                CancellationCategory = s.CancellationCategory,
                ChargeId = s.ChargeId,
                ChargeNumber = s.ChargeNumber,
                FeeAmount = s.ChargeFeeAmount ?? s.FeeAmountSnapshot,
                PaidAmount = s.ChargePaidAmount ?? 0m,
                OutstandingAmount = s.ChargeId == null
                    ? s.FeeAmountSnapshot
                    : s.ChargeStatus == MembershipFeeChargeStatusCodes.Cancelled
                        ? 0m
                        : (s.ChargeFeeAmount ?? 0m) - (s.ChargePaidAmount ?? 0m),
                PaymentDueAt = s.ChargeId == null ? s.MembershipPaymentDueAt : s.ChargePaymentDueAt,
                PaidAt = s.SettledAt,
                PaymentStatus = s.ChargeId == null ? NoChargeStatus : s.ChargeStatus!,
                IsMismatchPaidNotActive =
                    s.ChargeStatus == MembershipFeeChargeStatusCodes.Paid &&
                    (s.MembershipStatus == MembershipStatus.PendingPayment ||
                     (s.MembershipStatus == MembershipStatus.Cancelled &&
                      s.CancellationCategory == MembershipCancellationCategory.Unpaid)),
                IsMismatchRunningNotPaid =
                    (s.MembershipStatus == MembershipStatus.Active || s.MembershipStatus == MembershipStatus.Scheduled) &&
                    (s.ChargeId == null || s.ChargeStatus != MembershipFeeChargeStatusCodes.Paid),
                IsRefundPending =
                    s.MembershipStatus == MembershipStatus.Cancelled &&
                    (s.ChargePaidAmount ?? 0m) > 0m &&
                    (s.ActivatedAt == null || s.CancellationCategory == MembershipCancellationCategory.InputError),
                RefundPendingAmount =
                    s.MembershipStatus == MembershipStatus.Cancelled &&
                    (s.ChargePaidAmount ?? 0m) > 0m &&
                    (s.ActivatedAt == null || s.CancellationCategory == MembershipCancellationCategory.InputError)
                        ? s.ChargePaidAmount ?? 0m
                        : 0m,
                HasReversal = s.HasReversal ?? false
            });

            return filter.Flag switch
            {
                MembershipFeeRecapFlag.Mismatch => rows.Where(x => x.IsMismatchPaidNotActive || x.IsMismatchRunningNotPaid),
                MembershipFeeRecapFlag.RefundPending => rows.Where(x => x.IsRefundPending),
                MembershipFeeRecapFlag.Reversed => rows.Where(x => x.HasReversal),
                _ => rows
            };
        }

        /// <summary>Satu kueri agregat atas seluruh baris yang cocok filter (bukan hanya halaman yang tampil).</summary>
        public static IQueryable<PatientMembershipFeeRecapTotals> QueryTotals(IQueryable<PatientMembershipFeeRecapRow> rows) =>
            rows
                .GroupBy(_ => 1)
                .Select(g => new PatientMembershipFeeRecapTotals
                {
                    RowCount = g.Count(),
                    TotalFeeAmount = g.Sum(x => x.FeeAmount),
                    TotalPaidAmount = g.Sum(x => x.PaidAmount),
                    TotalOutstandingAmount = g.Sum(x => x.OutstandingAmount),
                    RefundPendingCount = g.Count(x => x.IsRefundPending),
                    TotalRefundPendingAmount = g.Sum(x => x.RefundPendingAmount)
                });

        public static IQueryable<PatientMembershipFeeRecapRow> ApplySorting(
            IQueryable<PatientMembershipFeeRecapRow> rows,
            PatientMembershipFeeRecapFilter filter)
        {
            var ordered = (filter.SortBy, filter.SortDescending) switch
            {
                (SortPaidAt, true) => rows.OrderByDescending(x => x.PaidAt),
                (SortPaidAt, false) => rows.OrderBy(x => x.PaidAt),
                (SortMemberNumber, true) => rows.OrderByDescending(x => x.MemberNumber),
                (SortMemberNumber, false) => rows.OrderBy(x => x.MemberNumber),
                (SortFeeAmount, true) => rows.OrderByDescending(x => x.FeeAmount),
                (SortFeeAmount, false) => rows.OrderBy(x => x.FeeAmount),
                (_, true) => rows.OrderByDescending(x => x.RegistrationDate),
                _ => rows.OrderBy(x => x.RegistrationDate)
            };

            // Urutan kedua yang unik supaya paging stabil.
            return filter.SortDescending
                ? ordered.ThenByDescending(x => x.MemberNumber).ThenByDescending(x => x.MembershipId)
                : ordered.ThenBy(x => x.MemberNumber).ThenBy(x => x.MembershipId);
        }

        public static PatientMembershipFeeRecapItem MapItem(PatientMembershipFeeRecapRow row) => new()
        {
            MembershipId = row.MembershipId,
            MemberNumber = row.MemberNumber,
            ChargeId = row.ChargeId,
            ChargeNumber = row.ChargeNumber,
            PatientId = row.PatientId,
            PatientName = row.PatientName,
            MedicalRecordNumber = row.MedicalRecordNumber,
            TierName = row.TierName,
            RegistrationType = row.RegistrationType,
            RegistrationTypeName = RegistrationTypeLabel(row.RegistrationType),
            RegistrationDate = row.RegistrationDate,
            FeeAmount = row.FeeAmount,
            PaidAmount = row.PaidAmount,
            OutstandingAmount = row.OutstandingAmount,
            PaymentDueAt = row.PaymentDueAt,
            PaidAt = row.PaidAt,
            PaymentStatus = row.PaymentStatus,
            PaymentStatusName = PaymentStatusLabel(row.PaymentStatus),
            MembershipStatus = row.MembershipStatus,
            MembershipStatusName = MembershipStatusLabel(row.MembershipStatus),
            CancellationCategoryName = row.MembershipStatus == MembershipStatus.Cancelled && row.CancellationCategory.HasValue
                ? CancellationCategoryLabel(row.CancellationCategory.Value)
                : null,
            IsMismatch = row.IsMismatchPaidNotActive || row.IsMismatchRunningNotPaid,
            MismatchReason = row.IsMismatchPaidNotActive
                ? MismatchPaidNotActiveReason
                : row.IsMismatchRunningNotPaid ? MismatchRunningNotPaidReason : null,
            IsRefundPending = row.IsRefundPending,
            RefundPendingAmount = row.RefundPendingAmount,
            HasReversal = row.HasReversal
        };

        public static string PaymentStatusLabel(string code) => code switch
        {
            MembershipFeeChargeStatusCodes.Unpaid => "Belum Dibayar",
            MembershipFeeChargeStatusCodes.PartiallyPaid => "Dibayar Sebagian",
            MembershipFeeChargeStatusCodes.Paid => "Lunas",
            MembershipFeeChargeStatusCodes.Cancelled => "Dibatalkan",
            NoChargeStatus => "Belum Ada Tagihan",
            _ => code
        };

        public static string PaymentLineStatusLabel(string code) => code switch
        {
            "SUCCEEDED" => "Berhasil",
            "PENDING" => "Sedang diproses",
            "REVERSED" => "Dibalik",
            _ => code
        };

        public static string RegistrationTypeLabel(MembershipRegistrationType type) => type switch
        {
            MembershipRegistrationType.New => "Baru",
            MembershipRegistrationType.Renewal => "Perpanjangan",
            MembershipRegistrationType.Upgrade => "Upgrade",
            MembershipRegistrationType.LegacyImport => "Data Lama",
            _ => type.ToString()
        };

        public static string MembershipStatusLabel(MembershipStatus status) => status switch
        {
            MembershipStatus.Active => "Aktif",
            MembershipStatus.Expired => "Kedaluwarsa",
            MembershipStatus.Suspended => "Ditangguhkan",
            MembershipStatus.Cancelled => "Dibatalkan",
            MembershipStatus.Upgraded => "Di-upgrade",
            MembershipStatus.Downgraded => "Downgrade",
            MembershipStatus.PendingPayment => "Menunggu Pembayaran",
            MembershipStatus.Scheduled => "Terjadwal",
            MembershipStatus.NeedsVerification => "Perlu Verifikasi",
            _ => status.ToString()
        };

        public static string CancellationCategoryLabel(MembershipCancellationCategory category) => (int)category switch
        {
            1 => "Permintaan pasien",
            2 => "Salah input",
            3 => "Tidak dibayar",
            4 => "Digantikan upgrade",
            // SupersededByReversal (CRM-DEC-051, BE-CRM-041).
            5 => "Induk dibalik",
            _ => category.ToString()
        };

        private (DateTime Start, DateTime End) GetCurrentWibMonth()
        {
            var today = _statusResolver.GetTodayWib();
            var start = new DateTime(today.Year, today.Month, 1, 0, 0, 0, DateTimeKind.Unspecified);
            return (start, start.AddMonths(1).AddDays(-1));
        }

        private DateTimeOffset ToUtcInstant(DateTime wibDate)
        {
            var local = DateTime.SpecifyKind(wibDate.Date, DateTimeKind.Unspecified);
            return new DateTimeOffset(local, _statusResolver.TimeZone.GetUtcOffset(local)).ToUniversalTime();
        }

        private static DateTime AsCalendarDate(DateTime value) =>
            DateTime.SpecifyKind(value.Date, DateTimeKind.Unspecified);

        // Hanya nama anggota enum (tanpa angka), supaya "4" tidak lolos sebagai LegacyImport.
        private static bool TryParseName<TEnum>(string value, out TEnum result)
            where TEnum : struct, Enum
        {
            result = default;
            var name = Enum.GetNames<TEnum>()
                .FirstOrDefault(x => string.Equals(x, value, StringComparison.OrdinalIgnoreCase));
            return name != null && Enum.TryParse(name, out result);
        }

        private static PatientMembershipFeeRecapOptionResponse Option(string value, string label) =>
            new() { Value = value, Label = label };

        private sealed class RecapSource
        {
            public Guid MembershipId { get; init; }
            public string MemberNumber { get; init; } = string.Empty;
            public Guid PatientId { get; init; }
            public string PatientName { get; init; } = string.Empty;
            public string MedicalRecordNumber { get; init; } = string.Empty;
            public Guid MembershipTierId { get; init; }
            public string TierName { get; init; } = string.Empty;
            public MembershipRegistrationType RegistrationType { get; init; }
            public DateTime RegistrationDate { get; init; }
            public MembershipStatus MembershipStatus { get; init; }
            public MembershipCancellationCategory? CancellationCategory { get; init; }
            public DateTimeOffset? ActivatedAt { get; init; }
            public decimal FeeAmountSnapshot { get; init; }
            public DateTimeOffset? MembershipPaymentDueAt { get; init; }
            public Guid? ChargeId { get; init; }
            public string? ChargeNumber { get; init; }
            public decimal? ChargeFeeAmount { get; init; }
            public decimal? ChargePaidAmount { get; init; }
            public string? ChargeStatus { get; init; }
            public DateTimeOffset? ChargePaymentDueAt { get; init; }
            public DateTimeOffset? SettledAt { get; init; }
            public bool? HasReversal { get; init; }
        }
    }
}
