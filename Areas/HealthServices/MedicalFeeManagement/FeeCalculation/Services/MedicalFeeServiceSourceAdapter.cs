using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.Models;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Models;
using QuilvianSystemBackend.Areas.HealthServices.ClinicalManagement.Enums;
using QuilvianSystemBackend.Areas.HealthServices.ClinicalManagement.Models;
using QuilvianSystemBackend.Areas.HealthServices.ClinicalManagement.Services;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Enums;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Models;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Models;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.MasterData.Models;
using QuilvianSystemBackend.Areas.HealthServices.OperatingRoomManagement.Enums;
using QuilvianSystemBackend.Areas.HealthServices.OperatingRoomManagement.Models;
using QuilvianSystemBackend.Areas.HealthServices.OpticalManagement.Enums;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Services
{
    /// <summary>
    /// Adapter penarik dan penormalisasi data layanan medis dari berbagai modul sumber (Kamar Operasi, Poliklinik/Rawat Inap,
    /// Laboratorium, dan Billing) ke dalam struktur seragam AdaptedServiceItem (MDF-DES-011, MF-DEC-003, MF-DEC-015, MDF-INTEGRATION-1.0 §2).
    /// Mengisolasi seluruh perbedaan teknis antar sumber layanan agar tidak merembes ke mesin perhitungan jasa medis.
    /// </summary>
    public class MedicalFeeServiceSourceAdapter
    {
        private static readonly TimeZoneInfo AsiaJakartaTimeZone = GetAsiaJakartaTimeZone();

        private static TimeZoneInfo GetAsiaJakartaTimeZone()
        {
            try
            {
                return TimeZoneInfo.FindSystemTimeZoneById("Asia/Jakarta");
            }
            catch (TimeZoneNotFoundException)
            {
                return TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time");
            }
        }

        private readonly ApplicationDbContext _dbContext;
        private readonly ILogger<MedicalFeeServiceSourceAdapter> _logger;

        public MedicalFeeServiceSourceAdapter(
            ApplicationDbContext dbContext,
            ILogger<MedicalFeeServiceSourceAdapter> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        /// <summary>
        /// Menarik seluruh layanan medis yang tagihannya difinalisasi pada rentang periode kalkulasi,
        /// memetakan pelaksana dan peran, serta mengambil nilai kotornya dari baris tagihan.
        /// Periode ditentukan oleh tanggal tagihan, bukan tanggal layanan (<c>MF-DEC-010</c>): layanan akhir bulan yang
        /// tagihannya baru final bulan berikutnya terhitung pada periode tagihan itu, dan layanan yang belum ditagih
        /// belum dihitung. Tanggal layanan tetap dipakai untuk memilih kesepakatan dan baris aturan tarif.
        /// </summary>
        public async Task<List<AdaptedServiceItem>> ExtractServicesForPeriodAsync(
            DateOnly periodStart,
            DateOnly periodEnd,
            CancellationToken ct = default)
        {
            var startUtc = periodStart.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            var endUtc = periodEnd.ToDateTime(TimeOnly.MaxValue, DateTimeKind.Utc);
            // Batas sebagai DateTimeOffset UTC (offset 0, syarat Npgsql untuk timestamptz). Perbandingan DateTimeOffset memakai
            // instan UTC, sehingga hasilnya sama dengan membandingkan .UtcDateTime, tetapi dapat diterjemahkan semua provider.
            var startOffset = new DateTimeOffset(startUtc);
            var endOffset = new DateTimeOffset(endUtc);

            _logger.LogInformation(
                "Memulai penarikan layanan medis untuk periode {Start} s.d. {End}",
                periodStart, periodEnd);

            // 1. Pemuatan referensi peran jasa medis dan pemetaannya
            var roles = await _dbContext.MstMedicalFeeRoles
                .AsNoTracking()
                .Where(r => !r.IsDelete && r.IsActive)
                .ToListAsync(ct);

            var primaryRole = roles.FirstOrDefault(r => r.IsPrimaryRole);
            var oprRoleMap = roles
                .Where(r => !string.IsNullOrWhiteSpace(r.OprTeamRoleMapping))
                .ToDictionary(r => r.OprTeamRoleMapping!.Trim(), r => r, StringComparer.OrdinalIgnoreCase);

            var roleByCodeMap = roles
                .Where(r => !string.IsNullOrWhiteSpace(r.RoleCode))
                .ToDictionary(r => r.RoleCode.Trim(), r => r, StringComparer.OrdinalIgnoreCase);

            // 2. Pemuatan pemetaan WorkforceProfileId -> DoctorId dan DoctorId -> DoctorName
            var doctors = await _dbContext.MstDoctors
                .AsNoTracking()
                .Where(d => !d.IsDelete)
                .Select(d => new { d.Id, DoctorName = d.FullName, d.WorkforceProfileId })
                .ToListAsync(ct);

            var doctorByWorkforceMap = doctors
                .Where(d => d.WorkforceProfileId != Guid.Empty)
                .GroupBy(d => d.WorkforceProfileId)
                .ToDictionary(g => g.Key, g => (Id: g.First().Id, DoctorName: g.First().DoctorName));

            var doctorByIdMap = doctors
                .ToDictionary(d => d.Id, d => d.DoctorName);

            // 3. Pemuatan baris tagihan Billing yang sudah final/closed pada rentang tanggal
            var invoiceItems = await _dbContext.BilInvoiceItems
                .AsNoTracking()
                .Include(i => i.Invoice)
                .Where(i => !i.IsDelete &&
                            i.Status == BillingInvoiceItemStatuses.Active &&
                            (i.Invoice.Status == BillingInvoiceStatuses.Final || i.Invoice.Status == BillingInvoiceStatuses.Closed) &&
                            i.Invoice.InvoiceDate.HasValue &&
                            i.Invoice.InvoiceDate.Value >= startOffset &&
                            i.Invoice.InvoiceDate.Value <= endOffset)
                .ToListAsync(ct);

            // Indeks pencarian cepat Billing item: key = "{SourceDomain}_{SourceDetailId}"
            var invoiceMap = invoiceItems
                .GroupBy(i => $"{i.SourceDomain}_{i.SourceDetailId}")
                .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

            var result = new List<AdaptedServiceItem>();

            // 4. Adaptasi Kamar Operasi (OPERATING_ROOM) — Dukungan tim penuh (T-25)
            var oprServices = await ExtractOperatingRoomServicesAsync(
                invoiceItems, invoiceMap, oprRoleMap, doctorByWorkforceMap, ct);
            result.AddRange(oprServices);

            // 5. Adaptasi Tindakan Klinis (PROCEDURE) — Pelaksana tunggal
            var procedureServices = await ExtractProcedureServicesAsync(
                invoiceItems, invoiceMap, primaryRole, ct);
            result.AddRange(procedureServices);

            // 6. Adaptasi Laboratorium (LABORATORY) — Pelaksana tunggal (T-39)
            var labServices = await ExtractLaboratoryServicesAsync(
                invoiceItems, primaryRole, ct);
            result.AddRange(labServices);

            // 6b. Adaptasi pemeriksaan refraksi Optik (OPTICAL) — BE-OPT-051, OPT-DEC-055: RO dan Sp.M berhak jasa medis
            var opticalServices = await ExtractOpticalExamServicesAsync(
                invoiceItems, invoiceMap, primaryRole, doctorByWorkforceMap, ct);
            result.AddRange(opticalServices);

            // 7. Adaptasi Entri Bebas Kasir (ADHOC & ADHOC_CATALOG) — Terkunci MDF-INTEGRATION-1.1 §5 (BE-MDF-015)
            var adhocServices = ExtractAdhocBillingServices(
                invoiceItems, primaryRole, roleByCodeMap, doctorByIdMap);
            result.AddRange(adhocServices);

            // 8. Adaptasi Konsultasi Poli (CONSULTATION) — satu dokter, peran utama (MF-DEC-022, MF-DEC-023)
            var consultationServices = await ExtractConsultationServicesAsync(
                invoiceItems, primaryRole, doctorByIdMap, ct);
            result.AddRange(consultationServices);

            // 9. Adaptasi Visite Dokter Rawat Inap (PHYSICIAN_VISIT) — dokter pelaksana, peran utama (MF-DEC-026)
            var visitServices = await ExtractPhysicianVisitServicesAsync(
                invoiceItems, primaryRole, doctorByIdMap, ct);
            result.AddRange(visitServices);

            // CATATAN PENTING (T-38, MF-DEC-015):
            // Layanan Radiologi DIABAIKAN SEPENUHNYA — tidak ditarik, tidak dihitung, dan tidak dicatat ke unresolved.

            _logger.LogInformation(
                "Penarikan layanan selesai. Total {Count} item diadaptasi (Kamar Operasi: {Opr}, Klinis: {Proc}, Lab: {Lab}, Optik: {Optical}, Adhoc: {Adhoc}, Konsultasi: {Consultation}, Visite: {Visit})",
                result.Count, oprServices.Count, procedureServices.Count, labServices.Count, opticalServices.Count, adhocServices.Count,
                consultationServices.Count, visitServices.Count);

            return result;
        }

        // =====================================================================
        // 4. Sumber Kamar Operasi (OPERATING_ROOM)
        // =====================================================================

        /// <summary>
        /// Menarik kasus operasi beserta seluruh anggota timnya (OprTeamMember).
        /// Satu operasi dengan 3 anggota tim menghasilkan tepat 3 rincian (T-25, MDF-DES-013).
        /// </summary>
        private async Task<List<AdaptedServiceItem>> ExtractOperatingRoomServicesAsync(
            List<BilInvoiceItem> invoiceItems,
            Dictionary<string, BilInvoiceItem> invoiceMap,
            Dictionary<string, MstMedicalFeeRole> oprRoleMap,
            Dictionary<Guid, (Guid Id, string DoctorName)> doctorByWorkforceMap,
            CancellationToken ct)
        {
            var items = new List<AdaptedServiceItem>();

            // Kasus yang ikut periode ini = kasus yang tagihan operasinya final pada periode ini, lewat kunci yang sama
            // dengan pencarian nilai dasar di bawah.
            var oprSourceIds = SourceIds(invoiceItems, MdfServiceSourceDomains.OperatingRoom);
            var procedureSourceIds = SourceIds(invoiceItems, MdfServiceSourceDomains.Procedure);

            if (oprSourceIds.Count == 0 && procedureSourceIds.Count == 0)
            {
                return items;
            }

            var oprCases = await _dbContext.Set<OprCase>()
                .AsNoTracking()
                .Include(c => c.TeamMembers.Where(m => !m.IsDelete && m.IsCurrent))
                .ThenInclude(m => m.Workforce)
                .Include(c => c.Procedures.Where(p => !p.IsDelete))
                .ThenInclude(p => p.PatientProcedure)
                .Where(c => !c.IsDelete &&
                            c.Status != OprCaseStatus.Cancelled &&
                            c.Status != OprCaseStatus.Rejected &&
                            (oprSourceIds.Contains(c.Id) ||
                             c.Procedures.Any(p => !p.IsDelete &&
                                                   (oprSourceIds.Contains(p.Id) ||
                                                    procedureSourceIds.Contains(p.PatientProcedureId)))))
                .ToListAsync(ct);

            foreach (var oprCase in oprCases)
            {
                var serviceDate = DateOnly.FromDateTime(oprCase.RequestedAt);

                // Mencari tagihan billing yang berkaitan dengan OprCase
                BilInvoiceItem? invoiceItem = null;
                if (!invoiceMap.TryGetValue($"OPERATING_ROOM_{oprCase.Id}", out invoiceItem))
                {
                    // Fallback bila ditagihkan per prosedur kasus
                    foreach (var proc in oprCase.Procedures)
                    {
                        if (invoiceMap.TryGetValue($"OPERATING_ROOM_{proc.Id}", out invoiceItem) ||
                            invoiceMap.TryGetValue($"PROCEDURE_{proc.PatientProcedureId}", out invoiceItem))
                        {
                            break;
                        }
                    }
                }

                // Nilai kotor dasar baris tagihan sebelum diskon (MDF-DES-012)
                var baseAmount = invoiceItem != null
                    ? (invoiceItem.Quantity * invoiceItem.UnitPrice)
                    : 0m;

                var tariffId = invoiceItem?.TariffId;
                var tariffCategoryId = invoiceItem?.CategoryId;

                // Bila belum ada anggota tim yang terdaftar pada kasus operasi
                if (!oprCase.TeamMembers.Any())
                {
                    items.Add(new AdaptedServiceItem
                    {
                        SourceDomain = MdfServiceSourceDomains.OperatingRoom,
                        SourceDetailId = oprCase.Id.ToString(),
                        InvoiceItemId = invoiceItem?.Id,
                        TariffId = tariffId,
                        TariffCategoryId = tariffCategoryId,
                        ServiceDescription = $"Operasi {oprCase.CaseNumber}: {oprCase.Indication}",
                        ServiceDate = serviceDate,
                        BaseAmount = baseAmount,
                        PayeeType = MdfPayeeTypes.Doctor,
                        PayeeReferenceId = null,
                        PayeeName = string.Empty,
                        RoleId = null,
                        UnresolvedReason = MdfUnresolvedReasons.PerformerMissing,
                        UnresolvedReasonDetail = $"Kasus operasi {oprCase.CaseNumber} belum memiliki anggota tim operasi terdaftar."
                    });
                    continue;
                }

                // T-25: Setiap anggota tim menghasilkan tepat satu rincian mandiri
                foreach (var member in oprCase.TeamMembers)
                {
                    var sourceDetailId = $"{oprCase.Id}/{member.Id}";

                    // Pemetaan peran OprTeamRole ke MstMedicalFeeRole (MDF-VAL 5.5)
                    var roleMappingKey = member.Role.ToString();
                    oprRoleMap.TryGetValue(roleMappingKey, out var feeRole);

                    // Pemetaan pelaksana (WorkforceId -> MstDoctor atau MstWorkforceProfile)
                    Guid? payeeReferenceId = null;
                    var payeeType = MdfPayeeTypes.Doctor;
                    var payeeName = string.Empty;

                    if (member.WorkforceId != Guid.Empty)
                    {
                        if (doctorByWorkforceMap.TryGetValue(member.WorkforceId, out var doc))
                        {
                            payeeType = MdfPayeeTypes.Doctor;
                            payeeReferenceId = doc.Id;
                            payeeName = doc.DoctorName;
                        }
                        else
                        {
                            payeeType = MdfPayeeTypes.Workforce;
                            payeeReferenceId = member.WorkforceId;
                            payeeName = member.Workforce?.DisplayName ?? "Tenaga Medis Kamar Operasi";
                        }
                    }

                    string? unresolvedReason = null;
                    string? unresolvedReasonDetail = null;

                    if (!payeeReferenceId.HasValue || payeeReferenceId.Value == Guid.Empty)
                    {
                        unresolvedReason = MdfUnresolvedReasons.PerformerMissing;
                        unresolvedReasonDetail = $"Anggota tim operasi ({member.Role}) belum memiliki data tenaga kerja/dokter sah.";
                    }
                    else if (feeRole == null)
                    {
                        unresolvedReason = MdfUnresolvedReasons.RoleUnmapped;
                        unresolvedReasonDetail = $"Peran kamar operasi '{member.Role}' belum dipetakan ke MstMedicalFeeRole.";
                    }

                    items.Add(new AdaptedServiceItem
                    {
                        SourceDomain = MdfServiceSourceDomains.OperatingRoom,
                        SourceDetailId = sourceDetailId,
                        InvoiceItemId = invoiceItem?.Id,
                        TariffId = tariffId,
                        TariffCategoryId = tariffCategoryId,
                        ServiceDescription = $"Operasi {oprCase.CaseNumber} - {member.Role}",
                        ServiceDate = serviceDate,
                        BaseAmount = baseAmount,
                        PayeeType = payeeType,
                        PayeeReferenceId = payeeReferenceId,
                        PayeeName = payeeName,
                        RoleId = feeRole?.Id,
                        RoleCode = feeRole?.RoleCode,
                        RoleName = feeRole?.RoleName,
                        IsPrimaryRole = member.IsLead || (feeRole?.IsPrimaryRole ?? false),
                        UnresolvedReason = unresolvedReason,
                        UnresolvedReasonDetail = unresolvedReasonDetail
                    });
                }
            }

            return items;
        }

        // =====================================================================
        // 5. Sumber Tindakan Klinis (PROCEDURE)
        // =====================================================================

        /// <summary>
        /// Menarik tindakan poliklinik dan rawat inap dari TrxPatientProcedure.
        /// Pelaksana tunggal (DoctorId) dengan peran utama (IsPrimaryRole = true) (MDF-INTEGRATION-1.0 §2.2).
        /// Tindakan yang dibatalkan tidak dihitung. Status <c>Planned</c>/<c>Ordered</c> sengaja tetap dihitung: tindakan
        /// poli baru menjadi <c>Completed</c> saat konsultasinya difinalkan (MF-DEC-031) dan data sebelum aturan itu
        /// tetap <c>Planned</c>, sehingga menyaring <c>Completed</c> saja akan membuang jasa tindakan dokter.
        /// </summary>
        private async Task<List<AdaptedServiceItem>> ExtractProcedureServicesAsync(
            List<BilInvoiceItem> invoiceItems,
            Dictionary<string, BilInvoiceItem> invoiceMap,
            MstMedicalFeeRole? primaryRole,
            CancellationToken ct)
        {
            var items = new List<AdaptedServiceItem>();

            var procedureIds = SourceIds(invoiceItems, MdfServiceSourceDomains.Procedure);
            if (procedureIds.Count == 0)
            {
                return items;
            }

            var procedures = await _dbContext.Set<TrxPatientProcedure>()
                .AsNoTracking()
                .Include(p => p.Doctor)
                .Where(p => !p.IsDelete &&
                            !p.IsCancel &&
                            p.ProcedureStatus != PatientProcedureStatus.Cancelled &&
                            !p.IsSurgeryRelated && // Tindakan operasi ditangani oleh modul Kamar Operasi
                            procedureIds.Contains(p.Id))
                .ToListAsync(ct);

            foreach (var proc in procedures)
            {
                var sourceDetailId = proc.Id.ToString();
                var serviceDate = DateOnly.FromDateTime(proc.ProcedureDateTime);

                if (!invoiceMap.TryGetValue($"PROCEDURE_{sourceDetailId}", out var invoiceItem))
                {
                    continue;
                }

                var baseAmount = invoiceItem.Quantity * invoiceItem.UnitPrice;
                var tariffId = invoiceItem.TariffId ?? proc.TariffId;
                var tariffCategoryId = invoiceItem.CategoryId;

                string? unresolvedReason = null;
                string? unresolvedReasonDetail = null;

                Guid? payeeReferenceId = proc.DoctorId != Guid.Empty ? proc.DoctorId : null;

                if (!payeeReferenceId.HasValue)
                {
                    unresolvedReason = MdfUnresolvedReasons.PerformerMissing;
                    unresolvedReasonDetail = $"Tindakan medis '{proc.ProcedureNameSnapshot}' belum memiliki dokter pelaksana (DoctorId).";
                }
                else if (primaryRole == null)
                {
                    unresolvedReason = MdfUnresolvedReasons.RoleUnmapped;
                    unresolvedReasonDetail = "Peran utama (IsPrimaryRole = true) belum dikonfigurasi pada data induk peran jasa medis.";
                }

                items.Add(new AdaptedServiceItem
                {
                    SourceDomain = MdfServiceSourceDomains.Procedure,
                    SourceDetailId = sourceDetailId,
                    InvoiceItemId = invoiceItem.Id,
                    TariffId = tariffId,
                    TariffCategoryId = tariffCategoryId,
                    ServiceDescription = proc.ProcedureNameSnapshot,
                    ServiceDate = serviceDate,
                    BaseAmount = baseAmount,
                    PayeeType = MdfPayeeTypes.Doctor,
                    PayeeReferenceId = payeeReferenceId,
                    PayeeName = proc.Doctor?.FullName ?? string.Empty,
                    RoleId = primaryRole?.Id,
                    RoleCode = primaryRole?.RoleCode,
                    RoleName = primaryRole?.RoleName,
                    IsPrimaryRole = true,
                    UnresolvedReason = unresolvedReason,
                    UnresolvedReasonDetail = unresolvedReasonDetail
                });
            }

            return items;
        }

        // =====================================================================
        // 6b. Sumber Optik (OPTICAL)
        // =====================================================================

        /// <summary>
        /// Menarik pemeriksaan refraksi Optik final yang tagihannya final pada periode (<c>BE-OPT-051</c>, <c>INT-OPT-08</c>, <c>OPT-DEC-055</c>).
        /// Satu pemeriksaan = satu layanan, berapa pun revisinya (revisi tidak menagih ulang, <c>OPT-DEC-047</c>).
        /// Pelaksana = pemeriksa: Sp.M yang punya data dokter dibayar sebagai <c>Doctor</c>, RO sebagai <c>Workforce</c>
        /// (pola anggota tim Kamar Operasi). Nilai dasar dari baris tagihan final <c>OPTICAL</c> pemeriksaan itu
        /// (<c>SourceDetailId</c> = id pemeriksaan, <c>BE-OPT-030</c>); belum ditagih → belum dihitung.
        /// </summary>
        private async Task<List<AdaptedServiceItem>> ExtractOpticalExamServicesAsync(
            List<BilInvoiceItem> invoiceItems,
            Dictionary<string, BilInvoiceItem> invoiceMap,
            MstMedicalFeeRole? primaryRole,
            Dictionary<Guid, (Guid Id, string DoctorName)> doctorByWorkforceMap,
            CancellationToken ct)
        {
            var items = new List<AdaptedServiceItem>();

            var examIds = SourceIds(invoiceItems, MdfServiceSourceDomains.Optical);
            if (examIds.Count == 0)
            {
                return items;
            }

            var exams = await _dbContext.OptRefractionExams
                .AsNoTracking()
                .Where(x => !x.IsDelete &&
                            x.Status == OptRefractionExamStatus.Final &&
                            x.FinalizedAt.HasValue &&
                            examIds.Contains(x.Id))
                .Select(x => new { x.Id, x.ExamNumber, x.ExaminerWorkforceProfileId, FinalizedAt = x.FinalizedAt!.Value })
                .ToListAsync(ct);

            var workforceIds = exams.Select(x => x.ExaminerWorkforceProfileId).Distinct().ToList();
            var workforceNames = await _dbContext.MstWorkforceProfiles
                .AsNoTracking()
                .Where(w => workforceIds.Contains(w.Id))
                .ToDictionaryAsync(w => w.Id, w => w.DisplayName, ct);

            foreach (var exam in exams)
            {
                var sourceDetailId = exam.Id.ToString();
                var serviceDate = DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(
                    DateTime.SpecifyKind(exam.FinalizedAt, DateTimeKind.Utc), AsiaJakartaTimeZone));

                invoiceMap.TryGetValue($"{MdfServiceSourceDomains.Optical}_{sourceDetailId}", out var invoiceItem);

                Guid? payeeReferenceId = null;
                var payeeType = MdfPayeeTypes.Workforce;
                var payeeName = string.Empty;
                if (exam.ExaminerWorkforceProfileId != Guid.Empty)
                {
                    if (doctorByWorkforceMap.TryGetValue(exam.ExaminerWorkforceProfileId, out var doc))
                    {
                        payeeType = MdfPayeeTypes.Doctor;
                        payeeReferenceId = doc.Id;
                        payeeName = doc.DoctorName;
                    }
                    else
                    {
                        payeeReferenceId = exam.ExaminerWorkforceProfileId;
                        payeeName = workforceNames.GetValueOrDefault(exam.ExaminerWorkforceProfileId) ?? string.Empty;
                    }
                }

                string? unresolvedReason = null;
                string? unresolvedReasonDetail = null;
                if (!payeeReferenceId.HasValue)
                {
                    unresolvedReason = MdfUnresolvedReasons.PerformerMissing;
                    unresolvedReasonDetail = $"Pemeriksaan refraksi {exam.ExamNumber} belum memiliki pemeriksa.";
                }
                else if (primaryRole == null)
                {
                    unresolvedReason = MdfUnresolvedReasons.RoleUnmapped;
                    unresolvedReasonDetail = "Peran utama (IsPrimaryRole = true) belum dikonfigurasi pada data induk peran jasa medis.";
                }

                items.Add(new AdaptedServiceItem
                {
                    SourceDomain = MdfServiceSourceDomains.Optical,
                    SourceDetailId = sourceDetailId,
                    InvoiceItemId = invoiceItem?.Id,
                    TariffId = invoiceItem?.TariffId,
                    TariffCategoryId = invoiceItem?.CategoryId,
                    ServiceDescription = $"Pemeriksaan Refraksi {exam.ExamNumber}",
                    ServiceDate = serviceDate,
                    BaseAmount = invoiceItem != null ? invoiceItem.Quantity * invoiceItem.UnitPrice : 0m,
                    PayeeType = payeeType,
                    PayeeReferenceId = payeeReferenceId,
                    PayeeName = payeeName,
                    RoleId = primaryRole?.Id,
                    RoleCode = primaryRole?.RoleCode,
                    RoleName = primaryRole?.RoleName,
                    IsPrimaryRole = true,
                    UnresolvedReason = unresolvedReason,
                    UnresolvedReasonDetail = unresolvedReasonDetail
                });
            }

            return items;
        }

        // =====================================================================
        // 6. Sumber Laboratorium (LABORATORY)
        // =====================================================================

        /// <summary>
        /// Menarik jasa laboratorium dari baris tagihan yang final pada periode. Satu baris tagihan = satu rincian, karena
        /// tarif dan aturan bagi hasilnya bisa berbeda antar pemeriksaan dalam satu order.
        /// Baris tagihan menunjuk pemeriksaan (<c>LabExamination</c>), wadah peninggalan (<c>LabSpecimen</c>), order, atau
        /// tindakan yang dipesan (jalur rawat inap), sehingga order dicari lewat keempatnya.
        /// <c>SourceDetailId</c> rincian = "{LabOrderId}/{id pada baris tagihan}".
        /// Pelaksana adalah ExaminerDoctorId. Bila kosong, dicatat sebagai PERFORMER_MISSING (T-39, MDF-INTEGRATION-1.0 §2.3).
        /// </summary>
        private async Task<List<AdaptedServiceItem>> ExtractLaboratoryServicesAsync(
            List<BilInvoiceItem> invoiceItems,
            MstMedicalFeeRole? primaryRole,
            CancellationToken ct)
        {
            var items = new List<AdaptedServiceItem>();

            var labItems = invoiceItems
                .Where(i => string.Equals(i.SourceDomain, MdfServiceSourceDomains.Laboratory, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (labItems.Count == 0)
            {
                return items;
            }

            var sourceIds = SourceIds(labItems, MdfServiceSourceDomains.Laboratory);

            var orderByExamination = await _dbContext.LabExaminations
                .AsNoTracking()
                .Where(x => sourceIds.Contains(x.Id))
                .ToDictionaryAsync(x => x.Id, x => x.LabOrderId, ct);

            var orderBySpecimen = await _dbContext.LabSpecimens
                .AsNoTracking()
                .Where(x => sourceIds.Contains(x.Id))
                .ToDictionaryAsync(x => x.Id, x => x.LabOrderId, ct);

            // Sisanya menunjuk order atau tindakan yang dipesan; keduanya dicari dari kunjungan pada tagihannya.
            var encounterIds = labItems.Select(i => i.Invoice.EncounterId).Distinct().ToList();
            var linkedOrderIds = orderByExamination.Values.Concat(orderBySpecimen.Values).Distinct().ToList();

            var labOrders = await _dbContext.Set<LabOrder>()
                .AsNoTracking()
                .Where(l => linkedOrderIds.Contains(l.Id) || sourceIds.Contains(l.Id) || encounterIds.Contains(l.EncounterId))
                .ToListAsync(ct);

            var orderById = labOrders.ToDictionary(l => l.Id);
            var allOrderIds = orderById.Keys.ToList();

            var orderedProcedures = await _dbContext.LabOrderedProcedures
                .AsNoTracking()
                .Where(x => !x.IsDelete && allOrderIds.Contains(x.LabOrderId))
                .Select(x => new { x.LabOrderId, x.ProcedureId })
                .ToListAsync(ct);

            var orderIdsByProcedure = orderedProcedures
                .GroupBy(x => x.ProcedureId)
                .ToDictionary(g => g.Key, g => g.Select(x => x.LabOrderId).ToHashSet());

            // Memuat nama dokter pemeriksa bila ada
            var examinerDoctorIds = labOrders
                .Where(l => l.ExaminerDoctorId.HasValue && l.ExaminerDoctorId.Value != Guid.Empty)
                .Select(l => l.ExaminerDoctorId!.Value)
                .Distinct()
                .ToList();

            var examinerDoctorMap = await _dbContext.MstDoctors
                .AsNoTracking()
                .Where(d => examinerDoctorIds.Contains(d.Id))
                .ToDictionaryAsync(d => d.Id, d => d.FullName, ct);

            foreach (var item in labItems)
            {
                Guid.TryParse(item.SourceDetailId, out var sourceId);

                LabOrder? lab = null;
                if (orderByExamination.TryGetValue(sourceId, out var orderId) ||
                    orderBySpecimen.TryGetValue(sourceId, out orderId))
                {
                    lab = orderById.GetValueOrDefault(orderId);
                }
                else if (!orderById.TryGetValue(sourceId, out lab))
                {
                    // Jalur rawat inap menagih per tindakan: order pada kunjungan yang sama, utamakan yang sudah punya pemeriksa.
                    var byProcedure = orderIdsByProcedure.GetValueOrDefault(sourceId);
                    lab = labOrders
                        .Where(l => l.EncounterId == item.Invoice.EncounterId &&
                                    !l.IsDelete &&
                                    l.OrderStatus != LabOrderStatus.Cancelled &&
                                    (l.ProcedureId == sourceId || (byProcedure != null && byProcedure.Contains(l.Id))))
                        .OrderByDescending(l => l.ExaminerDoctorId.HasValue)
                        .ThenBy(l => l.RequestedAt)
                        .FirstOrDefault();
                }

                // Order yang dibatalkan atau dihapus tidak menjadi hak jasa.
                if (lab != null && (lab.IsDelete || lab.OrderStatus == LabOrderStatus.Cancelled))
                {
                    continue;
                }

                var serviceDate = DateOnly.FromDateTime(lab?.CompletedAt ?? lab?.RequestedAt ?? item.SourceOccurredAt.UtcDateTime);

                string? unresolvedReason = null;
                string? unresolvedReasonDetail = null;

                // T-39: LabOrder tanpa ExaminerDoctorId ditandai PERFORMER_MISSING
                Guid? payeeReferenceId = lab?.ExaminerDoctorId is Guid examinerId && examinerId != Guid.Empty
                    ? examinerId
                    : null;

                var payeeName = string.Empty;
                if (payeeReferenceId.HasValue && examinerDoctorMap.TryGetValue(payeeReferenceId.Value, out var name))
                {
                    payeeName = name;
                }

                if (!payeeReferenceId.HasValue)
                {
                    unresolvedReason = MdfUnresolvedReasons.PerformerMissing;
                    unresolvedReasonDetail = lab == null
                        ? $"Pesanan laboratorium sumber untuk baris tagihan '{item.DescriptionSnapshot}' tidak ditemukan."
                        : $"Pesanan laboratorium {lab.OrderNumber} belum memiliki dokter pemeriksa (ExaminerDoctorId).";
                }
                else if (primaryRole == null)
                {
                    unresolvedReason = MdfUnresolvedReasons.RoleUnmapped;
                    unresolvedReasonDetail = "Peran utama (IsPrimaryRole = true) belum dikonfigurasi pada data induk peran jasa medis.";
                }

                items.Add(new AdaptedServiceItem
                {
                    SourceDomain = MdfServiceSourceDomains.Laboratory,
                    SourceDetailId = lab == null ? item.SourceDetailId : $"{lab.Id}/{item.SourceDetailId}",
                    InvoiceItemId = item.Id,
                    TariffId = item.TariffId,
                    TariffCategoryId = item.CategoryId,
                    ServiceDescription = lab == null
                        ? item.DescriptionSnapshot
                        : $"Pemeriksaan Lab {lab.OrderNumber} - {item.DescriptionSnapshot}",
                    ServiceDate = serviceDate,
                    BaseAmount = item.Quantity * item.UnitPrice, // Nilai kotor sebelum diskon (MDF-DES-012)
                    PayeeType = MdfPayeeTypes.Doctor,
                    PayeeReferenceId = payeeReferenceId,
                    PayeeName = payeeName,
                    RoleId = primaryRole?.Id,
                    RoleCode = primaryRole?.RoleCode,
                    RoleName = primaryRole?.RoleName,
                    IsPrimaryRole = true,
                    UnresolvedReason = unresolvedReason,
                    UnresolvedReasonDetail = unresolvedReasonDetail
                });
            }

            return items;
        }

        /// <summary>Id sumber pada baris tagihan satu domain, untuk menarik catatan asalnya.</summary>
        private static List<Guid> SourceIds(IEnumerable<BilInvoiceItem> invoiceItems, string sourceDomain) =>
            invoiceItems
                .Where(i => string.Equals(i.SourceDomain, sourceDomain, StringComparison.OrdinalIgnoreCase))
                .Select(i => Guid.TryParse(i.SourceDetailId, out var id) ? id : Guid.Empty)
                .Where(id => id != Guid.Empty)
                .Distinct()
                .ToList();

        // =====================================================================
        // 7. Sumber Adhoc Billing (ADHOC & ADHOC_CATALOG)
        // =====================================================================

        /// <summary>
        /// Menarik entri bebas kasir yang mengandung hak jasa (IsFeeBearing == true)
        /// sesuai kontrak terkunci MDF-INTEGRATION-1.1 §5 (locked 27 Oktober 2026, MDF-DES-021, BE-MDF-015).
        /// Menutup celah G1–G4:
        /// - G1 & T-104: Memetakan PerformerType mentah (DOCTOR/WORKFORCE) ke MdfPayeeTypes (Doctor/Workforce). Nilai lain -> PERFORMER_MISSING.
        /// - G2 & T-105: Memakai PerformerRoleCode jika terisi; tidak dikenal/nonaktif -> ROLE_UNMAPPED; kosong -> peran utama aktif.
        /// - G3 & T-106: Mengonversi SourceOccurredAt ke zona waktu Asia/Jakarta (WIB) sehingga layanan pukul 23.30 WIB jatuh pada tanggal WIB.
        /// - G4: Komentar kontrak §5 disesuaikan dengan versi 1.1 yang terkunci.
        /// - T-103: Baris IsFeeBearing == false tidak dihitung dan TIDAK dicatat ke daftar belum dapat dihitung (unresolved).
        /// - T-107: Entri bebas ADHOC tanpa tarif (TariffId == null) dihitung memakai baris tarif bawaan peran (MF-OQ-012 pilihan A).
        /// </summary>
        private List<AdaptedServiceItem> ExtractAdhocBillingServices(
            List<BilInvoiceItem> invoiceItems,
            MstMedicalFeeRole? primaryRole,
            Dictionary<string, MstMedicalFeeRole> roleByCodeMap,
            Dictionary<Guid, string> doctorByIdMap)
        {
            var items = new List<AdaptedServiceItem>();

            // T-103, Rule 5.3: Baris dengan IsFeeBearing == false tidak dihitung dan TIDAK dicatat PERFORMER_MISSING.
            var feeBearingItems = invoiceItems
                .Where(i => i.IsFeeBearing &&
                            (i.SourceDomain == MdfServiceSourceDomains.Adhoc ||
                             i.SourceDomain == MdfServiceSourceDomains.AdhocCatalog))
                .ToList();

            foreach (var item in feeBearingItems)
            {
                // G3 & T-106: Tanggal layanan dari SourceOccurredAt dikonversi ke tanggal Asia/Jakarta (WIB).
                // Layanan pukul 23.30 WIB jatuh pada tanggal WIB, bukan tanggal UTC.
                DateTimeOffset sourceTime = item.SourceOccurredAt != default && item.SourceOccurredAt > DateTimeOffset.MinValue
                    ? item.SourceOccurredAt
                    : (item.Invoice.InvoiceDate ?? DateTimeOffset.UtcNow);

                var localTime = TimeZoneInfo.ConvertTime(sourceTime, AsiaJakartaTimeZone);
                var serviceDate = DateOnly.FromDateTime(localTime.DateTime);

                var baseAmount = item.Quantity * item.UnitPrice; // Nilai kotor sebelum diskon (MDF-DES-012)

                string? unresolvedReason = null;
                string? unresolvedReasonDetail = null;

                // G1 & T-104: Pemetaan PerformerType mentah ke MdfPayeeTypes (Doctor / Workforce).
                // Nilai kosong atau lain TIDAK menebak Doctor, melainkan ditandai PERFORMER_MISSING (MDF-VAL-1.0 §5.3).
                string payeeType;
                if (string.Equals(item.PerformerType, BillingPerformerTypes.Doctor, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(item.PerformerType, "Doctor", StringComparison.OrdinalIgnoreCase))
                {
                    payeeType = MdfPayeeTypes.Doctor;
                }
                else if (string.Equals(item.PerformerType, BillingPerformerTypes.Workforce, StringComparison.OrdinalIgnoreCase) ||
                         string.Equals(item.PerformerType, "Workforce", StringComparison.OrdinalIgnoreCase))
                {
                    payeeType = MdfPayeeTypes.Workforce;
                }
                else
                {
                    payeeType = string.IsNullOrWhiteSpace(item.PerformerType) ? "UNKNOWN" : item.PerformerType.Trim();
                    unresolvedReason = MdfUnresolvedReasons.PerformerMissing;
                    unresolvedReasonDetail = $"Jenis pelaksana jasa ('{item.PerformerType}') pada entri kasir '{item.DescriptionSnapshot}' tidak valid atau tidak dikenal (wajib DOCTOR atau WORKFORCE).";
                }

                if (!item.PerformerReferenceId.HasValue || item.PerformerReferenceId.Value == Guid.Empty)
                {
                    unresolvedReason = MdfUnresolvedReasons.PerformerMissing;
                    unresolvedReasonDetail = $"Item tagihan bebas '{item.DescriptionSnapshot}' belum memiliki rujukan pelaksana jasa (PerformerReferenceId kosong).";
                }

                // G2 & T-105: Pemilihan peran berdasarkan PerformerRoleCode
                MstMedicalFeeRole? targetRole = null;
                if (string.IsNullOrWhiteSpace(item.PerformerRoleCode))
                {
                    // PerformerRoleCode kosong -> gunakan peran utama aktif
                    if (primaryRole != null)
                    {
                        targetRole = primaryRole;
                    }
                    else if (unresolvedReason == null)
                    {
                        unresolvedReason = MdfUnresolvedReasons.RoleUnmapped;
                        unresolvedReasonDetail = "Peran utama (IsPrimaryRole = true) belum dikonfigurasi pada data induk peran jasa medis.";
                    }
                }
                else
                {
                    // PerformerRoleCode terisi -> cari peran aktif yang cocok pada data induk peran
                    var roleCode = item.PerformerRoleCode.Trim();
                    if (roleByCodeMap.TryGetValue(roleCode, out var matchedRole) && matchedRole.IsActive)
                    {
                        targetRole = matchedRole;
                    }
                    else if (unresolvedReason == null)
                    {
                        unresolvedReason = MdfUnresolvedReasons.RoleUnmapped;
                        unresolvedReasonDetail = $"Kode peran pelaksana '{roleCode}' tidak ditemukan atau nonaktif pada data induk peran jasa medis.";
                    }
                }

                // Nama penerima jika bertipe Doctor dan terdaftar di master dokter
                var payeeName = string.Empty;
                if (payeeType == MdfPayeeTypes.Doctor && item.PerformerReferenceId.HasValue &&
                    doctorByIdMap.TryGetValue(item.PerformerReferenceId.Value, out var docName))
                {
                    payeeName = docName;
                }

                items.Add(new AdaptedServiceItem
                {
                    SourceDomain = item.SourceDomain,
                    SourceDetailId = item.SourceDetailId,
                    InvoiceItemId = item.Id,
                    TariffId = item.TariffId,
                    TariffCategoryId = item.CategoryId,
                    ServiceDescription = item.DescriptionSnapshot,
                    ServiceDate = serviceDate,
                    BaseAmount = baseAmount,
                    PayeeType = payeeType,
                    PayeeReferenceId = item.PerformerReferenceId,
                    PayeeName = payeeName,
                    RoleId = targetRole?.Id,
                    RoleCode = targetRole?.RoleCode,
                    RoleName = targetRole?.RoleName,
                    IsPrimaryRole = targetRole?.IsPrimaryRole ?? false,
                    UnresolvedReason = unresolvedReason,
                    UnresolvedReasonDetail = unresolvedReasonDetail
                });
            }

            return items;
        }

        // =====================================================================
        // 9. Sumber Visite Dokter Rawat Inap (PHYSICIAN_VISIT)
        // =====================================================================

        /// <summary>
        /// Menarik jasa visite dokter yang sudah ditagihkan (<c>MF-DEC-026</c>, <c>MF-DEC-028</c>). Sama seperti
        /// konsultasi, titik awalnya baris tagihan final. Satu baris tagihan mewakili satu dokter pada satu tanggal
        /// perawatan; dokternya dibaca dari fakta klinis terakhir baris itu. Peran utama dipakai untuk seluruh
        /// peran visite karena pemetaan peran (<c>MF-DEC-025</c>) belum dibangun.
        /// </summary>
        private async Task<List<AdaptedServiceItem>> ExtractPhysicianVisitServicesAsync(
            List<BilInvoiceItem> invoiceItems,
            MstMedicalFeeRole? primaryRole,
            Dictionary<Guid, string> doctorByIdMap,
            CancellationToken ct)
        {
            var items = new List<AdaptedServiceItem>();

            var visitItems = invoiceItems
                .Where(i => string.Equals(i.SourceDomain, MdfServiceSourceDomains.PhysicianVisit, StringComparison.OrdinalIgnoreCase))
                .GroupBy(i => i.SourceDetailId, StringComparer.OrdinalIgnoreCase)
                .Select(g => g.First())
                .ToList();

            if (visitItems.Count == 0)
            {
                return items;
            }

            var charges = await PhysicianVisitBillingSource.LoadAsync(
                _dbContext,
                visitItems
                    .Select(i => Guid.TryParse(i.SourceDetailId, out var id) ? id : Guid.Empty)
                    .Where(id => id != Guid.Empty)
                    .ToList(),
                ct);

            foreach (var item in visitItems)
            {
                var charge = Guid.TryParse(item.SourceDetailId, out var dayKey)
                    ? charges.GetValueOrDefault(dayKey)
                    : null;

                // Seluruh visite hari itu sudah dibatalkan: tidak ada hak jasa walau barisnya sudah terlanjur final.
                if (charge is { IsCancelled: true })
                {
                    continue;
                }

                var serviceDate = charge != null
                    ? PhysicianVisitBillingKey.ServiceDate(charge.VisitDateTime)
                    : DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(item.SourceOccurredAt, AsiaJakartaTimeZone).DateTime);

                Guid? payeeReferenceId = charge != null && charge.DoctorId != Guid.Empty
                    ? charge.DoctorId
                    : null;

                string? unresolvedReason = null;
                string? unresolvedReasonDetail = null;

                if (!payeeReferenceId.HasValue)
                {
                    unresolvedReason = MdfUnresolvedReasons.PerformerMissing;
                    unresolvedReasonDetail = $"Catatan visite sumber untuk baris tagihan '{item.DescriptionSnapshot}' tidak ditemukan.";
                }
                else if (primaryRole == null)
                {
                    unresolvedReason = MdfUnresolvedReasons.RoleUnmapped;
                    unresolvedReasonDetail = "Peran utama (IsPrimaryRole = true) belum dikonfigurasi pada data induk peran jasa medis.";
                }

                items.Add(new AdaptedServiceItem
                {
                    SourceDomain = MdfServiceSourceDomains.PhysicianVisit,
                    SourceDetailId = item.SourceDetailId,
                    InvoiceItemId = item.Id,
                    TariffId = item.TariffId,
                    TariffCategoryId = item.CategoryId,
                    ServiceDescription = item.DescriptionSnapshot,
                    ServiceDate = serviceDate,
                    BaseAmount = item.Quantity * item.UnitPrice, // Nilai kotor sebelum diskon (MDF-DES-012)
                    PayeeType = MdfPayeeTypes.Doctor,
                    PayeeReferenceId = payeeReferenceId,
                    PayeeName = payeeReferenceId.HasValue
                        ? doctorByIdMap.GetValueOrDefault(payeeReferenceId.Value) ?? string.Empty
                        : string.Empty,
                    RoleId = primaryRole?.Id,
                    RoleCode = primaryRole?.RoleCode,
                    RoleName = primaryRole?.RoleName,
                    IsPrimaryRole = true,
                    UnresolvedReason = unresolvedReason,
                    UnresolvedReasonDetail = unresolvedReasonDetail
                });
            }

            return items;
        }

        // =====================================================================
        // 8. Sumber Konsultasi Poli (CONSULTATION)
        // =====================================================================

        /// <summary>
        /// Menarik jasa konsultasi dokter yang sudah ditagihkan (<c>MF-DEC-022</c> butir 1, <c>MF-DEC-023</c>).
        /// Titik awalnya baris tagihan final, bukan konsultasinya: syarat "tagihan valid" terpenuhi dengan sendirinya,
        /// dan konsultasi akhir bulan yang tagihannya baru final bulan berikutnya tetap terhitung pada periode tagihan itu
        /// (<c>MF-DEC-010</c>). Billing hanya menerbitkan baris ini untuk rawat jalan non-IGD.
        /// Satu konsultasi hanya punya satu dokter, sehingga dipakai peran utama tanpa pemetaan peran.
        /// </summary>
        private async Task<List<AdaptedServiceItem>> ExtractConsultationServicesAsync(
            List<BilInvoiceItem> invoiceItems,
            MstMedicalFeeRole? primaryRole,
            Dictionary<Guid, string> doctorByIdMap,
            CancellationToken ct)
        {
            var items = new List<AdaptedServiceItem>();

            // Satu konsultasi hanya boleh menghasilkan satu jasa, walau baris tagihannya lebih dari satu.
            var consultationItems = invoiceItems
                .Where(i => string.Equals(i.SourceDomain, MdfServiceSourceDomains.Consultation, StringComparison.OrdinalIgnoreCase))
                .GroupBy(i => i.SourceDetailId, StringComparer.OrdinalIgnoreCase)
                .Select(g => g.First())
                .ToList();

            if (consultationItems.Count == 0)
            {
                return items;
            }

            var consultationIds = consultationItems
                .Select(i => Guid.TryParse(i.SourceDetailId, out var id) ? id : Guid.Empty)
                .Where(id => id != Guid.Empty)
                .ToList();

            var consultations = await _dbContext.TrxDoctorConsultations
                .AsNoTracking()
                .Where(c => !c.IsDelete && consultationIds.Contains(c.Id))
                .Select(c => new { c.Id, c.DoctorId, c.ConsultationStatus, c.ConsultationDateTime, c.CompletedAt })
                .ToDictionaryAsync(c => c.Id, ct);

            foreach (var item in consultationItems)
            {
                var consultation = Guid.TryParse(item.SourceDetailId, out var consultationId)
                    ? consultations.GetValueOrDefault(consultationId)
                    : null;

                // Konsultasi yang belum selesai atau dibatalkan belum menjadi hak jasa.
                if (consultation != null && consultation.ConsultationStatus != DoctorConsultationStatus.Completed)
                {
                    continue;
                }

                var occurredAt = consultation != null
                    ? new DateTimeOffset(DateTime.SpecifyKind(
                        consultation.CompletedAt ?? consultation.ConsultationDateTime, DateTimeKind.Utc))
                    : item.SourceOccurredAt;
                var serviceDate = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(occurredAt, AsiaJakartaTimeZone).DateTime);

                Guid? payeeReferenceId = consultation != null && consultation.DoctorId != Guid.Empty
                    ? consultation.DoctorId
                    : null;

                string? unresolvedReason = null;
                string? unresolvedReasonDetail = null;

                if (!payeeReferenceId.HasValue)
                {
                    unresolvedReason = MdfUnresolvedReasons.PerformerMissing;
                    unresolvedReasonDetail = consultation == null
                        ? $"Konsultasi sumber untuk baris tagihan '{item.DescriptionSnapshot}' tidak ditemukan."
                        : $"Konsultasi '{item.DescriptionSnapshot}' belum memiliki dokter.";
                }
                else if (primaryRole == null)
                {
                    unresolvedReason = MdfUnresolvedReasons.RoleUnmapped;
                    unresolvedReasonDetail = "Peran utama (IsPrimaryRole = true) belum dikonfigurasi pada data induk peran jasa medis.";
                }

                items.Add(new AdaptedServiceItem
                {
                    SourceDomain = MdfServiceSourceDomains.Consultation,
                    SourceDetailId = item.SourceDetailId,
                    InvoiceItemId = item.Id,
                    TariffId = item.TariffId,
                    TariffCategoryId = item.CategoryId,
                    ServiceDescription = item.DescriptionSnapshot,
                    ServiceDate = serviceDate,
                    BaseAmount = item.Quantity * item.UnitPrice, // Nilai kotor sebelum diskon (MDF-DES-012)
                    PayeeType = MdfPayeeTypes.Doctor,
                    PayeeReferenceId = payeeReferenceId,
                    PayeeName = payeeReferenceId.HasValue
                        ? doctorByIdMap.GetValueOrDefault(payeeReferenceId.Value) ?? string.Empty
                        : string.Empty,
                    RoleId = primaryRole?.Id,
                    RoleCode = primaryRole?.RoleCode,
                    RoleName = primaryRole?.RoleName,
                    IsPrimaryRole = true,
                    UnresolvedReason = unresolvedReason,
                    UnresolvedReasonDetail = unresolvedReasonDetail
                });
            }

            return items;
        }
    }
}

