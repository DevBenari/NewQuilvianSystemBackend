using System.Globalization;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Constants;

namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Sourcing.Services;

/// <summary>
/// Isi dokumen RFQ untuk vendor (BE-PBJ-PS-009; PBJ-DEC-087). Sengaja tidak memuat HPS, harga apa pun, atau daftar vendor
/// lain yang diundang: dokumen yang sama dikirim ke setiap vendor.
/// </summary>
public sealed class ProcurementRfqDocumentData
{
    public Guid PackageId { get; set; }
    public string? RfqNumber { get; set; }
    public string Status { get; set; } = string.Empty;
    public string StatusLabel { get; set; } = string.Empty;
    public string? PackageNumber { get; set; }
    public string PackageTitle { get; set; } = string.Empty;
    public string ProcurementTypeName { get; set; } = string.Empty;
    public DateTimeOffset? SentAt { get; set; }
    public DateTimeOffset Deadline { get; set; }
    public List<ProcurementRfqDocumentItem> Items { get; set; } = new();
}

public sealed class ProcurementRfqDocumentItem
{
    public int LineNo { get; set; }
    public string ItemCode { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public string? Specification { get; set; }
    public decimal Quantity { get; set; }
    public string? MeasurementName { get; set; }
    public List<string> Criteria { get; set; } = new();
}

/// <summary>
/// Menyusun PDF dokumen RFQ dengan QuestPDF (pola <c>AssetMovementDocumentService</c>; lisensi diatur sekali di
/// <c>Program.cs</c>). Waktu ditampilkan dalam WIB (NFR-005). Contoh: "Batas waktu penawaran: 10 April 2027, 16.00 WIB".
/// RFQ yang belum dikirim atau sudah tidak berlaku diberi tanda status di bawah judul agar tidak terkirim keliru.
/// </summary>
public sealed class ProcurementRfqDocumentService
{
    private static readonly TimeZoneInfo ReportTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Jakarta");
    private static readonly CultureInfo ReportCulture = CultureInfo.GetCultureInfo("id-ID");

    public byte[] Render(ProcurementRfqDocumentData rfq)
    {
        ArgumentNullException.ThrowIfNull(rfq);
        var isActive = rfq.Status == ProcurementStatuses.Rfq.Sent || rfq.Status == ProcurementStatuses.Rfq.Closed;

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.PageColor(Colors.White);
                page.Margin(18, Unit.Millimetre);
                page.DefaultTextStyle(x => x.FontSize(9));

                page.Header().Column(header =>
                {
                    header.Item().Text("Pengadaan Barang dan Jasa").FontSize(11).Bold();
                    header.Item().PaddingTop(8).AlignCenter().Text("PERMINTAAN PENAWARAN HARGA (RFQ)").FontSize(13).Bold();
                    header.Item().AlignCenter().Text(rfq.RfqNumber ?? "Nomor RFQ diberikan saat dikirim").FontSize(10);
                    if (!isActive)
                        header.Item().AlignCenter().Text($"Status: {rfq.StatusLabel} — bukan dokumen yang berlaku untuk dikirim")
                            .FontSize(9).Bold().FontColor(Colors.Red.Darken2);
                    header.Item().PaddingTop(6).LineHorizontal(0.75f).LineColor(Colors.Grey.Medium);
                });

                page.Content().PaddingTop(10).Column(content =>
                {
                    content.Spacing(10);
                    content.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(48, Unit.Millimetre);
                            columns.RelativeColumn();
                        });

                        void Row(string label, string? value)
                        {
                            table.Cell().PaddingVertical(2).Text(label).FontColor(Colors.Grey.Darken2);
                            table.Cell().PaddingVertical(2).Text(string.IsNullOrWhiteSpace(value) ? "-" : value);
                        }

                        Row("Paket", $"{rfq.PackageNumber ?? "-"} — {rfq.PackageTitle}");
                        Row("Jenis pengadaan", rfq.ProcurementTypeName);
                        Row("Tanggal permintaan", rfq.SentAt.HasValue ? FormatTime(rfq.SentAt.Value) : null);
                        Row("Batas waktu penawaran", FormatTime(rfq.Deadline));
                    });

                    content.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(10, Unit.Millimetre);
                            columns.ConstantColumn(28, Unit.Millimetre);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(3);
                            columns.ConstantColumn(20, Unit.Millimetre);
                            columns.ConstantColumn(20, Unit.Millimetre);
                        });

                        table.Header(head =>
                        {
                            foreach (var title in new[] { "No", "Kode", "Barang/Jasa", "Spesifikasi dan kriteria teknis", "Jumlah", "Satuan" })
                                head.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text(title).Bold();
                        });

                        foreach (var item in rfq.Items)
                        {
                            table.Cell().Element(Cell).Text(item.LineNo.ToString(ReportCulture));
                            table.Cell().Element(Cell).Text(item.ItemCode);
                            table.Cell().Element(Cell).Text(item.ItemName);
                            table.Cell().Element(Cell).Column(column =>
                            {
                                column.Item().Text(string.IsNullOrWhiteSpace(item.Specification) ? "-" : item.Specification);
                                for (var index = 0; index < item.Criteria.Count; index++)
                                    column.Item().PaddingTop(2).Text($"Kriteria {index + 1}: {item.Criteria[index]}").FontSize(8);
                            });
                            table.Cell().Element(Cell).AlignRight().Text(item.Quantity.ToString("#,##0.##", ReportCulture));
                            table.Cell().Element(Cell).Text(item.MeasurementName ?? "-");
                        }
                    });

                    content.Item().Column(notes =>
                    {
                        notes.Spacing(3);
                        notes.Item().Text("Ketentuan penawaran").Bold();
                        notes.Item().Text($"1. Penawaran diterima paling lambat {FormatTime(rfq.Deadline)}. Penawaran yang diterima setelah batas waktu tidak diikutkan.");
                        notes.Item().Text("2. Cantumkan harga satuan sebelum pajak untuk setiap barang/jasa di atas, tarif PPN yang berlaku, dan masa berlaku penawaran.");
                        notes.Item().Text("3. Sebutkan nomor RFQ di atas pada surat penawaran dan kirimkan ke alamat email Pengadaan yang mengirimkan dokumen ini.");
                    });
                });

                page.Footer().AlignRight().Text(text =>
                {
                    text.Span("Halaman ").FontSize(8);
                    text.CurrentPageNumber().FontSize(8);
                    text.Span(" dari ").FontSize(8);
                    text.TotalPages().FontSize(8);
                });
            });
        }).GeneratePdf();
    }

    private static IContainer Cell(IContainer container) =>
        container.BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4);

    private static string FormatTime(DateTimeOffset value)
    {
        var local = TimeZoneInfo.ConvertTime(value, ReportTimeZone);
        return $"{local.ToString("dd MMMM yyyy, HH.mm", ReportCulture)} WIB";
    }
}
