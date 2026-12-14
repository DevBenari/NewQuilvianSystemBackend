using System.Globalization;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Constants;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.DTOs;

namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Services;

/// <summary>
/// Menyusun PDF Berita Acara Serah Terima (BE-PBJ-KP-008; PBJ-DEC-134) dengan QuestPDF, pola dokumen RFQ
/// (<c>BE-PBJ-PS-009</c>; lisensi diatur sekali di <c>Program.cs</c>). Dokumen tidak memuat harga atau nilai apa pun, sehingga
/// sama untuk setiap pembaca. Barang: daftar barang dan kuantitas diterima; jasa: tahap pekerjaan dan hasilnya. Tiga kolom tanda
/// tangan: penerima unit, petugas Pengadaan, dan penanda tangan vendor dari kontrak. BAST yang sudah batal diberi tanda
/// "DIBATALKAN" di bawah judul. Contoh: "BAST-000004 — Urutan 1, 10 Mei 2027, SPK-000004, GR-2027-0877, Kursi roda 8 unit".
/// </summary>
public sealed class ProcurementBastDocumentService
{
    private static readonly CultureInfo ReportCulture = CultureInfo.GetCultureInfo("id-ID");

    public byte[] Render(BastResponse bast)
    {
        ArgumentNullException.ThrowIfNull(bast);
        var isCancelled = bast.Status == ProcurementStatuses.Inspection.Cancelled;
        var isGoods = bast.InspectionType == ProcurementStatuses.Inspection.TypeGoods;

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
                    header.Item().PaddingTop(8).AlignCenter().Text("BERITA ACARA SERAH TERIMA").FontSize(13).Bold();
                    header.Item().AlignCenter().Text($"{bast.BastNumber} — Urutan {bast.BastSequence.ToString(ReportCulture)}").FontSize(10);
                    if (isCancelled)
                        header.Item().AlignCenter().Text("DIBATALKAN — bukan dokumen yang berlaku")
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

                        Row("Tanggal serah terima", FormatDate(bast.BastDate));
                        Row(bast.ContractTypeLabel, bast.ContractNumber);
                        Row("Nomor dokumen kontrak", bast.DocumentNumber);
                        Row("Nomor PO", bast.PurchaseOrderNumber);
                        Row("Paket", $"{bast.PackageNumber ?? "-"} — {bast.PackageTitle}");
                        Row("Vendor", bast.SupplierName);
                        Row("Pemeriksaan", $"{bast.InspectionNumber}, {FormatDate(bast.InspectedAt)}");
                        if (isGoods)
                            Row("Nomor GR", bast.GoodsReceiptNumber);
                        if (bast.StageNo.HasValue)
                            Row("Tahap", string.IsNullOrWhiteSpace(bast.StageDescription)
                                ? $"Tahap {bast.StageNo.Value.ToString(ReportCulture)}"
                                : $"Tahap {bast.StageNo.Value.ToString(ReportCulture)} — {bast.StageDescription}");
                        if (!isGoods)
                            Row("Hasil pekerjaan", bast.ServiceResultLabel);
                        Row("Unit penerima", bast.ReceiverDepartmentName);
                    });

                    if (isGoods)
                    {
                        content.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(10, Unit.Millimetre);
                                columns.RelativeColumn(3);
                                columns.ConstantColumn(30, Unit.Millimetre);
                                columns.ConstantColumn(24, Unit.Millimetre);
                            });

                            table.Header(head =>
                            {
                                foreach (var title in new[] { "No", "Barang", "Jumlah diterima", "Satuan" })
                                    head.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text(title).Bold();
                            });

                            for (var index = 0; index < bast.Items.Count; index++)
                            {
                                var item = bast.Items[index];
                                table.Cell().Element(Cell).Text((index + 1).ToString(ReportCulture));
                                table.Cell().Element(Cell).Text(item.ItemName);
                                table.Cell().Element(Cell).AlignRight().Text(item.AcceptedQuantity.ToString("#,##0.###", ReportCulture));
                                table.Cell().Element(Cell).Text(item.MeasurementName ?? "-");
                            }
                        });
                    }

                    content.Item().Text(isGoods
                        ? "Pada tanggal di atas telah diserahterimakan barang tersebut dalam keadaan baik dan sesuai hasil pemeriksaan."
                        : "Pada tanggal di atas telah diserahterimakan hasil pekerjaan tahap tersebut sesuai hasil pemeriksaan.");

                    content.Item().PaddingTop(16).Row(row =>
                    {
                        row.Spacing(12);
                        Signature(row.RelativeItem(), "Penerima", bast.ReceiverName, bast.ReceiverDepartmentName);
                        Signature(row.RelativeItem(), "Petugas Pengadaan", bast.ProcurementOfficerName, null);
                        Signature(row.RelativeItem(), "Vendor", bast.VendorSignatoryName, bast.VendorSignatoryPosition ?? bast.SupplierName);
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

    private static void Signature(IContainer container, string role, string? name, string? detail) =>
        container.Column(column =>
        {
            column.Item().AlignCenter().Text(role).Bold();
            column.Item().Height(22, Unit.Millimetre);
            column.Item().AlignCenter().Text(string.IsNullOrWhiteSpace(name) ? "(..............................)" : name);
            if (!string.IsNullOrWhiteSpace(detail))
                column.Item().AlignCenter().Text(detail).FontSize(8).FontColor(Colors.Grey.Darken2);
        });

    private static IContainer Cell(IContainer container) =>
        container.BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4);

    private static string FormatDate(DateOnly value) => value.ToString("d MMMM yyyy", ReportCulture);
}
