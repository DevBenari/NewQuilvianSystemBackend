using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Dtos;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Models;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;

namespace QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Services;

/// <summary>
/// FIN Fase 4 / BIL-BE-06: pemeriksaan invarian BACA-SAJA atas versi kalkulasi yang tersimpan, dan penamaan basis tiap jumlah
/// (lapisan moneter master plan 2.1) supaya laporan Finance tidak mencampur jumlah. Tidak pernah mengubah, menghitung ulang,
/// atau memperbaiki angka: selisih dilaporkan apa adanya.
///
/// Identitas yang diperiksa mengikuti <c>BillingCalculationService</c>: porsi pasien dihitung dari tagihan yang memenuhi syarat
/// dikurangi porsi penjamin, kelebihan, belum terselesaikan, dan residual non-billable; lalu dikurangi promo total dan kredit
/// administrasi rawat jalan asal, lalu ditambah pembulatan:
/// <code>Patient + Primary + Excess + Unresolved + NonBillable
///   = Gross + Admin + Room − ItemDiscount + Tax − (TotalDiscount − ItemDiscount) − AppliedReferredCredit + Rounding</code>
/// Nilai tidak diketahui bukan nol: bagian yang tidak dapat dinilai dilaporkan sebagai pelanggaran, bukan dianggap lolos.
/// </summary>
public static class BillingInvoiceInvariants
{
    public const string Reconciliation = "RECONCILIATION";
    public const string NonNegative = "NON_NEGATIVE";
    public const string DiscountOrder = "DISCOUNT_ORDER";

    public static InvoiceFinancialBasisResponse Evaluate(BilInvoice invoice, BilCalculationVersion? version, IReadOnlyCollection<BilInvoiceItem> items)
    {
        var activeItems = items.Where(x => !x.IsDelete && x.Status == BillingInvoiceItemStatuses.Active).ToList();

        var response = new InvoiceFinancialBasisResponse
        {
            InvoiceId = invoice.Id,
            InvoiceStatus = invoice.Status,
            CalculationVersionNo = version?.VersionNo,
            HasCalculation = version is not null,
            ItemCount = activeItems.Count,
            ItemsWithPricingSnapshot = activeItems.Count(x => x.PricingBasis != null),
            ItemsWithoutTariff = activeItems.Count(x => x.TariffId == null),
            ItemsWithNonTariffPrice = activeItems.Count(x => x.PricingBasis == BillingPricingBases.NonTariffPrice),
            ItemsComponentBased = activeItems.Count(x => x.PricingMode == MstTariffPricingModes.ComponentBased)
        };

        if (version is null)
        {
            response.Violations.Add(new InvoiceInvariantViolation(
                Reconciliation, "Belum ada versi kalkulasi; jumlah tidak dapat dinilai (bukan nol).", null, null));
            response.IsConsistent = false;
            return response;
        }

        // Basis tiap jumlah: lapisan master plan 2.1, tanpa menyebut dokter/jasa.
        response.Amounts = new List<InvoiceAmountBasis>
        {
            new("grossAmount", version.GrossAmount, "REVENUE_GROSS", "Σ Quantity × Harga Satuan baris aktif, sebelum diskon dan pajak."),
            new("administrationFeeAmount", version.AdministrationFeeAmount, "REVENUE_GROSS", "Biaya administrasi yang diberlakukan kebijakan; bukan baris invoice."),
            new("roomChargeAmount", version.RoomChargeAmount, "REVENUE_GROSS", "Biaya kamar hasil hitung kebijakan."),
            new("itemDiscount", version.ItemDiscount, "REVENUE_GROSS", "Diskon yang disahkan pada baris; mengurangi tagihan sebelum pajak."),
            new("totalDiscount", version.TotalDiscount, "REVENUE_GROSS", "Diskon baris + promo total pada porsi pasien."),
            new("taxAmount", version.TaxAmount, "REVENUE_GROSS", "Pajak invoice menurut aturan pajak berlaku."),
            new("primaryAmount", version.PrimaryAmount, "COVERED", "Porsi penjamin utama; belum tentu sudah dibayar penjamin."),
            new("excessAmount", version.ExcessAmount, "COVERED", "Kelebihan di atas plafon penjamin."),
            new("unresolvedCoverageAmount", version.UnresolvedCoverageAmount, "UNRESOLVED", "Belum terselesaikan; bukan porsi pasien dan bukan nol."),
            new("nonBillableResidualAmount", version.NonBillableResidualAmount, "UNRESOLVED", "Residual yang dilarang ditagihkan ke pasien."),
            new("patientAmount", version.PatientAmount, "PATIENT_PAY", "Porsi pasien setelah promo, kredit administrasi asal, dan pembulatan."),
            new("roundingAmount", version.RoundingAmount, "PATIENT_PAY", "Pembulatan ke atas rupiah penuh pada porsi pasien.")
        };

        foreach (var amount in response.Amounts)
        {
            if (amount.Amount < 0)
                response.Violations.Add(new InvoiceInvariantViolation(
                    NonNegative, $"{amount.Field} bernilai negatif.", amount.Field, amount.Amount));
        }

        if (version.TotalDiscount < version.ItemDiscount)
            response.Violations.Add(new InvoiceInvariantViolation(
                DiscountOrder, "Total diskon lebih kecil daripada diskon baris.", "totalDiscount", version.TotalDiscount));

        var parts = version.PatientAmount + version.PrimaryAmount + version.ExcessAmount
            + version.UnresolvedCoverageAmount + version.NonBillableResidualAmount;
        var expected = version.GrossAmount + version.AdministrationFeeAmount + version.RoomChargeAmount
            - version.ItemDiscount + version.TaxAmount
            - (version.TotalDiscount - version.ItemDiscount)
            - version.ReferredOutpatientAdminCreditAmount
            + version.RoundingAmount;

        if (parts != expected)
        {
            response.Violations.Add(new InvoiceInvariantViolation(
                Reconciliation,
                "Porsi pasien + penjamin + kelebihan + belum terselesaikan + residual tidak sama dengan tagihan setelah diskon, pajak, kredit, dan pembulatan.",
                "reconciliation",
                parts - expected));
        }

        // Σ baris aktif harus sama dengan gross versi kalkulasi yang berlaku; selisih berarti item berubah sesudah hitung.
        var itemsGross = activeItems.Sum(x => x.Quantity * x.UnitPrice);
        if (invoice.CurrentCalculationVersion == version.VersionNo && itemsGross != version.GrossAmount)
        {
            response.Violations.Add(new InvoiceInvariantViolation(
                Reconciliation,
                "Gross versi kalkulasi berlaku tidak sama dengan Σ baris aktif; hitung ulang atau periksa perubahan baris.",
                "grossAmount",
                itemsGross - version.GrossAmount));
        }

        response.IsConsistent = response.Violations.Count == 0;
        return response;
    }
}
