namespace QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.DTOs
{
    /// <summary>
    /// Keadaan tagihan sebuah tindakan yang sudah selesai dikerjakan tetapi belum ikut hitungan jasa medis.
    /// Nilai ini diturunkan saat dibaca dari catatan tindakan dan Billing; tidak disimpan ke database.
    /// </summary>
    public static class MdfUnbilledBillingStates
    {
        /// <summary>Tindakan belum punya baris tagihan aktif pada invoice mana pun.</summary>
        public const string NotInInvoice = "NOT_IN_INVOICE";

        /// <summary>Tindakan sudah masuk invoice, tetapi invoice-nya belum final. Jasa dihitung setelah invoice final.</summary>
        public const string InvoiceNotFinal = "INVOICE_NOT_FINAL";

        /// <summary>
        /// Invoice diselesaikan lewat write-off. Mesin perhitungan jasa hanya membaca invoice berstatus Final atau Closed,
        /// sehingga tindakan ini tidak ikut hitungan sampai ada keputusan pemilik.
        /// </summary>
        public const string SettledByWriteOff = "SETTLED_BY_WRITE_OFF";
    }

    /// <summary>
    /// Parameter daftar tindakan belum ditagih pada satu periode jasa medis.
    /// </summary>
    public class UnbilledServicePagedQuery
    {
        /// <summary>Periode jasa medis yang rentang tanggalnya dipakai. Wajib.</summary>
        public Guid? PeriodId { get; set; }

        /// <summary>Pencarian pada nama layanan.</summary>
        public string? Search { get; set; }

        /// <summary>PROCEDURE, LABORATORY, CONSULTATION, PHYSICIAN_VISIT, OPTICAL, atau OPERATING_ROOM. Kosong atau tidak dikenal = seluruh domain.</summary>
        public string? SourceDomain { get; set; }

        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 25;
    }

    /// <summary>
    /// Satu layanan (tindakan, laboratorium, konsultasi, atau visite) yang sudah selesai pada rentang periode, memenuhi
    /// syarat ditagih, tetapi belum menjadi baris tagihan final sehingga belum bisa dihitung jasanya.
    /// </summary>
    public class UnbilledServiceItemResponse
    {
        /// <summary>
        /// Id sumber pada domainnya: id tindakan pasien (PROCEDURE) atau id efek penagihan (LABORATORY, CONSULTATION,
        /// PHYSICIAN_VISIT). Hanya untuk kunci baris, bukan untuk ditelusuri ke layar lain.
        /// </summary>
        public Guid SourceId { get; set; }

        /// <summary>PROCEDURE, LABORATORY, CONSULTATION, PHYSICIAN_VISIT, OPTICAL, atau OPERATING_ROOM (MdfServiceSourceDomains).</summary>
        public string SourceDomain { get; set; } = "PROCEDURE";

        public string ServiceName { get; set; } = string.Empty;

        public DateOnly ServiceDate { get; set; }

        /// <summary>MstDoctor.Id pelaksana. Null bila tindakan tidak punya dokter.</summary>
        public Guid? PayeeReferenceId { get; set; }

        public string? PayeeName { get; set; }

        /// <summary>Kode keadaan tagihan (<see cref="MdfUnbilledBillingStates"/>).</summary>
        public string BillingState { get; set; } = MdfUnbilledBillingStates.NotInInvoice;

        /// <summary>Penjelasan bagi petugas atas keadaan tagihan.</summary>
        public string BillingStateNote { get; set; } = string.Empty;

        public string? InvoiceNumber { get; set; }

        public string? InvoiceStatus { get; set; }

        /// <summary>
        /// Perkiraan dari catatan klinis (jumlah x harga satuan saat tindakan dicatat). Bukan nilai tagihan dan tidak
        /// dipakai menghitung jasa; nilai dasar jasa tetap diambil dari baris tagihan final.
        /// </summary>
        public decimal? EstimatedBaseAmount { get; set; }

        /// <summary>CASH, INSURANCE, atau COMPANY_GUARANTOR menurut sumber pembayaran aktif kunjungan. Hanya untuk petugas.</summary>
        public string? PayerKind { get; set; }

        /// <summary>Nama penjamin. Hanya untuk petugas.</summary>
        public string? PayerName { get; set; }
    }
}
