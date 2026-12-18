using System.Globalization;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.Register.Services;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.Valuation.Enums;

namespace QuilvianSystemBackend.Areas.Corporate.AssetManagement.Valuation.Services;

public sealed record ValueChangeBookState(
    bool IsCapitalized,
    bool IsDepreciable,
    AssetBookStatus BookStatus,
    decimal CapitalizedCost,
    decimal AccumulatedDepreciation,
    decimal AccumulatedImpairment,
    decimal ResidualValue,
    int UsefulLifeMonths,
    int DepreciatedMonths,
    bool HasEstimateOverride,
    decimal? ResidualValuePercent)
{
    public decimal NetBookValue => CapitalizedCost - AccumulatedDepreciation - AccumulatedImpairment;

    public int RemainingMonths => Math.Max(0, UsefulLifeMonths - DepreciatedMonths);

    public decimal ImpairmentHeadroom => Math.Max(0m, NetBookValue - ResidualValue);
}

public sealed record ValueChangeInput(
    ValueChangeType ChangeType,
    decimal? Amount,
    int? AdditionalLifeMonths,
    int? NewUsefulLifeMonths,
    decimal? NewResidualValue);

public sealed record ValueChangeOutcome(
    decimal CapitalizedCost,
    decimal AccumulatedImpairment,
    decimal ResidualValue,
    int UsefulLifeMonths,
    bool HasEstimateOverride,
    decimal CostDelta,
    decimal ImpairmentDelta,
    decimal PriceCorrectionAdjustment,
    decimal MonthlyDepreciation);

public static class ValueChangeCalculator
{
    private static readonly CultureInfo Indonesian = CultureInfo.GetCultureInfo("id-ID");

    public static ValueEntryType EntryTypeOf(ValueChangeType changeType) => changeType switch
    {
        ValueChangeType.PerbaikanBesar => ValueEntryType.PerbaikanBesar,
        ValueChangeType.KoreksiHargaPerolehan => ValueEntryType.KoreksiHargaPerolehan,
        ValueChangeType.PenurunanNilai => ValueEntryType.PenurunanNilai,
        ValueChangeType.PerubahanEstimasi => ValueEntryType.PerubahanEstimasi,
        _ => throw new ArgumentOutOfRangeException(nameof(changeType), changeType, "Jenis perubahan nilai tidak dikenal.")
    };

    public static ValueChangeInput Normalize(ValueChangeInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        return input.ChangeType switch
        {
            ValueChangeType.PerbaikanBesar => input with { NewUsefulLifeMonths = null, NewResidualValue = null },
            ValueChangeType.KoreksiHargaPerolehan or ValueChangeType.PenurunanNilai =>
                input with { AdditionalLifeMonths = null, NewUsefulLifeMonths = null, NewResidualValue = null },
            ValueChangeType.PerubahanEstimasi => input with { Amount = null, AdditionalLifeMonths = null },
            _ => input
        };
    }

    public static void ValidateInput(ValueChangeInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        if (!Enum.IsDefined(input.ChangeType))
        {
            throw AssetManagementException.Invalid(AssetValuationErrorCodes.Field, AssetValuationMessages.ValueChangeTypeRequired);
        }

        if (input.ChangeType != ValueChangeType.PerubahanEstimasi)
        {
            if (input.Amount is not { } amount || amount <= 0m)
            {
                throw AssetManagementException.Invalid(AssetValuationErrorCodes.ValueChangeAmount, AssetValuationMessages.ValueChangeAmount);
            }

            if (!AssetValuationMoney.HasAtMostTwoDecimals(amount))
            {
                throw AssetManagementException.Invalid(AssetValuationErrorCodes.Field, AssetValuationMessages.AmountDecimals);
            }
        }

        if (input.ChangeType == ValueChangeType.PerbaikanBesar && input.AdditionalLifeMonths is < 1)
        {
            throw AssetManagementException.Invalid(AssetValuationErrorCodes.Field, AssetValuationMessages.AdditionalLifeRange);
        }

        if (input.ChangeType == ValueChangeType.PerubahanEstimasi)
        {
            if (input.NewUsefulLifeMonths == null && input.NewResidualValue == null)
            {
                throw AssetManagementException.Invalid(AssetValuationErrorCodes.Field, AssetValuationMessages.EstimateRequired);
            }

            if (input.NewResidualValue is { } residual)
            {
                if (residual < 0m)
                {
                    throw AssetManagementException.Invalid(AssetValuationErrorCodes.Field, AssetValuationMessages.ResidualNegative);
                }

                if (!AssetValuationMoney.HasAtMostTwoDecimals(residual))
                {
                    throw AssetManagementException.Invalid(AssetValuationErrorCodes.Field, AssetValuationMessages.AmountDecimals);
                }
            }
        }
    }

    public static ValueChangeOutcome Apply(ValueChangeBookState book, ValueChangeInput input)
    {
        ArgumentNullException.ThrowIfNull(book);
        ArgumentNullException.ThrowIfNull(input);

        if (!book.IsCapitalized || book.BookStatus != AssetBookStatus.Aktif)
        {
            throw AssetManagementException.Conflict(AssetValuationErrorCodes.ValueChangeNoBook, AssetValuationMessages.ValueChangeNoBook);
        }

        var normalized = Normalize(input);
        ValidateInput(normalized);

        return normalized.ChangeType switch
        {
            ValueChangeType.PerbaikanBesar => ApplyMajorRepair(book, normalized.Amount!.Value, normalized.AdditionalLifeMonths),
            ValueChangeType.KoreksiHargaPerolehan => ApplyPriceCorrection(book, normalized.Amount!.Value),
            ValueChangeType.PenurunanNilai => ApplyImpairment(book, normalized.Amount!.Value),
            _ => ApplyEstimateChange(book, normalized.NewUsefulLifeMonths, normalized.NewResidualValue)
        };
    }

    public static decimal MonthlyDepreciation(ValueChangeBookState book)
    {
        ArgumentNullException.ThrowIfNull(book);
        return book.IsDepreciable
            ? DepreciationCalculator.MonthlyAmount(book.NetBookValue, book.ResidualValue, book.RemainingMonths)
            : 0m;
    }

    private static ValueChangeOutcome ApplyMajorRepair(ValueChangeBookState book, decimal amount, int? additionalLifeMonths)
    {
        if (additionalLifeMonths.HasValue && !book.IsDepreciable)
        {
            throw AssetManagementException.Invalid(AssetValuationErrorCodes.Field, AssetValuationMessages.NotDepreciable);
        }

        var cost = book.CapitalizedCost + amount;
        var residual = ResidualFor(book, cost);
        var life = book.UsefulLifeMonths + (additionalLifeMonths ?? 0);
        var after = book with
        {
            CapitalizedCost = cost,
            ResidualValue = residual,
            UsefulLifeMonths = life,
            HasEstimateOverride = book.HasEstimateOverride || additionalLifeMonths.HasValue
        };

        return new ValueChangeOutcome(cost, book.AccumulatedImpairment, residual, life, after.HasEstimateOverride, amount, 0m, 0m, MonthlyDepreciation(after));
    }

    private static ValueChangeOutcome ApplyPriceCorrection(ValueChangeBookState book, decimal correctedCost)
    {
        if (correctedCost == book.CapitalizedCost)
        {
            throw AssetManagementException.Invalid(AssetValuationErrorCodes.Field, AssetValuationMessages.CorrectionSame);
        }

        var residual = ResidualFor(book, correctedCost);
        var floor = book.AccumulatedDepreciation + book.AccumulatedImpairment + residual;
        if (correctedCost < floor)
        {
            throw AssetManagementException.Invalid(
                AssetValuationErrorCodes.Field,
                string.Format(Indonesian, AssetValuationMessages.CorrectionBelowFormat, AssetValuationMoney.Format(floor)));
        }

        var after = book with { CapitalizedCost = correctedCost, ResidualValue = residual };
        var adjustment = 0m;
        if (book.IsDepreciable && book.UsefulLifeMonths > 0)
        {
            var state = new DepreciationBookState(
                correctedCost,
                book.AccumulatedDepreciation,
                book.AccumulatedImpairment,
                residual,
                book.UsefulLifeMonths,
                book.DepreciatedMonths);
            adjustment = DepreciationCalculator.PriceCorrectionAdjustment(state, book.CapitalizedCost, book.ResidualValue);
        }

        var adjusted = after with { AccumulatedDepreciation = after.AccumulatedDepreciation + adjustment };
        return new ValueChangeOutcome(
            correctedCost,
            book.AccumulatedImpairment,
            residual,
            book.UsefulLifeMonths,
            book.HasEstimateOverride,
            correctedCost - book.CapitalizedCost,
            0m,
            adjustment,
            MonthlyDepreciation(adjusted));
    }

    private static ValueChangeOutcome ApplyImpairment(ValueChangeBookState book, decimal amount)
    {
        var headroom = book.ImpairmentHeadroom;
        if (amount > headroom)
        {
            throw AssetManagementException.Invalid(
                AssetValuationErrorCodes.ImpairmentLimit,
                string.Format(Indonesian, AssetValuationMessages.ImpairmentLimitFormat, AssetValuationMoney.Format(headroom)));
        }

        var after = book with { AccumulatedImpairment = book.AccumulatedImpairment + amount };
        return new ValueChangeOutcome(
            book.CapitalizedCost,
            after.AccumulatedImpairment,
            book.ResidualValue,
            book.UsefulLifeMonths,
            book.HasEstimateOverride,
            0m,
            amount,
            0m,
            MonthlyDepreciation(after));
    }

    private static ValueChangeOutcome ApplyEstimateChange(ValueChangeBookState book, int? newUsefulLifeMonths, decimal? newResidualValue)
    {
        if (!book.IsDepreciable)
        {
            throw AssetManagementException.Invalid(AssetValuationErrorCodes.Field, AssetValuationMessages.NotDepreciable);
        }

        if (newUsefulLifeMonths is { } life && life <= book.DepreciatedMonths)
        {
            throw AssetManagementException.Invalid(
                AssetValuationErrorCodes.EstimateRange,
                string.Format(Indonesian, AssetValuationMessages.EstimateLifeFormat, book.DepreciatedMonths));
        }

        if (newResidualValue is { } residual && residual > book.NetBookValue)
        {
            throw AssetManagementException.Invalid(
                AssetValuationErrorCodes.EstimateRange,
                string.Format(Indonesian, AssetValuationMessages.EstimateResidualFormat, AssetValuationMoney.Format(book.NetBookValue)));
        }

        var after = book with
        {
            UsefulLifeMonths = newUsefulLifeMonths ?? book.UsefulLifeMonths,
            ResidualValue = newResidualValue ?? book.ResidualValue,
            HasEstimateOverride = true
        };

        return new ValueChangeOutcome(
            book.CapitalizedCost,
            book.AccumulatedImpairment,
            after.ResidualValue,
            after.UsefulLifeMonths,
            true,
            0m,
            0m,
            0m,
            MonthlyDepreciation(after));
    }

    private static decimal ResidualFor(ValueChangeBookState book, decimal cost) =>
        !book.HasEstimateOverride && book.ResidualValuePercent is { } percent
            ? AssetValuationMoney.Round(cost * percent / 100m)
            : book.ResidualValue;
}
