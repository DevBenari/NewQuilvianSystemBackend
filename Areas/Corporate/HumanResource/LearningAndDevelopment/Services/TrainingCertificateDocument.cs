using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.LearningAndDevelopment.Services;

/// <summary>Data cetak satu e-sertifikat pelatihan (diambil dari TrxTrainingCertificate saat diunduh).</summary>
public sealed record TrainingCertificatePdfModel(
    string HospitalName,
    string CertificateNumber,
    string StaffName,
    string? StaffCode,
    string TrainingName,
    string? SessionCode,
    DateTime? TrainingStartDate,
    DateTime? TrainingEndDate,
    DateTime IssuedDate,
    DateTime? ExpiredDate,
    decimal? CreditPoint,
    decimal? FinalScore,
    string IssuerName,
    string? Checksum,
    string? VerificationUrl);

/// <summary>
/// PLANNING_PENGEMBANGAN_KINERJA_SISA_GO_LIVE S2: PDF e-sertifikat dibuat saat diunduh dari data sertifikat yang
/// sudah terbit, sehingga isinya selalu sama dengan catatan di registri. Lisensi QuestPDF Community dikonfigurasi
/// sekali di Program.cs. Kop memakai nama situs utama rumah sakit (MstHospitalSite), bukan nama tertulis tetap.
/// </summary>
public static class TrainingCertificateDocument
{
    private static readonly string[] MonthNames =
        { "Januari", "Februari", "Maret", "April", "Mei", "Juni", "Juli", "Agustus", "September", "Oktober", "November", "Desember" };

    public static byte[] BuildPdf(TrainingCertificatePdfModel model)
    {
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(36);
                page.DefaultTextStyle(x => x.FontSize(11));

                page.Content().Border(2).BorderColor(Colors.Teal.Darken2).Padding(28).Column(col =>
                {
                    col.Item().AlignCenter().Text(model.HospitalName).FontSize(14).SemiBold().FontColor(Colors.Teal.Darken3);
                    col.Item().PaddingTop(18).AlignCenter().Text("SERTIFIKAT").FontSize(30).Bold().LetterSpacing(0.1f);
                    col.Item().AlignCenter().Text($"Nomor: {model.CertificateNumber}").FontSize(10).FontColor(Colors.Grey.Darken2);

                    col.Item().PaddingTop(22).AlignCenter().Text("Diberikan kepada").FontSize(12);
                    col.Item().PaddingTop(6).AlignCenter().Text(model.StaffName).FontSize(22).Bold();
                    if (!string.IsNullOrWhiteSpace(model.StaffCode))
                    {
                        col.Item().AlignCenter().Text($"NIP {model.StaffCode}").FontSize(10).FontColor(Colors.Grey.Darken2);
                    }

                    col.Item().PaddingTop(16).AlignCenter().Text("yang telah mengikuti dan dinyatakan lulus pelatihan").FontSize(12);
                    col.Item().PaddingTop(6).AlignCenter().Text(model.TrainingName).FontSize(16).SemiBold();
                    var period = FormatPeriod(model.TrainingStartDate, model.TrainingEndDate);
                    if (period != null)
                    {
                        col.Item().AlignCenter().Text($"dilaksanakan {period}{(string.IsNullOrWhiteSpace(model.SessionCode) ? "" : $" ({model.SessionCode})")}").FontSize(11);
                    }

                    col.Item().PaddingTop(18).Row(row =>
                    {
                        row.RelativeItem().Column(info =>
                        {
                            info.Item().Text(text =>
                            {
                                text.Span("Tanggal terbit: ").SemiBold();
                                text.Span(FormatDate(model.IssuedDate));
                            });
                            info.Item().Text(text =>
                            {
                                text.Span("Berlaku sampai: ").SemiBold();
                                text.Span(model.ExpiredDate.HasValue ? FormatDate(model.ExpiredDate.Value) : "-");
                            });
                            if (model.CreditPoint.HasValue)
                            {
                                info.Item().Text(text =>
                                {
                                    text.Span("SKP: ").SemiBold();
                                    text.Span(model.CreditPoint.Value.ToString("0.##", System.Globalization.CultureInfo.GetCultureInfo("id-ID")));
                                });
                            }
                        });
                        row.RelativeItem().AlignRight().Column(sign =>
                        {
                            sign.Item().AlignRight().Text("Penerbit").FontSize(10).FontColor(Colors.Grey.Darken2);
                            sign.Item().AlignRight().Text(model.IssuerName).SemiBold();
                        });
                    });

                    col.Item().PaddingTop(16).LineHorizontal(0.5f).LineColor(Colors.Grey.Lighten1);
                    col.Item().PaddingTop(4).Text(text =>
                    {
                        text.DefaultTextStyle(x => x.FontSize(8).FontColor(Colors.Grey.Darken1));
                        text.Span("Dokumen elektronik ini diterbitkan sistem dari data pelatihan yang telah disahkan.");
                        if (!string.IsNullOrWhiteSpace(model.Checksum))
                        {
                            text.Span($" Kode keaslian: {model.Checksum[..Math.Min(16, model.Checksum.Length)]}.");
                        }
                        if (!string.IsNullOrWhiteSpace(model.VerificationUrl))
                        {
                            text.Span($" Verifikasi: {model.VerificationUrl}");
                        }
                    });
                });
            });
        }).GeneratePdf();
    }

    private static string FormatDate(DateTime value)
    {
        // Data disimpan dalam UTC (DateTime.UtcNow / ISO dari layar); tampil dalam WIB.
        var local = value.Kind == DateTimeKind.Local ? value : value.AddHours(7);
        return $"{local.Day} {MonthNames[local.Month - 1]} {local.Year}";
    }

    private static string? FormatPeriod(DateTime? start, DateTime? end)
    {
        if (!start.HasValue) return null;
        if (!end.HasValue || start.Value.Date == end.Value.Date) return FormatDate(start.Value);
        return $"{FormatDate(start.Value)} sampai {FormatDate(end.Value)}";
    }
}
