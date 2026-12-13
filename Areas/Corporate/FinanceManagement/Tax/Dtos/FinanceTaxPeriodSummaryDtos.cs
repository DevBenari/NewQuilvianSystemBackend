namespace QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Tax.Dtos;

/// <summary>
/// Ringkasan satu masa pajak (BE-FIN-160, FIN-API-1.15, FIN-DES-156). Dihitung saat dibaca, tidak disimpan.
/// Nilai yang tidak dapat dihitung dikirim <c>null</c> beserta alasannya; tidak pernah ditebak sebagai nol.
/// </summary>
public sealed class TaxPeriodSummaryResponse
{
    /// <summary>Masa pajak <c>YYYY-MM</c>.</summary>
    public string PeriodCode { get; set; } = string.Empty;

    public string LegalEntityName { get; set; } = string.Empty;
    public DateTime GeneratedAt { get; set; }

    /// <summary>Bulan pembukuan yang dibaca untuk total pajak masa (FIN-DES-156 butir 3).</summary>
    public TaxReadWindow ReadWindow { get; set; } = new();

    /// <summary>Satu entri per jenis setoran selain PPN, urut menurut urutan resmi jenis.</summary>
    public List<TaxTypeSummary> TaxTypes { get; set; } = new();

    /// <summary>Pembanding PPN: tanpa status setor (FIN-DEC-306).</summary>
    public TaxVatSummary Vat { get; set; } = new();
}

public sealed class TaxReadWindow
{
    public string FromPeriodCode { get; set; } = string.Empty;
    public string ToPeriodCode { get; set; } = string.Empty;
}

/// <summary>Ringkasan satu jenis setoran pada satu masa.</summary>
public sealed class TaxTypeSummary
{
    public string DepositTaxType { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;

    /// <summary>Jenis pajak antarmuka Accounting (FIN-DES-152), mis. PPh 21 = 1.</summary>
    public int InterfaceTaxType { get; set; }

    /// <summary>Total pajak masa dari seluruh modul; <c>null</c> bila tidak dapat dihitung.</summary>
    public decimal? TotalTaxAmount { get; set; }

    public string? TotalEmptyReason { get; set; }
    public List<TaxSourceSummary> Sources { get; set; } = new();

    /// <summary>Jumlah setoran aktif (batal tidak dihitung) untuk jenis dan masa ini.</summary>
    public decimal ActiveDepositAmount { get; set; }

    public int ActiveDepositCount { get; set; }

    /// <summary><c>NOT_DEPOSITED</c>, <c>PARTIALLY_DEPOSITED</c>, <c>DEPOSITED</c>, atau <c>null</c> bila tidak dapat diturunkan.</summary>
    public string? DepositStatus { get; set; }

    public string? DepositStatusEmptyReason { get; set; }

    /// <summary>Tanggal dan NTPN setoran aktif terakhir (tanggal setor terbaru, lalu waktu catat).</summary>
    public DateOnly? LatestDepositDate { get; set; }

    public string? LatestNtpn { get; set; }
}

/// <summary>Sumbangan satu modul pada total pajak masa.</summary>
public sealed class TaxSourceSummary
{
    public string SourceModule { get; set; } = string.Empty;
    public string SourceName { get; set; } = string.Empty;
    public bool Available { get; set; }
    public string? UnavailableReason { get; set; }
    public decimal? TaxAmount { get; set; }
}

/// <summary>Pembanding PPN: Keluaran, Masukan, selisih, dan setoran PPN aktif.</summary>
public sealed class TaxVatSummary
{
    public decimal? OutputVatAmount { get; set; }
    public decimal? InputVatAmount { get; set; }

    /// <summary>Keluaran − Masukan; negatif berarti lebih bayar.</summary>
    public decimal? NetVatAmount { get; set; }

    public decimal ActiveDepositAmount { get; set; }
    public List<TaxSourceSummary> Sources { get; set; } = new();
    public string? EmptyReason { get; set; }
}
