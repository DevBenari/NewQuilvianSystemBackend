using ClosedXML.Excel;
using QuilvianSystemBackend.Areas.HealthServices.PatientManagement.MasterData.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.PatientManagement.Membership.Enums;

namespace QuilvianSystemBackend.Areas.HealthServices.PatientManagement.Membership.Services
{
    /// <summary>Berkas unduhan rekap iuran beserta nama berkasnya.</summary>
    public sealed record PatientMembershipFeeRecapExportFile(byte[] Content, string FileName, int RowCount);

    /// <summary>
    /// Berkas Excel Rekap Iuran Membership (crm-membership `BE-CRM-032`, `02-backend-architecture.md` §15.4,
    /// pola <c>AssetReportWorkbook</c>). Baris 1 judul, baris 2 keterangan bukan laporan keuangan resmi,
    /// baris 3 filter dan waktu unduh WIB, lalu tabel kolom layar dan satu baris total. Nominal ditulis
    /// sebagai angka dan tanggal sebagai tanggal, supaya bisa dijumlah dan disaring di Excel.
    /// </summary>
    public static class PatientMembershipFeeRecapWorkbook
    {
        public const string ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
        public const string Title = "Rekap Iuran Membership";
        public const string NotOfficialReportNote = "Rekap operasional CRM, bukan laporan keuangan resmi";
        public const string SheetName = "Rekap Iuran";
        public const int HeaderRow = 5;

        private const string DateFormat = "dd/mm/yyyy";
        private const string DateTimeFormat = "dd/mm/yyyy hh:mm";
        private const string AmountFormat = "#,##0.00";

        public static readonly IReadOnlyList<string> Headers =
        [
            "No",
            "No. Membership",
            "No. Tagihan",
            "Nama Pasien",
            "No. RM",
            "Tingkat",
            "Jenis",
            "Tanggal Daftar",
            "Nominal",
            "Sudah Dibayar",
            "Sisa",
            "Batas Bayar",
            "Tanggal Lunas",
            "Status Bayar",
            "Status Membership",
            "Kategori Batal",
            "Tanda",
            "Nominal Perlu Refund"
        ];

        // Kolom (1-based) yang dijumlah di baris total.
        private const int FeeColumn = 9;
        private const int PaidColumn = 10;
        private const int OutstandingColumn = 11;
        private const int RefundColumn = 18;

        /// <summary>`rekap-iuran-membership_&lt;daftar|lunas&gt;_&lt;yyyyMMdd&gt;-&lt;yyyyMMdd&gt;.xlsx`.</summary>
        public static string BuildFileName(PatientMembershipFeeRecapFilter filter)
        {
            var basis = filter.DateBasis == MembershipFeeRecapDateBasis.Paid ? "lunas" : "daftar";
            return $"rekap-iuran-membership_{basis}_{filter.StartDate:yyyyMMdd}-{filter.EndDate:yyyyMMdd}.xlsx";
        }

        public static byte[] Build(
            IReadOnlyList<PatientMembershipFeeRecapRow> rows,
            string filterDescription,
            DateTimeOffset downloadedAt,
            TimeZoneInfo timeZone)
        {
            ArgumentNullException.ThrowIfNull(rows);
            ArgumentNullException.ThrowIfNull(timeZone);

            using var workbook = new XLWorkbook();
            var sheet = workbook.Worksheets.Add(SheetName);

            sheet.Cell(1, 1).Value = Title;
            sheet.Cell(1, 1).Style.Font.Bold = true;
            sheet.Cell(1, 1).Style.Font.FontSize = 14;
            sheet.Cell(2, 1).Value = NotOfficialReportNote;
            sheet.Cell(2, 1).Style.Font.Italic = true;
            sheet.Cell(3, 1).Value =
                $"{filterDescription}. Diunduh {ToWib(downloadedAt, timeZone):dd/MM/yyyy HH:mm} WIB.";

            for (var index = 0; index < Headers.Count; index++)
            {
                var header = sheet.Cell(HeaderRow, index + 1);
                header.Value = Headers[index];
                header.Style.Font.Bold = true;
                header.Style.Fill.BackgroundColor = XLColor.LightGray;
                header.Style.Border.BottomBorder = XLBorderStyleValues.Thin;
            }

            var rowNumber = HeaderRow + 1;
            var sequence = 1;
            foreach (var row in rows)
            {
                var item = PatientMembershipFeeRecapService.MapItem(row);
                sheet.Cell(rowNumber, 1).Value = sequence++;
                sheet.Cell(rowNumber, 2).Value = item.MemberNumber;
                SetText(sheet.Cell(rowNumber, 3), item.ChargeNumber);
                sheet.Cell(rowNumber, 4).Value = item.PatientName;
                sheet.Cell(rowNumber, 5).Value = item.MedicalRecordNumber;
                sheet.Cell(rowNumber, 6).Value = item.TierName;
                sheet.Cell(rowNumber, 7).Value = item.RegistrationTypeName;
                SetDate(sheet.Cell(rowNumber, 8), item.RegistrationDate.Date, DateFormat);
                SetAmount(sheet.Cell(rowNumber, FeeColumn), item.FeeAmount);
                SetAmount(sheet.Cell(rowNumber, PaidColumn), item.PaidAmount);
                SetAmount(sheet.Cell(rowNumber, OutstandingColumn), item.OutstandingAmount);
                if (item.PaymentDueAt.HasValue)
                {
                    SetDate(sheet.Cell(rowNumber, 12), ToWib(item.PaymentDueAt.Value, timeZone), DateTimeFormat);
                }

                if (item.PaidAt.HasValue)
                {
                    SetDate(sheet.Cell(rowNumber, 13), ToWib(item.PaidAt.Value, timeZone), DateTimeFormat);
                }

                sheet.Cell(rowNumber, 14).Value = item.PaymentStatusName;
                sheet.Cell(rowNumber, 15).Value = item.MembershipStatusName;
                SetText(sheet.Cell(rowNumber, 16), item.CancellationCategoryName);
                SetText(sheet.Cell(rowNumber, 17), DescribeFlags(item));
                SetAmount(sheet.Cell(rowNumber, RefundColumn), item.RefundPendingAmount);
                rowNumber++;
            }

            var totalRow = rowNumber;
            sheet.Cell(totalRow, 1).Value = "Total";
            sheet.Cell(totalRow, 2).Value = $"{rows.Count} pendaftaran";
            SetAmount(sheet.Cell(totalRow, FeeColumn), rows.Sum(x => x.FeeAmount));
            SetAmount(sheet.Cell(totalRow, PaidColumn), rows.Sum(x => x.PaidAmount));
            SetAmount(sheet.Cell(totalRow, OutstandingColumn), rows.Sum(x => x.OutstandingAmount));
            SetAmount(sheet.Cell(totalRow, RefundColumn), rows.Sum(x => x.RefundPendingAmount));
            sheet.Range(totalRow, 1, totalRow, Headers.Count).Style.Font.Bold = true;
            sheet.Range(totalRow, 1, totalRow, Headers.Count).Style.Border.TopBorder = XLBorderStyleValues.Thin;

            if (rows.Count > 0)
            {
                sheet.Range(HeaderRow, 1, totalRow - 1, Headers.Count).SetAutoFilter();
            }

            sheet.SheetView.FreezeRows(HeaderRow);
            sheet.Columns(1, Headers.Count).AdjustToContents(HeaderRow, Math.Min(totalRow, HeaderRow + 500));

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }

        /// <summary>Tanda baris dalam satu sel teks, dengan istilah yang sama dengan layar.</summary>
        public static string? DescribeFlags(PatientMembershipFeeRecapItem item)
        {
            var flags = new List<string>();
            if (item.IsMismatch)
            {
                flags.Add($"Tidak Sesuai: {item.MismatchReason}");
            }

            if (item.IsRefundPending)
            {
                flags.Add("Batal – Perlu Refund");
            }

            if (item.HasReversal)
            {
                flags.Add("Pembayaran Dibalik");
            }

            return flags.Count == 0 ? null : string.Join("; ", flags);
        }

        private static DateTime ToWib(DateTimeOffset value, TimeZoneInfo timeZone) =>
            DateTime.SpecifyKind(TimeZoneInfo.ConvertTime(value, timeZone).DateTime, DateTimeKind.Unspecified);

        private static void SetAmount(IXLCell cell, decimal value)
        {
            cell.Value = value;
            cell.Style.NumberFormat.Format = AmountFormat;
        }

        private static void SetDate(IXLCell cell, DateTime value, string format)
        {
            cell.Value = value;
            cell.Style.DateFormat.Format = format;
        }

        private static void SetText(IXLCell cell, string? value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                cell.Value = value;
            }
        }
    }
}
