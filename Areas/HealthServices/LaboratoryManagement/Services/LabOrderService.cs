using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.Models;
using QuilvianSystemBackend.Areas.HealthServices.ClinicalManagement.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Constants;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Enums;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Models;
using QuilvianSystemBackend.Areas.HealthServices.InPatientManagement.Models;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;
using QuilvianSystemBackend.Areas.HealthServices.RegistrationManagement.Enums;
using QuilvianSystemBackend.Areas.HealthServices.RegistrationManagement.Models;
using QuilvianSystemBackend.Helpers.QuilvianSystemBackend.Helpers;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;
using System.Text.Json;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Operational.Constants;
using QuilvianSystemBackend.Areas.HealthServices.ClinicalManagement.Services;
using QuilvianSystemBackend.Services.Logging;
using System.Linq.Expressions;
using System.Security.Claims;
using EmergencyDoctorAssignmentService = QuilvianSystemBackend.Areas.HealthServices.EmergencyInstallationManagement.Services.EmergencyDoctorAssignmentService;

using InpatientClinicalContextService =
    QuilvianSystemBackend.Areas.HealthServices.ClinicalManagement.Services.InpatientClinicalContextService;
using MstDoctorForInstruction =
    QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.Models.MstDoctor;

namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Services
{
    /// <summary>
    /// Siklus hidup pesanan laboratorium sesuai <c>RJ-BIL-GATE-DEC-003</c>.
    ///
    /// Pesanan tidak pernah menerbitkan fakta kelayakan tagih. Yang menerbitkan hanyalah
    /// penetapan layak pada tingkat sampel, karena kelayakan tagih dinilai per komponen
    /// pemeriksaan sesuai keputusan author <c>RJ-BIL-OQ-008</c>.
    /// </summary>
    public class LabOrderService
    {
        private const string LogCategory = "HealthServices.LaboratoryManagement";

        private readonly ApplicationDbContext _dbContext;
        private readonly LabSpecimenService _labSpecimenService;
        private readonly LabOrderNumberService _labOrderNumberService;
        private readonly LabReportNumberService _labReportNumberService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly LoggerService _loggerService;

        /// <summary>
        /// Pembaca penugasan dokter pada episode — <c>BE-RWI-104</c>, <c>INT-DOK-19</c>. Laboratorium
        /// <b>membaca</b> penugasan lewat service bersama, bukan menyalinnya.
        /// </summary>
        private readonly InpatientClinicalContextService _clinicalContextService;
        private readonly ClinicalMilestoneFactProducer _clinicalMilestoneFactProducer;
        private readonly EmergencyDoctorAssignmentService _emergencyDoctorAssignmentService;

        /// <summary>Penerbit dokumen hasil pasien versi 1 sesudah <see cref="CompleteAsync"/> (<c>BE-LAB-106</c>).</summary>
        private readonly LabPatientResultDocumentService _patientResultDocumentService;

        public LabOrderService(
            ApplicationDbContext dbContext,
            LabSpecimenService labSpecimenService,
            LabOrderNumberService labOrderNumberService,
            LabReportNumberService labReportNumberService,
            IHttpContextAccessor httpContextAccessor,
            LoggerService loggerService,
            InpatientClinicalContextService clinicalContextService,
            ClinicalMilestoneFactProducer clinicalMilestoneFactProducer,
            EmergencyDoctorAssignmentService emergencyDoctorAssignmentService,
            LabPatientResultDocumentService patientResultDocumentService)
        {
            _patientResultDocumentService = patientResultDocumentService;
            _dbContext = dbContext;
            _labSpecimenService = labSpecimenService;
            _labOrderNumberService = labOrderNumberService;
            _labReportNumberService = labReportNumberService;
            _httpContextAccessor = httpContextAccessor;
            _loggerService = loggerService;
            _clinicalContextService = clinicalContextService;
            _clinicalMilestoneFactProducer = clinicalMilestoneFactProducer;
            _emergencyDoctorAssignmentService = emergencyDoctorAssignmentService;
        }

        /// <summary>
        /// Keterangan bentuk layar daftar pesanan. Tidak menyentuh database sama sekali.
        /// </summary>
        public LabOrderFilterMetadataResponse GetFilterMetadata() =>
            LabFilterMetadataFactory.LabOrder();

        /// <summary>
        /// Rekap pesanan pada satu rentang waktu, dihitung dari baris yang belum ditandai
        /// terhapus. Rentangnya memakai waktu pesanan dibuat.
        /// </summary>
        public async Task<LabOrderSummaryResponse> GetSummaryAsync(
            DateTime startDate,
            DateTime endDate,
            CancellationToken cancellationToken = default)
        {
            var source = _dbContext.LabOrders
                .AsNoTracking()
                .Where(x => !x.IsDelete &&
                            x.CreateDateTime >= startDate &&
                            x.CreateDateTime <= endDate);

            // Satu perjalanan ke database, bukan sebelas. Pencacahan per status dan per
            // disiplin dikerjakan di sisi server lewat satu proyeksi agregat.
            var rekap = await source
                .GroupBy(x => 1)
                .Select(g => new
                {
                    Total = g.Count(),
                    Draft = g.Count(x => x.OrderStatus == LabOrderStatus.Draft),
                    Diminta = g.Count(x => x.OrderStatus == LabOrderStatus.Requested),
                    Diterima = g.Count(x => x.OrderStatus == LabOrderStatus.Accepted),
                    SedangDikerjakan = g.Count(x => x.OrderStatus == LabOrderStatus.InProcess),
                    Selesai = g.Count(x => x.OrderStatus == LabOrderStatus.Completed),
                    Ditahan = g.Count(x => x.OrderStatus == LabOrderStatus.OnHold),
                    PembatalanDiminta = g.Count(x => x.OrderStatus == LabOrderStatus.CancelRequested),
                    Dibatalkan = g.Count(x => x.OrderStatus == LabOrderStatus.Cancelled),
                    PatologiKlinik = g.Count(x => x.Discipline == LabDiscipline.ClinicalPathology),
                    PatologiAnatomi = g.Count(x => x.Discipline == LabDiscipline.AnatomicalPathology),
                    Mikrobiologi = g.Count(x => x.Discipline == LabDiscipline.Microbiology),
                    TanpaDisiplin = g.Count(x => x.Discipline == null)
                })
                .FirstOrDefaultAsync(cancellationToken);

            return new LabOrderSummaryResponse
            {
                StartDate = startDate,
                EndDate = endDate,
                TotalPesanan = rekap?.Total ?? 0,
                Draft = rekap?.Draft ?? 0,
                Diminta = rekap?.Diminta ?? 0,
                Diterima = rekap?.Diterima ?? 0,
                SedangDikerjakan = rekap?.SedangDikerjakan ?? 0,
                Selesai = rekap?.Selesai ?? 0,
                Ditahan = rekap?.Ditahan ?? 0,
                PembatalanDiminta = rekap?.PembatalanDiminta ?? 0,
                Dibatalkan = rekap?.Dibatalkan ?? 0,
                PatologiKlinik = rekap?.PatologiKlinik ?? 0,
                PatologiAnatomi = rekap?.PatologiAnatomi ?? 0,
                Mikrobiologi = rekap?.Mikrobiologi ?? 0,
                TanpaDisiplin = rekap?.TanpaDisiplin ?? 0
            };
        }

        /// <summary>
        /// Daftar pesanan dengan penyaring, pengurutan, dan pagination di sisi server.
        ///
        /// Penyaring <c>EncounterId</c> adalah yang paling menentukan: tanpanya, pemanggil yang
        /// hanya butuh pesanan satu pasien terpaksa menarik seluruh tabel lalu menyaringnya
        /// sendiri — dan pesanan pasien lain ikut terkirim ke browsernya. Itu keadaan yang
        /// sebelumnya benar-benar terjadi pada layar IGD (<c>IGD-DEC-105</c>).
        /// </summary>
        /// <remarks>
        /// <c>BE-LAB-18</c> dan <c>BE-RWI-042</c> bertemu di jalur yang sama. Penyaring
        /// kunjungan yang semula berdiri sendiri sebagai parameter lepas kini menjadi ruas
        /// <c>EncounterId</c> pada <see cref="LabOrderPagedQuery"/>, sehingga hanya ada satu
        /// daftar pesanan yang perlu dirawat — bukan dua yang perlahan berbeda isi.
        /// </remarks>
        public async Task<PagedResult<LabOrderListResponse>> GetListAsync(
            LabOrderPagedQuery query,
            CancellationToken cancellationToken = default)
        {
            var pageNumber = Math.Max(1, query.PageNumber);
            var pageSize = Math.Clamp(query.PageSize, 1, 100);

            var source = _dbContext.LabOrders
                .AsNoTracking()
                .Where(x => !x.IsDelete);

            if (query.EncounterId.HasValue && query.EncounterId.Value != Guid.Empty)
                source = source.Where(x => x.EncounterId == query.EncounterId.Value);

            if (query.OrderStatus.HasValue)
                source = source.Where(x => x.OrderStatus == query.OrderStatus.Value);

            if (query.Discipline.HasValue)
                source = source.Where(x => x.Discipline == query.Discipline.Value);

            if (query.StartDate.HasValue)
                source = source.Where(x => x.CreateDateTime >= query.StartDate.Value);

            if (query.EndDate.HasValue)
                source = source.Where(x => x.CreateDateTime <= query.EndDate.Value);

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var search = query.Search.Trim();

                source = source.Where(x =>
                    x.Procedure != null &&
                    (EF.Functions.ILike(x.Procedure.ProcedureCode, $"%{search}%") ||
                     EF.Functions.ILike(x.Procedure.ProcedureName, $"%{search}%")));
            }

            var totalData = await source.CountAsync(cancellationToken);

            // Nama kolom yang tidak dikenal dikembalikan ke bawaan, bukan ditolak. Layar lama
            // yang mengirim kolom yang sudah tidak ada tetap memperoleh daftar yang masuk akal.
            var menaik = string.Equals(query.SortDirection, "asc", StringComparison.OrdinalIgnoreCase);

            var terurut = query.SortBy?.Trim().ToLowerInvariant() switch
            {
                "orderstatus" => menaik
                    ? source.OrderBy(x => x.OrderStatus).ThenByDescending(x => x.CreateDateTime).ThenBy(x => x.Id)
                    : source.OrderByDescending(x => x.OrderStatus).ThenByDescending(x => x.CreateDateTime).ThenBy(x => x.Id),
                _ => menaik
                    ? source.OrderBy(x => x.CreateDateTime).ThenBy(x => x.Id)
                    : source.OrderByDescending(x => x.CreateDateTime).ThenBy(x => x.Id)
            };

            // Proyeksinya dipinjam dari jalur per-perawatan supaya penanda hasil final ikut
            // terisi di sini juga. Daftar berpagination yang mengirim IsResultFinal selalu
            // false akan menyatakan setiap hasil belum final - keliru ke arah yang berlawanan,
            // tetapi tetap keliru.
            var items = await ProyeksikanDaftarAsync(
                terurut.Skip((pageNumber - 1) * pageSize).Take(pageSize),
                cancellationToken);

            return new PagedResult<LabOrderListResponse>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalData = totalData,
                TotalPage = (int)Math.Ceiling(totalData / (double)pageSize),
                Items = items
            };
        }

        /// <summary>
        /// Pesanan laboratorium beserta ketersediaan hasilnya untuk satu perawatan rawat inap.
        /// </summary>
        /// <remarks>
        /// <para>
        /// <c>BE-RWI-052</c>, <c>INV-DOK-12</c>, <c>RUL-DOK-02</c>. Penyaringnya adalah penanda
        /// perawatan, bukan pasien. Pasien yang dirawat dua kali dalam sebulan memiliki dua
        /// rangkaian pesanan yang berbeda, dan menyaring per pasien akan menampilkan hasil
        /// perawatan lama pada layar perawatan yang sedang berjalan.
        /// </para>
        /// <para>
        /// <b>Nol tabel salinan.</b> Yang dibaca adalah baris pesanan milik Laboratorium apa
        /// adanya. Rawat Inap tidak menyimpan satu baris hasil pun; menyalinnya berarti
        /// menampilkan hasil yang sudah basi ketika Laboratorium merevisinya.
        /// </para>
        /// </remarks>
        /// <param name="episodeId">Perawatan yang pesanannya dibaca.</param>
        /// <param name="cancellationToken">Token pembatalan permintaan.</param>
        public async Task<List<LabOrderListResponse>> GetByEpisodeAsync(
            Guid episodeId,
            CancellationToken cancellationToken = default)
        {
            var query = _dbContext.LabOrders
                .AsNoTracking()
                .Where(x => !x.IsDelete && x.InpEpisodeId == episodeId);

            return await ProyeksikanDaftarAsync(
                query.OrderBy(x => x.CreateDateTime), cancellationToken);
        }

        /// <summary>
        /// Pesanan laboratorium pasien yang masih berjalan, dikelompokkan per kunjungan, untuk
        /// kiosk jalur Laboratorium (<c>LAB-EVD-013</c> butir 1).
        /// </summary>
        /// <remarks>
        /// Hanya pesanan yang masih menunggu pasien datang atau sedang dikerjakan yang dihitung:
        /// pesanan selesai, dibatalkan, atau dalam pengajuan batal tidak membuat kiosk menawarkan
        /// konfirmasi kehadiran. Jendela <paramref name="lookbackDays"/> menjaga pesanan lama yang
        /// terlupa tidak menahan pasien di jalur konfirmasi selamanya.
        ///
        /// <see cref="LabOrderStatus.Confirmed"/> ikut dihitung (<c>LAB-REQ-019</c> butir 6):
        /// pesanan yang sudah dikonfirmasi petugas tetapi sampelnya belum diterima masih
        /// menunggu pasien datang, sehingga pasiennya tidak boleh diarahkan ke pendaftaran baru.
        /// </remarks>
        public async Task<List<LabKioskPendingOrderGroupResponse>> GetKioskPendingByPatientAsync(
            Guid patientId,
            int lookbackDays = 30,
            CancellationToken cancellationToken = default)
        {
            var batasAwal = DateTime.UtcNow.AddDays(-Math.Clamp(lookbackDays, 1, 90));

            var statusAktif = new[]
            {
                LabOrderStatus.Requested,
                LabOrderStatus.Confirmed,
                LabOrderStatus.Accepted,
                LabOrderStatus.InProcess,
                LabOrderStatus.OnHold
            };

            var baris = await _dbContext.LabOrders
                .AsNoTracking()
                .Where(x =>
                    !x.IsDelete &&
                    x.Encounter != null &&
                    x.Encounter.PatientId == patientId &&
                    x.CreateDateTime >= batasAwal &&
                    statusAktif.Contains(x.OrderStatus))
                .OrderByDescending(x => x.CreateDateTime)
                .Select(x => new
                {
                    x.Id,
                    x.OrderNumber,
                    x.EncounterId,
                    x.Discipline,
                    x.OrderStatus,
                    x.PlannedDate,
                    RequestedAt = x.RequestedAt ?? x.CreateDateTime,
                    ProcedureName = x.Procedure != null ? x.Procedure.ProcedureName : string.Empty,
                    EncounterNumber = x.Encounter!.EncounterNumber,
                    ClinicName = x.Encounter.Clinic != null ? x.Encounter.Clinic.ClinicName : null,
                    DoctorName = x.Encounter.Doctor != null ? x.Encounter.Doctor.FullName : null
                })
                .Take(200)
                .ToListAsync(cancellationToken);

            // r50 45.6 (BE-LAB-103, LAB-DEC-266) — tanggal rencana, lebih awal, dan Terlewat; tanpa
            // alasan maupun riwayat. Kiosk tetap nol tulis dan tidak menolak.
            var today = TodayPlannedDate();
            var potret = await LabRescheduleSnapshotReader.ReadAsync(
                _dbContext, baris.Select(x => x.Id).ToList(), cancellationToken);

            return baris
                .GroupBy(x => x.EncounterId)
                .Select(g =>
                {
                    var pertama = g.OrderBy(x => x.RequestedAt).First();

                    return new LabKioskPendingOrderGroupResponse
                    {
                        EncounterId = g.Key,
                        EncounterNumber = pertama.EncounterNumber,
                        RequestedAt = pertama.RequestedAt,
                        ClinicName = pertama.ClinicName,
                        DoctorName = pertama.DoctorName,
                        Items = g
                            .OrderBy(x => x.RequestedAt)
                            .Select(x => new LabKioskPendingOrderItemResponse
                            {
                                LabOrderId = x.Id,
                                OrderNumber = x.OrderNumber,
                                DisciplineLabel = x.Discipline switch
                                {
                                    LabDiscipline.ClinicalPathology => "Patologi Klinik",
                                    LabDiscipline.AnatomicalPathology => "Patologi Anatomi",
                                    LabDiscipline.Microbiology => "Mikrobiologi",
                                    _ => null
                                },
                                ProcedureName = x.ProcedureName,
                                OrderStatus = x.OrderStatus.ToString(),
                                PlannedDate = x.PlannedDate,
                                IsEarly = x.PlannedDate > today,
                                IsOverdue = potret.TryGetValue(x.Id, out var snapshot) &&
                                            LabRescheduleEligibility.IsOverdue(snapshot, today)
                            })
                            .ToList()
                    };
                })
                .OrderByDescending(x => x.RequestedAt)
                .ToList();
        }

        /// <summary>
        /// Memproyeksikan pesanan menjadi baris daftar beserta penanda ketersediaan hasilnya.
        /// </summary>
        /// <remarks>
        /// <c>VAL-DOK-30</c>. Hasil dinyatakan final hanya ketika pesanannya benar-benar selesai
        /// dan tidak dibatalkan. Selain itu, barisnya ditandai belum final beserta kalimat yang
        /// siap ditampilkan apa adanya - dokter harus melihat perbedaannya tanpa perlu
        /// menerjemahkan nama status.
        ///
        /// Dipakai bersama oleh daftar berpagination dan daftar per perawatan, supaya penanda
        /// keselamatan ini tidak dapat hilang hanya karena barisnya dibaca lewat jalur lain.
        ///
        /// <para>
        /// Sejak <c>LAB-API-v1</c> <c>r13</c> method ini <b>bukan lagi</b> <c>static</c>: kedua
        /// nama yang ditambahkan amandemen itu diterjemahkan di dalam proyeksi yang sama,
        /// sehingga ia membutuhkan <c>DbContext</c>. Menjadikannya method instance lebih murah
        /// daripada meneruskan context sebagai parameter, dan ia tetap privat sehingga nol
        /// pemanggil di luar kelas ini terpengaruh.
        /// </para>
        /// </remarks>
        private async Task<List<LabOrderListResponse>> ProyeksikanDaftarAsync(
            IQueryable<LabOrder> query,
            CancellationToken cancellationToken)
        {
            var baris = await query
                .Select(x => new
                {
                    x.Id,
                    x.OrderNumber,
                    x.LabReportNumber,
                    x.EncounterId,
                    x.InpEpisodeId,
                    x.ProcedureId,
                    ProcedureCode = x.Procedure != null ? x.Procedure.ProcedureCode : string.Empty,
                    ProcedureName = x.Procedure != null ? x.Procedure.ProcedureName : string.Empty,
                    x.OrderStatus,
                    SpecimenCount = x.Specimens.Count(s => !s.IsDelete),
                    AcceptedSpecimenCount = x.Specimens.Count(s =>
                        !s.IsDelete && s.SpecimenStatus == LabSpecimenStatus.Accepted),
                    x.IsCancel,
                    x.CreateDateTime,

                    // LAB-API-v1 r13. Kedua nama diambil di dalam proyeksi yang sama, bukan
                    // lewat pencarian per baris sesudahnya — daftar berisi 25 pesanan tidak
                    // boleh berubah menjadi 51 perjalanan ke database hanya untuk menerjemahkan
                    // dua penunjuk. Cara yang sama sudah dipakai RequestedByName pada
                    // GetDetailAsync.
                    x.ConfirmedAt,
                    ConfirmedByName = x.ConfirmedByUserId == null
                        ? null
                        : _dbContext.Users
                            .Where(u => u.Id == x.ConfirmedByUserId)
                            .Select(u => u.DisplayName ?? u.UserName ?? u.Email ?? u.UserCode)
                            .FirstOrDefault(),
                    ExaminerDoctorName = x.ExaminerDoctorId == null
                        ? null
                        : _dbContext.Set<MstDoctor>()
                            .Where(d => d.Id == x.ExaminerDoctorId)
                            .Select(d => d.FullName)
                            .FirstOrDefault()
                })
                .ToListAsync(cancellationToken);

            return baris.Select(x =>
            {
                var final = x.OrderStatus == LabOrderStatus.Completed && !x.IsCancel;

                return new LabOrderListResponse
                {
                    Id = x.Id,

                    OrderNumber = x.OrderNumber,
                    LabReportNumber = x.LabReportNumber,
                    EncounterId = x.EncounterId,
                    InpEpisodeId = x.InpEpisodeId,
                    ProcedureId = x.ProcedureId,
                    ProcedureCode = x.ProcedureCode,
                    ProcedureName = x.ProcedureName,
                    OrderStatus = x.OrderStatus.ToString(),
                    SpecimenCount = x.SpecimenCount,
                    AcceptedSpecimenCount = x.AcceptedSpecimenCount,
                    IsCancel = x.IsCancel,
                    IsResultFinal = final,
                    ResultAvailabilityNote = x.IsCancel
                        ? "Pesanan dibatalkan; tidak ada hasil."
                        : final
                            ? "Hasil sudah final."
                            : "Hasil belum final. Jangan dipakai sebagai dasar keputusan klinis.",
                    CreateDateTime = x.CreateDateTime,
                    ConfirmedAt = x.ConfirmedAt,
                    ConfirmedByName = x.ConfirmedByName,
                    ExaminerDoctorName = x.ExaminerDoctorName
                };
            }).ToList();
        }

        public async Task<LabOrderDetailResponse?> GetDetailAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            var detail = await _dbContext.LabOrders
                .AsNoTracking()
                .Where(x => x.Id == id && !x.IsDelete)
                .Select(x => new LabOrderDetailResponse
                {
                    Id = x.Id,

                    OrderNumber = x.OrderNumber,
                    LabReportNumber = x.LabReportNumber,
                    EncounterId = x.EncounterId,
                    ProcedureId = x.ProcedureId,
                    ProcedureCode = x.Procedure != null ? x.Procedure.ProcedureCode : string.Empty,
                    ProcedureName = x.Procedure != null ? x.Procedure.ProcedureName : string.Empty,
                    OrderStatus = x.OrderStatus.ToString(),
                    SpecimenCount = x.Specimens.Count(s => !s.IsDelete),
                    AcceptedSpecimenCount = x.Specimens.Count(s =>
                        !s.IsDelete && s.SpecimenStatus == LabSpecimenStatus.Accepted),
                    IsCancel = x.IsCancel,
                    CreateDateTime = x.CreateDateTime,
                    Discipline = x.Discipline != null ? x.Discipline.ToString() : null,
                    RequestedAt = x.RequestedAt,
                    RequestedByUserId = x.RequestedByUserId,
                    RequestedByName = x.RequestedByUserId == null
                        ? null
                        : _dbContext.Users
                            .Where(u => u.Id == x.RequestedByUserId)
                            .Select(u => u.DisplayName ?? u.UserName ?? u.Email ?? u.UserCode)
                            .FirstOrDefault(),
                    PlannedDate = x.PlannedDate,
                    // r50 45.3 (BE-LAB-103) — dihitung dari riwayat, bukan kolom tersimpan (33.9).
                    RescheduleCount = _dbContext.LabOrderReschedules
                        .Count(r => r.LabOrderId == x.Id && !r.IsDelete),
                    CompletedAt = x.CompletedAt,
                    StatusBeforeHold = x.StatusBeforeHold != null ? x.StatusBeforeHold.ToString() : null,
                    Version = x.Version,
                    CancelDateTime = x.CancelDateTime,
                    CancelBy = x.CancelBy == Guid.Empty ? null : x.CancelBy,
                    InstructingDoctorId = x.InstructingDoctorId,
                    InstructingDoctorName = x.InstructingDoctorId == null
                        ? null
                        : _dbContext.Set<MstDoctorForInstruction>()
                            .Where(d => d.Id == x.InstructingDoctorId)
                            .Select(d => d.FullName)
                            .FirstOrDefault(),
                    InstructionVerificationStatus = x.InstructionVerificationStatus.ToString(),
                    InstructionVerifiedAt = x.InstructionVerifiedAt,
                    InstructionVerifiedByUserId = x.InstructionVerifiedByUserId,

                    // BE-MCU-020 — dicakup paket MCU, ruas baca.
                    IsCoveredByMcuPackage = x.CoveringMcuOrderId != null,
                    CoveringMcuOrderNumber = x.CoveringMcuOrderId == null
                        ? null
                        : _dbContext.McuOrders
                            .Where(o => o.Id == x.CoveringMcuOrderId)
                            .Select(o => o.OrderNumber)
                            .FirstOrDefault(),

                    // r13 bagian 8 / r41 36.4 (BE-LAB-91, LAB-DEC-203). Jejak konfirmasi — sejak
                    // Konfirmasi pada Accepted tidak lagi memindahkan status (r40), jawaban confirm
                    // adalah satu-satunya cara layar mengetahui pesanan sudah dikonfirmasi tanpa
                    // memuat ulang daftar. Nama diturunkan lewat jalur yang sama dengan
                    // RequestedByName dan LabMonitoringService, supaya satu orang terbaca satu nama.
                    ConfirmedAt = x.ConfirmedAt,
                    ConfirmedByUserId = x.ConfirmedByUserId,
                    ConfirmedByName = x.ConfirmedByUserId == null
                        ? null
                        : _dbContext.Users
                            .Where(u => u.Id == x.ConfirmedByUserId)
                            .Select(u => u.DisplayName ?? u.UserName ?? u.Email ?? u.UserCode)
                            .FirstOrDefault(),
                    ExaminerDoctorId = x.ExaminerDoctorId,
                    ExaminerDoctorName = x.ExaminerDoctorId == null
                        ? null
                        : _dbContext.Set<MstDoctor>()
                            .Where(d => d.Id == x.ExaminerDoctorId)
                            .Select(d => d.FullName)
                            .FirstOrDefault(),

                    // r38 33.2 (BE-LAB-87, LAB-DEC-166). Sub-query ke MstPatient lewat
                    // Encounter.PatientId — jalur yang sama dengan LabMonitoringService, bukan
                    // navigation property baru.
                    PatientId = x.Encounter != null ? x.Encounter.PatientId : null,
                    PatientName = x.Encounter == null
                        ? null
                        : _dbContext.MstPatients
                            .Where(p => p.Id == x.Encounter.PatientId)
                            .Select(p => p.FullName)
                            .FirstOrDefault(),
                    MedicalRecordNumber = x.Encounter == null
                        ? null
                        : _dbContext.MstPatients
                            .Where(p => p.Id == x.Encounter.PatientId)
                            .Select(p => p.MedicalRecordNumber)
                            .FirstOrDefault(),
                    Gender = x.Encounter == null
                        ? null
                        : _dbContext.MstPatients
                            .Where(p => p.Id == x.Encounter.PatientId)
                            .Select(p => p.Gender.HasValue ? p.Gender.Value.ToString() : null)
                            .FirstOrDefault(),
                    BirthDate = x.Encounter == null
                        ? null
                        : _dbContext.MstPatients
                            .Where(p => p.Id == x.Encounter.PatientId)
                            .Select(p => p.BirthDate)
                            .FirstOrDefault(),
                    EncounterNumber = x.Encounter != null ? x.Encounter.EncounterNumber : null,
                    EncounterType = x.Encounter != null ? x.Encounter.EncounterType.ToString() : null,
                    ServiceUnitName = x.Encounter != null && x.Encounter.ServiceUnit != null
                        ? x.Encounter.ServiceUnit.ServiceUnitName
                        : null,

                    // r48 — kartu info halaman hasil v1. Sub-query/navigasi dalam proyeksi yang sama.
                    ClinicName = x.Encounter != null && x.Encounter.Clinic != null
                        ? x.Encounter.Clinic.ClinicName
                        : null,
                    RoomName = x.Encounter != null && x.Encounter.Room != null
                        ? x.Encounter.Room.RoomName
                        : null,
                    PatientClassName = x.Encounter != null && x.Encounter.PatientClass != null
                        ? x.Encounter.PatientClass.PatientClassName
                        : null,
                    PaymentType = x.Encounter != null ? x.Encounter.PaymentType.ToString() : null,
                    PayerName = _dbContext.RegPatientEncounterGuarantors
                        .Where(g => g.EncounterId == x.EncounterId && !g.IsDelete && g.IsActive)
                        .OrderByDescending(g => g.IsPrimary)
                        .ThenBy(g => g.Priority)
                        .Select(g => g.PaymentSourceNameSnapshot)
                        .FirstOrDefault(),
                    ReferringDoctorName = x.Encounter == null
                        ? null
                        : x.Encounter.Doctor != null
                            ? x.Encounter.Doctor.FullName
                            : x.Encounter.ReferralDoctor != null
                                ? x.Encounter.ReferralDoctor.DoctorName
                                : null,
                    FirstCollectedAt = _dbContext.LabSpecimens
                        .Where(s => s.LabOrderId == x.Id && !s.IsDelete && s.CollectedAt.HasValue)
                        .Min(s => s.CollectedAt),
                    FirstExaminedAt = _dbContext.LabExaminations
                        .Where(e => e.LabOrderId == x.Id && !e.IsDelete && e.ExaminedAt.HasValue)
                        .Min(e => e.ExaminedAt)
                })
                .FirstOrDefaultAsync(cancellationToken);

            // r34 29.5, r35 30.5 — label order turunan bagi disiplin yang dapat dirilis (Patologi
            // Klinik dan Mikrobiologi). Dibaca, tidak pernah disimpan, dan orderStatus tidak disentuh
            // — Completed tetap tindakan manual lewat PUT complete (LAB-DEC-154, BE-LAB-81).
            if (detail is not null &&
                Enum.TryParse<LabDiscipline>(detail.Discipline, out var disiplinDetail) &&
                LabReleasableDisciplines.Contains(disiplinDetail))
            {
                var progres = await LabOrderResultProgressRules.ReadAsync(
                    _dbContext, new[] { detail.Id }, cancellationToken);

                detail.ResultProgress = progres.TryGetValue(detail.Id, out var label) ? label.ToString() : null;
            }

            // LAB-EVD-013 butir 3 — Terima Sampling dari Daftar Pasien merencanakan wadah untuk
            // pemeriksaan yang dipesan dokter, sehingga daftar beserta penunjuk prosedurnya dibaca
            // di sini. Ruas ini sebelumnya dideklarasikan tetapi tidak pernah diisi.
            if (detail is not null)
            {
                detail.OrderedProcedures = await _dbContext.LabOrderedProcedures
                    .AsNoTracking()
                    .Where(x => x.LabOrderId == detail.Id && !x.IsDelete)
                    .OrderBy(x => x.CreateDateTime)
                    .Select(x => new LabOrderedProcedureResponse
                    {
                        ProcedureId = x.ProcedureId,
                        ProcedureCode = x.ProcedureCodeSnapshot,
                        ProcedureName = x.ProcedureNameSnapshot,
                        Urgency = x.Urgency.ToString(),
                        OrderedStatus = x.OrderedStatus.ToString()
                    })
                    .ToListAsync(cancellationToken);
            }

            // r50 45.3 (BE-LAB-103) — penanda kelayakan dan Terlewat dari potret dan rumus yang
            // sama dengan penjaga PUT reschedule (INV-67).
            if (detail is not null)
            {
                var potret = await LabRescheduleSnapshotReader.ReadAsync(
                    _dbContext, new[] { detail.Id }, cancellationToken);

                if (potret.TryGetValue(detail.Id, out var snapshot))
                {
                    var today = TodayPlannedDate();
                    var verdict = LabRescheduleEligibility.Evaluate(snapshot, today);

                    detail.CanReschedule = verdict.CanReschedule;
                    detail.RescheduleBlockReasonCode = verdict.BlockReasonCode;
                    detail.RescheduleBlockReason = verdict.BlockReason;
                    detail.IsOverdue = LabRescheduleEligibility.IsOverdue(snapshot, today);
                    detail.OverdueDays = LabRescheduleEligibility.OverdueDays(snapshot, today);
                }
            }

            // r53 48.7 (BE-LAB-118) — kejadian kritis pesanan, tuntas maupun belum; keadaan
            // diturunkan saat dibaca. Tanpa ringkasan kritis (sensitif).
            if (detail is not null)
            {
                detail.CriticalEvents = await LabCriticalEventReader.ReadByOrderAsync(
                    _dbContext, detail.Id, unresolvedOnly: false, cancellationToken);
            }

            return detail;
        }

        // =====================================================================
        // BE-LAB-91 — pilihan dokter pemeriksa bagi pengonfirmasi (r41 36.3, BR-139)
        // =====================================================================

        /// <summary>Ukuran halaman bawaan dan batas atas daftar dokter pemeriksa (<c>r41</c> 36.3).</summary>
        public const int ExaminerDoctorDefaultPageSize = 25;
        public const int ExaminerDoctorMaxPageSize = 50;
        public const int ExaminerDoctorMaxSearchLength = 100;

        /// <summary>
        /// Dokter yang boleh dipilih sebagai dokter pemeriksa: belum dihapus <b>dan</b> masih aktif.
        ///
        /// <para>
        /// <b>Satu-satunya tempat syarat ini ditulis.</b> Validasi Konfirmasi (<c>VAL-73</c>) dan
        /// daftar pilihan (<see cref="GetExaminerDoctorOptionsAsync"/>) sama-sama memakainya. Bila
        /// keduanya ditulis terpisah, suatu hari daftar menawarkan dokter yang lalu ditolak
        /// <c>422</c> — atau menyembunyikan dokter yang sebenarnya sah (<c>02-backend-architecture.md</c>
        /// 25.4).
        /// </para>
        /// </summary>
        private static readonly Expression<Func<MstDoctor, bool>> SelectableExaminerDoctor =
            x => !x.IsDelete && x.IsActive;

        /// <summary>
        /// Daftar dokter aktif yang dapat dipilih sebagai dokter pemeriksa saat Konfirmasi
        /// (<c>LAB-DEC-200</c>, <c>LAB-DEC-201</c>).
        ///
        /// <para>
        /// Tanpa penyaring dokter laboratorium, spesialisasi, disiplin, unit, maupun jadwal jaga.
        /// Proyeksi langsung ke <b>empat</b> ruas di dalam kueri — data kontak dan data pribadi
        /// <c>MstDoctor</c> tidak pernah dibaca ke memori. Baca murni: nol transaksi, nol log.
        /// </para>
        /// </summary>
        public async Task<PagedResult<LabExaminerDoctorOptionResponse>> GetExaminerDoctorOptionsAsync(
            LabExaminerDoctorOptionQuery? query,
            CancellationToken cancellationToken = default)
        {
            // Menjepit, bukan menolak: salah ketik ukuran halaman tidak layak menjadi 400.
            var pageNumber = Math.Max(query?.PageNumber ?? 1, 1);
            var pageSize = Math.Clamp(query?.PageSize ?? ExaminerDoctorDefaultPageSize, 1, ExaminerDoctorMaxPageSize);

            var search = query?.Search?.Trim();
            if (search?.Length > ExaminerDoctorMaxSearchLength)
                search = search[..ExaminerDoctorMaxSearchLength];

            var source = _dbContext.Set<MstDoctor>()
                .AsNoTracking()
                .Where(SelectableExaminerDoctor);

            if (!string.IsNullOrEmpty(search))
            {
                var pattern = $"%{search}%";

                source = source.Where(x =>
                    EF.Functions.ILike(x.FullName, pattern) ||
                    EF.Functions.ILike(x.DoctorCode, pattern) ||
                    (x.SpecialistName != null && EF.Functions.ILike(x.SpecialistName, pattern)));
            }

            var totalData = await source.CountAsync(cancellationToken);

            var items = await source
                .OrderBy(x => x.FullName)
                .ThenBy(x => x.DoctorCode)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new LabExaminerDoctorOptionResponse
                {
                    Id = x.Id,
                    DoctorCode = x.DoctorCode,
                    FullName = x.FullName,
                    SpecialistName = x.SpecialistName
                })
                .ToListAsync(cancellationToken);

            return new PagedResult<LabExaminerDoctorOptionResponse>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalData = totalData,
                TotalPage = (int)Math.Ceiling(totalData / (double)pageSize),
                Items = items
            };
        }

        // =====================================================================
        // BE-RWI-104 — pemberi instruksi dan verifikasinya
        // =====================================================================

        /// <summary>
        /// Menentukan pemberi instruksi dan status verifikasi awal pesanan baru.
        /// </summary>
        /// <remarks>
        /// <para>
        /// Pesanan tanpa perawatan rawat inap: <c>NotRequired</c>, isian pemberi instruksi diabaikan —
        /// alur poliklinik dan IGD tidak berubah (kriteria 3).
        /// </para>
        /// <para>
        /// Pesanan rawat inap oleh akun yang tertaut dokter: <c>NotRequired</c>. Oleh akun tanpa tautan
        /// dokter (perawat): pemberi instruksi wajib dipilih (<c>400</c>) dan wajib punya penugasan
        /// aktif atas pasien (<c>403</c>), lalu berstatus <c>Pending</c>.
        /// </para>
        /// </remarks>
        private async Task<(Guid? InstructingDoctorId, LabOrderInstructionVerificationStatus Status)> ResolveInstructionAsync(
            Guid encounterId,
            Guid? inpEpisodeId,
            Guid? instructingDoctorId,
            CancellationToken cancellationToken)
        {
            if (!inpEpisodeId.HasValue || inpEpisodeId.Value == Guid.Empty)
                return await ResolveInstructionIgdAsync(encounterId, instructingDoctorId, cancellationToken);

            var user = _httpContextAccessor.HttpContext?.User;
            var actorDoctorId = await _clinicalContextService.ResolveActorDoctorIdAsync(
                user, GetCurrentUserId(), cancellationToken);

            if (actorDoctorId.HasValue)
                return (null, LabOrderInstructionVerificationStatus.NotRequired);

            if (!instructingDoctorId.HasValue || instructingDoctorId.Value == Guid.Empty)
                throw new ArgumentException("Pilih dokter yang memberi instruksi.");

            var bertugas = await _clinicalContextService.IsDoctorAssignedAsync(
                inpEpisodeId.Value, instructingDoctorId.Value, DateTime.UtcNow, cancellationToken);

            if (!bertugas)
                throw new UnauthorizedAccessException("Dokter yang dipilih tidak sedang bertugas atas pasien ini.");

            return (instructingDoctorId.Value, LabOrderInstructionVerificationStatus.Pending);
        }

        private async Task<(Guid? InstructingDoctorId, LabOrderInstructionVerificationStatus Status)> ResolveInstructionIgdAsync(
            Guid encounterId,
            Guid? instructingDoctorId,
            CancellationToken cancellationToken)
        {
            var kunjunganIgdId = await _emergencyDoctorAssignmentService.AmbilKunjunganUntukEncounterAsync(
                encounterId, cancellationToken);

            if (!kunjunganIgdId.HasValue)
                return (null, LabOrderInstructionVerificationStatus.NotRequired);

            var actorDoctorId = await _clinicalContextService.ResolveActorDoctorIdAsync(
                _httpContextAccessor.HttpContext?.User, GetCurrentUserId(), cancellationToken);

            if (actorDoctorId.HasValue)
                return (null, LabOrderInstructionVerificationStatus.NotRequired);

            if (!instructingDoctorId.HasValue || instructingDoctorId.Value == Guid.Empty)
                throw new ArgumentException("Pilih dokter yang memberi instruksi.");

            var sah = await _emergencyDoctorAssignmentService.ApakahDokterPemberiInstruksiSahAsync(
                kunjunganIgdId.Value, instructingDoctorId.Value, cancellationToken);

            if (!sah)
                throw new UnauthorizedAccessException("Dokter yang dipilih tidak sedang bertugas atas pasien ini.");

            return (instructingDoctorId.Value, LabOrderInstructionVerificationStatus.Pending);
        }

        /// <summary>
        /// Dokter pemberi instruksi memverifikasi pesanan laboratorium yang dibuat perawat —
        /// <c>BE-RWI-104</c>, <c>VAL-DOK-50</c>, <c>VAL-DOK-50a</c>.
        /// </summary>
        /// <remarks>
        /// Verifikasi hanya menyentuh kolom verifikasi dan token konkurensi; penginput, pemeriksaan,
        /// dan status pesanan tidak berubah. Tidak bergantung status pesanan, dan pemberi instruksi
        /// yang penugasannya sudah berakhir tetap boleh memverifikasi.
        /// Melempar <see cref="KeyNotFoundException"/> (404), <see cref="UnauthorizedAccessException"/>
        /// (403), atau <see cref="InvalidOperationException"/> (409).
        /// </remarks>
        public async Task<LabOrderDetailResponse> VerifyInstructionAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            var entity = await _dbContext.LabOrders
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete, cancellationToken);

            if (entity == null)
                throw new KeyNotFoundException("Order laboratorium tidak ditemukan.");

            if (!entity.InstructingDoctorId.HasValue)
                throw new InvalidOperationException("Pesanan ini sudah diverifikasi atau tidak memerlukan verifikasi.");

            var actorUserId = GetCurrentUserId();
            var actorDoctorId = await _clinicalContextService.ResolveActorDoctorIdAsync(
                _httpContextAccessor.HttpContext?.User, actorUserId, cancellationToken);

            if (!actorDoctorId.HasValue || actorDoctorId.Value != entity.InstructingDoctorId.Value)
                throw new UnauthorizedAccessException("Hanya dokter pemberi instruksi yang dapat memverifikasi pesanan ini.");

            if (entity.InstructionVerificationStatus != LabOrderInstructionVerificationStatus.Pending)
                throw new InvalidOperationException("Pesanan ini sudah diverifikasi atau tidak memerlukan verifikasi.");

            var now = DateTime.UtcNow;
            entity.InstructionVerificationStatus = LabOrderInstructionVerificationStatus.Verified;
            entity.InstructionVerifiedAt = now;
            entity.InstructionVerifiedByUserId = actorUserId;
            entity.Version++;
            entity.UpdateDateTime = now;
            entity.UpdateBy = actorUserId;

            try
            {
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new InvalidOperationException("Pesanan ini baru saja diubah petugas lain. Muat ulang lalu coba lagi.");
            }

            await _loggerService.InfoAsync(
                LogCategory,
                "LabOrder.VerifyInstruction",
                "Dokter pemberi instruksi memverifikasi order laboratorium.",
                new { entity.Id, entity.InpEpisodeId, entity.InstructingDoctorId, entity.RequestedByUserId, VerifiedBy = actorUserId });

            return (await GetDetailAsync(entity.Id, cancellationToken))!;
        }

        /// <summary>
        /// Pesanan laboratorium yang menunggu verifikasi dokter login — <c>BE-RWI-104</c>.
        /// </summary>
        /// <remarks>
        /// Dokter diambil dari akun login. Akun tanpa tautan dokter melempar
        /// <see cref="UnauthorizedAccessException"/> (403) alih-alih daftar kosong.
        /// </remarks>
        public async Task<PagedResult<LabOrderInstructionVerificationItemResponse>> GetInstructionVerificationWorklistAsync(
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken = default)
        {
            var doctorId = await _clinicalContextService.ResolveActorDoctorIdAsync(
                _httpContextAccessor.HttpContext?.User, GetCurrentUserId(), cancellationToken);

            if (!doctorId.HasValue)
                throw new UnauthorizedAccessException(InpatientClinicalContextService.PenolakanBukanDokter);

            if (pageNumber <= 0) pageNumber = 1;
            if (pageSize <= 0) pageSize = 25;
            if (pageSize > 100) pageSize = 100;

            var query = _dbContext.LabOrders
                .AsNoTracking()
                .Where(x => !x.IsDelete &&
                            x.InstructingDoctorId == doctorId.Value &&
                            x.InstructionVerificationStatus == LabOrderInstructionVerificationStatus.Pending);

            var totalData = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderBy(x => x.RequestedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new LabOrderInstructionVerificationItemResponse
                {
                    OrderId = x.Id,
                    EncounterId = x.EncounterId,
                    InpEpisodeId = x.InpEpisodeId,
                    EpisodeNumber = _dbContext.Set<InpEpisode>()
                        .Where(e => e.Id == x.InpEpisodeId)
                        .Select(e => e.EpisodeNumber)
                        .FirstOrDefault(),
                    PatientName = x.Encounter != null && x.Encounter.Patient != null ? x.Encounter.Patient.FullName : string.Empty,
                    MedicalRecordNumber = x.Encounter != null && x.Encounter.Patient != null ? x.Encounter.Patient.MedicalRecordNumber : string.Empty,
                    ProcedureId = x.ProcedureId,
                    ProcedureName = x.Procedure != null ? x.Procedure.ProcedureName : string.Empty,
                    OrderStatus = x.OrderStatus.ToString(),
                    RequestedAt = x.RequestedAt,
                    RequestedByUserId = x.RequestedByUserId,
                    RequestedByName = x.RequestedByUserId == null
                        ? null
                        : _dbContext.Users
                            .Where(u => u.Id == x.RequestedByUserId)
                            .Select(u => u.DisplayName ?? u.UserName ?? u.Email ?? u.UserCode)
                            .FirstOrDefault(),
                    InstructionVerificationStatus = x.InstructionVerificationStatus.ToString()
                })
                .ToListAsync(cancellationToken);

            return new PagedResult<LabOrderInstructionVerificationItemResponse>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalData = totalData,
                TotalPage = (int)Math.Ceiling(totalData / (double)pageSize),
                Items = items
            };
        }

        public async Task<LabOrderDetailResponse> CreateAsync(
            CreateLabOrderRequest request,
            CancellationToken cancellationToken = default)
        {
            if (request.EncounterId == Guid.Empty)
                throw new ArgumentException("EncounterId wajib diisi.");

            if (request.ProcedureId == Guid.Empty)
                throw new ArgumentException("ProcedureId wajib diisi.");

            // BE-LAB-101 / VAL-166: diperiksa sebelum apa pun dibaca atau ditulis.
            var plannedDate = ResolvePlannedDate(request.PlannedDate);

            // LAB-DEC-025: hanya tiga disiplin yang ada. Angka di luar ketiganya ditolak di
            // sini, bukan disimpan diam-diam sebagai nilai enum yang tidak berarti apa pun.
            if (request.Discipline.HasValue && !Enum.IsDefined(request.Discipline.Value))
                throw new ArgumentException("Disiplin laboratorium tidak dikenal.");

            var encounterExists = await _dbContext.Set<RegPatientEncounter>()
                .AsNoTracking()
                .AnyAsync(x => x.Id == request.EncounterId && !x.IsDelete, cancellationToken);

            if (!encounterExists)
                throw new KeyNotFoundException("Encounter tidak ditemukan.");

            // BE-RWI-052 kriteria 1, VAL-DOK-22. Penanda perawatan boleh kosong - pesanan
            // poliklinik dan IGD memang tidak punya perawatan rawat inap. Yang dijaga adalah
            // KECOCOKANNYA ketika penandanya dikirim: pesanan perawatan A tidak boleh diproses
            // sebagai milik perawatan B.
            if (request.InpEpisodeId.HasValue && request.InpEpisodeId.Value != Guid.Empty)
            {
                var episodeCocok = await _dbContext.Set<InpEpisode>()
                    .AsNoTracking()
                    .AnyAsync(x => x.Id == request.InpEpisodeId.Value
                                   && x.EncounterId == request.EncounterId
                                   && !x.IsDelete,
                              cancellationToken);

                if (!episodeCocok)
                    throw new ArgumentException("Pesanan ini tidak cocok dengan perawatan pasien.");
            }

            // BE-RWI-104 / FR-DOK-106, VAL-DOK-46, VAL-DOK-47. Hanya pesanan rawat inap yang
            // dibaca; pesanan poliklinik dan IGD melewati blok ini tanpa perubahan apa pun.
            var instruksi = await ResolveInstructionAsync(request.EncounterId, request.InpEpisodeId, request.InstructingDoctorId, cancellationToken);

            var procedure = await _dbContext.Set<MstProcedure>()
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.Id == request.ProcedureId &&
                    x.IsLaboratory &&
                    x.IsActive &&
                    !x.IsDelete,
                    cancellationToken);

            if (procedure == null)
                throw new ArgumentException("Procedure tidak ditemukan, tidak aktif, atau bukan procedure laboratorium.");

            var now = DateTime.UtcNow;
            var actorUserId = GetCurrentUserId();

            // LAB-DEC-072. Transaksi eksplisit dibuka SEBELUM nomor dialokasikan, dan itu
            // menentukan apakah kuncinya berarti sama sekali: `pg_advisory_xact_lock` dilepas
            // ketika transaksi berakhir, sehingga alokasi di luar transaksi memperoleh dan
            // melepas kuncinya seketika dan tidak menjaga apa pun.
            await using var transaction =
                await _dbContext.Database.BeginTransactionAsync(cancellationToken);

            var orderNumber = await _labOrderNumberService.AllocateOneAsync(cancellationToken);

            // Endpoint pembuatan yang sudah ada sejak sebelum RJ-BIL-BE-003 berarti "pesanan
            // dikirim ke laboratorium", sehingga status awalnya Requested dan bukan Draft.
            // Mengubah artinya menjadi Draft akan mengubah perilaku endpoint lama tanpa manfaat.
            var entity = new LabOrder
            {
                OrderNumber = orderNumber,
                EncounterId = request.EncounterId,
                // BE-RWI-052. Konteks perawatan distempel saat pesanan lahir, sehingga
                // pembacaan per perawatan menjadi pemeriksaan satu kolom.
                InpEpisodeId = request.InpEpisodeId,
                ProcedureId = request.ProcedureId,
                // Disiplin hanya boleh ditetapkan di sini. Setelah baris ini tersimpan, EF
                // menolak setiap upaya mengubahnya (INV-21).
                //
                // BE-LAB-29: bila permintaan tidak membawa disiplin, ia DITURUNKAN dari
                // penggolongan katalog. Sebelumnya ruas ini disalin apa adanya, dan karena
                // ruasnya tidak wajib, setiap pesanan yang dibuat tanpa memilihnya tersimpan
                // berdisiplin kosong — lalu HILANG dari ketiga layar Pemeriksaan, yang menyaring
                // tepat atas kolom ini. Pasiennya tersimpan dengan benar tetapi tidak muncul di
                // layar yang justru dipakai petugas mengerjakannya.
                //
                // AC-83 menjanjikan hal ini sejak LAB-DEC-048, tetapi janji itu selama ini hanya
                // ditegakkan layar. Pemanggil lain mana pun masih dapat menembusnya, dan memang
                // sudah terjadi.
                //
                // Nilai yang DIKIRIM pemanggil tetap dihormati apa adanya — penurunan ini
                // mengisi yang kosong, bukan menimpa yang terisi. Katalog yang belum digolongkan
                // tetap menghasilkan pesanan tanpa disiplin, dan itu sah (AC-85).
                Discipline = request.Discipline ?? procedure.LabDiscipline,
                OrderStatus = LabOrderStatus.Requested,
                RequestedAt = now,
                PlannedDate = plannedDate,
                RequestedByUserId = actorUserId,
                InstructingDoctorId = instruksi.InstructingDoctorId,
                InstructionVerificationStatus = instruksi.Status,
                CreateDateTime = now,
                CreateBy = actorUserId
            };

            // LAB-DEC-117. Nomor cetak dialokasikan SESUDAH disiplinnya diketahui — ia per
            // disiplin per tahun, sehingga urutannya mustahil ditentukan sebelum itu.
            //
            // Pesanan berdisiplin KOSONG nol memperoleh nomor cetak, dan itu sah (AC-85):
            // lembar hasilnya pun belum dapat dicetak sebelum disiplinnya diketahui.
            if (entity.Discipline.HasValue)
            {
                entity.LabReportNumber = await _labReportNumberService.AllocateOneAsync(
                    entity.Discipline.Value, now.Year, cancellationToken);
            }

            _dbContext.LabOrders.Add(entity);

            _labSpecimenService.AppendHistory(
                entity,
                specimen: null,
                LabTransitionScope.LabOrder,
                "Order.Request",
                fromStatus: null,
                LabOrderStatus.Requested.ToString(),
                reasonCode: null,
                reasonNote: null,
                actorUserId,
                now);

            await _dbContext.SaveChangesAsync(cancellationToken);

            // Kunci alokasi baru benar-benar dilepas di sini. Commit ditempatkan sesudah
            // SaveChangesAsync dan SEBELUM pencatatan log, supaya kegagalan menulis log tidak
            // membatalkan pesanan yang sudah sah tersimpan.
            await transaction.CommitAsync(cancellationToken);

            if (entity.InpEpisodeId.HasValue && entity.InpEpisodeId.Value != Guid.Empty)
            {
                try
                {
                    var factRequest = new ClinicalMilestoneFactRequest
                    {
                        SourceContext = BillingSourceContract.LaboratorySourceContext,
                        SourceAggregateId = entity.Id,
                        SourceItemId = entity.ProcedureId,
                        EffectType = BillingSourceContract.LaboratoryChargeEffectType,
                        EncounterId = entity.EncounterId,
                        OccurredAt = now,
                        Quantity = 1m,
                        Unit = "Pemeriksaan",
                        TariffSnapshot = JsonSerializer.Serialize(new
                        {
                            source = "LaboratorySnapshot",
                            procedureCode = procedure.ProcedureCode,
                            procedureName = procedure.ProcedureName
                        }),
                        RuleSnapshot = JsonSerializer.Serialize(new
                        {
                            milestone = "OrderRequested",
                            orderNumber = entity.OrderNumber,
                            procedureId = entity.ProcedureId
                        })
                    };
                    await _clinicalMilestoneFactProducer.EmitChargeEligibilityAsync(factRequest, actorUserId, cancellationToken);
                }
                catch (Exception ex)
                {
                    await _loggerService.ErrorAsync(LogCategory, "LabOrder.EmitChargeEligibility", "Gagal menerbitkan tagihan lab rawat inap", ex);
                }
            }

            await _loggerService.InfoAsync(
                LogCategory,
                "LabOrder.Create",
                "Membuat order laboratorium.",
                new
                {
                    entity.Id,
                    entity.OrderNumber,
                    entity.EncounterId,
                    entity.ProcedureId,
                    Discipline = entity.Discipline?.ToString(),
                    ActorUserId = actorUserId
                });

            return MapDetailResponse(entity, procedure, await ResolveUserNameAsync(entity.RequestedByUserId, cancellationToken));
        }

        /// <summary>
        /// Memesan beberapa pemeriksaan sekaligus, dipecah menjadi <b>satu pesanan per disiplin</b>
        /// (<c>LAB-DEC-055</c>, <c>LAB-DEC-056</c>).
        ///
        /// <b>Kenapa dipecah, bukan satu pesanan lintas disiplin.</b>
        /// <see cref="LabOrder.Discipline"/> adalah satu nilai dan terkunci setelah pesanan
        /// dibuat (<c>INV-21</c>); ketiga layar Pemeriksaan menyaring tepat atas kolom itu; dan
        /// <c>VAL-46</c> sudah menolak pemeriksaan yang disiplinnya tidak cocok. Memindahkan
        /// disiplin ke baris pemeriksaan berarti membongkar ketiganya sekaligus. Pemecahan
        /// mencapai hasil yang sama — setiap pemeriksaan muncul di menu yang benar — tanpa
        /// menyentuh satu pun invariant yang sudah berjalan.
        ///
        /// <b>Satu transaksi.</b> Seluruh pemeriksaan divalidasi <b>sebelum</b> satu baris pun
        /// ditambahkan, dan seluruh pesanan beserta permintaannya disimpan lewat satu
        /// <c>SaveChangesAsync</c>. Satu pemeriksaan ditolak berarti nol pesanan terbentuk —
        /// pemesanan yang gagal separuh akan meninggalkan pasien dengan satu disiplin terpesan
        /// dan satu disiplin hilang, dan hilangnya tidak terlihat sampai hasil yang ditunggu
        /// tidak pernah keluar.
        ///
        /// <b>Endpoint lama tidak disentuh.</b> <see cref="CreateAsync"/> tetap menerima satu
        /// procedure dan tetap mengembalikan satu pesanan (<c>AC-88</c>).
        /// </summary>
        public Task<List<LabOrderDetailResponse>> CreateByExaminationsAsync(
            CreateLabOrderByExaminationsRequest request,
            CancellationToken cancellationToken = default) =>
            CreateByExaminationsCoreAsync(request, coverage: null, cancellationToken);

        /// <summary>
        /// Jalur internal MCU (<c>BE-MCU-020</c>, <c>INT-MCU-05</c>, <c>MCU-COORD-002</c>): pesanan per
        /// disiplin seperti <see cref="CreateByExaminationsAsync"/>, bertanda paket
        /// (<c>CoveringMcuOrderId</c>) dan berdokter pemberi instruksi = dokter MCU, verifikasi
        /// instruksi <c>NotRequired</c>.
        /// </summary>
        /// <remarks>
        /// Sengaja <c>internal</c> dan tidak terhubung ke endpoint mana pun: tanda paket hanya boleh
        /// ditulis MCU (kriteria <c>BE-MCU-003</c>). Bila pemanggil sudah membuka transaksi
        /// (<i>Mulai pemeriksaan</i>), pesanan ikut di dalamnya.
        /// </remarks>
        internal Task<List<LabOrderDetailResponse>> CreateForMcuAsync(
            CreateLabOrderByExaminationsRequest request,
            Guid coveringMcuOrderId,
            Guid mcuDoctorId,
            CancellationToken cancellationToken = default) =>
            CreateByExaminationsCoreAsync(request, new McuCoverage(coveringMcuOrderId, mcuDoctorId), cancellationToken);

        /// <summary>
        /// Memindah dokter penanggung jawab pesanan paket MCU yang masih terbuka ke dokter MCU pengganti
        /// (<c>BE-MCU-032</c>, <c>MCU-DEC-040</c>, <c>INT-MCU-06</c> baris ganti dokter). Dokter pengganti sejak itu
        /// menerima nilai kritis pesanan tersebut; pesanan yang sudah selesai atau batal tetap atas nama dokter lama.
        /// </summary>
        /// <remarks>Sengaja <c>internal</c>, hanya dipanggil MCU. Ikut transaksi pemanggil; tiap pesanan mencatat riwayat beralasan.</remarks>
        internal async Task<int> ReassignMcuDoctorAsync(
            Guid coveringMcuOrderId,
            Guid newDoctorId,
            string reason,
            CancellationToken cancellationToken = default)
        {
            var orders = await _dbContext.LabOrders
                .Where(x => x.CoveringMcuOrderId == coveringMcuOrderId && !x.IsDelete && !x.IsCancel
                    && x.OrderStatus != LabOrderStatus.Completed && x.OrderStatus != LabOrderStatus.Cancelled
                    && x.InstructingDoctorId != newDoctorId)
                .ToListAsync(cancellationToken);
            if (orders.Count == 0)
                return 0;

            var now = DateTime.UtcNow;
            var actorUserId = GetCurrentUserId();
            foreach (var entity in orders)
            {
                entity.InstructingDoctorId = newDoctorId;
                entity.UpdateDateTime = now;
                entity.UpdateBy = actorUserId;
                entity.Version++;

                _labSpecimenService.AppendHistory(
                    entity,
                    specimen: null,
                    LabTransitionScope.LabOrder,
                    "Order.ReassignMcuDoctor",
                    entity.OrderStatus.ToString(),
                    entity.OrderStatus.ToString(),
                    reasonCode: null,
                    reasonNote: reason,
                    actorUserId,
                    now);
            }

            await SaveWithConcurrencyGuardAsync(cancellationToken);
            return orders.Count;
        }

        /// <summary>Tanda paket MCU untuk pesanan yang dibuat jalur internal MCU.</summary>
        internal sealed record McuCoverage(Guid CoveringMcuOrderId, Guid McuDoctorId);

        private async Task<List<LabOrderDetailResponse>> CreateByExaminationsCoreAsync(
            CreateLabOrderByExaminationsRequest request,
            McuCoverage? coverage,
            CancellationToken cancellationToken)
        {
            if (request.EncounterId == Guid.Empty)
                throw new ArgumentException("EncounterId wajib diisi.");

            // MCU-DEC-006: order MCU tidak pernah menumpang perawatan rawat inap.
            if (coverage != null && request.InpEpisodeId.HasValue && request.InpEpisodeId.Value != Guid.Empty)
                throw new ArgumentException("Pesanan paket MCU tidak boleh menumpang perawatan rawat inap.");

            // BE-LAB-101 / VAL-166: satu tanggal rencana bagi setiap pesanan hasil pemecahan,
            // diperiksa sebelum nomor dialokasikan maupun pesanan apa pun ditulis.
            var plannedDate = ResolvePlannedDate(request.PlannedDate);

            var procedureIds = request.Examinations?
                .Where(x => x != Guid.Empty)
                .ToList() ?? new List<Guid>();

            // VAL-64.
            if (procedureIds.Count == 0)
                throw new LabOrderValidationException("Pilih sekurang-kurangnya satu pemeriksaan.");

            // VAL-65. Pesannya menyebut duplo karena tanpa itu petugas yang benar-benar perlu
            // mengerjakan satu pemeriksaan dua kali akan mencoba memilihnya dua kali, ditolak,
            // lalu tidak tahu harus berbuat apa.
            if (procedureIds.Count != procedureIds.Distinct().Count())
            {
                throw new LabOrderValidationException(
                    "Pemeriksaan yang sama tidak boleh dipilih dua kali. " +
                    "Untuk pengerjaan ganda, tandai duplo saat mencatat wadah.");
            }

            var encounter = await _dbContext.Set<RegPatientEncounter>()
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == request.EncounterId && !x.IsDelete, cancellationToken);

            if (encounter == null)
                throw new KeyNotFoundException("Encounter tidak ditemukan.");

            // VAL-67.
            if (encounter.EncounterStatus is EncounterStatus.Completed
                or EncounterStatus.Cancelled
                or EncounterStatus.NoShow)
            {
                throw new LabOrderValidationException(
                    "Kunjungan ini sudah selesai, pemeriksaan baru tidak dapat dipesankan.");
            }

            // BE-RWI-052, VAL-DOK-22 — penjagaan yang sama persis dengan CreateAsync.
            if (request.InpEpisodeId.HasValue && request.InpEpisodeId.Value != Guid.Empty)
            {
                var episodeCocok = await _dbContext.Set<InpEpisode>()
                    .AsNoTracking()
                    .AnyAsync(x => x.Id == request.InpEpisodeId.Value
                                   && x.EncounterId == request.EncounterId
                                   && !x.IsDelete,
                              cancellationToken);

                if (!episodeCocok)
                    throw new ArgumentException("Pesanan ini tidak cocok dengan perawatan pasien.");
            }

            var procedures = await _dbContext.Set<MstProcedure>()
                .AsNoTracking()
                .Where(x =>
                    procedureIds.Contains(x.Id) &&
                    x.IsLaboratory &&
                    x.IsActive &&
                    !x.IsDelete)
                .ToListAsync(cancellationToken);

            // VAL-66.
            if (procedures.Count != procedureIds.Count)
            {
                throw new LabOrderValidationException(
                    "Ada pemeriksaan yang tidak dapat dipesan. Periksa kembali pilihan Anda.");
            }

            var cito = new HashSet<Guid>(request.CitoExaminations ?? new List<Guid>());
            var now = DateTime.UtcNow;
            var actorUserId = GetCurrentUserId();

            // Urutan pilihan pemanggil dipertahankan di dalam setiap kelompok, supaya pemeriksaan
            // pertama yang menjadi penunjuk wakil pesanan bukan hasil pengurutan yang sewenang.
            var berurutan = procedureIds
                .Select(id => procedures.First(p => p.Id == id))
                .ToList();

            // Kelompok tanpa disiplin diletakkan paling akhir. Ia tetap dibentuk — AC-85
            // menyatakan pemeriksaan yang belum digolongkan tetap sah dipesan, dan pesanannya
            // memang tidak akan muncul di ketiga layar Pemeriksaan sampai katalognya dirawat.
            var kelompok = berurutan
                .GroupBy(x => x.LabDiscipline)
                .OrderBy(g => g.Key.HasValue ? (int)g.Key.Value : int.MaxValue)
                .ToList();

            var terbentuk = new List<(LabOrder Order, MstProcedure Wakil)>();

            // LAB-DEC-072. Transaksi eksplisit, sebab yang sama dengan CreateAsync: kunci
            // alokasi hanya berarti di dalamnya. BE-MCU-020: bila pemanggil (MCU) sudah membuka
            // transaksi, pesanan ikut di dalamnya dan commit milik pemanggil.
            await using var transaction = _dbContext.Database.CurrentTransaction == null
                ? await _dbContext.Database.BeginTransactionAsync(cancellationToken)
                : null;

            // Seluruh nomor diambil SEKALIGUS, bukan satu per satu di dalam perulangan.
            //
            // Entity yang belum tersimpan tidak terlihat oleh kueri SQL mentah, sehingga alokasi
            // per pesanan di dalam transaksi yang sama akan mengembalikan NOMOR YANG SAMA
            // BERULANG KALI — lalu ditolak index unik, dan seluruh permintaan gagal. Kegagalannya
            // hanya muncul ketika seorang pasien memesan pemeriksaan lintas disiplin, bukan pada
            // pemakaian biasa, sehingga ia mudah lolos dari pengujian yang memesan satu disiplin.
            var orderNumbers = await _labOrderNumberService.AllocateAsync(
                kelompok.Count, cancellationToken);

            var nomorKe = 0;

            foreach (var g in kelompok)
            {
                var wakil = g.First();

                var entity = new LabOrder
                {
                    OrderNumber = orderNumbers[nomorKe++],
                    EncounterId = request.EncounterId,
                    InpEpisodeId = request.InpEpisodeId,
                    // Penunjuk wakil, bukan satu-satunya pemeriksaan pesanan ini. Kolomnya tidak
                    // dapat dikosongkan tanpa mengubah endpoint lama, dan pembaca yang sudah ada
                    // tetap memperoleh nilai yang masuk akal.
                    ProcedureId = wakil.Id,
                    Discipline = g.Key,
                    OrderStatus = LabOrderStatus.Requested,
                    RequestedAt = now,
                    PlannedDate = plannedDate,
                    RequestedByUserId = actorUserId,
                    // BE-MCU-020: tanda paket dan dokter MCU sebagai pemberi instruksi (penerima
                    // nilai kritis). Verifikasi instruksi tetap NotRequired (bawaan).
                    CoveringMcuOrderId = coverage?.CoveringMcuOrderId,
                    InstructingDoctorId = coverage?.McuDoctorId,
                    CreateDateTime = now,
                    CreateBy = actorUserId
                };

                // LAB-DEC-117. Satu panggilan per kelompok sudah cukup DAN aman, berbeda dari
                // nomor order di atas: kelompoknya dibentuk PER DISIPLIN, sehingga setiap
                // iterasi menyentuh penghitung yang berbeda. Yang menjebak pada nomor order
                // adalah penghitung tunggal yang dibaca berulang di dalam satu transaksi.
                if (entity.Discipline.HasValue)
                {
                    entity.LabReportNumber = await _labReportNumberService.AllocateOneAsync(
                        entity.Discipline.Value, now.Year, cancellationToken);
                }

                _dbContext.LabOrders.Add(entity);

                _labSpecimenService.AppendHistory(
                    entity,
                    specimen: null,
                    LabTransitionScope.LabOrder,
                    "Order.Request",
                    fromStatus: null,
                    LabOrderStatus.Requested.ToString(),
                    reasonCode: null,
                    reasonNote: null,
                    actorUserId,
                    now);

                foreach (var procedure in g)
                {
                    _dbContext.LabOrderedProcedures.Add(new LabOrderedProcedure
                    {
                        LabOrderId = entity.Id,
                        ProcedureId = procedure.Id,
                        ProcedureCodeSnapshot = procedure.ProcedureCode,
                        ProcedureNameSnapshot = procedure.ProcedureName,
                        DisciplineSnapshot = procedure.LabDiscipline,
                        Urgency = cito.Contains(procedure.Id)
                            ? LabExaminationUrgency.Cito
                            : LabExaminationUrgency.Routine,
                        OrderedStatus = LabOrderedProcedureStatus.Ordered,
                        CreateDateTime = now,
                        CreateBy = actorUserId
                    });
                }

                terbentuk.Add((entity, wakil));
            }

            // Satu penyimpanan untuk seluruhnya. EF membungkusnya dalam satu transaksi, sehingga
            // kegagalan di tengah tidak meninggalkan sebagian pesanan.
            await _dbContext.SaveChangesAsync(cancellationToken);

            if (transaction != null)
                await transaction.CommitAsync(cancellationToken);

            if (request.InpEpisodeId.HasValue && request.InpEpisodeId.Value != Guid.Empty)
            {
                foreach (var (orderEntity, _) in terbentuk)
                {
                    var orderedProcs = await _dbContext.LabOrderedProcedures.AsNoTracking()
                        .Where(x => x.LabOrderId == orderEntity.Id && !x.IsDelete)
                        .ToListAsync(cancellationToken);

                    foreach (var op in orderedProcs)
                    {
                        try
                        {
                            var factRequest = new ClinicalMilestoneFactRequest
                            {
                                SourceContext = BillingSourceContract.LaboratorySourceContext,
                                SourceAggregateId = orderEntity.Id,
                                SourceItemId = op.ProcedureId,
                                EffectType = BillingSourceContract.LaboratoryChargeEffectType,
                                EncounterId = orderEntity.EncounterId,
                                OccurredAt = now,
                                Quantity = 1m,
                                Unit = "Pemeriksaan",
                                TariffSnapshot = JsonSerializer.Serialize(new
                                {
                                    source = "LaboratorySnapshot",
                                    procedureCode = op.ProcedureCodeSnapshot,
                                    procedureName = op.ProcedureNameSnapshot
                                }),
                                RuleSnapshot = JsonSerializer.Serialize(new
                                {
                                    milestone = "OrderRequested",
                                    orderNumber = orderEntity.OrderNumber,
                                    procedureId = op.ProcedureId
                                })
                            };
                            await _clinicalMilestoneFactProducer.EmitChargeEligibilityAsync(factRequest, actorUserId, cancellationToken);
                        }
                        catch (Exception ex)
                        {
                            await _loggerService.ErrorAsync(LogCategory, "LabOrder.EmitChargeEligibility", "Gagal menerbitkan tagihan lab rawat inap by-examinations", ex);
                        }
                    }
                }
            }

            await _loggerService.InfoAsync(
                LogCategory,
                "LabOrder.CreateByExaminations",
                "Membuat pesanan laboratorium dari daftar pemeriksaan.",
                new
                {
                    request.EncounterId,
                    ExaminationCount = berurutan.Count,
                    OrderCount = terbentuk.Count,
                    Disciplines = terbentuk.Select(x => x.Order.Discipline?.ToString() ?? "TanpaDisiplin").ToList(),
                    ActorUserId = actorUserId
                });

            var namaPemesan = await ResolveUserNameAsync(actorUserId, cancellationToken);

            return terbentuk
                .Select(x => MapDetailResponse(x.Order, x.Wakil, namaPemesan))
                .ToList();
        }

        /// <summary>
        /// Mengonfirmasi pesanan laboratorium beserta dokter pemeriksanya
        /// (<c>LAB-DEC-061</c>, <c>LAB-STATE-v1</c> <c>r3</c> bagian 1a, <c>AC-94</c>,
        /// <c>AC-95</c>).
        ///
        /// <para>
        /// <b>Konfirmator dan waktunya diturunkan di sini, tidak pernah dari badan permintaan.</b>
        /// Nama konfirmator adalah pertanyaan audit: siapa yang menyatakan pesanan ini siap
        /// dikerjakan. Ruas yang boleh dikirim pemanggil adalah ruas yang boleh dipalsukan
        /// pemanggil, dan ini bukan salah satunya.
        /// </para>
        ///
        /// <para>
        /// <b>Jalur lama tidak disentuh.</b> Konfirmasi tidak diwajibkan sebelum wadah layak:
        /// pesanan yang tidak pernah dikonfirmasi tetap berpindah <c>Requested</c> ke
        /// <c>Accepted</c> ketika wadah pertamanya dinyatakan layak. Yang mewajibkannya adalah
        /// Proses Pemeriksaan (<c>VAL-151</c>, <c>LAB-DEC-194</c>).
        /// </para>
        ///
        /// <para>
        /// <b>Urutan v1 (<c>LAB-DEC-193</c>, <c>LAB-DEC-195</c>, <c>LAB-STATE-v1</c> <c>r8</c>).</b>
        /// Konfirmasi juga sah pada <c>Accepted</c> yang belum pernah dikonfirmasi — sampel diterima
        /// dulu, baru dikonfirmasi. Di sana status <b>tidak berpindah</b>: status tidak pernah
        /// mundur ke <c>Confirmed</c>; yang tercatat hanya konfirmator, waktu, dan dokter pemeriksa.
        /// </para>
        /// </summary>
        public async Task<LabOrderDetailResponse> ConfirmAsync(
            Guid id,
            ConfirmLabOrderRequest request,
            CancellationToken cancellationToken = default)
        {
            var entity = await LoadTrackedAsync(id, cancellationToken);

            // VAL-70 diperiksa lebih dulu daripada VAL-71, dan urutannya bermakna. Pesanan yang
            // sudah dikonfirmasi lalu berpindah ke Accepted memenuhi kedua syarat sekaligus;
            // yang benar dibaca petugas adalah "sudah dikonfirmasi", bukan "sudah melewati
            // tahap konfirmasi". Jejaknya dibaca dari ConfirmedAt, bukan dari statusnya saja,
            // supaya pesanan yang sudah melaju tetap terbaca pernah dikonfirmasi.
            if (entity.OrderStatus == LabOrderStatus.Confirmed || entity.ConfirmedAt != null)
                throw new LabOrderConflictException("Pesanan ini sudah dikonfirmasi.");

            // VAL-71 (r17): Requested atau Accepted. Selain keduanya — termasuk InProcess yang belum
            // pernah dikonfirmasi — pesanan sudah melewati tahap konfirmasi (LAB-DEC-196).
            if (entity.OrderStatus is not (LabOrderStatus.Requested or LabOrderStatus.Accepted))
                throw new LabOrderConflictException("Pesanan ini sudah melewati tahap konfirmasi.");

            // VAL-72.
            if (request == null || request.ExaminerDoctorId == Guid.Empty)
                throw new LabOrderValidationException("Pilih dokter pemeriksa terlebih dahulu.");

            // VAL-73. Dokter yang sudah dihapus maupun yang sudah tidak aktif sama-sama ditolak:
            // keduanya berarti tidak ada orang yang dapat dimintai pertanggungjawaban atas
            // pemeriksaan ini.
            var examinerIsSelectable = await _dbContext.Set<MstDoctor>()
                .AsNoTracking()
                .Where(SelectableExaminerDoctor)
                .AnyAsync(x => x.Id == request.ExaminerDoctorId, cancellationToken);

            if (!examinerIsSelectable)
                throw new LabOrderValidationException("Dokter pemeriksa tidak ditemukan atau tidak aktif.");

            var now = DateTime.UtcNow;
            var actorUserId = GetCurrentUserId();
            var fromStatus = entity.OrderStatus;

            // LAB-DEC-195: hanya Requested yang berpindah ke Confirmed. Accepted tetap Accepted;
            // riwayatnya tercatat Accepted -> Accepted supaya konfirmasi terlambat tetap terbaca.
            var toStatus = fromStatus == LabOrderStatus.Requested
                ? LabOrderStatus.Confirmed
                : fromStatus;

            entity.OrderStatus = toStatus;
            entity.ConfirmedByUserId = actorUserId;
            entity.ConfirmedAt = now;
            entity.ExaminerDoctorId = request.ExaminerDoctorId;
            entity.UpdateDateTime = now;
            entity.UpdateBy = actorUserId;
            entity.Version++;

            _labSpecimenService.AppendHistory(
                entity,
                specimen: null,
                LabTransitionScope.LabOrder,
                "Order.Confirm",
                fromStatus.ToString(),
                toStatus.ToString(),
                reasonCode: null,
                reasonNote: null,
                actorUserId,
                now);

            await SaveWithConcurrencyGuardAsync(cancellationToken);

            await _loggerService.InfoAsync(
                LogCategory,
                "LabOrder.Confirm",
                "Mengonfirmasi pesanan laboratorium.",
                new
                {
                    entity.Id,
                    entity.EncounterId,
                    entity.ExaminerDoctorId,
                    ActorUserId = actorUserId
                });

            return await GetDetailOrThrowAsync(entity.Id, cancellationToken);
        }

        /// <summary>
        /// Menandai pesanan mulai dikerjakan. Tidak menerbitkan fakta apa pun; tagihan sudah
        /// terbentuk pada saat sampel dinyatakan layak, bukan di sini.
        ///
        /// <para>
        /// Sejak <c>LAB-STATE-v1</c> <c>r8</c> / <c>LAB-VAL-v1</c> <c>r17</c> (<c>BE-LAB-90</c>):
        /// status selain <c>Accepted</c> → <c>409</c> dengan bunyi pesan lama (sebelumnya
        /// <c>400</c> dari <see cref="MoveOrderStatusAsync"/>); lalu pesanan wajib sudah
        /// dikonfirmasi (<c>VAL-151</c>, <c>LAB-DEC-194</c>). Penjaga berjalan <b>sebelum</b>
        /// <see cref="MoveOrderStatusAsync"/>, yang tidak diubah — <c>hold</c>/<c>resume</c> tetap
        /// menjawab seperti sebelumnya.
        /// </para>
        ///
        /// <para>
        /// Jejak konfirmasi dibaca dari <c>ConfirmedAt</c>, bukan dari status: pesanan yang
        /// dikonfirmasi lalu wadahnya layak berstatus <c>Accepted</c>, sama dengan pesanan yang
        /// belum pernah dikonfirmasi.
        /// </para>
        /// </summary>
        /// <exception cref="LabOrderConflictException">Status bukan <c>Accepted</c>, atau <c>VAL-151</c>.</exception>
        public async Task<LabOrderDetailResponse> StartProcessAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            var entity = await LoadTrackedAsync(id, cancellationToken);

            if (entity.OrderStatus != LabOrderStatus.Accepted)
            {
                throw new LabOrderConflictException(
                    $"Pesanan berstatus {entity.OrderStatus} tidak dapat dipindahkan ke {LabOrderStatus.InProcess}.");
            }

            // VAL-151.
            if (entity.ConfirmedAt == null)
            {
                throw new LabOrderConflictException(
                    "Pesanan ini belum dikonfirmasi. Konfirmasi dan pilih dokter pemeriksa sebelum memproses.");
            }

            // LAB-EVD-013 butir 5: pasien tunai wajib lunas sebelum diproses; asuransi/penjamin
            // lolos. Dinilai dengan aturan yang sama dengan kolom Pembayaran daftar pantau —
            // termasuk rawat inap dan IGD yang ditagih kemudian (LAB-DEC-223, VAL-152/153 r19).
            var kunjungan = await _dbContext.RegPatientEncounters
                .AsNoTracking()
                .Where(x => x.Id == entity.EncounterId)
                .Select(x => new
                {
                    PaymentType = (EncounterPaymentType?)x.PaymentType,
                    EncounterType = (EncounterType?)x.EncounterType
                })
                .FirstOrDefaultAsync(cancellationToken);

            var pembayaran = await LabPaymentClearanceRules.ReadAsync(
                _dbContext,
                new[] { (entity.EncounterId, kunjungan?.PaymentType, kunjungan?.EncounterType) },
                cancellationToken);

            if (pembayaran.TryGetValue(entity.EncounterId, out var statusBayar) && !statusBayar.IsCleared)
            {
                throw new LabOrderConflictException(statusBayar.Status == LabPaymentClearanceRules.NotBilled
                    ? "Tagihan pemeriksaan belum terbit. Pastikan sampling sudah diterima, lalu selesaikan pembayaran di kasir sebelum memproses."
                    : $"Pemeriksaan belum dapat diproses karena pembayaran belum lunas (sisa Rp {statusBayar.OutstandingAmount.ToString("N0", System.Globalization.CultureInfo.GetCultureInfo("id-ID"))}).");
            }

            return await MoveOrderStatusAsync(
                id,
                new[] { LabOrderStatus.Accepted },
                LabOrderStatus.InProcess,
                "Order.StartProcess",
                note: null,
                cancellationToken);
        }

        /// <summary>
        /// Menandai pesanan selesai — <b>hanya</b> bila setiap pemeriksaan tidak batal sudah
        /// dirilis (<c>LAB-DEC-154</c>, <c>VAL-146</c>, rancangan 22.1).
        ///
        /// <para>
        /// Urutannya: pesanan ada (<c>404</c>); berstatus <c>InProcess</c> — selain itu
        /// <see cref="LabOrderConflictException"/> (<c>409</c>, bunyi pesan tetap); lalu pemeriksaan
        /// yang dihitung, dengan definisi yang <b>sama</b> dengan label <c>resultProgress</c>
        /// (<see cref="LabOrderResultProgressRules.Counted"/>). Tanpa satu pun pemeriksaan yang
        /// dihitung, penyelesaian <b>diterima</b> (22.7 butir 3): pembatalan pesanan hanya sah pada
        /// <c>Requested</c>/<c>Confirmed</c>, sehingga menolaknya mengunci pesanan itu selamanya.
        /// </para>
        ///
        /// <para>
        /// <b>Seluruh</b> pemeriksaan yang belum dirilis dikumpulkan, bukan berhenti pada yang
        /// pertama — petugas tidak perlu mencoba berulang kali untuk mengetahui semua penahannya.
        /// Penulisannya tetap <see cref="MoveOrderStatusAsync"/>, <b>tidak diubah</b>: tindakan lain
        /// memakainya dan tetap menjawab seperti sebelumnya.
        /// </para>
        ///
        /// <para>
        /// <b>Risiko yang disadari</b> (22.6): jalur tambah pemeriksaan tidak menaikkan
        /// <c>Version</c> pesanan, sehingga pemeriksaan yang ditambahkan pada detik yang sama dengan
        /// penyelesaian lolos dari penjaga ini.
        /// </para>
        /// </summary>
        /// <exception cref="LabOrderConflictException">Pesanan bukan <c>InProcess</c>.</exception>
        /// <exception cref="LabOrderCompletionBlockedException"><c>VAL-146</c>.</exception>
        public async Task<LabOrderDetailResponse> CompleteAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            var entity = await LoadTrackedAsync(id, cancellationToken);

            // 22.7 butir 4 — 409 sesuai LAB-STATE-v1 bagian 1, bukan 400. Bunyinya dipertahankan.
            if (entity.OrderStatus != LabOrderStatus.InProcess)
            {
                throw new LabOrderConflictException(
                    $"Pesanan berstatus {entity.OrderStatus} tidak dapat dipindahkan ke {LabOrderStatus.Completed}.");
            }

            var penahan = await ReadCompletionBlockersAsync(entity, cancellationToken);

            // VAL-146 dan/atau VAL-202 (INV-95) — satu 409 memuat kedua jenis butir.
            if (penahan.Count > 0)
            {
                throw new LabOrderCompletionBlockedException(penahan);
            }

            var detail = await MoveOrderStatusAsync(
                id,
                new[] { LabOrderStatus.InProcess },
                LabOrderStatus.Completed,
                "Order.Complete",
                note: null,
                cancellationToken);

            // BE-LAB-106 (34.10 no. 1) — terbit versi 1 SESUDAH commit, di luar transaksi penyelesaian.
            // Tidak pernah melempar; kegagalannya dicatat dan tidak mengubah respons complete
            // (LAB-DEC-183 butir 5). Bila gagal, pembaca dokumen pertama menerbitkannya.
            await _patientResultDocumentService.TryIssueFirstVersionAsync(id, CancellationToken.None);

            return detail;
        }

        /// <summary>
        /// Pemeriksaan yang menahan penyelesaian: yang dihitung dan belum dirilis, urut pemesanan.
        ///
        /// <para>
        /// Keadaannya dari turunan yang <b>sama</b> dengan halaman hasil —
        /// <see cref="LabExaminationService.DeriveResultStatus(DateTime?, DateTime?, DateTime?, DateTime?)"/>
        /// — bukan rumus kedua. Disiplin dibaca seperti <see cref="LabExaminationService.ResolveDiscipline"/>:
        /// disiplin pesanan, lalu katalog pemeriksaan.
        /// </para>
        ///
        /// <para>
        /// <b>Patologi Anatomi</b> tidak berhasil per pemeriksaan (<c>LAB-DEC-085</c>): turunan yang
        /// sama diberi waktu laporan PA pesanan, sehingga belum ada laporan → <c>NotEntered</c>,
        /// laporan belum difinalkan → <c>Draft</c>, difinalkan → <c>Final</c>, divalidasi →
        /// <c>Tervalidasi</c> (S4e, <c>r52</c> 47.5). Laporan terrilis tidak pernah menahan: rilisnya
        /// mencap seluruh pemeriksaan terhitung (<c>INV-87</c>). Hasil Mikrobiologi
        /// <c>Sementara</c> tetap <c>Final</c> — kualifikasi, bukan keadaan (<c>LAB-DEC-114</c>).
        /// </para>
        ///
        /// <para>
        /// <b>S5</b> (<c>VAL-202</c>, <c>INV-95</c>, <c>AC-402</c>; rancangan 37.5): sesudah butir
        /// <c>NotReleased</c>, satu butir <c>CriticalEventUnreported</c> per kejadian kritis pesanan
        /// yang belum punya laporan baca ulang, urut saat dibuka. Kejadian dibuka saat rilis,
        /// sehingga butirnya selalu <c>Released</c>. Kejadian PA tidak berpemeriksaan: butirnya
        /// menunjuk pemeriksaan terhitung pertama pesanan — yang distempel rilis laporan itu.
        /// </para>
        /// </summary>
        private async Task<List<LabOrderCompletionBlockedItem>> ReadCompletionBlockersAsync(
            LabOrder order,
            CancellationToken cancellationToken)
        {
            var rows = await _dbContext.LabExaminations
                .AsNoTracking()
                .Where(LabOrderResultProgressRules.Counted)
                .Where(x => x.LabOrderId == order.Id && x.ReleasedAt == null)
                .OrderBy(x => x.CreateDateTime)
                .ThenBy(x => x.Id)
                .Select(x => new
                {
                    x.Id,
                    ProcedureName = x.ProcedureNameSnapshot ?? (x.Procedure != null ? x.Procedure.ProcedureName : null),
                    ProcedureDiscipline = x.Procedure != null ? x.Procedure.LabDiscipline : null,
                    x.ReleasedAt,
                    x.ValidatedAt,
                    x.FinalizedAt,
                    x.ResultEnteredAt
                })
                .ToListAsync(cancellationToken);

            // Tanpa pemeriksaan belum dirilis, butir NotReleased kosong — penahan kritis tetap dibaca.
            bool IsAnatomicalPathology(LabDiscipline? procedureDiscipline) =>
                (order.Discipline ?? procedureDiscipline) == LabDiscipline.AnatomicalPathology;

            LabResultStatus? keadaanLaporanPa = null;

            if (rows.Any(x => IsAnatomicalPathology(x.ProcedureDiscipline)))
            {
                var laporan = await _dbContext.LabPathologyReports
                    .AsNoTracking()
                    .Where(x => x.LabOrderId == order.Id && !x.IsDelete)
                    .Select(x => new { x.CreateDateTime, x.FinalizedAt, x.ValidatedAt, x.ReleasedAt })
                    .FirstOrDefaultAsync(cancellationToken);

                keadaanLaporanPa = LabExaminationService.DeriveResultStatus(
                    releasedAt: laporan?.ReleasedAt,
                    validatedAt: laporan?.ValidatedAt,
                    finalizedAt: laporan?.FinalizedAt,
                    resultEnteredAt: laporan?.CreateDateTime);
            }

            var penahan = rows.Select(x =>
            {
                var keadaan = IsAnatomicalPathology(x.ProcedureDiscipline)
                    ? keadaanLaporanPa!.Value
                    : LabExaminationService.DeriveResultStatus(x.ReleasedAt, x.ValidatedAt, x.FinalizedAt, x.ResultEnteredAt);

                return new LabOrderCompletionBlockedItem
                {
                    ExaminationId = x.Id,
                    ProcedureName = x.ProcedureName ?? string.Empty,
                    ResultStatus = keadaan.ToString(),
                    Status = CompletionBlockedLabel(keadaan),
                    Kind = LabOrderCompletionBlockedItem.KindNotReleased
                };
            }).ToList();

            // VAL-202 — kejadian kritis yang belum dilaporkan.
            var kritis = await LabCriticalEventReader.ReadUnresolvedForCompletionAsync(_dbContext, order.Id, cancellationToken);
            if (kritis.Count > 0)
            {
                Guid? pemeriksaanPertama = kritis.Any(x => x.ExaminationId is null)
                    ? await _dbContext.LabExaminations
                        .AsNoTracking()
                        .Where(LabOrderResultProgressRules.Counted)
                        .Where(x => x.LabOrderId == order.Id)
                        .OrderBy(x => x.CreateDateTime)
                        .ThenBy(x => x.Id)
                        .Select(x => (Guid?)x.Id)
                        .FirstOrDefaultAsync(cancellationToken)
                    : null;

                penahan.AddRange(kritis.Select(x => new LabOrderCompletionBlockedItem
                {
                    ExaminationId = x.ExaminationId ?? pemeriksaanPertama ?? Guid.Empty,
                    ProcedureName = x.ProcedureName,
                    ResultStatus = LabResultStatus.Released.ToString(),
                    Status = CriticalEventUnreportedLabel,
                    Kind = LabOrderCompletionBlockedItem.KindCriticalEventUnreported,
                    CriticalEventId = x.EventId
                }));
            }

            return penahan;
        }

        // Label butir VAL-202 (r53 48.7).
        private const string CriticalEventUnreportedLabel = "Kritis belum dilaporkan";

        // Label keadaan pemeriksaan LAB-DEC-156. Satu-satunya pemakaiannya di backend adalah
        // rincian VAL-146; di layar, label ini milik frontend.
        private static string CompletionBlockedLabel(LabResultStatus status) => status switch
        {
            LabResultStatus.NotEntered => "Menunggu Hasil",
            LabResultStatus.Draft => "Draft",
            LabResultStatus.Final => "Menunggu Validasi",
            LabResultStatus.Validated => "Tervalidasi",
            _ => "Dirilis"
        };

        public async Task<LabOrderDetailResponse> HoldAsync(
            Guid id,
            HoldLabRequest request,
            CancellationToken cancellationToken = default)
        {
            var entity = await LoadTrackedAsync(id, cancellationToken);

            if (entity.OrderStatus == LabOrderStatus.OnHold)
                throw new InvalidOperationException("Pesanan laboratorium sudah ditahan.");

            if (entity.OrderStatus is LabOrderStatus.Cancelled or LabOrderStatus.Completed)
            {
                throw new InvalidOperationException(
                    $"Pesanan laboratorium berstatus {entity.OrderStatus} tidak dapat ditahan.");
            }

            var reason = request.Reason?.Trim();
            if (string.IsNullOrWhiteSpace(reason))
                throw new ArgumentException("Alasan penahanan wajib diisi.");

            var now = DateTime.UtcNow;
            var actorUserId = GetCurrentUserId();
            var fromStatus = entity.OrderStatus;

            entity.StatusBeforeHold = fromStatus;
            entity.OrderStatus = LabOrderStatus.OnHold;
            entity.UpdateDateTime = now;
            entity.UpdateBy = actorUserId;
            entity.Version++;

            _labSpecimenService.AppendHistory(
                entity,
                specimen: null,
                LabTransitionScope.LabOrder,
                "Order.Hold",
                fromStatus.ToString(),
                LabOrderStatus.OnHold.ToString(),
                reasonCode: null,
                reasonNote: reason,
                actorUserId,
                now);

            await SaveWithConcurrencyGuardAsync(cancellationToken);

            return await GetDetailOrThrowAsync(entity.Id, cancellationToken);
        }

        public async Task<LabOrderDetailResponse> ResumeAsync(
            Guid id,
            ResumeLabRequest request,
            CancellationToken cancellationToken = default)
        {
            var entity = await LoadTrackedAsync(id, cancellationToken);

            if (entity.OrderStatus != LabOrderStatus.OnHold)
                throw new InvalidOperationException("Pesanan laboratorium tidak sedang ditahan.");

            var resumeTo = entity.StatusBeforeHold ?? LabOrderStatus.Requested;

            var now = DateTime.UtcNow;
            var actorUserId = GetCurrentUserId();

            entity.OrderStatus = resumeTo;
            entity.StatusBeforeHold = null;
            entity.UpdateDateTime = now;
            entity.UpdateBy = actorUserId;
            entity.Version++;

            _labSpecimenService.AppendHistory(
                entity,
                specimen: null,
                LabTransitionScope.LabOrder,
                "Order.Resume",
                LabOrderStatus.OnHold.ToString(),
                resumeTo.ToString(),
                reasonCode: null,
                reasonNote: string.IsNullOrWhiteSpace(request.Note) ? null : request.Note.Trim(),
                actorUserId,
                now);

            await SaveWithConcurrencyGuardAsync(cancellationToken);

            return await GetDetailOrThrowAsync(entity.Id, cancellationToken);
        }

        /// <summary>
        /// Membatalkan pesanan laboratorium beserta seluruh sampel yang masih berjalan.
        ///
        /// Pembatalan klinis bukan pembatalan finansial. Untuk setiap sampel yang sebelumnya
        /// sudah dinyatakan layak, diterbitkan fakta pembatalan sebagai revisi baru atas fakta
        /// yang sama, sehingga tagihan lama tetap utuh dan Billing yang menentukan koreksinya.
        /// Sampel yang belum pernah layak tidak menghasilkan koreksi apa pun karena tagihannya
        /// memang belum pernah terbentuk.
        ///
        /// <para>
        /// <b>Dua aturan ditambahkan <c>BE-LAB-32</c> (<c>LAB-DEC-063</c>, <c>LAB-VAL-v1</c>
        /// <c>r6</c>).</b> Alasan pembatalan kini <b>wajib</b> (<c>VAL-74</c>), dan pembatalan
        /// hanya sah pada <c>Requested</c> serta <c>Confirmed</c> (<c>VAL-75</c>). Alasannya
        /// tetap disimpan sebagai <c>ReasonNote</c> pada jejak audit; nol kolom baru dibutuhkan.
        /// </para>
        ///
        /// <para>
        /// <b>Sampel yang sudah layak tidak akan pernah lagi sampai ke sini.</b> Penerbitan
        /// fakta pembatalan di bawah karena itu menjadi jalur yang secara praktis tidak lagi
        /// tercapai lewat pembatalan pesanan — ia sengaja <b>tidak dibongkar</b>, karena
        /// pembatalan pada tingkat wadah tetap memakainya dan aturan koreksi pesanan yang sudah
        /// berjalan belum diputuskan (<c>LAB-P0-003</c>).
        /// </para>
        /// </summary>
        public async Task<LabOrderCancellationResult> CancelAsync(
            Guid id,
            CancelLabOrderRequest request,
            CancellationToken cancellationToken = default)
        {
            var entity = await LoadTrackedAsync(id, cancellationToken);

            // VAL-75 — satu-satunya pengetatan pada amandemen r12, dan ia disengaja.
            //
            // Pembatalan kini hanya sah pada Requested dan Confirmed. Pesanan yang wadahnya
            // sudah dinyatakan layak berarti bahan pasien sudah diambil dan pekerjaan sudah
            // dimulai; membatalkannya bukan lagi pembatalan melainkan koreksi — dan aturan
            // koreksi belum diputuskan (LAB-P0-003).
            //
            // Satu penjaga digantikan tiga: baris ini sekaligus menutup Cancelled, Completed,
            // Accepted, InProcess, OnHold, Draft, dan CancelRequested, persis seperti yang
            // ditagih T-97a. IsCancel ikut diperiksa supaya pesanan yang sudah ditandai batal
            // tanpa sempat berpindah status tidak dapat dibatalkan dua kali.
            if (entity.IsCancel ||
                entity.OrderStatus is not (LabOrderStatus.Requested or LabOrderStatus.Confirmed))
            {
                throw new LabOrderConflictException("Pesanan yang sudah diproses tidak dapat dibatalkan.");
            }

            // VAL-74. Diperiksa sesudah VAL-75, mengikuti urutan yang sama dengan ConfirmAsync:
            // keadaan pesanan lebih dulu, isi permintaan sesudahnya. Pesanan yang memang tidak
            // boleh dibatalkan tidak perlu diminta alasannya lebih dulu.
            var reason = request?.CancelReason?.Trim();
            if (string.IsNullOrWhiteSpace(reason))
                throw new LabOrderValidationException("Alasan pembatalan wajib diisi.");

            var now = DateTime.UtcNow;
            var actorUserId = GetCurrentUserId();
            var fromStatus = entity.OrderStatus;

            var previouslyAccepted = await _labSpecimenService.CancelAllForOrderInMemoryAsync(
                entity,
                reason,
                actorUserId,
                now,
                cancellationToken);

            // Status klinis dan status pemenuhan saja. Tidak ada status pembayaran yang
            // disentuh dari sini — sejalan dengan keputusan author 1B pada RJ-BIL-BE-002.
            entity.OrderStatus = LabOrderStatus.Cancelled;
            entity.IsCancel = true;
            entity.CancelDateTime = now;
            entity.CancelBy = actorUserId;
            entity.UpdateDateTime = now;
            entity.UpdateBy = actorUserId;
            entity.Version++;

            _labSpecimenService.AppendHistory(
                entity,
                specimen: null,
                LabTransitionScope.LabOrder,
                "Order.Cancel",
                fromStatus.ToString(),
                LabOrderStatus.Cancelled.ToString(),
                reasonCode: null,
                reasonNote: reason,
                actorUserId,
                now);

            await SaveWithConcurrencyGuardAsync(cancellationToken);

            await _loggerService.InfoAsync(
                LogCategory,
                "LabOrder.Cancel",
                "Membatalkan order laboratorium.",
                new
                {
                    entity.Id,
                    entity.EncounterId,
                    PreviouslyAcceptedSpecimens = previouslyAccepted.Count,
                    ActorUserId = actorUserId
                });

            // Penyerahan ke Billing dilakukan setelah perubahan klinis tersimpan. Billing yang
            // tidak dapat dihubungi tidak boleh membatalkan pembatalan klinis yang sudah sah.
            var handoffs = new List<LabBillingHandoffResponse>();

            foreach (var specimen in previouslyAccepted)
            {
                var emission = await _labSpecimenService.EmitClinicalCancellationAsync(
                    specimen,
                    entity,
                    actorUserId,
                    cancellationToken);

                // Kosong untuk pesanan paket MCU: tidak ada tagihan Lab yang perlu dibatalkan.
                if (emission != null)
                    handoffs.Add(MapHandoff(emission));
            }

            if (entity.InpEpisodeId.HasValue && entity.InpEpisodeId.Value != Guid.Empty)
            {
                var orderedProcedures = await _dbContext.LabOrderedProcedures.AsNoTracking()
                    .Where(x => x.LabOrderId == entity.Id && !x.IsDelete)
                    .ToListAsync(cancellationToken);

                if (orderedProcedures.Count > 0)
                {
                    foreach (var op in orderedProcedures)
                    {
                        try
                        {
                            var cancelFact = new ClinicalMilestoneFactRequest
                            {
                                SourceContext = BillingSourceContract.LaboratorySourceContext,
                                SourceAggregateId = entity.Id,
                                SourceItemId = op.ProcedureId,
                                EffectType = BillingSourceContract.LaboratoryChargeEffectType,
                                EncounterId = entity.EncounterId,
                                OccurredAt = DateTime.UtcNow,
                                TariffSnapshot = null,
                                RuleSnapshot = JsonSerializer.Serialize(new
                                {
                                    milestone = "OrderCancelled",
                                    orderNumber = entity.OrderNumber,
                                    procedureId = op.ProcedureId,
                                    reason = request.CancelReason
                                })
                            };
                            var cancelRes = await _clinicalMilestoneFactProducer.EmitClinicalCancellationAsync(cancelFact, actorUserId, cancellationToken);
                            handoffs.Add(MapHandoff(cancelRes));
                        }
                        catch (Exception ex)
                        {
                            await _loggerService.ErrorAsync(LogCategory, "LabOrder.EmitClinicalCancellation", "Gagal membatalkan tagihan lab rawat inap", ex);
                        }
                    }
                }
                else
                {
                    try
                    {
                        var cancelFact = new ClinicalMilestoneFactRequest
                        {
                            SourceContext = BillingSourceContract.LaboratorySourceContext,
                            SourceAggregateId = entity.Id,
                            SourceItemId = entity.ProcedureId,
                            EffectType = BillingSourceContract.LaboratoryChargeEffectType,
                            EncounterId = entity.EncounterId,
                            OccurredAt = DateTime.UtcNow,
                            TariffSnapshot = null,
                            RuleSnapshot = JsonSerializer.Serialize(new
                            {
                                milestone = "OrderCancelled",
                                orderNumber = entity.OrderNumber,
                                procedureId = entity.ProcedureId,
                                reason = request.CancelReason
                            })
                        };
                        var cancelRes = await _clinicalMilestoneFactProducer.EmitClinicalCancellationAsync(cancelFact, actorUserId, cancellationToken);
                        handoffs.Add(MapHandoff(cancelRes));
                    }
                    catch (Exception ex)
                    {
                        await _loggerService.ErrorAsync(LogCategory, "LabOrder.EmitClinicalCancellation", "Gagal membatalkan tagihan lab rawat inap", ex);
                    }
                }
            }

            var detail = await GetDetailOrThrowAsync(entity.Id, cancellationToken);

            return new LabOrderCancellationResult(detail, handoffs);
        }

        // =====================================================================
        // BE-LAB-102 — penjadwalan ulang pesanan (r50 45.2, LAB-VAL-v1 r22, LAB-STATE-v1 r12)
        // =====================================================================

        /// <summary>Pesan <c>VAL-158</c>.</summary>
        internal const string PlannedDateUnchangedMessage = "Tanggal baru sama dengan tanggal rencana saat ini.";

        /// <summary>Pesan <c>VAL-159</c>.</summary>
        internal const string RescheduleReasonRequiredMessage = "Alasan penjadwalan ulang wajib diisi.";

        /// <summary>Pesan <c>VAL-165</c> — bunyi yang sama dengan penolakan versi pada verifikasi instruksi.</summary>
        internal const string StaleVersionMessage = "Pesanan ini baru saja diubah petugas lain. Muat ulang lalu coba lagi.";

        /// <summary>
        /// Memindahkan tanggal rencana pesanan ke tanggal lain, beralasan; status pesanan, wadah,
        /// permintaan, dan pemeriksaan tidak disentuh (<c>LAB-DEC-257</c>).
        /// </summary>
        /// <remarks>
        /// <para>
        /// Urutan penjaga (<c>LAB-VAL-v1</c> <c>r22</c> 24.1): pesanan ada (<c>404</c>) → versi
        /// (<c>VAL-165</c>) → kelayakan lewat <see cref="LabRescheduleEligibility"/> — rumus yang sama
        /// dengan penanda layar (<c>INV-67</c>) — (<c>409</c>) → isi (<c>VAL-157</c>..<c>159</c>,
        /// <c>422</c>). Keadaan lebih dulu: pesanan yang memang tidak boleh dipindah tidak diminta
        /// alasannya — pola <c>VAL-75</c> lalu <c>VAL-74</c>.
        /// </para>
        /// <para>
        /// <b>Satu <c>SaveChangesAsync</c></b> menulis perubahan pesanan dan satu baris
        /// <see cref="LabOrderReschedule"/> bersama (<c>INV-69</c>); setiap penolakan terjadi sebelum
        /// tulis. Balapan simpan ditangkap token <see cref="LabOrder.Version"/>. Riwayat perpindahan
        /// status <b>tidak</b> ditulis — jadwal ulang bukan perpindahan status (33.10 no. 1).
        /// </para>
        /// </remarks>
        public async Task<LabOrderDetailResponse> RescheduleAsync(
            Guid id,
            RescheduleLabOrderRequest request,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            var entity = await LoadTrackedAsync(id, cancellationToken);

            // VAL-165 — 33.10 no. 2: layar basi ditolak sebelum apa pun dinilai.
            if (request.Version.HasValue && request.Version.Value != entity.Version)
                throw new LabOrderConflictException(StaleVersionMessage);

            var today = TodayPlannedDate();
            var snapshot = await ReadRescheduleSnapshotAsync(entity, cancellationToken);
            var verdict = LabRescheduleEligibility.Evaluate(snapshot, today);

            // VAL-164, VAL-160, VAL-161, VAL-162, VAL-163 — pesan sama persis dengan penanda layar.
            if (!verdict.CanReschedule)
                throw new LabOrderConflictException(verdict.BlockReason!);

            // VAL-156 menjamin tanggal ada; penjaga ini hanya untuk pemanggil di luar pengikatan.
            if (!request.PlannedDate.HasValue)
                throw new ArgumentException("Tanggal rencana wajib diisi.");

            var newPlannedDate = request.PlannedDate.Value;

            // VAL-157.
            if (newPlannedDate < today)
                throw new LabOrderValidationException(PlannedDateBeforeTodayMessage);

            // VAL-158.
            if (newPlannedDate == entity.PlannedDate)
                throw new LabOrderValidationException(PlannedDateUnchangedMessage);

            // VAL-159 — pola VAL-74.
            var reason = request.Reason?.Trim();
            if (string.IsNullOrWhiteSpace(reason))
                throw new LabOrderValidationException(RescheduleReasonRequiredMessage);

            var now = DateTime.UtcNow;
            var actorUserId = GetCurrentUserId();
            var previousPlannedDate = entity.PlannedDate;

            entity.PlannedDate = newPlannedDate;
            entity.UpdateDateTime = now;
            entity.UpdateBy = actorUserId;
            entity.Version++;

            _dbContext.LabOrderReschedules.Add(new LabOrderReschedule
            {
                LabOrderId = entity.Id,
                PreviousPlannedDate = previousPlannedDate,
                NewPlannedDate = newPlannedDate,
                Reason = reason,
                ActorUserId = actorUserId,
                OccurredAt = now,
                CreateDateTime = now,
                CreateBy = actorUserId
            });

            await SaveWithConcurrencyGuardAsync(cancellationToken);

            // 33.10 no. 4 — tanpa alasan dan tanpa identitas pasien: alasan dapat menyebut kondisi
            // pasien. LoggerService mengabaikan payload, sehingga isinya ditulis di teks pesan.
            await _loggerService.InfoAsync(
                LogCategory,
                "LabOrder.Reschedule",
                $"Pesanan {entity.OrderNumber} dijadwalkan ulang dari {previousPlannedDate:yyyy-MM-dd} " +
                $"ke {newPlannedDate:yyyy-MM-dd} oleh pengguna {actorUserId}.");

            return await GetDetailOrThrowAsync(entity.Id, cancellationToken);
        }

        /// <summary>
        /// Riwayat penjadwalan ulang satu pesanan, terbaru di atas (<c>LAB-DEC-268</c>). Baca murni;
        /// daftar kosong bila pesanan belum pernah dijadwalkan ulang.
        /// </summary>
        /// <exception cref="KeyNotFoundException">Pesanan tidak ada atau terhapus.</exception>
        public async Task<List<LabOrderRescheduleResponse>> GetRescheduleHistoryAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            var exists = await _dbContext.LabOrders
                .AsNoTracking()
                .AnyAsync(x => x.Id == id && !x.IsDelete, cancellationToken);

            if (!exists)
                throw new KeyNotFoundException("Order laboratorium tidak ditemukan.");

            return await _dbContext.LabOrderReschedules
                .AsNoTracking()
                .Where(x => x.LabOrderId == id && !x.IsDelete)
                .OrderByDescending(x => x.OccurredAt)
                .ThenByDescending(x => x.CreateDateTime)
                .Select(x => new LabOrderRescheduleResponse
                {
                    Id = x.Id,
                    PreviousPlannedDate = x.PreviousPlannedDate,
                    NewPlannedDate = x.NewPlannedDate,
                    Reason = x.Reason,
                    ActorUserId = x.ActorUserId,
                    // Jalur nama pelaku r48 — sama dengan RequestedByName pada detail pesanan.
                    ActorName = _dbContext.Users
                        .Where(u => u.Id == x.ActorUserId)
                        .Select(u => u.DisplayName ?? u.UserName ?? u.Email ?? u.UserCode)
                        .FirstOrDefault(),
                    OccurredAt = x.OccurredAt
                })
                .ToListAsync(cancellationToken);
        }

        /// <summary>
        /// Potret kelayakan satu pesanan — lewat <see cref="LabRescheduleSnapshotReader"/>, penyusun yang
        /// sama dengan penanda detail, daftar pantau, dan kiosk (<c>BE-LAB-103</c>, <c>INV-67</c>).
        /// </summary>
        private async Task<LabRescheduleSnapshot> ReadRescheduleSnapshotAsync(
            LabOrder entity,
            CancellationToken cancellationToken)
        {
            var potret = await LabRescheduleSnapshotReader.ReadAsync(
                _dbContext, new[] { entity.Id }, cancellationToken);

            return potret.TryGetValue(entity.Id, out var snapshot)
                ? snapshot
                : throw new KeyNotFoundException("Order laboratorium tidak ditemukan.");
        }

        public static LabBillingHandoffResponse MapHandoff(ClinicalFactEmissionResult emission) =>
            new()
            {
                Kind = emission.Kind.ToString(),
                IsClinicallySafe = emission.IsClinicallySafe,
                MilestoneFactId = emission.MilestoneFactId,
                MilestoneFactVersion = emission.MilestoneFactVersion,
                Code = emission.Code,
                Message = emission.Message,
                MilestoneFactIds = emission.MilestoneFactId.HasValue
                    ? new List<Guid> { emission.MilestoneFactId.Value }
                    : new List<Guid>()
            };

        /// <summary>
        /// Bentuk jawaban untuk keputusan yang menerbitkan fakta <b>per pemeriksaan</b>
        /// (<c>FR-05.1</c>).
        ///
        /// <c>MilestoneFactId</c> tetap diisi identitas fakta pertama supaya pemanggil lama
        /// tidak putus, sementara <c>MilestoneFactIds</c> membawa seluruhnya. Satu wadah berisi
        /// tiga pemeriksaan menerbitkan tiga fakta, dan satu ruas tidak dapat mewakili
        /// ketiganya.
        /// </summary>
        public static LabBillingHandoffResponse MapHandoff(LabFactEmission emission)
        {
            var response = MapHandoff(emission.Perwakilan);

            response.MilestoneFactIds = emission.FactIds.ToList();
            response.MilestoneFactCount = emission.Count;

            return response;
        }

        private async Task<LabOrderDetailResponse> MoveOrderStatusAsync(
            Guid id,
            LabOrderStatus[] allowedFrom,
            LabOrderStatus target,
            string action,
            string? note,
            CancellationToken cancellationToken)
        {
            var entity = await LoadTrackedAsync(id, cancellationToken);

            if (Array.IndexOf(allowedFrom, entity.OrderStatus) < 0)
            {
                throw new InvalidOperationException(
                    $"Pesanan berstatus {entity.OrderStatus} tidak dapat dipindahkan ke {target}.");
            }

            var now = DateTime.UtcNow;
            var actorUserId = GetCurrentUserId();
            var fromStatus = entity.OrderStatus;

            entity.OrderStatus = target;
            entity.UpdateDateTime = now;
            entity.UpdateBy = actorUserId;
            entity.Version++;

            if (target == LabOrderStatus.Completed)
                entity.CompletedAt = now;

            _labSpecimenService.AppendHistory(
                entity,
                specimen: null,
                LabTransitionScope.LabOrder,
                action,
                fromStatus.ToString(),
                target.ToString(),
                reasonCode: null,
                reasonNote: note,
                actorUserId,
                now);

            await SaveWithConcurrencyGuardAsync(cancellationToken);

            return await GetDetailOrThrowAsync(entity.Id, cancellationToken);
        }

        private async Task<LabOrder> LoadTrackedAsync(Guid id, CancellationToken cancellationToken)
        {
            var entity = await _dbContext.LabOrders
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete, cancellationToken);

            if (entity == null)
                throw new KeyNotFoundException("Order laboratorium tidak ditemukan.");

            return entity;
        }

        private async Task<LabOrderDetailResponse> GetDetailOrThrowAsync(
            Guid id,
            CancellationToken cancellationToken)
        {
            var detail = await GetDetailAsync(id, cancellationToken);

            if (detail == null)
                throw new KeyNotFoundException("Order laboratorium tidak ditemukan.");

            return detail;
        }

        private async Task SaveWithConcurrencyGuardAsync(CancellationToken cancellationToken)
        {
            try
            {
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new LabConcurrencyException(
                    "Data laboratorium sudah diubah oleh petugas lain. Muat ulang lalu ulangi tindakan Anda.");
            }
        }

        private Guid GetCurrentUserId()
        {
            var user = _httpContextAccessor.HttpContext?.User;
            var value = user?.FindFirstValue(ClaimTypes.NameIdentifier) ??
                        user?.FindFirstValue("user_id");

            return Guid.TryParse(value, out var userId) ? userId : Guid.Empty;
        }

        /// <summary>
        /// Nama pengguna untuk ditampilkan. Sumbernya sama dengan yang dipakai Master Data,
        /// sehingga satu orang tidak terbaca dengan dua nama berbeda antar layar.
        /// </summary>
        private async Task<string?> ResolveUserNameAsync(
            Guid? userId,
            CancellationToken cancellationToken = default)
        {
            if (userId == null || userId == Guid.Empty)
            {
                return null;
            }

            return await _dbContext.Users
                .AsNoTracking()
                .Where(x => x.Id == userId.Value)
                .Select(x => x.DisplayName ?? x.UserName ?? x.Email ?? x.UserCode)
                .FirstOrDefaultAsync(cancellationToken);
        }

        private static LabOrderDetailResponse MapDetailResponse(
            LabOrder entity,
            MstProcedure? procedure,
            string? requestedByName = null)
        {
            return new LabOrderDetailResponse
            {
                Id = entity.Id,

                OrderNumber = entity.OrderNumber,
                LabReportNumber = entity.LabReportNumber,
                EncounterId = entity.EncounterId,
                ProcedureId = entity.ProcedureId,
                ProcedureCode = procedure?.ProcedureCode ?? string.Empty,
                ProcedureName = procedure?.ProcedureName ?? string.Empty,
                OrderStatus = entity.OrderStatus.ToString(),
                SpecimenCount = 0,
                AcceptedSpecimenCount = 0,
                IsCancel = entity.IsCancel,
                CreateDateTime = entity.CreateDateTime,
                Discipline = entity.Discipline?.ToString(),
                RequestedAt = entity.RequestedAt,
                RequestedByUserId = entity.RequestedByUserId,
                RequestedByName = requestedByName,
                PlannedDate = entity.PlannedDate,
                CompletedAt = entity.CompletedAt,
                StatusBeforeHold = entity.StatusBeforeHold?.ToString(),
                Version = entity.Version,
                CancelDateTime = entity.CancelDateTime,
                CancelBy = entity.CancelBy == Guid.Empty ? null : entity.CancelBy,
                InstructingDoctorId = entity.InstructingDoctorId,
                InstructionVerificationStatus = entity.InstructionVerificationStatus.ToString(),
                InstructionVerifiedAt = entity.InstructionVerifiedAt,
                InstructionVerifiedByUserId = entity.InstructionVerifiedByUserId,
                IsCoveredByMcuPackage = entity.CoveringMcuOrderId != null
            };
        }

        /// <summary>
        /// Pesan <c>VAL-166</c> dan <c>VAL-157</c> — satu bunyi bagi setiap jalur yang menetapkan
        /// tanggal rencana.
        /// </summary>
        internal const string PlannedDateBeforeTodayMessage = "Tanggal rencana tidak boleh sebelum hari ini.";

        /// <summary>
        /// Hari ini menurut tanggal operasional WIB (<c>LAB-DEC-263</c>), bukan tanggal UTC —
        /// pukul 00.30 WIB masih tanggal UTC kemarin.
        /// </summary>
        internal static DateOnly TodayPlannedDate() =>
            DateOnly.FromDateTime(AppDateTimeHelper.OperationalDate());

        /// <summary>
        /// Tanggal rencana pesanan yang lahir (<c>LAB-DEC-253</c>, <c>VAL-166</c>): kosong berarti
        /// hari ini; tanggal ke depan dihormati apa adanya; tanggal sebelum hari ini ditolak
        /// <c>422</c>. Tidak ada batas atas (<c>LAB-DEC-264</c>).
        /// </summary>
        private static DateOnly ResolvePlannedDate(DateOnly? requested)
        {
            var today = TodayPlannedDate();

            if (requested.HasValue && requested.Value < today)
                throw new LabOrderValidationException(PlannedDateBeforeTodayMessage);

            return requested ?? today;
        }
    }

    /// <summary>
    /// Hasil pembatalan pesanan beserta ringkasan penyerahan fakta pembatalan untuk setiap
    /// sampel yang sebelumnya sudah dinyatakan layak.
    /// </summary>
    public sealed record LabOrderCancellationResult(
        LabOrderDetailResponse Order,
        List<LabBillingHandoffResponse> BillingHandoffs);

    /// <summary>
    /// Pelanggaran aturan isi permintaan pemesanan. Dipetakan menjadi <c>422</c>.
    ///
    /// Dibedakan dari <see cref="ArgumentException"/> yang tetap menjadi <c>400</c>, mengikuti
    /// pembagian yang sudah dipakai <c>LabSpecimenService</c>: <c>400</c> berarti permintaannya
    /// cacat bentuk, <c>422</c> berarti bentuknya benar tetapi isinya melanggar aturan bisnis.
    /// Matriks validasi menetapkan kode yang berbeda untuk aturan yang berbeda, dan layar
    /// membedakan keduanya.
    /// </summary>
    public sealed class LabOrderValidationException(string message) : Exception(message);

    /// <summary>
    /// Tindakan yang bertabrakan dengan keadaan pesanan saat ini. Dipetakan menjadi <c>409</c>.
    ///
    /// Dibedakan dari <see cref="LabOrderValidationException"/> yang menjadi <c>422</c>:
    /// <c>422</c> berarti isi permintaannya yang salah dan pemanggil dapat memperbaikinya,
    /// sedangkan <c>409</c> berarti permintaannya benar tetapi pesanannya sudah tidak berada
    /// pada keadaan yang menerimanya — memperbaiki isian tidak akan menolong. Matriks validasi
    /// menetapkan kode yang berbeda untuk keduanya, dan layar membedakannya.
    /// </summary>
    public sealed class LabOrderConflictException(string message) : Exception(message);

    /// <summary>
    /// Penyelesaian pesanan ditolak karena masih ada pemeriksaan tidak batal yang belum dirilis
    /// (<c>VAL-146</c>, <c>LAB-DEC-154</c>). Dipetakan menjadi <c>409</c>, dengan <see cref="Code"/>
    /// dan <see cref="Details"/> di dalam <c>errors</c> — pola Farmasi <c>DrugReturnController</c>
    /// (<c>LAB-API-v1</c> <c>r36</c> 31.3).
    ///
    /// Tersendiri, bukan <see cref="LabOrderConflictException"/>: yang itu hanya membawa pesan,
    /// sedangkan penolakan ini wajib menyebut <b>setiap</b> pemeriksaan yang menahan.
    /// </summary>
    public sealed class LabOrderCompletionBlockedException(IReadOnlyList<LabOrderCompletionBlockedItem> details)
        : Exception(MessageFor(details))
    {
        /// <summary><c>VAL-146</c> — juga bila bersama butir <c>VAL-202</c> (<c>r53</c> 48.7).</summary>
        public const string NotReleasedMessage =
            "Order belum dapat diselesaikan karena masih terdapat pemeriksaan yang belum dirilis.";

        /// <summary><c>VAL-202</c> — hanya bila seluruh butir kejadian kritis.</summary>
        public const string CriticalEventUnreportedMessage =
            "Order belum dapat diselesaikan karena masih ada hasil kritis yang belum dilaporkan.";

        private static string MessageFor(IReadOnlyList<LabOrderCompletionBlockedItem> details) =>
            details.Count > 0 && details.All(x => x.Kind == LabOrderCompletionBlockedItem.KindCriticalEventUnreported)
                ? CriticalEventUnreportedMessage
                : NotReleasedMessage;

        public string Code { get; } = "LAB_ORDER_COMPLETION_BLOCKED";

        public IReadOnlyList<LabOrderCompletionBlockedItem> Details { get; } = details;
    }
}
