using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Constants;
using QuilvianSystemBackend.Helpers.QuilvianSystemBackend.Helpers;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Services;

/// <summary>
/// Menghitung status serah terima dan keterlambatan tahap kontrak (BE-PBJ-KP-007; PBJ-DEC-119, 129, 136; kamus data
/// <c>PrcContractStage</c>). Status dan keterlambatan <b>tidak disimpan</b>; keduanya dihitung dari BAST yang berlaku setiap kali
/// dibaca, sehingga pembatalan pemeriksaan (<c>BE-PBJ-KP-008</c>) langsung tercermin.
/// </summary>
/// <remarks>
/// <para><b>Barang</b>: kuantitas diterima per barang dari BAST berlaku (pemeriksaan dan BAST <c>RECORDED</c>) dibagikan ke tahap
/// menurut nomor tahap, tahap 1 lebih dulu. Tahap diserahterimakan bila setiap barangnya sudah tertutup; tanggal serah terimanya
/// = tanggal BAST yang menutup barang terakhir tahap itu. Contoh: tahap 1 — 10 kursi roda (janji 10 Mei), tahap 2 — 5 kursi roda
/// (janji 24 Mei); BAST-1 12 Mei 8 unit, BAST-2 15 Mei 4 unit → tahap 1 diserahterimakan 15 Mei, terlambat 5 hari; tahap 2
/// "Sebagian" (2 dari 5).</para>
/// <para><b>Jasa</b>: tahap diserahterimakan bila ada BAST berlaku dari pemeriksaan tahap itu; tanpa status "Sebagian" (progres
/// jasa dicatat terpisah dalam persen).</para>
/// <para><b>Terlambat</b> (PBJ-DEC-119): tanggal serah terima &gt; tanggal janji, atau hari ini (WIB, <c>NFR-KP-002</c>) &gt; tanggal
/// janji dan tahap belum diserahterimakan. Untuk kontrak <c>TERMINATED</c> hitungan berhenti di tanggal pemutusan. <b>Jatuh
/// tempo</b> (PBJ-DEC-136): tahap belum diserahterimakan pada kontrak berjalan dengan tanggal janji 0–3 hari dari hari ini.
/// Kontrak yang belum berjalan (draf, menunggu persetujuan, ditolak) tidak pernah bertanda terlambat atau jatuh tempo.</para>
/// </remarks>
public sealed class ProcurementContractStageTracker
{
    public const string NotDelivered = "NOT_DELIVERED";
    public const string Partial = "PARTIAL";
    public const string Delivered = "DELIVERED";

    /// <summary>Batas tanda jatuh tempo: tanggal janji paling lama 3 hari lagi (PBJ-DEC-136).</summary>
    public const int DueSoonDays = 3;

    private static readonly IReadOnlyDictionary<string, string> DeliveryLabels = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        [NotDelivered] = "Belum",
        [Partial] = "Sebagian",
        [Delivered] = "Diserahterimakan"
    };

    /// <summary>Kontrak yang sudah atau pernah berjalan; hanya tahapnya yang dipantau (daftar monitoring dan termin).</summary>
    public static readonly IReadOnlyList<string> ExecutionStatuses =
    [
        ProcurementStatuses.Contract.Active,
        ProcurementStatuses.Contract.CompletionPendingApproval,
        ProcurementStatuses.Contract.TerminationPendingApproval,
        ProcurementStatuses.Contract.Completed,
        ProcurementStatuses.Contract.Terminated
    ];

    /// <summary>Kontrak yang masih berjalan; hanya tahapnya yang dapat bertanda jatuh tempo.</summary>
    private static readonly IReadOnlySet<string> RunningStatuses = new HashSet<string>(StringComparer.Ordinal)
    {
        ProcurementStatuses.Contract.Active,
        ProcurementStatuses.Contract.CompletionPendingApproval,
        ProcurementStatuses.Contract.TerminationPendingApproval
    };

    private readonly ApplicationDbContext _dbContext;

    public ProcurementContractStageTracker(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public static string DeliveryLabelOf(string? status) =>
        status != null && DeliveryLabels.TryGetValue(status, out var label) ? label : status ?? string.Empty;

    public static IReadOnlyDictionary<string, string> DeliveryStatusLabels => DeliveryLabels;

    /// <summary>Hari ini menurut tanggal operasional aplikasi (WIB).</summary>
    public static DateOnly Today() => DateOnly.FromDateTime(AppDateTimeHelper.OperationalDate());

    /// <summary>Menghitung status seluruh tahap kontrak yang diminta. Kontrak yang tidak ada dilewati.</summary>
    public async Task<ContractTrackingResult> TrackAsync(IReadOnlyCollection<Guid> contractIds, CancellationToken cancellationToken)
    {
        var result = new ContractTrackingResult();
        if (contractIds.Count == 0) return result;
        var ids = contractIds.Distinct().ToList();

        var contracts = await _dbContext.PrcContracts.AsNoTracking()
            .Where(x => ids.Contains(x.Id) && !x.IsDelete)
            .Select(x => new
            {
                x.Id,
                x.Status,
                x.TerminatedAt,
                IsService = _dbContext.MstProcurementTypes.Any(t => t.TypeCode == x.ProcurementTypeCode && !t.IsDelete && !t.IsGoods)
            })
            .ToListAsync(cancellationToken);
        if (contracts.Count == 0) return result;
        var liveIds = contracts.Select(x => x.Id).ToList();

        var stages = await _dbContext.PrcContractStages.AsNoTracking()
            .Where(x => liveIds.Contains(x.ContractId) && !x.IsDelete)
            .Select(x => new { x.Id, x.ContractId, x.StageNo, x.PromisedDate })
            .ToListAsync(cancellationToken);
        var stageIds = stages.Select(x => x.Id).ToList();
        var stageItems = await _dbContext.PrcContractStageItems.AsNoTracking()
            .Where(x => stageIds.Contains(x.StageId) && !x.IsDelete)
            .Select(x => new { x.StageId, x.ContractItemId, x.Quantity })
            .ToListAsync(cancellationToken);

        // BAST berlaku = BAST dan pemeriksaannya sama-sama RECORDED (BAST lahir dan batal bersama pemeriksaannya).
        var basts = await _dbContext.PrcBasts.AsNoTracking()
            .Where(x => liveIds.Contains(x.ContractId) && !x.IsDelete
                        && x.Status == ProcurementStatuses.Inspection.Recorded
                        && x.Inspection!.Status == ProcurementStatuses.Inspection.Recorded
                        && !x.Inspection.IsDelete)
            .Select(x => new { x.ContractId, x.InspectionId, x.BastDate, x.BastSequence, x.Inspection!.StageId })
            .ToListAsync(cancellationToken);
        var inspectionIds = basts.Select(x => x.InspectionId).Distinct().ToList();
        var acceptedRows = await _dbContext.PrcInspectionItems.AsNoTracking()
            .Where(x => inspectionIds.Contains(x.InspectionId) && !x.IsDelete && x.AcceptedQuantity > 0)
            .Select(x => new { x.InspectionId, x.ContractItemId, x.AcceptedQuantity })
            .ToListAsync(cancellationToken);

        var today = Today();
        foreach (var contract in contracts)
        {
            var isExecuting = ExecutionStatuses.Contains(contract.Status);
            var isRunning = RunningStatuses.Contains(contract.Status);
            var referenceDate = today;
            if (contract.Status == ProcurementStatuses.Contract.Terminated && contract.TerminatedAt.HasValue)
            {
                var terminatedOn = DateOnly.FromDateTime(AppDateTimeHelper.UtcToLocal(contract.TerminatedAt.Value.UtcDateTime));
                if (terminatedOn < referenceDate) referenceDate = terminatedOn;
            }

            var contractStages = stages.Where(x => x.ContractId == contract.Id).OrderBy(x => x.StageNo).ToList();
            var contractBasts = basts.Where(x => x.ContractId == contract.Id)
                .OrderBy(x => x.BastDate).ThenBy(x => x.BastSequence).ToList();

            // Penerimaan per barang, urut tanggal BAST: (tanggal, kuantitas diterima).
            var receipts = contractBasts
                .SelectMany(b => acceptedRows.Where(a => a.InspectionId == b.InspectionId)
                    .Select(a => new { a.ContractItemId, b.BastDate, a.AcceptedQuantity }))
                .GroupBy(x => x.ContractItemId)
                .ToDictionary(g => g.Key, g => g.Select(x => (x.BastDate, x.AcceptedQuantity)).ToList());
            foreach (var receipt in receipts)
                result.AcceptedByContractItem[receipt.Key] = receipt.Value.Sum(x => x.AcceptedQuantity);

            // Kuantitas tahap sebelumnya yang sudah "dipakai" per barang, untuk membagi penerimaan ke tahap berikutnya.
            var allocatedBefore = new Dictionary<Guid, decimal>();
            foreach (var stage in contractStages)
            {
                var tracking = new StageTracking { StageId = stage.Id, ContractId = contract.Id };
                DateOnly? deliveredAt = null;

                if (contract.IsService)
                {
                    var stageBast = contractBasts.FirstOrDefault(x => x.StageId == stage.Id);
                    if (stageBast != null)
                    {
                        tracking.DeliveryStatus = Delivered;
                        deliveredAt = stageBast.BastDate;
                    }
                }
                else
                {
                    var lines = stageItems.Where(x => x.StageId == stage.Id).ToList();
                    var allClosed = lines.Count > 0;
                    var anyReceived = false;
                    DateOnly? lastClose = null;
                    foreach (var line in lines)
                    {
                        var before = allocatedBefore.GetValueOrDefault(line.ContractItemId);
                        var needed = before + line.Quantity;
                        var itemReceipts = receipts.TryGetValue(line.ContractItemId, out var found)
                            ? found
                            : new List<(DateOnly BastDate, decimal AcceptedQuantity)>();
                        var total = itemReceipts.Sum(x => x.AcceptedQuantity);
                        var forStage = Math.Clamp(total - before, 0m, line.Quantity);
                        tracking.AcceptedByContractItem[line.ContractItemId] = forStage;
                        if (forStage > 0) anyReceived = true;

                        // Tanggal BAST yang membuat kumulatif diterima mencapai kebutuhan sampai tahap ini.
                        DateOnly? closedOn = null;
                        var running = 0m;
                        foreach (var (bastDate, quantity) in itemReceipts)
                        {
                            running += quantity;
                            if (running >= needed)
                            {
                                closedOn = bastDate;
                                break;
                            }
                        }

                        if (closedOn == null) allClosed = false;
                        else if (lastClose == null || closedOn > lastClose) lastClose = closedOn;
                        allocatedBefore[line.ContractItemId] = needed;
                    }

                    if (allClosed)
                    {
                        tracking.DeliveryStatus = Delivered;
                        deliveredAt = lastClose;
                    }
                    else if (anyReceived)
                    {
                        tracking.DeliveryStatus = Partial;
                    }
                }

                tracking.DeliveredAt = deliveredAt;
                if (isExecuting)
                {
                    var compareDate = deliveredAt ?? referenceDate;
                    if (compareDate > stage.PromisedDate)
                    {
                        tracking.IsLate = true;
                        tracking.LateDays = compareDate.DayNumber - stage.PromisedDate.DayNumber;
                    }
                }

                if (isRunning && deliveredAt == null && stage.PromisedDate >= today)
                {
                    tracking.DaysUntilDue = stage.PromisedDate.DayNumber - today.DayNumber;
                    tracking.IsDueSoon = tracking.DaysUntilDue <= DueSoonDays;
                }

                result.Stages[stage.Id] = tracking;
            }
        }

        return result;
    }
}

/// <summary>Hasil hitung tahap: per tahap dan total diterima per barang kontrak.</summary>
public sealed class ContractTrackingResult
{
    public Dictionary<Guid, StageTracking> Stages { get; } = new();

    /// <summary>Σ kuantitas diterima dari BAST berlaku per <c>PrcContractItem</c>.</summary>
    public Dictionary<Guid, decimal> AcceptedByContractItem { get; } = new();
}

/// <summary>Status hitungan satu tahap.</summary>
public sealed class StageTracking
{
    public Guid StageId { get; set; }
    public Guid ContractId { get; set; }
    public string DeliveryStatus { get; set; } = ProcurementContractStageTracker.NotDelivered;
    public DateOnly? DeliveredAt { get; set; }
    public bool IsLate { get; set; }
    public int LateDays { get; set; }
    public bool IsDueSoon { get; set; }
    public int? DaysUntilDue { get; set; }

    /// <summary>Kuantitas diterima yang jatuh ke tahap ini per barang kontrak (barang saja).</summary>
    public Dictionary<Guid, decimal> AcceptedByContractItem { get; } = new();
}
