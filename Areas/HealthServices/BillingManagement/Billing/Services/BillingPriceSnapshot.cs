using System.Text.Json;
using System.Text.Json.Serialization;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Dtos;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Models;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;

namespace QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Services;

/// <summary>
/// FIN Fase 4 / BIL-BE-02: membekukan dasar harga sebuah baris tagihan pada saat baris itu dibuat (atau saat tarif/harga
/// satuannya berubah). Murni dan tanpa akses database: pemanggil memuat tarif + komponennya, lalu memanggil
/// <see cref="Build"/> dan <see cref="Apply"/>.
///
/// Aturan:
/// <list type="bullet">
/// <item><description>Baris tanpa tarif (ADHOC bebas, domain lama): seluruh kolom snapshot dikosongkan. Tidak ada angka karangan.</description></item>
/// <item><description>Harga satuan = Harga Normal tarif: basis <c>TARIFF_NORMAL_PRICE</c>; tarif komponen membawa rincian komponen dan Unit Cost saat harga dihitung.</description></item>
/// <item><description>Harga satuan berbeda (harga kontrak penjamin dst): basis <c>NON_TARIFF_PRICE</c>, rincian komponen tidak dibawa karena
/// komponen hanya menjelaskan Harga Normal, bukan harga lain; Harga Normal tarif tetap dicatat sebagai pembanding.</description></item>
/// <item><description>Billing tidak pernah menambahkan komponen ke harga satuan: harga komponen sudah ada di <c>NormalPrice</c> tarif.
/// Snapshot hanya menjelaskan, bukan menghitung.</description></item>
/// </list>
/// </summary>
public static class BillingPriceSnapshot
{
    public const int CurrentVersion = 1;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.Never,
        WriteIndented = false
    };

    public static BillingPriceSnapshotData? Build(
        MstTariff? tariff,
        IEnumerable<MstTariffComponent>? components,
        decimal unitPrice,
        DateTimeOffset at)
    {
        if (tariff is null) return null;

        var basis = unitPrice == tariff.NormalPrice
            ? BillingPricingBases.TariffNormalPrice
            : BillingPricingBases.NonTariffPrice;

        var mode = MstTariffPricingModes.IsKnown(tariff.PricingMode)
            ? tariff.PricingMode
            : MstTariffPricingModes.LegacyPrice;

        var lines = new List<BillingPriceSnapshotComponent>();
        decimal? unitCost = null;
        decimal? componentTotal = null;

        if (basis == BillingPricingBases.TariffNormalPrice && mode == MstTariffPricingModes.ComponentBased)
        {
            lines = (components ?? Enumerable.Empty<MstTariffComponent>())
                .Where(x => !x.IsDelete && x.IsActive)
                .OrderBy(x => x.SortOrder)
                .ThenBy(x => x.ComponentCode, StringComparer.Ordinal)
                .Select(x => new BillingPriceSnapshotComponent(
                    x.ComponentCode, x.ComponentName, x.ValueType, x.InputValue, x.CalculatedAmount))
                .ToList();
            unitCost = tariff.UnitCostSnapshotAmount;
            componentTotal = lines.Sum(x => x.CalculatedAmount);
        }

        var payload = new BillingPriceSnapshotPayload(
            CurrentVersion,
            tariff.Id,
            tariff.TariffCode,
            mode,
            basis,
            tariff.NormalPrice,
            unitPrice,
            unitCost,
            componentTotal,
            tariff.PricingCalculatedAt.HasValue
                ? new DateTimeOffset(DateTime.SpecifyKind(tariff.PricingCalculatedAt.Value, DateTimeKind.Utc))
                : null,
            tariff.DoctorServiceAmount,
            lines);

        return new BillingPriceSnapshotData(
            basis,
            mode,
            tariff.TariffCode,
            tariff.EffectiveStartDate?.Date,
            tariff.EffectiveEndDate?.Date,
            unitCost,
            JsonSerializer.Serialize(payload, JsonOptions),
            at);
    }

    /// <summary>Menulis snapshot ke baris; <c>null</c> mengosongkan seluruh kolom snapshot.</summary>
    public static void Apply(BilInvoiceItem item, BillingPriceSnapshotData? data)
    {
        if (data is null)
        {
            item.PricingBasis = null;
            item.PricingMode = null;
            item.PricingTariffCode = null;
            item.PricingTariffEffectiveStart = null;
            item.PricingTariffEffectiveEnd = null;
            item.PricingUnitCostAmount = null;
            item.PricingSnapshotVersion = null;
            item.PricingSnapshot = null;
            item.PricingSnapshotAt = null;
            return;
        }

        item.PricingBasis = data.Basis;
        item.PricingMode = data.Mode;
        item.PricingTariffCode = data.TariffCode;
        item.PricingTariffEffectiveStart = data.EffectiveStart;
        item.PricingTariffEffectiveEnd = data.EffectiveEnd;
        item.PricingUnitCostAmount = data.UnitCostAmount;
        item.PricingSnapshotVersion = CurrentVersion;
        item.PricingSnapshot = data.Json;
        item.PricingSnapshotAt = data.CapturedAt;
    }

    /// <summary>Menyalin snapshot apa adanya dari baris asal (salinan baris yang harga dan tarifnya sama).</summary>
    public static void CopyFrom(BilInvoiceItem target, BilInvoiceItem source)
    {
        target.PricingBasis = source.PricingBasis;
        target.PricingMode = source.PricingMode;
        target.PricingTariffCode = source.PricingTariffCode;
        target.PricingTariffEffectiveStart = source.PricingTariffEffectiveStart;
        target.PricingTariffEffectiveEnd = source.PricingTariffEffectiveEnd;
        target.PricingUnitCostAmount = source.PricingUnitCostAmount;
        target.PricingSnapshotVersion = source.PricingSnapshotVersion;
        target.PricingSnapshot = source.PricingSnapshot;
        target.PricingSnapshotAt = source.PricingSnapshotAt;
    }

    /// <summary>
    /// Respons baca-saja untuk layar. Baris tanpa snapshot (lama, atau tanpa tarif) menghasilkan <c>null</c>: layar menulis
    /// "tidak tersedia", bukan menghitung ulang dari master yang sekarang. JSON rusak atau berversi tak dikenal dilaporkan
    /// sebagai tidak terbaca, bukan ditebak.
    /// </summary>
    public static InvoiceItemPricingResponse? ToResponse(BilInvoiceItem item)
    {
        if (item.PricingBasis is null) return null;

        var response = new InvoiceItemPricingResponse
        {
            Basis = item.PricingBasis,
            Mode = item.PricingMode ?? string.Empty,
            TariffCode = item.PricingTariffCode ?? string.Empty,
            TariffEffectiveStart = item.PricingTariffEffectiveStart,
            TariffEffectiveEnd = item.PricingTariffEffectiveEnd,
            UnitCostAmount = item.PricingUnitCostAmount,
            CapturedAt = item.PricingSnapshotAt,
            SnapshotVersion = item.PricingSnapshotVersion ?? 0,
            IsReadable = false
        };

        if (item.PricingSnapshotVersion != CurrentVersion || string.IsNullOrWhiteSpace(item.PricingSnapshot))
            return response;

        try
        {
            var payload = JsonSerializer.Deserialize<BillingPriceSnapshotPayload>(item.PricingSnapshot, JsonOptions);
            if (payload is null) return response;

            response.IsReadable = true;
            response.TariffNormalPrice = payload.TariffNormalPrice;
            response.ComponentTotal = payload.ComponentTotal;
            response.PricingCalculatedAt = payload.PricingCalculatedAt;
            response.DoctorServiceAmount = payload.DoctorServiceAmount;
            response.Components = payload.Components
                .Select(x => new InvoiceItemPricingComponentResponse
                {
                    ComponentCode = x.Code,
                    ComponentName = x.Name,
                    ValueType = x.ValueType,
                    InputValue = x.InputValue,
                    CalculatedAmount = x.CalculatedAmount
                })
                .ToList();
        }
        catch (JsonException)
        {
            response.IsReadable = false;
        }

        return response;
    }
}

public sealed record BillingPriceSnapshotData(
    string Basis,
    string Mode,
    string TariffCode,
    DateTime? EffectiveStart,
    DateTime? EffectiveEnd,
    decimal? UnitCostAmount,
    string Json,
    DateTimeOffset CapturedAt);

public sealed record BillingPriceSnapshotComponent(
    string Code,
    string Name,
    string ValueType,
    decimal InputValue,
    decimal CalculatedAmount);

public sealed record BillingPriceSnapshotPayload(
    int Version,
    Guid TariffId,
    string TariffCode,
    string PricingMode,
    string Basis,
    decimal TariffNormalPrice,
    decimal UnitPrice,
    decimal? UnitCostAmount,
    decimal? ComponentTotal,
    DateTimeOffset? PricingCalculatedAt,
    decimal? DoctorServiceAmount,
    IReadOnlyList<BillingPriceSnapshotComponent> Components);

/// <summary>
/// FIN Fase 4 / BIL-BE-03: tanggal bisnis (kalender Asia/Jakarta) dari sebuah instan. Dipakai sekali saat finalisasi pertama;
/// batas hari 00:00 WIB diuji, termasuk akhir bulan.
/// </summary>
public static class BillingBusinessDate
{
    private static readonly TimeZoneInfo BusinessZone = ResolveZone();

    public static DateTime FromInstant(DateTimeOffset instant) =>
        TimeZoneInfo.ConvertTime(instant, BusinessZone).Date;

    private static TimeZoneInfo ResolveZone()
    {
        foreach (var id in new[] { "Asia/Jakarta", "SE Asia Standard Time" })
        {
            try { return TimeZoneInfo.FindSystemTimeZoneById(id); }
            catch (TimeZoneNotFoundException) { }
            catch (InvalidTimeZoneException) { }
        }

        return TimeZoneInfo.CreateCustomTimeZone("WIB", TimeSpan.FromHours(7), "WIB", "WIB");
    }
}
