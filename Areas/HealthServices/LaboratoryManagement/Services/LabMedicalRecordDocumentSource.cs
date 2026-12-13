using System.Globalization;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Enums;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Models;
using QuilvianSystemBackend.Areas.HealthServices.MedicalRecordManagement.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.MedicalRecordManagement.Enums;
using QuilvianSystemBackend.Areas.HealthServices.MedicalRecordManagement.Services.Sources;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Services
{
    /// <summary>
    /// Pembaca hasil laboratorium untuk berkas rekam medis (`INT-RM-10a`, `BE-23`).
    ///
    /// Ditulis di modul Laboratorium dengan persetujuan pemiliknya (`RM-DEC-063`), karena
    /// `RM-DEC-038` menetapkan pemilik dokumen yang menerjemahkan id pasien. Laboratorium tidak
    /// menyimpan `PatientId` (`RM-FACT-010`); kunjungan pasien dicari lewat subquery pada
    /// <c>RegPatientEncounters</c> dalam satu perjalanan ke database — pola yang sama dengan
    /// <c>RadReportService.GetByPatientAsync</c>. Nol kolom ditambahkan pada tabel Laboratorium
    /// (`RM-DEC-031`).
    ///
    /// YANG DIBACA. Hasil Patologi Klinik dan Mikrobiologi yang sudah DIRILIS
    /// (<c>ReleasedAt</c> terisi, `RM-DEC-041`), satu dokumen per pemeriksaan
    /// (<see cref="ClinicalDocumentKind.LaboratoryResult"/>). Sejak S4e juga laporan Patologi
    /// Anatomi yang sudah DIRILIS, satu dokumen per laporan
    /// (<see cref="ClinicalDocumentKind.PathologyAnatomyResult"/>, `LAB-DEC-321`,
    /// `LAB-INT-v1` `r8` bagian 12). Laporan terrilis tidak dapat lagi dibuka kembali
    /// (`VAL-181`), sehingga alasan penahanan `RM-DEC-058` gugur (`LAB-COORD-025`). Isian
    /// laporan ditampilkan; tingkat temuan tidak pernah dibaca.
    ///
    /// PEMERIKSAAN TERTUNDA. Sebaliknya, pemeriksaan PA yang belum dirilis TETAP dilaporkan
    /// tertunda: berkas pasien yang masih menunggu hasil PA memang belum lengkap (`RM-DEC-035`).
    ///
    /// PERNAH DIRALAT selalu <c>false</c>. Hasil non-PA yang sudah divalidasi tidak dapat diubah
    /// (`RM-FACT-019`), dan koreksi hasil terrilis (`S6`) belum dibangun. `S6` tidak boleh
    /// dirilis sebelum penanda ini disambungkan (`RM-DEC-057`).
    ///
    /// Disiplin sebuah pemeriksaan mengikuti aturan Laboratorium sendiri: disiplin order, lalu
    /// disiplin katalog pemeriksaan bagi order lama berdisiplin kosong (`LAB-DEC-048`,
    /// <c>LabExaminationService.ResolveDiscipline</c>).
    /// </summary>
    public class LabMedicalRecordDocumentSource : IMedicalRecordDocumentSource, IMedicalRecordCompletenessProbe
    {
        private const int PanjangRingkasanMaksimal = 300;

        private readonly ApplicationDbContext _dbContext;

        public LabMedicalRecordDocumentSource(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public string SourceModule => "Laboratorium";

        public IReadOnlyCollection<ClinicalDocumentKind> Kinds { get; } =
            [ClinicalDocumentKind.LaboratoryResult, ClinicalDocumentKind.PathologyAnatomyResult];

        public IReadOnlyCollection<CompletenessCriterion> Criteria { get; } = [];

        public IReadOnlyCollection<CompletenessCondition> Conditions { get; } = [];

        public bool ReportsPendingResults => true;

        public async Task<MedicalRecordSourcePage> ReadAsync(
            MedicalRecordSourceQuery query,
            CancellationToken cancellationToken)
        {
            var hasil = new MedicalRecordSourcePage();

            if (query.Kinds.Contains(ClinicalDocumentKind.PathologyAnatomyResult))
                await ReadPathologyAsync(query, hasil, cancellationToken);

            if (!query.Kinds.Contains(ClinicalDocumentKind.LaboratoryResult))
                return hasil;

            var dasar = HasilTerrilisPasien(query.PatientId);

            if (query.EncounterId.HasValue)
                dasar = dasar.Where(x => x.LabOrder!.EncounterId == query.EncounterId.Value);

            if (query.StartDate.HasValue)
                dasar = dasar.Where(x => x.ReleasedAt >= query.StartDate.Value);

            if (query.EndDate.HasValue)
                dasar = dasar.Where(x => x.ReleasedAt <= query.EndDate.Value);

            hasil.Totals[ClinicalDocumentKind.LaboratoryResult] = await dasar.CountAsync(cancellationToken);

            if (query.Limit <= 0)
                return hasil;

            var terurut = query.NewestFirst
                ? dasar.OrderByDescending(x => x.ReleasedAt)
                : dasar.OrderBy(x => x.ReleasedAt);

            var baris = await terurut
                .Take(query.Limit)
                .Select(x => new
                {
                    x.Id,
                    x.LabOrder!.EncounterId,
                    x.LabOrder.OrderNumber,
                    ReleasedAt = x.ReleasedAt!.Value,
                    CollectedAt = x.Specimen != null ? x.Specimen.CollectedAt : null,
                    NamaPemeriksaan = x.ProcedureNameSnapshot ?? x.Procedure!.ProcedureName,
                    x.ResultNumeric,
                    x.ResultUnitSnapshot,
                    Pilihan = x.ResultOption != null ? x.ResultOption.OptionName : null,
                    x.MicrobiologyFinding,
                    x.ResultQualifier,
                    x.ResultEnteredByUserId
                })
                .ToListAsync(cancellationToken);

            hasil.Items.AddRange(baris
                .Select(x => new MedicalRecordFinalDocumentDescriptor
                {
                    Kind = ClinicalDocumentKind.LaboratoryResult,
                    DocumentId = x.Id,
                    EncounterId = x.EncounterId,
                    FinalizedAt = x.ReleasedAt,
                    OccurredAt = x.CollectedAt,
                    DocumentNumber = x.OrderNumber,
                    Title = x.NamaPemeriksaan,
                    Summary = Potong(TulisHasil(
                        x.ResultNumeric, x.ResultUnitSnapshot, x.Pilihan, x.MicrobiologyFinding, x.ResultQualifier)),
                    IsCorrected = false,
                    IsProvisional = false,
                    AuthorUserId = x.ResultEnteredByUserId
                }));

            return hasil;
        }

        public async Task<MedicalRecordSourceDocumentDetail?> ReadDetailAsync(
            ClinicalDocumentKind kind,
            Guid documentId,
            Guid patientId,
            CancellationToken cancellationToken)
        {
            if (kind == ClinicalDocumentKind.PathologyAnatomyResult)
                return await ReadPathologyDetailAsync(documentId, patientId, cancellationToken);

            if (kind != ClinicalDocumentKind.LaboratoryResult)
                return null;

            // Kepemilikan pasien diperiksa di query yang sama: id hasil milik pasien lain
            // menghasilkan null, bukan isinya.
            var x = await HasilTerrilisPasien(patientId)
                .Where(e => e.Id == documentId)
                .Select(e => new
                {
                    e.LabOrder!.EncounterId,
                    e.LabOrder.OrderNumber,
                    e.LabOrder.LabReportNumber,
                    ReleasedAt = e.ReleasedAt!.Value,
                    e.ValidatedAt,
                    e.ExaminedAt,
                    CollectedAt = e.Specimen != null ? e.Specimen.CollectedAt : null,
                    NamaPemeriksaan = e.ProcedureNameSnapshot ?? e.Procedure!.ProcedureName,
                    e.ResultNumeric,
                    e.ResultUnitSnapshot,
                    Pilihan = e.ResultOption != null ? e.ResultOption.OptionName : null,
                    e.MicrobiologyFinding,
                    e.ResultQualifier,
                    e.ValidatedByPositionNameSnapshot,
                    e.ReleasedByPositionNameSnapshot
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (x == null)
                return null;

            var bagian = new List<MedicalRecordDocumentSectionResponse>();
            Tambah(bagian, "Pemeriksaan", x.NamaPemeriksaan);
            Tambah(bagian, "Hasil", TulisHasil(x.ResultNumeric, x.ResultUnitSnapshot, x.Pilihan, x.MicrobiologyFinding, x.ResultQualifier));
            Tambah(bagian, "Nomor order", x.OrderNumber);
            Tambah(bagian, "Nomor laporan", x.LabReportNumber);
            Tambah(bagian, "Spesimen diambil", TulisWaktu(x.CollectedAt));
            Tambah(bagian, "Diperiksa", TulisWaktu(x.ExaminedAt));
            Tambah(bagian, "Divalidasi", TulisWaktu(x.ValidatedAt));
            Tambah(bagian, "Jabatan validator", x.ValidatedByPositionNameSnapshot);
            Tambah(bagian, "Dirilis", TulisWaktu(x.ReleasedAt));
            Tambah(bagian, "Jabatan perilis", x.ReleasedByPositionNameSnapshot);

            return new MedicalRecordSourceDocumentDetail
            {
                EncounterId = x.EncounterId,
                DocumentNumber = x.OrderNumber,
                Title = x.NamaPemeriksaan,
                FinalizedAt = x.ReleasedAt,
                OccurredAt = x.CollectedAt,
                IsCorrected = false,
                IsProvisional = false,
                Sections = bagian
            };
        }

        public async Task<MedicalRecordCompletenessProbeResult> ProbeAsync(
            MedicalRecordCompletenessProbeQuery query,
            CancellationToken cancellationToken)
        {
            // Syarat 2 `RM-DEC-045`: pemeriksaan yang dipesan tetapi belum dirilis, TERMASUK
            // Patologi Anatomi. Pemeriksaan batal dan dihapus dari tagihan (Voided) tidak
            // ditunggu hasilnya.
            var tertunda = await _dbContext.LabExaminations
                .AsNoTracking()
                .Where(x => !x.IsDelete
                            && x.ReleasedAt == null
                            && x.ExaminationStatus != LabExaminationStatus.Voided
                            && x.ExaminationStatus != LabExaminationStatus.Cancelled
                            && x.LabOrder != null
                            && !x.LabOrder.IsDelete
                            && x.LabOrder.EncounterId == query.EncounterId)
                .Select(x => new
                {
                    x.Id,
                    NamaPemeriksaan = x.ProcedureNameSnapshot ?? x.Procedure!.ProcedureName,
                    Disiplin = x.LabOrder!.Discipline ?? x.Procedure!.LabDiscipline
                })
                .ToListAsync(cancellationToken);

            return new MedicalRecordCompletenessProbeResult
            {
                PendingResults = tertunda
                    .Select(x => new MedicalRecordPendingResult
                    {
                        Kind = x.Disiplin == LabDiscipline.AnatomicalPathology
                            ? ClinicalDocumentKind.PathologyAnatomyResult
                            : ClinicalDocumentKind.LaboratoryResult,
                        DocumentId = x.Id,
                        Name = x.NamaPemeriksaan
                    })
                    .ToList()
            };
        }

        /// <summary>
        /// Laporan PA terrilis bagi daftar berkas: judul <i>Hasil Patologi Anatomi — {pemeriksaan}</i>,
        /// ringkasan = isian TERAKHIR formulir (lazimnya Kesimpulan), dipotong 300 karakter
        /// (36.10 butir 9). Penulis = pemfinal laporan.
        /// </summary>
        private async Task ReadPathologyAsync(
            MedicalRecordSourceQuery query,
            MedicalRecordSourcePage hasil,
            CancellationToken cancellationToken)
        {
            var dasar = LaporanPaTerrilisPasien(query.PatientId);

            if (query.EncounterId.HasValue)
                dasar = dasar.Where(x => x.LabOrder!.EncounterId == query.EncounterId.Value);

            if (query.StartDate.HasValue)
                dasar = dasar.Where(x => x.ReleasedAt >= query.StartDate.Value);

            if (query.EndDate.HasValue)
                dasar = dasar.Where(x => x.ReleasedAt <= query.EndDate.Value);

            hasil.Totals[ClinicalDocumentKind.PathologyAnatomyResult] = await dasar.CountAsync(cancellationToken);

            if (query.Limit <= 0)
                return;

            var terurut = query.NewestFirst
                ? dasar.OrderByDescending(x => x.ReleasedAt)
                : dasar.OrderBy(x => x.ReleasedAt);

            var baris = await terurut
                .Take(query.Limit)
                .Select(x => new
                {
                    x.Id,
                    x.LabOrderId,
                    x.LabOrder!.EncounterId,
                    x.LabOrder.OrderNumber,
                    ReleasedAt = x.ReleasedAt!.Value,
                    CollectedAt = x.LabOrder.Specimens
                        .Where(s => !s.IsDelete && s.CollectedAt != null)
                        .Min(s => s.CollectedAt),
                    x.FinalizedByUserId
                })
                .ToListAsync(cancellationToken);

            if (baris.Count == 0)
                return;

            var reportIds = baris.Select(x => x.Id).ToList();
            var orderIds = baris.Select(x => x.LabOrderId).ToList();

            var isian = await IsianUrutFormulir(reportIds).ToListAsync(cancellationToken);
            var namaPemeriksaan = await NamaPemeriksaanPesananAsync(orderIds, cancellationToken);

            hasil.Items.AddRange(baris.Select(x => new MedicalRecordFinalDocumentDescriptor
            {
                Kind = ClinicalDocumentKind.PathologyAnatomyResult,
                DocumentId = x.Id,
                EncounterId = x.EncounterId,
                FinalizedAt = x.ReleasedAt,
                OccurredAt = x.CollectedAt,
                DocumentNumber = x.OrderNumber,
                Title = JudulPa(namaPemeriksaan.GetValueOrDefault(x.LabOrderId)),
                Summary = Potong(isian
                    .Where(i => i.ReportId == x.Id && !string.IsNullOrWhiteSpace(i.Value))
                    .Select(i => i.Value)
                    .LastOrDefault()),
                IsCorrected = false,
                IsProvisional = false,
                AuthorUserId = x.FinalizedByUserId
            }));
        }

        /// <summary>
        /// Rincian laporan PA terrilis: seluruh isian sebagai bagian menurut urutan formulir,
        /// ditambah pemvalidasi dan perilis. Kepemilikan pasien diperiksa di query yang sama.
        /// </summary>
        private async Task<MedicalRecordSourceDocumentDetail?> ReadPathologyDetailAsync(
            Guid documentId,
            Guid patientId,
            CancellationToken cancellationToken)
        {
            var x = await LaporanPaTerrilisPasien(patientId)
                .Where(r => r.Id == documentId)
                .Select(r => new
                {
                    r.LabOrderId,
                    r.LabOrder!.EncounterId,
                    r.LabOrder.OrderNumber,
                    r.LabOrder.LabReportNumber,
                    ReleasedAt = r.ReleasedAt!.Value,
                    r.FinalizedAt,
                    r.ValidatedAt,
                    CollectedAt = r.LabOrder.Specimens
                        .Where(s => !s.IsDelete && s.CollectedAt != null)
                        .Min(s => s.CollectedAt),
                    r.ValidatedByUserId,
                    r.ValidatedByPositionNameSnapshot,
                    r.ReleasedByUserId,
                    r.ReleasedByPositionNameSnapshot
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (x == null)
                return null;

            var isian = await IsianUrutFormulir([documentId]).ToListAsync(cancellationToken);
            var namaPemeriksaan = (await NamaPemeriksaanPesananAsync([x.LabOrderId], cancellationToken))
                .GetValueOrDefault(x.LabOrderId);

            var penggunaIds = new[] { x.ValidatedByUserId, x.ReleasedByUserId }
                .Where(id => id.HasValue)
                .Select(id => id!.Value)
                .Distinct()
                .ToList();

            var namaPengguna = await _dbContext.Users
                .AsNoTracking()
                .Where(u => penggunaIds.Contains(u.Id))
                .Select(u => new { u.Id, Name = u.DisplayName ?? u.UserName ?? u.Email ?? u.UserCode })
                .ToDictionaryAsync(u => u.Id, u => u.Name, cancellationToken);

            string? Nama(Guid? id) => id is Guid g && namaPengguna.TryGetValue(g, out var n) ? n : null;

            var bagian = new List<MedicalRecordDocumentSectionResponse>();
            Tambah(bagian, "Pemeriksaan", namaPemeriksaan);
            foreach (var i in isian)
                Tambah(bagian, i.ParameterName, i.Value);
            Tambah(bagian, "Nomor order", x.OrderNumber);
            Tambah(bagian, "Nomor laporan", x.LabReportNumber);
            Tambah(bagian, "Spesimen diambil", TulisWaktu(x.CollectedAt));
            Tambah(bagian, "Selesai ditulis", TulisWaktu(x.FinalizedAt));
            Tambah(bagian, "Divalidasi", TulisWaktu(x.ValidatedAt));
            Tambah(bagian, "Pemvalidasi", Nama(x.ValidatedByUserId));
            Tambah(bagian, "Jabatan validator", x.ValidatedByPositionNameSnapshot);
            Tambah(bagian, "Dirilis", TulisWaktu(x.ReleasedAt));
            Tambah(bagian, "Perilis", Nama(x.ReleasedByUserId));
            Tambah(bagian, "Jabatan perilis", x.ReleasedByPositionNameSnapshot);

            return new MedicalRecordSourceDocumentDetail
            {
                EncounterId = x.EncounterId,
                DocumentNumber = x.OrderNumber,
                Title = JudulPa(namaPemeriksaan),
                FinalizedAt = x.ReleasedAt,
                OccurredAt = x.CollectedAt,
                IsCorrected = false,
                IsProvisional = false,
                Sections = bagian
            };
        }

        /// <summary>Laporan PA yang sudah dirilis milik satu pasien, lewat kunjungannya.</summary>
        private IQueryable<LabPathologyReport> LaporanPaTerrilisPasien(Guid patientId)
        {
            var kunjunganPasien = _dbContext.RegPatientEncounters
                .AsNoTracking()
                .Where(x => x.PatientId == patientId && !x.IsDelete)
                .Select(x => x.Id);

            return _dbContext.LabPathologyReports
                .AsNoTracking()
                .Where(x => !x.IsDelete
                            && x.ReleasedAt != null
                            && x.LabOrder != null
                            && !x.LabOrder.IsDelete
                            && x.LabOrder.OrderStatus != LabOrderStatus.Cancelled
                            && kunjunganPasien.Contains(x.LabOrder.EncounterId));
        }

        /// <summary>Isian laporan menurut urutan formulir (urutan parameter, lalu nama salinan).</summary>
        private IQueryable<IsianPa> IsianUrutFormulir(List<Guid> reportIds) =>
            _dbContext.Set<LabPathologyReportValue>()
                .AsNoTracking()
                .Where(v => reportIds.Contains(v.LabPathologyReportId) && !v.IsDelete)
                .OrderBy(v => v.LabPathologyParameter != null ? v.LabPathologyParameter.SortOrder : int.MaxValue)
                .ThenBy(v => v.ParameterNameSnapshot)
                .Select(v => new IsianPa(v.LabPathologyReportId, v.ParameterNameSnapshot, v.Value));

        /// <summary>Nama pemeriksaan terhitung per pesanan, dipisah koma, urut pemesanan.</summary>
        private async Task<Dictionary<Guid, string>> NamaPemeriksaanPesananAsync(
            List<Guid> orderIds,
            CancellationToken cancellationToken)
        {
            var baris = await _dbContext.LabExaminations
                .AsNoTracking()
                .Where(e => orderIds.Contains(e.LabOrderId)
                            && !e.IsDelete
                            && e.ExaminationStatus != LabExaminationStatus.Voided
                            && e.ExaminationStatus != LabExaminationStatus.Cancelled)
                .OrderBy(e => e.CreateDateTime)
                .ThenBy(e => e.Id)
                .Select(e => new { e.LabOrderId, Name = e.ProcedureNameSnapshot ?? e.Procedure!.ProcedureName })
                .ToListAsync(cancellationToken);

            return baris
                .GroupBy(e => e.LabOrderId)
                .ToDictionary(
                    g => g.Key,
                    g => string.Join(", ", g.Select(e => e.Name).Where(n => !string.IsNullOrWhiteSpace(n))));
        }

        private static string JudulPa(string? namaPemeriksaan) =>
            string.IsNullOrWhiteSpace(namaPemeriksaan)
                ? "Hasil Patologi Anatomi"
                : $"Hasil Patologi Anatomi — {namaPemeriksaan}";

        private sealed record IsianPa(Guid ReportId, string ParameterName, string Value);

        /// <summary>
        /// Hasil non-PA yang sudah dirilis milik satu pasien. Satu-satunya tempat aturan "final"
        /// dan pengecualian PA ditulis, dipakai daftar maupun rincian.
        /// </summary>
        private IQueryable<LabExamination> HasilTerrilisPasien(Guid patientId)
        {
            var kunjunganPasien = _dbContext.RegPatientEncounters
                .AsNoTracking()
                .Where(x => x.PatientId == patientId && !x.IsDelete)
                .Select(x => x.Id);

            return _dbContext.LabExaminations
                .AsNoTracking()
                .Where(x => !x.IsDelete
                            && x.ReleasedAt != null
                            && x.ExaminationStatus != LabExaminationStatus.Voided
                            && x.ExaminationStatus != LabExaminationStatus.Cancelled
                            && x.LabOrder != null
                            && !x.LabOrder.IsDelete
                            && kunjunganPasien.Contains(x.LabOrder.EncounterId)
                            && (x.LabOrder.Discipline ?? x.Procedure!.LabDiscipline) != LabDiscipline.AnatomicalPathology);
        }

        private static string? TulisHasil(
            decimal? angka,
            string? satuan,
            string? pilihan,
            LabMicrobiologyFinding? temuan,
            LabResultQualifier? kualifikasi)
        {
            var nilai = angka.HasValue
                ? $"{angka.Value.ToString("0.####", CultureInfo.GetCultureInfo("id-ID"))} {satuan}".Trim()
                : pilihan ?? temuan switch
                {
                    LabMicrobiologyFinding.Normal => "Normal",
                    LabMicrobiologyFinding.Positive => "Positif",
                    LabMicrobiologyFinding.Negative => "Negatif",
                    _ => null
                };

            if (nilai != null && kualifikasi == LabResultQualifier.Preliminary)
                nilai += " (Sementara)";

            return nilai;
        }

        /// <summary>
        /// Waktu tersimpan UTC; rincian berkas dibaca petugas di rumah sakit, sehingga ditulis WIB
        /// (UTC+7, tanpa musim panas) beserta labelnya supaya tidak tertukar (`NFR-005`).
        /// </summary>
        private static string? TulisWaktu(DateTime? waktu) =>
            waktu?.AddHours(7).ToString("dd-MM-yyyy HH:mm 'WIB'", CultureInfo.InvariantCulture);

        private static string? Potong(string? teks) =>
            teks == null || teks.Length <= PanjangRingkasanMaksimal ? teks : teks[..PanjangRingkasanMaksimal];

        private static void Tambah(List<MedicalRecordDocumentSectionResponse> bagian, string label, string? nilai)
        {
            if (!string.IsNullOrWhiteSpace(nilai))
                bagian.Add(new MedicalRecordDocumentSectionResponse { Label = label, Value = nilai });
        }
    }
}
