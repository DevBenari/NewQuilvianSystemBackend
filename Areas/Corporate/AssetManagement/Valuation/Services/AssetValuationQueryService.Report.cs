using System.Globalization;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.Register.Services;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.Valuation.DTOs;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.AccountingIntegration.Services;

namespace QuilvianSystemBackend.Areas.Corporate.AssetManagement.Valuation.Services;

public sealed partial class AssetValuationQueryService
{
    private const string ValuationReportTitle = "Laporan Nilai Aset";

    public async Task<AssetReportFile> ExportValuationReportAsync(AssetBookPagedQuery request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var entity = await _entityResolver.ResolveAsync(cancellationToken);
        var asOf = ResolveAsOfPeriod(request.AsOfPeriod);
        var rows = QueryBooks(entity.LegalEntityId, asOf, request, DefaultReportSort);

        var count = await rows.CountAsync(cancellationToken);
        if (count > AssetReportQueryService.MaxExportRows)
        {
            throw AssetManagementException.Invalid(
                AssetRegisterErrorCodes.ReportExportLimit,
                string.Format(Indonesian, AssetRegisterMessages.ReportExportLimitFormat, count, AssetReportQueryService.MaxExportRows));
        }

        var items = await rows.ToListAsync(cancellationToken);
        items.ForEach(DescribeBook);

        var isProcessed = await ProcessedPeriodsQuery(entity.LegalEntityId).AnyAsync(x => x == asOf, cancellationToken);
        var printedBy = await _context.Users
            .AsNoTracking()
            .Where(x => x.Id == actorUserId)
            .Select(x => x.DisplayName)
            .FirstOrDefaultAsync(cancellationToken);
        var printedAt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, FinanceBusinessDate.BusinessTimeZone);
        var periodLabel = AssetValuationPeriod.Format(asOf);

        var infoLines = new List<string>
        {
            $"Badan hukum: {entity.LegalEntityName}",
            isProcessed
                ? $"Periode: {periodLabel} (penyusutan sudah diproses)"
                : $"Periode: {periodLabel} (penyusutan periode ini belum diproses; nilai buku belum termasuk penyusutan {periodLabel})",
            $"Dicetak: {printedAt.ToString("dd MMMM yyyy HH:mm", Indonesian)} WIB oleh {printedBy ?? "-"}",
            await DescribeReportFilterAsync(request, cancellationToken),
            $"Jumlah: {items.Count.ToString("N0", Indonesian)} aset; biaya tercatat {AssetValuationMoney.Format(items.Sum(x => x.CapitalizedCost))}; " +
            $"akumulasi penyusutan {AssetValuationMoney.Format(items.Sum(x => x.AccumulatedDepreciation))}; " +
            $"akumulasi penurunan nilai {AssetValuationMoney.Format(items.Sum(x => x.AccumulatedImpairment))}; " +
            $"nilai buku {AssetValuationMoney.Format(items.Sum(x => x.NetBookValue))}"
        };

        var sheet = new AssetReportSheet(
            ValuationReportTitle,
            infoLines,
            [
                new("No"), new("Nomor Inventaris"), new("Nama Aset"), new("Kelompok"), new("Unit"), new("Dikapitalisasi"),
                new("Harga Perolehan Awal"), new("Biaya Tercatat"), new($"Penyusutan {periodLabel}"), new("Akumulasi Penyusutan"),
                new("Akumulasi Penurunan Nilai"), new("Nilai Buku")
            ],
            items.Select((x, index) => new object?[]
            {
                index + 1,
                x.InventoryNumber,
                x.AssetName,
                GroupLabel(x.InventoryCode, x.GroupName),
                x.OrganizationUnitName ?? "Belum ditempatkan",
                x.IsCapitalized ? "Ya" : "Tidak",
                x.AcquisitionCost,
                x.CapitalizedCost,
                x.PeriodDepreciation,
                x.AccumulatedDepreciation,
                x.AccumulatedImpairment,
                x.NetBookValue
            }).ToList());

        var stamp = printedAt.ToString("yyyyMMdd-HHmm", CultureInfo.InvariantCulture);
        return new AssetReportFile(AssetReportWorkbook.Build(sheet), $"laporan-nilai-aset-{PeriodValue(asOf)}-{stamp}.xlsx");
    }

    private async Task<string> DescribeReportFilterAsync(AssetBookPagedQuery request, CancellationToken cancellationToken)
    {
        var parts = new List<string>();

        if (request.AssetGroupId is { } groupId && groupId != Guid.Empty)
        {
            var group = await _context.MstAssetGroups
                .AsNoTracking()
                .Where(x => x.Id == groupId)
                .Select(x => new { x.InventoryCode, x.GroupName })
                .FirstOrDefaultAsync(cancellationToken);
            parts.Add($"Kelompok: {(group != null ? GroupLabel(group.InventoryCode, group.GroupName) : "-")}");
        }

        if (request.OrganizationUnitId is { } unitId && unitId != Guid.Empty)
        {
            var unitName = await _context.MstOrganizationUnits
                .AsNoTracking()
                .Where(x => x.Id == unitId)
                .Select(x => x.UnitName)
                .FirstOrDefaultAsync(cancellationToken);
            parts.Add($"Unit akhir periode: {unitName ?? "-"}");
        }

        if (request.IsCapitalized is { } isCapitalized)
        {
            parts.Add(isCapitalized ? "Hanya aset dikapitalisasi" : "Hanya aset tidak dikapitalisasi");
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            parts.Add($"Kata kunci: {request.Search.Trim()}");
        }

        return parts.Count == 0 ? "Saringan: seluruh aset bernilai buku" : $"Saringan: {string.Join("; ", parts)}";
    }

    private static string GroupLabel(string? inventoryCode, string? groupName) =>
        string.IsNullOrWhiteSpace(inventoryCode) ? groupName ?? "-" : $"{inventoryCode} · {groupName ?? "-"}";
}
