using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.BusinessTravelManagement.Services
{
    /// <summary>Data cetak satu surat tugas perjalanan dinas (diambil dari SPPD saat diunduh).</summary>
    public sealed record TravelOrderPdfModel(
        string HospitalName,
        string TravelRequestNumber,
        string EmployeeName,
        string? EmployeeCode,
        string? PositionName,
        string? DepartmentName,
        string TravelTitle,
        string TravelPurpose,
        string? ActivityDescription,
        string Origin,
        string Destination,
        DateOnly StartDate,
        DateOnly EndDate,
        int TravelDayCount,
        decimal ApprovedBudgetAmount,
        DateTime? ApprovedAt,
        string? ApproverName,
        string VerificationCode);

    /// <summary>
    /// PLAN-REPAIR-048 M16: surat tugas sebagai berkas PDF yang dapat dibuka dan dicetak. Dulu berkasnya berisi teks biasa
    /// berakhiran .pdf sehingga ditolak pembaca PDF. Lisensi QuestPDF Community dikonfigurasi sekali di Program.cs.
    /// </summary>
    public static class TravelOrderDocument
    {
        private static readonly string[] MonthNames =
            { "Januari", "Februari", "Maret", "April", "Mei", "Juni", "Juli", "Agustus", "September", "Oktober", "November", "Desember" };

        public static byte[] BuildPdf(TravelOrderPdfModel model)
        {
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(48);
                    page.DefaultTextStyle(x => x.FontSize(11));

                    page.Content().Column(col =>
                    {
                        col.Item().AlignCenter().Text(model.HospitalName).FontSize(15).Bold();
                        col.Item().PaddingTop(8).LineHorizontal(1.5f).LineColor(Colors.Teal.Darken2);
                        col.Item().PaddingTop(18).AlignCenter().Text("SURAT TUGAS PERJALANAN DINAS").FontSize(14).Bold();
                        col.Item().AlignCenter().Text($"Nomor: {model.TravelRequestNumber}");

                        col.Item().PaddingTop(20).Text("Yang bertanda tangan di bawah ini menugaskan:");
                        col.Item().PaddingTop(8).Element(e => Rows(e, new (string, string?)[]
                        {
                            ("Nama", model.EmployeeName),
                            ("Nomor Pegawai", model.EmployeeCode),
                            ("Jabatan", model.PositionName),
                            ("Unit Kerja", model.DepartmentName),
                        }));

                        col.Item().PaddingTop(14).Text("Untuk melaksanakan perjalanan dinas sebagai berikut:");
                        col.Item().PaddingTop(8).Element(e => Rows(e, new (string, string?)[]
                        {
                            ("Keperluan", model.TravelTitle),
                            ("Tujuan Penugasan", model.TravelPurpose),
                            ("Uraian Kegiatan", model.ActivityDescription),
                            ("Rute", $"{model.Origin} ke {model.Destination}"),
                            ("Tanggal", $"{FormatPeriod(model.StartDate, model.EndDate)} ({model.TravelDayCount} hari)"),
                            ("Anggaran Disetujui", $"Rp {model.ApprovedBudgetAmount.ToString("N0", System.Globalization.CultureInfo.GetCultureInfo("id-ID"))}"),
                        }));

                        col.Item().PaddingTop(14).Text("Pegawai wajib menyerahkan laporan pertanggungjawaban beserta kuitansi paling lambat 7 hari setelah pulang dinas.");

                        col.Item().PaddingTop(28).Row(row =>
                        {
                            row.RelativeItem();
                            row.ConstantItem(220).Column(sign =>
                            {
                                sign.Item().Text($"Disetujui {(model.ApprovedAt.HasValue ? FormatDate(DateOnly.FromDateTime(model.ApprovedAt.Value.AddHours(7))) : "-")}");
                                sign.Item().Text("Atasan yang menugaskan,");
                                sign.Item().PaddingTop(52).Text(model.ApproverName ?? "-").SemiBold();
                            });
                        });
                    });

                    page.Footer().Column(col =>
                    {
                        col.Item().LineHorizontal(0.5f).LineColor(Colors.Grey.Lighten1);
                        col.Item().PaddingTop(4).Text($"Dokumen elektronik ini diterbitkan sistem dari SPPD yang telah disetujui. Kode keaslian: {model.VerificationCode}.")
                            .FontSize(8).FontColor(Colors.Grey.Darken1);
                    });
                });
            }).GeneratePdf();
        }

        private static void Rows(IContainer container, IEnumerable<(string Label, string? Value)> rows)
        {
            container.PaddingLeft(12).Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.ConstantColumn(130);
                    columns.ConstantColumn(12);
                    columns.RelativeColumn();
                });
                foreach (var (label, value) in rows)
                {
                    if (string.IsNullOrWhiteSpace(value)) continue;
                    table.Cell().PaddingVertical(2).Text(label);
                    table.Cell().PaddingVertical(2).Text(":");
                    table.Cell().PaddingVertical(2).Text(value);
                }
            });
        }

        private static string FormatDate(DateOnly value) => $"{value.Day} {MonthNames[value.Month - 1]} {value.Year}";

        private static string FormatPeriod(DateOnly start, DateOnly end) =>
            start == end ? FormatDate(start) : $"{FormatDate(start)} sampai {FormatDate(end)}";
    }
}
