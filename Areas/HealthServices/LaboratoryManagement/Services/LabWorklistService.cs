using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Constants;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Enums;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;

namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Services
{
    /// <summary>
    /// Daftar kerja dan daftar pantau keterlambatan cito (<c>FR-04.1</c> .. <c>FR-04.4</c>,
    /// <c>LAB-DEC-013</c>).
    ///
    /// <b>Tidak ada tabel daftar kerja, dan itu keputusan.</b> Seluruh isinya diturunkan dari
    /// pesanan, wadah, dan pemeriksaan yang sudah ada (<c>FR-04.4</c>). Menyimpannya sebagai
    /// tabel tersendiri akan menciptakan sumber kebenaran kedua: begitu ada satu jalur yang lupa
    /// memperbaruinya, petugas melihat daftar yang tidak lagi sama dengan keadaan sebenarnya —
    /// dan kesalahan seperti itu tidak menghasilkan pesan galat apa pun.
    ///
    /// Service ini <b>hanya membaca</b>. Tidak ada satu pun jalur di sini yang mengubah data.
    /// </summary>
    public class LabWorklistService
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly LabExaminationService _labExaminationService;
        private readonly LabCitoTurnaroundPolicy _labCitoTurnaroundPolicy;

        public LabWorklistService(
            ApplicationDbContext dbContext,
            LabExaminationService labExaminationService,
            LabCitoTurnaroundPolicy labCitoTurnaroundPolicy)
        {
            _dbContext = dbContext;
            _labExaminationService = labExaminationService;
            _labCitoTurnaroundPolicy = labCitoTurnaroundPolicy;
        }

        /// <summary>
        /// Pekerjaan yang belum selesai, cito di urutan atas (<c>AC-10</c>, <c>AC-39</c>).
        ///
        /// Urutannya tiga tingkat: kesegeraan lebih dulu, lalu waktu pesanan masuk, lalu waktu
        /// pemeriksaan dibuat. Tingkat kedua itulah yang membuat empat belas pesanan biasa pukul
        /// 10.00 tetap berada di bawah satu pesanan cito pukul 10.05, sementara dua pesanan cito
        /// tetap urut menurut waktu masuknya sendiri.
        /// </summary>
        public async Task<PagedResult<LabWorklistItemResponse>> GetPendingAsync(
            LabWorklistPagedQuery query,
            CancellationToken cancellationToken = default)
        {
            var pageNumber = Math.Max(1, query.PageNumber);
            var pageSize = Math.Clamp(query.PageSize, 1, 100);

            var source = BelumSelesai();

            if (query.OnlyCito == true)
                source = source.Where(x => x.Urgency == LabExaminationUrgency.Cito);

            source = TerapkanPenyaringBersama(source, query);

            var totalData = await source.CountAsync(cancellationToken);

            var items = await source
                .OrderByDescending(x => x.Urgency)
                .ThenBy(x => x.LabOrder != null ? x.LabOrder.RequestedAt : null)
                .ThenBy(x => x.CreateDateTime)
                .ThenBy(x => x.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new LabWorklistItemResponse
                {
                    ExaminationId = x.Id,
                    LabOrderId = x.LabOrderId,
                    SpecimenId = x.SpecimenId,
                    SpecimenBarcode = x.Specimen != null ? x.Specimen.SpecimenBarcode : null,
                    EncounterId = x.LabOrder != null ? x.LabOrder.EncounterId : Guid.Empty,
                    ProcedureId = x.ProcedureId,
                    ProcedureCode = x.ProcedureCodeSnapshot,
                    ProcedureName = x.ProcedureNameSnapshot,
                    Discipline = x.LabOrder != null && x.LabOrder.Discipline != null
                        ? x.LabOrder.Discipline.ToString()
                        : null,
                    Urgency = x.Urgency.ToString(),
                    UrgencyMarkedAt = x.UrgencyMarkedAt,
                    IsDuplo = x.IsDuplo,
                    ExaminationStatus = x.ExaminationStatus.ToString(),
                    // r22. Waktu, bukan status — lihat DTO.
                    ExaminedAt = x.ExaminedAt,
                    ResultEnteredAt = x.ResultEnteredAt,
                    SpecimenStatus = x.Specimen != null ? x.Specimen.SpecimenStatus.ToString() : string.Empty,
                    RequestedAt = x.LabOrder != null ? x.LabOrder.RequestedAt : null,
                    ChargeEligibleAt = x.ChargeEligibleAt
                })
                .ToListAsync(cancellationToken);

            return Halaman(pageNumber, pageSize, totalData, items);
        }

        /// <summary>
        /// Pesanan cito yang melewati batas waktunya (<c>AC-17</c>, <c>VAL-39</c>).
        ///
        /// Perhitungannya dilakukan setelah baris ditarik ke memori, bukan di dalam kueri.
        /// Alasannya bukan kemalasan: batas waktu berbeda-beda per jenis pemeriksaan, sehingga
        /// penjumlahan waktu di dalam SQL menjadi aritmetika tanggal yang berbeda bentuk pada
        /// setiap provider. Yang ditarik hanya pemeriksaan cito yang wadahnya sudah layak dan
        /// pekerjaannya belum selesai — himpunan yang secara wajar berukuran kecil.
        /// </summary>
        public async Task<PagedResult<LabCitoOverdueResponse>> GetCitoOverdueAsync(
            LabWorklistPagedQuery query,
            DateTime? asOf = null,
            CancellationToken cancellationToken = default)
        {
            var pageNumber = Math.Max(1, query.PageNumber);
            var pageSize = Math.Clamp(query.PageSize, 1, 100);
            var sekarang = asOf ?? DateTime.UtcNow;

            var source = TerapkanPenyaringBersama(
                BelumSelesai().Where(x =>
                    x.Urgency == LabExaminationUrgency.Cito &&
                    x.ChargeEligibleAt != null),
                query);

            var kandidat = await source
                .Select(x => new Kandidat(
                    x.Id,
                    x.LabOrderId,
                    x.SpecimenId,
                    x.Specimen != null ? x.Specimen.SpecimenBarcode : null,
                    x.LabOrder != null ? x.LabOrder.EncounterId : Guid.Empty,
                    x.ProcedureId,
                    x.ProcedureCodeSnapshot,
                    x.ProcedureNameSnapshot,
                    x.LabOrder != null && x.LabOrder.Discipline != null
                        ? x.LabOrder.Discipline.ToString()
                        : null,
                    x.LabOrder != null ? x.LabOrder.RequestedAt : null,
                    x.ChargeEligibleAt!.Value))
                .ToListAsync(cancellationToken);

            if (kandidat.Count == 0)
                return Halaman(pageNumber, pageSize, 0, new List<LabCitoOverdueResponse>());

            // INV-57 — batas yang sama dengan laporan waktu penyelesaian (BE-LAB-82).
            var batasWaktu = await _labCitoTurnaroundPolicy.GetLimitsAsync(
                kandidat.Select(x => x.ProcedureId).Distinct().ToList(),
                cancellationToken);

            var semua = new List<LabCitoOverdueResponse>();

            foreach (var item in kandidat)
            {
                batasWaktu.TryGetValue(item.ProcedureId, out var menit);

                // VAL-39. Tanpa batas waktu tidak ada yang dapat dilewati, sehingga baris ini
                // tidak dianggap terlambat — tetapi tetap ditampilkan supaya kepala instalasi
                // tahu ada data induk yang belum lengkap.
                if (menit == null)
                {
                    semua.Add(Baris(item, null, null, null, hasTurnaround: false,
                        note: "Batas waktu cito untuk pemeriksaan ini belum diatur."));
                    continue;
                }

                var tenggat = item.ChargeEligibleAt.AddMinutes(menit.Value);

                if (sekarang <= tenggat)
                    continue;

                var kelebihan = (int)Math.Floor((sekarang - tenggat).TotalMinutes);

                semua.Add(Baris(item, menit, tenggat, kelebihan, hasTurnaround: true, note: null));
            }

            // Yang paling lama terlambat lebih dulu; baris tanpa batas waktu berada di bawah
            // seluruh keterlambatan yang sesungguhnya, lalu diurutkan menurut waktu masuk.
            var terurut = semua
                .OrderByDescending(x => x.OverdueMinutes ?? -1)
                .ThenBy(x => x.RequestedAt)
                .ThenBy(x => x.ChargeEligibleAt)
                .ThenBy(x => x.ExaminationId)
                .ToList();

            var items = terurut
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return Halaman(pageNumber, pageSize, terurut.Count, items);
        }

        /// <summary>
        /// Antrean hasil Patologi Klinik dan Mikrobiologi yang <b>menunggu validasi</b> atau
        /// <b>menunggu rilis</b> (<c>LAB-API-v1</c> <c>r34</c> 29.4, <c>r35</c> 30.4; <c>LAB-DEC-135</c>
        /// butir 2). <b>Kritis lebih dulu, lalu cito, lalu yang paling lama menunggu</b> (S5, 37.10 butir 4;
        /// sebelumnya cito lalu menunggu, <c>LAB-FE-006</c>) — <b>lintas disiplin</b>. Pemeriksaan kritis
        /// bila penanda tersimpannya kritis (<c>isCritical</c>, dinilai saat simpan hasil); laporan PA
        /// kritis bila tingkat temuannya <c>Critical</c>.
        ///
        /// <para>
        /// <b>Disiplin dibaca</b> (<c>r35</c>): kosong = seluruh disiplin yang dapat dirilis
        /// (<see cref="LabReleasableDisciplines"/>, sejak S4e termasuk Patologi Anatomi — satu butir per
        /// laporan); satu nama disiplin = disiplin itu saja; angka atau nilai tak dikenal → <c>VAL-145</c>, bukan
        /// dianggap kosong — nilai yang salah ketik tidak boleh diam-diam mengembalikan kedua disiplin.
        /// </para>
        ///
        /// <para>
        /// <b>Hasil Mikrobiologi <i>Sementara</i> dikeluarkan</b> dari tahap mana pun (21.10 butir 4):
        /// antrean berarti <i>menunggu tindakan Anda</i>, dan hasil itu pasti ditolak <c>VAL-144</c>.
        /// </para>
        ///
        /// <para>
        /// <b>Tahap diturunkan dengan rumus yang sama dengan <c>resultStatus</c></b> —
        /// <see cref="LabExaminationService.HasResultStatus"/>: menunggu validasi = <c>Final</c>,
        /// menunggu rilis = <c>Validated</c>. Antrean yang menurunkan keadaannya sendiri dapat
        /// menampilkan hasil yang di halaman hasil terbaca lain.
        /// </para>
        ///
        /// <para>
        /// <b>Isinya hanya yang dapat ditindak.</b> Disiplin dibaca sama dengan tindakan validasi —
        /// order, lalu jatuh ke katalog pemeriksaan (<c>VAL-126</c>) — dan pemeriksaan batal, gugur,
        /// atau ber-order batal keluar (<c>VAL-127</c>). Order yang sudah ditandai selesai secara
        /// manual <b>tidak</b> dikeluarkan: hasil Final di dalamnya tetap menunggu disahkan.
        /// </para>
        /// </summary>
        /// <exception cref="LabExaminationValidationException"><c>VAL-139</c> — tahap kosong atau tidak sah; <c>VAL-145</c> — disiplin tidak didukung.</exception>
        public async Task<PagedResult<LabValidationQueueItemResponse>> GetValidationQueueAsync(
            LabValidationQueueQuery query,
            CancellationToken cancellationToken = default)
        {
            // VAL-139. Hanya nama tahap; angka enum tidak diterima.
            var stageText = query.Stage?.Trim();
            if (string.IsNullOrEmpty(stageText) ||
                int.TryParse(stageText, out _) ||
                !Enum.TryParse<LabValidationQueueStage>(stageText, ignoreCase: true, out var stage) ||
                !Enum.IsDefined(stage))
            {
                throw new LabExaminationValidationException(
                    "Tahap antrean wajib dipilih: menunggu validasi atau menunggu rilis.");
            }

            // VAL-145. Hanya nama disiplin yang dapat dirilis; angka dan nilai tak dikenal ditolak.
            var disiplinDipilih = ResolveQueueDisciplines(query.Discipline);

            var pageNumber = Math.Max(1, query.PageNumber);
            var pageSize = Math.Clamp(query.PageSize, 1, 100);
            var menungguValidasi = stage == LabValidationQueueStage.AwaitingValidation;

            var source = ValidationQueueSource(stage, disiplinDipilih);
            var laporan = PathologyQueueSource(stage, disiplinDipilih);

            if (query.OnlyCito == true)
            {
                source = source.Where(x => x.Urgency == LabExaminationUrgency.Cito);
                laporan = laporan.Where(r => r.LabOrder!.Examinations.Any(e =>
                    !e.IsDelete &&
                    e.ExaminationStatus != LabExaminationStatus.Voided &&
                    e.ExaminationStatus != LabExaminationStatus.Cancelled &&
                    e.Urgency == LabExaminationUrgency.Cito));
            }

            // Penyaring disiplin daftar kerja (TerapkanPenyaringBersama) sengaja TIDAK dipakai: ia
            // menyaring disiplin ORDER saja, sedangkan antrean membaca disiplin seperti VAL-126.
            source = TerapkanPencarian(source, query.Search);
            laporan = TerapkanPencarianLaporan(laporan, query.Search);

            // S4e (r52 47.4): butir pemeriksaan dan butir laporan PA digabung SEBELUM diurutkan dan
            // dipotong per halaman — kritis lebih dulu (S5, 37.10 butir 4), lalu cito, lalu yang paling
            // lama menunggu, di atas gabungan.
            var kunciPemeriksaan = menungguValidasi
                ? source.Select(x => new QueueKey
                {
                    Id = x.Id,
                    IsReport = false,
                    IsCritical = x.IsCritical,
                    IsCito = x.Urgency == LabExaminationUrgency.Cito,
                    WaitingSince = x.FinalizedAt
                })
                : source.Select(x => new QueueKey
                {
                    Id = x.Id,
                    IsReport = false,
                    IsCritical = x.IsCritical,
                    IsCito = x.Urgency == LabExaminationUrgency.Cito,
                    WaitingSince = x.ValidatedAt
                });

            var kunciLaporan = menungguValidasi
                ? laporan.Select(r => new QueueKey
                {
                    Id = r.Id,
                    IsReport = true,
                    IsCritical = r.FindingStatus == LabPathologyFindingStatus.Critical,
                    IsCito = r.LabOrder!.Examinations.Any(e =>
                        !e.IsDelete &&
                        e.ExaminationStatus != LabExaminationStatus.Voided &&
                        e.ExaminationStatus != LabExaminationStatus.Cancelled &&
                        e.Urgency == LabExaminationUrgency.Cito),
                    WaitingSince = r.FinalizedAt
                })
                : laporan.Select(r => new QueueKey
                {
                    Id = r.Id,
                    IsReport = true,
                    IsCritical = r.FindingStatus == LabPathologyFindingStatus.Critical,
                    IsCito = r.LabOrder!.Examinations.Any(e =>
                        !e.IsDelete &&
                        e.ExaminationStatus != LabExaminationStatus.Voided &&
                        e.ExaminationStatus != LabExaminationStatus.Cancelled &&
                        e.Urgency == LabExaminationUrgency.Cito),
                    WaitingSince = r.ValidatedAt
                });

            var gabungan = kunciPemeriksaan.Concat(kunciLaporan);

            var totalData = await gabungan.CountAsync(cancellationToken);

            var halaman = await gabungan
                .OrderByDescending(x => x.IsCritical)
                .ThenByDescending(x => x.IsCito)
                .ThenBy(x => x.WaitingSince)
                .ThenBy(x => x.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            if (halaman.Count == 0)
            {
                return Halaman(pageNumber, pageSize, totalData, new List<LabValidationQueueItemResponse>());
            }

            var examinationIds = halaman.Where(x => !x.IsReport).Select(x => x.Id).ToList();
            var reportIds = halaman.Where(x => x.IsReport).Select(x => x.Id).ToList();

            var rows = await _dbContext.LabExaminations
                .AsNoTracking()
                .Where(x => examinationIds.Contains(x.Id))
                .Select(x => new
                {
                    x.Id,
                    x.LabOrderId,
                    Discipline = x.LabOrder!.Discipline ?? (x.Procedure != null ? x.Procedure.LabDiscipline : null),
                    x.ResultQualifier,
                    OrderNumber = x.LabOrder!.OrderNumber,
                    EncounterId = x.LabOrder!.EncounterId,
                    PatientId = x.LabOrder!.Encounter != null ? (Guid?)x.LabOrder.Encounter.PatientId : null,
                    ProcedureName = x.ProcedureNameSnapshot ?? (x.Procedure != null ? x.Procedure.ProcedureName : null),
                    x.Urgency,
                    x.ResultEnteredAt,
                    x.FinalizedAt,
                    x.ValidatedAt,
                    x.ValidatedByUserId,
                    x.ReleasedAt
                })
                .ToListAsync(cancellationToken);

            var laporanRows = reportIds.Count == 0
                ? []
                : await _dbContext.LabPathologyReports
                    .AsNoTracking()
                    .Where(r => reportIds.Contains(r.Id))
                    .Select(r => new
                    {
                        r.Id,
                        r.LabOrderId,
                        OrderNumber = r.LabOrder!.OrderNumber,
                        EncounterId = r.LabOrder!.EncounterId,
                        PatientId = r.LabOrder!.Encounter != null ? (Guid?)r.LabOrder.Encounter.PatientId : null,
                        r.CreateDateTime,
                        r.FinalizedAt,
                        r.ValidatedAt,
                        r.ValidatedByUserId,
                        r.ReleasedAt
                    })
                    .ToListAsync(cancellationToken);

            // Nama pemeriksaan terhitung per pesanan PA, urut pemesanan (r52 47.4).
            var paOrderIds = laporanRows.Select(r => r.LabOrderId).Distinct().ToList();
            var pemeriksaanPa = paOrderIds.Count == 0
                ? []
                : await _dbContext.LabExaminations
                    .AsNoTracking()
                    .Where(e =>
                        paOrderIds.Contains(e.LabOrderId) &&
                        !e.IsDelete &&
                        e.ExaminationStatus != LabExaminationStatus.Voided &&
                        e.ExaminationStatus != LabExaminationStatus.Cancelled)
                    .OrderBy(e => e.CreateDateTime)
                    .ThenBy(e => e.Id)
                    .Select(e => new
                    {
                        e.LabOrderId,
                        Name = e.ProcedureNameSnapshot ?? (e.Procedure != null ? e.Procedure.ProcedureName : null)
                    })
                    .ToListAsync(cancellationToken);

            var namaPemeriksaanPa = pemeriksaanPa
                .GroupBy(e => e.LabOrderId)
                .ToDictionary(
                    g => g.Key,
                    g => string.Join(", ", g.Select(e => e.Name).Where(n => !string.IsNullOrWhiteSpace(n))));

            // Pasien, nama pemvalidasi, dan penanda — masing-masing SATU kueri untuk seluruh halaman.
            var patientIds = rows.Select(x => x.PatientId)
                .Concat(laporanRows.Select(r => r.PatientId))
                .Where(x => x.HasValue)
                .Select(x => x!.Value)
                .Distinct()
                .ToList();
            var pasien = await _dbContext.MstPatients
                .AsNoTracking()
                .Where(p => patientIds.Contains(p.Id))
                .Select(p => new { p.Id, p.FullName, p.MedicalRecordNumber })
                .ToDictionaryAsync(p => p.Id, cancellationToken);

            var validatorIds = rows.Select(x => x.ValidatedByUserId)
                .Concat(laporanRows.Select(r => r.ValidatedByUserId))
                .Where(x => x.HasValue)
                .Select(x => x!.Value)
                .Distinct()
                .ToList();
            var namaPemvalidasi = validatorIds.Count == 0
                ? new Dictionary<Guid, string?>()
                : await _dbContext.Users
                    .AsNoTracking()
                    .Where(u => validatorIds.Contains(u.Id))
                    .Select(u => new { u.Id, Name = u.DisplayName ?? u.UserName ?? u.Email ?? u.UserCode })
                    .ToDictionaryAsync(x => x.Id, x => (string?)x.Name, cancellationToken);

            var penanda = await _labExaminationService.ResolveReferenceFlagsByIdAsync(
                rows.Select(x => x.Id).ToList(), cancellationToken);

            var butirPemeriksaan = rows.Select(x =>
            {
                var p = x.PatientId is Guid pid && pasien.TryGetValue(pid, out var ketemu) ? ketemu : null;

                return new LabValidationQueueItemResponse
                {
                    ExaminationId = x.Id,
                    LabOrderId = x.LabOrderId,
                    Discipline = x.Discipline?.ToString(),
                    ResultQualifier = x.ResultQualifier?.ToString(),
                    IsCritical = halaman.Any(k => !k.IsReport && k.Id == x.Id && k.IsCritical),
                    OrderNumber = x.OrderNumber,
                    EncounterId = x.EncounterId,
                    PatientName = p?.FullName,
                    MedicalRecordNumber = p?.MedicalRecordNumber,
                    ProcedureName = x.ProcedureName,
                    Urgency = x.Urgency.ToString(),
                    ResultStatus = LabExaminationService
                        .DeriveResultStatus(x.ReleasedAt, x.ValidatedAt, x.FinalizedAt, x.ResultEnteredAt)
                        .ToString(),
                    ReferenceFlag = penanda.TryGetValue(x.Id, out var flag) ? flag.ToString() : null,
                    FinalizedAt = x.FinalizedAt,
                    ValidatedAt = x.ValidatedAt,
                    ValidatedByName = x.ValidatedByUserId is Guid vid && namaPemvalidasi.TryGetValue(vid, out var nama) ? nama : null,
                    WaitingSince = menungguValidasi ? x.FinalizedAt : x.ValidatedAt
                };
            }).ToDictionary(x => x.ExaminationId!.Value);

            var butirLaporan = laporanRows.Select(r =>
            {
                var p = r.PatientId is Guid pid && pasien.TryGetValue(pid, out var ketemu) ? ketemu : null;
                var kunci = halaman.First(k => k.IsReport && k.Id == r.Id);

                return new LabValidationQueueItemResponse
                {
                    ExaminationId = null,
                    PathologyReportId = r.Id,
                    LabOrderId = r.LabOrderId,
                    Discipline = LabDiscipline.AnatomicalPathology.ToString(),
                    ResultQualifier = null,
                    IsCritical = kunci.IsCritical,
                    OrderNumber = r.OrderNumber,
                    EncounterId = r.EncounterId,
                    PatientName = p?.FullName,
                    MedicalRecordNumber = p?.MedicalRecordNumber,
                    ProcedureName = namaPemeriksaanPa.TryGetValue(r.LabOrderId, out var nama) ? nama : null,
                    Urgency = (kunci.IsCito ? LabExaminationUrgency.Cito : LabExaminationUrgency.Routine).ToString(),
                    ResultStatus = LabExaminationService
                        .DeriveResultStatus(r.ReleasedAt, r.ValidatedAt, r.FinalizedAt, r.CreateDateTime)
                        .ToString(),
                    ReferenceFlag = null,
                    FinalizedAt = r.FinalizedAt,
                    ValidatedAt = r.ValidatedAt,
                    ValidatedByName = r.ValidatedByUserId is Guid vid && namaPemvalidasi.TryGetValue(vid, out var namaV) ? namaV : null,
                    WaitingSince = menungguValidasi ? r.FinalizedAt : r.ValidatedAt
                };
            }).ToDictionary(x => x.PathologyReportId!.Value);

            // Urutan halaman = urutan gabungan, bukan urutan masing-masing kueri rincian.
            var items = halaman
                .Select(k => k.IsReport
                    ? butirLaporan.GetValueOrDefault(k.Id)
                    : butirPemeriksaan.GetValueOrDefault(k.Id))
                .Where(x => x != null)
                .Select(x => x!)
                .ToList();

            return Halaman(pageNumber, pageSize, totalData, items);
        }

        /// <summary>
        /// Banyaknya hasil di tahap <i>Menunggu Validasi</i> tanpa penyaring apa pun — angka kartu
        /// Beranda <i>Hasil menunggu validasi</i> (<c>LAB-API-v1</c> <c>r44</c> 39.7, <c>LAB-DEC-208</c>).
        ///
        /// <b>Sama persis dengan <c>totalData</c> antrean</b> pada tahap itu tanpa disiplin, cito, dan
        /// pencarian, karena keduanya memakai <see cref="ValidationQueueSource"/> yang sama. Patologi
        /// Anatomi ikut dengan sendirinya begitu ditambahkan ke <see cref="LabReleasableDisciplines"/>.
        /// </summary>
        public async Task<int> CountAwaitingValidationAsync(CancellationToken cancellationToken = default)
        {
            var disiplin = ResolveQueueDisciplines(null);

            return await ValidationQueueSource(LabValidationQueueStage.AwaitingValidation, disiplin)
                    .CountAsync(cancellationToken) +
                await PathologyQueueSource(LabValidationQueueStage.AwaitingValidation, disiplin)
                    .CountAsync(cancellationToken);
        }

        // =================================================================
        // Pembantu
        // =================================================================

        /// <summary>
        /// Isi dasar antrean validasi pada satu tahap — sebelum penyaring cito dan pencarian.
        /// Diangkat dari <see cref="GetValidationQueueAsync"/> tanpa perubahan bunyi supaya kartu
        /// Beranda tidak pernah menghitung dengan rumus lain (<c>02-backend-architecture.md</c> 28.2).
        /// </summary>
        private IQueryable<LabExamination> ValidationQueueSource(
            LabValidationQueueStage stage,
            List<LabDiscipline?> disiplinDipilih)
        {
            var menungguValidasi = stage == LabValidationQueueStage.AwaitingValidation;

            // S4e: hasil PA disahkan per LAPORAN (PathologyQueueSource), bukan per pemeriksaan —
            // pemeriksaan PA tidak pernah menjadi butir antrean walaupun PA kini dapat dirilis.
            disiplinDipilih = disiplinDipilih
                .Where(d => d != LabDiscipline.AnatomicalPathology)
                .ToList();

            // Disiplin dibaca sama dengan tindakan validasi (VAL-126): disiplin order, lalu jatuh ke
            // katalog pemeriksaan bagi order lama yang disiplinnya kosong.
            return _dbContext.LabExaminations
                .AsNoTracking()
                .Where(x =>
                    !x.IsDelete &&
                    x.ExaminationStatus != LabExaminationStatus.Voided &&
                    x.ExaminationStatus != LabExaminationStatus.Cancelled &&
                    x.LabOrder != null &&
                    !x.LabOrder.IsDelete &&
                    x.LabOrder.OrderStatus != LabOrderStatus.Cancelled &&
                    disiplinDipilih.Contains(x.LabOrder.Discipline ?? (x.Procedure != null ? x.Procedure.LabDiscipline : null)) &&
                    // 21.10 butir 4 — hasil Sementara tidak masuk tahap mana pun. Kualifikasi kosong
                    // tetap masuk (ARCH-GAP-LAB-10), sama dengan VAL-144.
                    x.ResultQualifier != LabResultQualifier.Preliminary)
                .Where(LabExaminationService.HasResultStatus(
                    menungguValidasi ? LabResultStatus.Final : LabResultStatus.Validated));
        }

        /// <summary>
        /// Butir laporan Patologi Anatomi pada satu tahap (<c>r52</c> 47.4, <c>LAB-DEC-322</c>).
        /// Tahap diturunkan dari fakta laporan dengan rumus yang sama dengan
        /// <see cref="LabExaminationService.HasResultStatus"/>: menunggu validasi = final belum
        /// divalidasi; menunggu rilis = tervalidasi belum dirilis. Pesanan batal keluar.
        /// </summary>
        private IQueryable<LabPathologyReport> PathologyQueueSource(
            LabValidationQueueStage stage,
            List<LabDiscipline?> disiplinDipilih)
        {
            var laporan = _dbContext.LabPathologyReports
                .AsNoTracking()
                .Where(r =>
                    !r.IsDelete &&
                    r.LabOrder != null &&
                    !r.LabOrder.IsDelete &&
                    r.LabOrder.OrderStatus != LabOrderStatus.Cancelled);

            if (!disiplinDipilih.Contains(LabDiscipline.AnatomicalPathology))
                return laporan.Where(r => false);

            return stage == LabValidationQueueStage.AwaitingValidation
                ? laporan.Where(r => r.ReleasedAt == null && r.ValidatedAt == null && r.FinalizedAt != null)
                : laporan.Where(r => r.ReleasedAt == null && r.ValidatedAt != null);
        }

        /// <summary>
        /// Pencarian antrean bagi butir laporan PA: cocok bila salah satu pemeriksaan terhitung
        /// pesanannya cocok dengan aturan <see cref="TerapkanPencarian"/>.
        /// </summary>
        private static IQueryable<LabPathologyReport> TerapkanPencarianLaporan(
            IQueryable<LabPathologyReport> source,
            string? search)
        {
            if (string.IsNullOrWhiteSpace(search))
            {
                return source;
            }

            var kata = search.Trim();

            return source.Where(r => r.LabOrder!.Examinations.Any(x =>
                !x.IsDelete &&
                x.ExaminationStatus != LabExaminationStatus.Voided &&
                x.ExaminationStatus != LabExaminationStatus.Cancelled &&
                ((x.ProcedureCodeSnapshot != null && x.ProcedureCodeSnapshot.Contains(kata)) ||
                 (x.ProcedureNameSnapshot != null && x.ProcedureNameSnapshot.Contains(kata)) ||
                 (x.Specimen != null && x.Specimen.SpecimenBarcode.Contains(kata)))));
        }

        /// <summary>Kunci urut gabungan antrean — satu bentuk bagi kedua jenis butir (UNION ALL).</summary>
        private sealed class QueueKey
        {
            public Guid Id { get; set; }

            public bool IsReport { get; set; }

            public bool IsCritical { get; set; }

            public bool IsCito { get; set; }

            public DateTime? WaitingSince { get; set; }
        }

        /// <summary>
        /// Pemeriksaan yang pekerjaannya belum selesai.
        ///
        /// Yang dikeluarkan: pemeriksaan yang sudah gugur atau dibatalkan, pemeriksaan yang
        /// pesanannya sudah selesai atau dibatalkan, dan — sejak <c>BE-LAB-77</c> — pemeriksaan
        /// yang hasilnya sudah <b>dirilis</b>. Wadah yang ditolak tidak perlu disebut tersendiri —
        /// menolak wadah menggugurkan seluruh pemeriksaan yang ditopangnya (<c>AC-36</c>),
        /// sehingga keduanya sudah tersaring lewat status pemeriksaannya.
        ///
        /// <b>Kenapa yang dirilis keluar</b> (<c>AC-17</c>, <c>r34</c> 29.8): pemeriksaan yang
        /// sudah dirilis sudah selesai dikerjakan. Tanpa penyaring ini, Kalium cito yang dirilis
        /// tepat waktu tetap tercatat terlambat sampai seseorang menandai ordernya selesai.
        /// </summary>
        private IQueryable<LabExamination> BelumSelesai() =>
            _dbContext.LabExaminations
                .AsNoTracking()
                .Where(x =>
                    !x.IsDelete &&
                    x.ReleasedAt == null &&
                    x.ExaminationStatus != LabExaminationStatus.Voided &&
                    x.ExaminationStatus != LabExaminationStatus.Cancelled &&
                    x.LabOrder != null &&
                    !x.LabOrder.IsDelete &&
                    x.LabOrder.OrderStatus != LabOrderStatus.Completed &&
                    x.LabOrder.OrderStatus != LabOrderStatus.Cancelled);

        private static IQueryable<LabExamination> TerapkanPenyaringBersama(
            IQueryable<LabExamination> source,
            LabWorklistPagedQuery query)
        {
            if (!string.IsNullOrWhiteSpace(query.Discipline) &&
                Enum.TryParse<LabDiscipline>(query.Discipline.Trim(), ignoreCase: true, out var discipline))
            {
                source = source.Where(x => x.LabOrder != null && x.LabOrder.Discipline == discipline);
            }

            return TerapkanPencarian(source, query.Search);
        }

        /// <summary>
        /// Disiplin antrean validasi (<c>r35</c> 30.4, <c>VAL-145</c>). Kosong = seluruh disiplin yang
        /// dapat dirilis. Nama disiplin yang dapat dirilis = disiplin itu saja. Angka atau nilai tak
        /// dikenal → <c>422</c> — <b>tidak</b> diperlakukan sebagai kosong.
        /// Daftar bertipe nullable supaya dapat dibandingkan dengan disiplin order yang boleh kosong.
        /// </summary>
        private static List<LabDiscipline?> ResolveQueueDisciplines(string? discipline)
        {
            var semua = Enum.GetValues<LabDiscipline>()
                .Where(LabReleasableDisciplines.Contains)
                .Select(x => (LabDiscipline?)x)
                .ToList();

            var teks = discipline?.Trim();

            if (string.IsNullOrEmpty(teks))
            {
                return semua;
            }

            if (int.TryParse(teks, out _) ||
                !Enum.TryParse<LabDiscipline>(teks, ignoreCase: true, out var dipilih) ||
                !Enum.IsDefined(dipilih) ||
                !LabReleasableDisciplines.Contains(dipilih))
            {
                // VAL-145 bunyi r24 — sejak S4e Patologi Anatomi diterima.
                throw new LabExaminationValidationException(
                    "Disiplin antrean validasi tidak dikenal.");
            }

            return new List<LabDiscipline?> { dipilih };
        }

        /// <summary>
        /// Pencarian bebas pada kode dan nama pemeriksaan serta barcode wadah — satu aturan bagi
        /// daftar kerja, daftar pantau cito, dan antrean validasi.
        /// </summary>
        private static IQueryable<LabExamination> TerapkanPencarian(
            IQueryable<LabExamination> source,
            string? search)
        {
            if (string.IsNullOrWhiteSpace(search))
            {
                return source;
            }

            var kata = search.Trim();

            return source.Where(x =>
                (x.ProcedureCodeSnapshot != null && x.ProcedureCodeSnapshot.Contains(kata)) ||
                (x.ProcedureNameSnapshot != null && x.ProcedureNameSnapshot.Contains(kata)) ||
                (x.Specimen != null && x.Specimen.SpecimenBarcode.Contains(kata)));
        }

        private static LabCitoOverdueResponse Baris(
            Kandidat item,
            int? menit,
            DateTime? tenggat,
            int? kelebihan,
            bool hasTurnaround,
            string? note) =>
            new()
            {
                ExaminationId = item.ExaminationId,
                LabOrderId = item.LabOrderId,
                SpecimenId = item.SpecimenId,
                SpecimenBarcode = item.SpecimenBarcode,
                EncounterId = item.EncounterId,
                ProcedureId = item.ProcedureId,
                ProcedureCode = item.ProcedureCode,
                ProcedureName = item.ProcedureName,
                Discipline = item.Discipline,
                RequestedAt = item.RequestedAt,
                ChargeEligibleAt = item.ChargeEligibleAt,
                CitoTurnaroundMinutes = menit,
                DeadlineAt = tenggat,
                OverdueMinutes = kelebihan,
                HasCitoTurnaround = hasTurnaround,
                Note = note
            };

        private static PagedResult<T> Halaman<T>(int pageNumber, int pageSize, int totalData, List<T> items) =>
            new()
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalData = totalData,
                TotalPage = (int)Math.Ceiling(totalData / (double)pageSize),
                Items = items
            };

        private sealed record Kandidat(
            Guid ExaminationId,
            Guid LabOrderId,
            Guid SpecimenId,
            string? SpecimenBarcode,
            Guid EncounterId,
            Guid ProcedureId,
            string? ProcedureCode,
            string? ProcedureName,
            string? Discipline,
            DateTime? RequestedAt,
            DateTime ChargeEligibleAt);
    }
}
