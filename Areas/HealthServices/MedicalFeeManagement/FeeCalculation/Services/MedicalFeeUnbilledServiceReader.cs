using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Models;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Operational.Constants;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Operational.Enums;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Operational.Models;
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
using QuilvianSystemBackend.Areas.HealthServices.OpticalManagement.Models;
using QuilvianSystemBackend.Areas.HealthServices.RegistrationManagement.Enums;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;

namespace QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Services
{
    /// <summary>
    /// Membaca layanan yang sudah selesai pada rentang sebuah periode jasa medis tetapi belum punya baris tagihan final,
    /// sehingga mesin perhitungan jasa belum dapat menghitungnya. Mencakup tindakan klinis, laboratorium, konsultasi
    /// poliklinik, visite dokter rawat inap, pemeriksaan refraksi optik, dan operasi (kasus Kamar Operasi yang selesai).
    ///
    /// Sengaja dibaca langsung dari catatan sumber dan Billing setiap kali dibuka, bukan disimpan ke
    /// <c>MdfUnresolvedService</c>: layanan yang belum ditagih bukan kesalahan data (pasien bisa masih dirawat), baris
    /// <c>Open</c> menahan penutupan periode (<c>MDF-DES-016</c>), dan keadaannya berubah sendiri saat tagihan final. Daftar ini
    /// tidak menghitung apa pun, tidak menulis apa pun, dan tidak mengubah hak jasa.
    ///
    /// Tindakan: status <c>Completed</c>, tidak dibatalkan, <c>IsBillable</c>, bukan gratis, bukan terkait operasi (syarat Billing
    /// menerbitkan tagihan tindakan; tindakan operasi mengikuti modul Kamar Operasi seperti pada adapter sumber).
    /// Laboratorium, konsultasi, dan visite: efek penagihan <c>BilProcessingEffect</c> versi terakhir yang bukan pembatalan,
    /// sudah diterima jembatan Billing (bukan <c>NotApplicable</c>, mis. konsultasi rawat inap), dan belum menjadi baris tagihan
    /// aktif pada invoice Final/Closed. Efek berstatus <c>Resolved</c> tanpa baris tagihan dianggap sudah diputuskan petugas
    /// Billing dan tidak ditampilkan.
    /// </summary>
    public sealed class MedicalFeeUnbilledServiceReader
    {
        private static readonly TimeZoneInfo AsiaJakartaTimeZone = GetAsiaJakartaTimeZone();

        private static readonly string[] BridgedContexts =
        {
            BillingSourceContract.LaboratorySourceContext,
            BillingSourceContract.ConsultationSourceContext,
            BillingSourceContract.PhysicianVisitSourceContext,
            BillingSourceContract.OpticalSourceContext
        };

        // Nilai OprStatusHistory.Action saat kasus operasi diselesaikan (OperatingRoomCompletionEffects.CompleteAction, privat).
        private const string OperatingRoomCompleteAction = "CompleteCase";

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

        public MedicalFeeUnbilledServiceReader(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<PagedResult<UnbilledServiceItemResponse>> GetPagedAsync(
            UnbilledServicePagedQuery query,
            MedicalFeeActorContext actor,
            CancellationToken ct)
        {
            if (!query.PeriodId.HasValue || query.PeriodId.Value == Guid.Empty)
            {
                throw new InvalidOperationException("MDF_PERIOD_REQUIRED: Periode jasa medis wajib dipilih untuk melihat layanan yang belum ditagih.");
            }

            var period = await _dbContext.MdfFeePeriods
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == query.PeriodId.Value && !p.IsDelete, ct)
                ?? throw new KeyNotFoundException($"Periode kalkulasi dengan ID '{query.PeriodId}' tidak ditemukan.");

            var pageNumber = query.PageNumber > 0 ? query.PageNumber : 1;
            var pageSize = query.PageSize > 0 && query.PageSize <= 100 ? query.PageSize : 25;

            // Pemanggil yang dibatasi hanya melihat layanannya sendiri. Dokter dikenali lewat id dokter dan id tenaga kerjanya
            // (tim operasi dan pemeriksa optik tercatat sebagai tenaga kerja); penerima non-dokter hanya cocok lewat tenaga kerja.
            Guid? restrictedDoctorId = null;
            Guid? restrictedWorkforceId = null;
            if (!actor.IsUnrestricted)
            {
                if (!actor.RestrictedPayeeReferenceId.HasValue)
                {
                    return EmptyPage(pageNumber, pageSize);
                }

                if (string.Equals(actor.RestrictedPayeeType, MdfPayeeTypes.Doctor, StringComparison.OrdinalIgnoreCase))
                {
                    restrictedDoctorId = actor.RestrictedPayeeReferenceId;
                    var doctorId = restrictedDoctorId.Value;
                    restrictedWorkforceId = await _dbContext.MstDoctors
                        .AsNoTracking()
                        .Where(d => d.Id == doctorId)
                        .Select(d => (Guid?)d.WorkforceProfileId)
                        .FirstOrDefaultAsync(ct);
                }
                else if (string.Equals(actor.RestrictedPayeeType, MdfPayeeTypes.Workforce, StringComparison.OrdinalIgnoreCase))
                {
                    restrictedWorkforceId = actor.RestrictedPayeeReferenceId;
                }
                else
                {
                    return EmptyPage(pageNumber, pageSize);
                }
            }

            // DEC-10: batas hari WIB (bukan tengah malam UTC), konsisten dengan tanggal layanan yang dihitung dalam WIB.
            var window = MedicalFeePeriodWindow.ToUtcRange(period.PeriodStart, period.PeriodEnd);
            var startUtc = window.StartInclusive.UtcDateTime;
            var endExclusiveUtc = window.EndExclusive.UtcDateTime;
            var domain = NormalizeDomain(query.SourceDomain);
            var search = string.IsNullOrWhiteSpace(query.Search) ? null : query.Search.Trim();

            // Tindakan, laboratorium, konsultasi, dan visite hanya berpenerima dokter; penerima tenaga kerja non-dokter
            // hanya dapat melihat operasi dan optik tempat ia tercatat.
            var doctorScopeAllowed = actor.IsUnrestricted || restrictedDoctorId.HasValue;

            var candidates = new List<Candidate>();
            if (doctorScopeAllowed && (domain == null || domain == MdfServiceSourceDomains.Procedure))
            {
                candidates.AddRange(await LoadProcedureCandidatesAsync(startUtc, endExclusiveUtc, restrictedDoctorId, search, ct));
            }

            var others = new List<Candidate>();
            var bridgedContexts = BridgedContexts
                .Where(c => domain == null || ContextOf(domain) == c)
                .Where(c => doctorScopeAllowed || c == BillingSourceContract.OpticalSourceContext)
                .ToArray();
            if (bridgedContexts.Length > 0)
            {
                others.AddRange(await LoadBridgedCandidatesAsync(startUtc, endExclusiveUtc, bridgedContexts, ct));
            }

            if (domain == null || domain == MdfServiceSourceDomains.OperatingRoom)
            {
                others.AddRange(await LoadOperatingRoomCandidatesAsync(startUtc, endExclusiveUtc, ct));
            }

            if (!actor.IsUnrestricted)
            {
                others = others.Where(c => MatchesRestriction(c, restrictedDoctorId, restrictedWorkforceId)).ToList();
            }

            if (search != null)
            {
                others = others.Where(c => c.Name.Contains(search, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            candidates.AddRange(others);

            var ordered = candidates
                .OrderByDescending(c => c.ServiceDate)
                .ThenBy(c => c.Name, StringComparer.OrdinalIgnoreCase)
                .ThenBy(c => c.SourceId)
                .ToList();
            var total = ordered.Count;
            var page = ordered.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();

            var items = await BuildItemsAsync(page, actor.IsUnrestricted, ct);

            return new PagedResult<UnbilledServiceItemResponse>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalData = total,
                TotalPage = (int)Math.Ceiling(total / (double)pageSize),
                Items = items
            };
        }

        // =====================================================================
        // Tindakan klinis (PROCEDURE)
        // =====================================================================

        private async Task<List<Candidate>> LoadProcedureCandidatesAsync(
            DateTime startUtc,
            DateTime endExclusiveUtc,
            Guid? restrictedDoctorId,
            string? search,
            CancellationToken ct)
        {
            var procedures = _dbContext.TrxPatientProcedures
                .AsNoTracking()
                .Where(p => !p.IsDelete &&
                            !p.IsCancel &&
                            p.ProcedureStatus == PatientProcedureStatus.Completed &&
                            p.IsBillable &&
                            !p.IsFreeOfCharge &&
                            !p.IsSurgeryRelated &&
                            p.ProcedureDateTime >= startUtc &&
                            p.ProcedureDateTime < endExclusiveUtc);

            if (restrictedDoctorId.HasValue)
            {
                var doctorId = restrictedDoctorId.Value;
                procedures = procedures.Where(p => p.DoctorId == doctorId);
            }

            if (search != null)
            {
                var term = $"%{search}%";
                procedures = procedures.Where(p => EF.Functions.ILike(p.ProcedureNameSnapshot, term));
            }

            // Yang sudah punya baris tagihan aktif pada invoice Final/Closed dihitung oleh mesin jasa (pada periode tanggal
            // invoice itu), jadi bukan "belum ditagih".
            var billedSourceIds = _dbContext.BilInvoiceItems
                .Where(i => !i.IsDelete &&
                            i.Status == BillingInvoiceItemStatuses.Active &&
                            i.SourceDomain == MdfServiceSourceDomains.Procedure &&
                            (i.Invoice.Status == BillingInvoiceStatuses.Final || i.Invoice.Status == BillingInvoiceStatuses.Closed))
                .Select(i => i.SourceDetailId.ToLower());
            procedures = procedures.Where(p => !billedSourceIds.Contains(p.Id.ToString().ToLower()));

            var rows = await procedures
                .Select(p => new ProcedureRow(
                    p.Id,
                    p.EncounterId,
                    p.DoctorId,
                    p.ProcedureNameSnapshot,
                    p.ProcedureDateTime,
                    p.Quantity * p.UnitPrice))
                .ToListAsync(ct);

            return rows
                .Select(r => new Candidate(
                    MdfServiceSourceDomains.Procedure,
                    r.Id,
                    r.EncounterId,
                    r.Name,
                    DateOnly.FromDateTime(r.ProcedureDateTime),
                    r.DoctorId,
                    r.EstimatedAmount > 0 ? r.EstimatedAmount : null,
                    null))
                .ToList();
        }

        // =====================================================================
        // Laboratorium, konsultasi, visite (lewat efek penagihan Billing)
        // =====================================================================

        private async Task<List<Candidate>> LoadBridgedCandidatesAsync(
            DateTime startUtc,
            DateTime endExclusiveUtc,
            string[] contexts,
            CancellationToken ct)
        {
            var effects = _dbContext.Set<BilProcessingEffect>();
            var facts = _dbContext.Set<CliClinicalMilestoneFact>();

            var rows = await (
                    from e in effects.AsNoTracking()
                    join f in facts.AsNoTracking()
                        on new { e.MilestoneFactId, e.MilestoneFactVersion, e.SourceContext, e.EffectType }
                        equals new { f.MilestoneFactId, f.MilestoneFactVersion, f.SourceContext, f.EffectType }
                    where !e.IsDelete &&
                          !f.IsDelete &&
                          contexts.Contains(e.SourceContext) &&
                          // Optik: hanya tarif pemeriksaan refraksi (jasa pemeriksa); penjualan barang bukan jasa medis.
                          (e.SourceContext != BillingSourceContract.OpticalSourceContext ||
                           e.EffectType == BillingSourceContract.OpticalExamChargeEffectType) &&
                          !e.IsClinicalCancellation &&
                          e.InvoiceSyncStatus != BillingInvoiceSyncStatus.NotApplicable &&
                          (e.InvoiceSyncStatus != BillingInvoiceSyncStatus.Resolved || e.InvoiceItemId != null) &&
                          e.OccurredAt >= startUtc &&
                          e.OccurredAt < endExclusiveUtc &&
                          // Hanya revisi terakhir; bila revisi terakhir pembatalan, layanan tidak lagi ditagih.
                          !effects.Any(x => x.MilestoneFactId == e.MilestoneFactId &&
                                            x.SourceContext == e.SourceContext &&
                                            !x.IsDelete &&
                                            x.MilestoneFactVersion > e.MilestoneFactVersion) &&
                          // Sudah menjadi baris tagihan aktif pada invoice Final/Closed: dihitung mesin jasa.
                          !(e.InvoiceItemId != null &&
                            _dbContext.BilInvoiceItems.Any(i => i.Id == e.InvoiceItemId &&
                                                                !i.IsDelete &&
                                                                i.Status == BillingInvoiceItemStatuses.Active &&
                                                                (i.Invoice.Status == BillingInvoiceStatuses.Final ||
                                                                 i.Invoice.Status == BillingInvoiceStatuses.Closed)))
                    select new BridgedRow(
                        e.Id,
                        e.SourceContext,
                        e.OccurredAt,
                        e.InvoiceSyncStatus,
                        e.InvoiceItemId,
                        f.EncounterId,
                        f.SourceAggregateId,
                        f.SourceItemId))
                .ToListAsync(ct);

            if (rows.Count == 0)
            {
                return new List<Candidate>();
            }

            var itemIds = rows.Where(r => r.InvoiceItemId.HasValue).Select(r => r.InvoiceItemId!.Value).Distinct().ToList();
            var invoiceItems = itemIds.Count == 0
                ? new Dictionary<Guid, InvoiceItemRow>()
                : await _dbContext.BilInvoiceItems
                    .AsNoTracking()
                    .Where(i => itemIds.Contains(i.Id) && !i.IsDelete)
                    .Select(i => new InvoiceItemRow(i.Id, i.Status, i.Invoice.InvoiceNumber, i.Invoice.Status))
                    .ToDictionaryAsync(i => i.Id, ct);

            var result = new List<Candidate>();
            result.AddRange(await BuildConsultationCandidatesAsync(rows, invoiceItems, ct));
            result.AddRange(await BuildPhysicianVisitCandidatesAsync(rows, invoiceItems, ct));
            result.AddRange(await BuildLaboratoryCandidatesAsync(rows, invoiceItems, ct));
            result.AddRange(await BuildOpticalCandidatesAsync(rows, invoiceItems, ct));
            return result;
        }

        private async Task<List<Candidate>> BuildOpticalCandidatesAsync(
            List<BridgedRow> rows,
            Dictionary<Guid, InvoiceItemRow> invoiceItems,
            CancellationToken ct)
        {
            var mine = rows.Where(r => r.SourceContext == BillingSourceContract.OpticalSourceContext).ToList();
            if (mine.Count == 0)
            {
                return new List<Candidate>();
            }

            // Fakta tarif pemeriksaan refraksi menunjuk pemeriksaan lewat SourceAggregateId (sama dengan SourceDetailId tagihan).
            var examIds = mine.Select(r => r.SourceAggregateId).Distinct().ToList();
            var exams = await _dbContext.OptRefractionExams
                .AsNoTracking()
                .Where(x => !x.IsDelete && examIds.Contains(x.Id))
                .Select(x => new OpticalExamRow(x.Id, x.ExamNumber, x.Status, x.FinalizedAt, x.ExaminerWorkforceProfileId))
                .ToDictionaryAsync(x => x.Id, ct);

            // Pemeriksa dipetakan ke dokter bila ia terdaftar sebagai dokter; bila tidak, tampil sebagai tenaga kerja.
            var workforceIds = exams.Values.Select(x => x.ExaminerWorkforceId).Distinct().ToList();
            var doctorByWorkforce = new Dictionary<Guid, Guid>();
            if (workforceIds.Count > 0)
            {
                var doctors = await _dbContext.MstDoctors
                    .AsNoTracking()
                    .Where(d => workforceIds.Contains(d.WorkforceProfileId))
                    .Select(d => new { d.Id, d.WorkforceProfileId })
                    .ToListAsync(ct);
                foreach (var d in doctors)
                {
                    doctorByWorkforce.TryAdd(d.WorkforceProfileId, d.Id);
                }
            }

            var workforceNames = workforceIds.Count == 0
                ? new Dictionary<Guid, string>()
                : await _dbContext.MstWorkforceProfiles
                    .AsNoTracking()
                    .Where(w => workforceIds.Contains(w.Id))
                    .ToDictionaryAsync(w => w.Id, w => w.DisplayName, ct);

            var list = new List<Candidate>();
            foreach (var row in mine)
            {
                exams.TryGetValue(row.SourceAggregateId, out var exam);

                // Pemeriksaan yang belum final atau dibatalkan belum menjadi hak jasa.
                if (exam != null && exam.Status != OptRefractionExamStatus.Final)
                {
                    continue;
                }

                var doctorId = Guid.Empty;
                string? payeeName = null;
                IReadOnlyCollection<Guid>? workforce = null;
                if (exam != null)
                {
                    workforce = new[] { exam.ExaminerWorkforceId };
                    if (doctorByWorkforce.TryGetValue(exam.ExaminerWorkforceId, out var mappedDoctorId))
                    {
                        doctorId = mappedDoctorId;
                    }
                    else
                    {
                        payeeName = workforceNames.GetValueOrDefault(exam.ExaminerWorkforceId);
                    }
                }

                list.Add(new Candidate(
                    MdfServiceSourceDomains.Optical,
                    row.EffectId,
                    row.EncounterId,
                    exam == null ? "Pemeriksaan refraksi" : $"Pemeriksaan Refraksi {exam.ExamNumber}",
                    ToJakartaDate(exam?.FinalizedAt ?? row.OccurredAt),
                    doctorId,
                    null,
                    DescribeBridgedState(row, invoiceItems),
                    workforce,
                    payeeName));
            }

            return list;
        }

        // =====================================================================
        // Operasi (OPERATING_ROOM) — dibaca dari kasus, bukan dari efek penagihan
        // =====================================================================

        /// <summary>
        /// Kasus operasi berstatus Selesai pada periode (waktu penyelesaian = riwayat status <c>CompleteCase</c> terakhir, bila
        /// tidak ada <c>UpdateDateTime</c>) yang belum punya baris tagihan aktif pada invoice Final/Closed, baik sebagai komponen
        /// Kamar Operasi (kasus/prosedur kasus) maupun sebagai tagihan tindakan operasi — kunci yang sama dengan adapter jasa.
        /// Tim operasi (tenaga kerja saat ini) dibawa untuk pembatasan akses; yang ditampilkan adalah dokter bedah utama.
        /// </summary>
        private async Task<List<Candidate>> LoadOperatingRoomCandidatesAsync(
            DateTime startUtc,
            DateTime endExclusiveUtc,
            CancellationToken ct)
        {
            var cases = await (
                    from c in _dbContext.OprCases.AsNoTracking()
                    where !c.IsDelete && c.Status == OprCaseStatus.Completed
                    let completedAt = _dbContext.OprStatusHistories
                        .Where(h => h.OprCaseId == c.Id && !h.IsDelete && h.Action == OperatingRoomCompleteAction)
                        .Max(h => (DateTime?)h.OccurredAt) ?? c.UpdateDateTime ?? c.RequestedAt
                    where completedAt >= startUtc && completedAt < endExclusiveUtc
                    select new OperatingRoomRow(c.Id, c.CaseNumber, c.EncounterId, c.PrimarySurgeonId, c.Indication, completedAt))
                .ToListAsync(ct);

            if (cases.Count == 0)
            {
                return new List<Candidate>();
            }

            var caseIds = cases.Select(c => c.Id).ToList();
            var caseProcedures = await _dbContext.OprCaseProcedures
                .AsNoTracking()
                .Where(p => !p.IsDelete && caseIds.Contains(p.OprCaseId))
                .Select(p => new { p.OprCaseId, p.Id, p.PatientProcedureId })
                .ToListAsync(ct);
            var team = await _dbContext.OprTeamMembers
                .AsNoTracking()
                .Where(m => !m.IsDelete && m.IsCurrent && caseIds.Contains(m.OprCaseId))
                .Select(m => new { m.OprCaseId, m.WorkforceId })
                .ToListAsync(ct);

            // Kunci tagihan sebuah kasus: id kasus, id prosedur kasus, dan id tindakan pasien.
            var keysByCase = new Dictionary<Guid, HashSet<string>>();
            foreach (var c in cases)
            {
                keysByCase[c.Id] = new HashSet<string> { c.Id.ToString().ToLower() };
            }

            foreach (var p in caseProcedures)
            {
                keysByCase[p.OprCaseId].Add(p.Id.ToString().ToLower());
                keysByCase[p.OprCaseId].Add(p.PatientProcedureId.ToString().ToLower());
            }

            var allKeys = keysByCase.Values.SelectMany(k => k).Distinct().ToList();
            var items = await _dbContext.BilInvoiceItems
                .AsNoTracking()
                .Where(i => !i.IsDelete &&
                            i.Status == BillingInvoiceItemStatuses.Active &&
                            (i.SourceDomain == MdfServiceSourceDomains.OperatingRoom || i.SourceDomain == MdfServiceSourceDomains.Procedure) &&
                            allKeys.Contains(i.SourceDetailId.ToLower()))
                .Select(i => new { Key = i.SourceDetailId.ToLower(), i.Invoice.InvoiceNumber, InvoiceStatus = i.Invoice.Status })
                .ToListAsync(ct);

            var teamByCase = team
                .GroupBy(m => m.OprCaseId)
                .ToDictionary(g => g.Key, g => (IReadOnlyCollection<Guid>)g.Select(m => m.WorkforceId).Distinct().ToList());

            var list = new List<Candidate>();
            foreach (var c in cases)
            {
                var keys = keysByCase[c.Id];
                var matched = items.Where(i => keys.Contains(i.Key)).ToList();

                // Sudah ada baris tagihan aktif pada invoice Final/Closed: dihitung mesin jasa.
                if (matched.Any(i => i.InvoiceStatus == BillingInvoiceStatuses.Final || i.InvoiceStatus == BillingInvoiceStatuses.Closed))
                {
                    continue;
                }

                BillingStateInfo state;
                var writeOff = matched.FirstOrDefault(i => i.InvoiceStatus == BillingInvoiceStatuses.SettledByWriteOff);
                if (writeOff != null)
                {
                    state = DescribeInvoiceState(writeOff.InvoiceNumber, writeOff.InvoiceStatus);
                }
                else if (matched.Count > 0)
                {
                    state = DescribeInvoiceState(matched[0].InvoiceNumber, matched[0].InvoiceStatus);
                }
                else
                {
                    state = new BillingStateInfo(
                        MdfUnbilledBillingStates.NotInInvoice,
                        "Operasi sudah selesai tetapi belum ada tagihan tindakan operasi atau komponen Kamar Operasi. Jasa dihitung setelah tagihannya final.",
                        null,
                        null);
                }

                var name = string.IsNullOrWhiteSpace(c.Indication) ? $"Operasi {c.CaseNumber}" : $"Operasi {c.CaseNumber}: {c.Indication}";
                list.Add(new Candidate(
                    MdfServiceSourceDomains.OperatingRoom,
                    c.Id,
                    c.EncounterId,
                    name,
                    ToJakartaDate(c.CompletedAt),
                    c.PrimarySurgeonId,
                    null,
                    state,
                    teamByCase.GetValueOrDefault(c.Id)));
            }

            return list;
        }

        /// <summary>
        /// Pemanggil terbatas cocok bila ia dokter pelaksana, atau tenaga kerjanya (dokter yang sama atau penerima non-dokter)
        /// tercatat pada layanan itu.
        /// </summary>
        private static bool MatchesRestriction(Candidate candidate, Guid? doctorId, Guid? workforceId)
        {
            if (doctorId.HasValue && candidate.DoctorId == doctorId.Value)
            {
                return true;
            }

            return workforceId.HasValue && candidate.WorkforceIds != null && candidate.WorkforceIds.Contains(workforceId.Value);
        }

        private async Task<List<Candidate>> BuildConsultationCandidatesAsync(
            List<BridgedRow> rows,
            Dictionary<Guid, InvoiceItemRow> invoiceItems,
            CancellationToken ct)
        {
            var mine = rows.Where(r => r.SourceContext == BillingSourceContract.ConsultationSourceContext).ToList();
            if (mine.Count == 0)
            {
                return new List<Candidate>();
            }

            var ids = mine.Select(r => r.SourceAggregateId).Distinct().ToList();
            var consultations = await _dbContext.TrxDoctorConsultations
                .AsNoTracking()
                .Where(c => !c.IsDelete && ids.Contains(c.Id))
                .Select(c => new { c.Id, c.DoctorId, c.ConsultationStatus, c.ConsultationDateTime, c.CompletedAt })
                .ToDictionaryAsync(c => c.Id, ct);

            var list = new List<Candidate>();
            foreach (var row in mine)
            {
                consultations.TryGetValue(row.SourceAggregateId, out var consultation);

                // Konsultasi yang belum selesai atau dibatalkan belum menjadi hak jasa.
                if (consultation != null && consultation.ConsultationStatus != DoctorConsultationStatus.Completed)
                {
                    continue;
                }

                var occurredAt = consultation?.CompletedAt ?? consultation?.ConsultationDateTime ?? row.OccurredAt;
                list.Add(new Candidate(
                    MdfServiceSourceDomains.Consultation,
                    row.EffectId,
                    row.EncounterId,
                    "Konsultasi dokter",
                    ToJakartaDate(occurredAt),
                    consultation?.DoctorId ?? Guid.Empty,
                    null,
                    DescribeBridgedState(row, invoiceItems)));
            }

            return list;
        }

        private async Task<List<Candidate>> BuildPhysicianVisitCandidatesAsync(
            List<BridgedRow> rows,
            Dictionary<Guid, InvoiceItemRow> invoiceItems,
            CancellationToken ct)
        {
            var mine = rows.Where(r => r.SourceContext == BillingSourceContract.PhysicianVisitSourceContext).ToList();
            if (mine.Count == 0)
            {
                return new List<Candidate>();
            }

            // Kunci harian visite = SourceItemId fakta, sama dengan SourceDetailId baris tagihan yang dibaca adapter jasa.
            var dayKeys = mine
                .Select(r => r.SourceItemId ?? Guid.Empty)
                .Where(id => id != Guid.Empty)
                .Distinct()
                .ToList();
            var charges = dayKeys.Count == 0
                ? new Dictionary<Guid, PhysicianVisitCharge>()
                : await PhysicianVisitBillingSource.LoadAsync(_dbContext, dayKeys, ct);

            var list = new List<Candidate>();
            foreach (var row in mine)
            {
                var charge = row.SourceItemId.HasValue ? charges.GetValueOrDefault(row.SourceItemId.Value) : null;

                // Seluruh visite hari itu sudah dibatalkan: tidak ada hak jasa.
                if (charge is { IsCancelled: true })
                {
                    continue;
                }

                list.Add(new Candidate(
                    MdfServiceSourceDomains.PhysicianVisit,
                    row.EffectId,
                    row.EncounterId,
                    "Visite dokter",
                    charge != null ? PhysicianVisitBillingKey.ServiceDate(charge.VisitDateTime) : ToJakartaDate(row.OccurredAt),
                    charge?.DoctorId ?? Guid.Empty,
                    null,
                    DescribeBridgedState(row, invoiceItems)));
            }

            return list;
        }

        private async Task<List<Candidate>> BuildLaboratoryCandidatesAsync(
            List<BridgedRow> rows,
            Dictionary<Guid, InvoiceItemRow> invoiceItems,
            CancellationToken ct)
        {
            var mine = rows.Where(r => r.SourceContext == BillingSourceContract.LaboratorySourceContext).ToList();
            if (mine.Count == 0)
            {
                return new List<Candidate>();
            }

            // Fakta lab menunjuk pemeriksaan atau wadah spesimen; adapter jasa juga menerima id pesanan langsung.
            var itemIds = mine.Select(r => r.SourceItemId ?? r.SourceAggregateId).Distinct().ToList();
            var orderByExamination = await _dbContext.LabExaminations
                .AsNoTracking()
                .Where(x => itemIds.Contains(x.Id))
                .ToDictionaryAsync(x => x.Id, x => x.LabOrderId, ct);
            var orderBySpecimen = await _dbContext.LabSpecimens
                .AsNoTracking()
                .Where(x => itemIds.Contains(x.Id))
                .ToDictionaryAsync(x => x.Id, x => x.LabOrderId, ct);

            var orderIds = orderByExamination.Values
                .Concat(orderBySpecimen.Values)
                .Concat(itemIds)
                .Distinct()
                .ToList();
            var orders = await _dbContext.Set<LabOrder>()
                .AsNoTracking()
                .Where(l => orderIds.Contains(l.Id))
                .Select(l => new LabOrderRow(l.Id, l.OrderNumber, l.ExaminerDoctorId, l.OrderStatus, l.IsDelete, l.CompletedAt, l.RequestedAt))
                .ToDictionaryAsync(l => l.Id, ct);

            var list = new List<Candidate>();
            foreach (var row in mine)
            {
                var itemId = row.SourceItemId ?? row.SourceAggregateId;
                LabOrderRow? order = null;
                if (orderByExamination.TryGetValue(itemId, out var orderId) || orderBySpecimen.TryGetValue(itemId, out orderId))
                {
                    orders.TryGetValue(orderId, out order);
                }
                else
                {
                    orders.TryGetValue(itemId, out order);
                }

                // Pesanan yang dibatalkan atau dihapus tidak menjadi hak jasa.
                if (order != null && (order.IsDelete || order.OrderStatus == LabOrderStatus.Cancelled))
                {
                    continue;
                }

                list.Add(new Candidate(
                    MdfServiceSourceDomains.Laboratory,
                    row.EffectId,
                    row.EncounterId,
                    order == null ? "Pemeriksaan laboratorium" : $"Pemeriksaan Lab {order.OrderNumber}",
                    ToJakartaDate(order?.CompletedAt ?? order?.RequestedAt ?? row.OccurredAt),
                    order?.ExaminerDoctorId is Guid examiner && examiner != Guid.Empty ? examiner : Guid.Empty,
                    null,
                    DescribeBridgedState(row, invoiceItems)));
            }

            return list;
        }

        /// <summary>
        /// Keadaan tagihan untuk efek yang belum menjadi baris tagihan final. Baris tagihan aktif pada invoice yang diselesaikan
        /// lewat write-off diutamakan karena itulah yang menahan layanan dari hitungan jasa.
        /// </summary>
        private static BillingStateInfo DescribeBridgedState(BridgedRow row, Dictionary<Guid, InvoiceItemRow> invoiceItems)
        {
            var item = row.InvoiceItemId.HasValue ? invoiceItems.GetValueOrDefault(row.InvoiceItemId.Value) : null;
            if (item != null && item.ItemStatus == BillingInvoiceItemStatuses.Active)
            {
                return DescribeInvoiceState(item.InvoiceNumber, item.InvoiceStatus);
            }

            var note = row.SyncStatus switch
            {
                BillingInvoiceSyncStatus.Failed =>
                    "Layanan sudah selesai, tetapi penerusan ke tagihan gagal dan akan dicoba lagi. Jasa dihitung setelah tagihannya final.",
                BillingInvoiceSyncStatus.ReconciliationRequired =>
                    "Layanan sudah selesai, tetapi penerusan ke tagihan perlu ditangani petugas Billing (rekonsiliasi).",
                BillingInvoiceSyncStatus.Synced or BillingInvoiceSyncStatus.Resolved =>
                    "Baris tagihan layanan ini sudah dibatalkan atau tidak ditemukan. Periksa tagihan pasien.",
                _ =>
                    "Layanan sudah selesai dan sedang diteruskan ke tagihan. Jasa dihitung setelah tagihannya final."
            };

            return new BillingStateInfo(MdfUnbilledBillingStates.NotInInvoice, note, null, null);
        }

        // =====================================================================
        // Penyusunan respons
        // =====================================================================

        private async Task<List<UnbilledServiceItemResponse>> BuildItemsAsync(
            List<Candidate> page,
            bool includePayer,
            CancellationToken ct)
        {
            if (page.Count == 0)
            {
                return new List<UnbilledServiceItemResponse>();
            }

            var procedureStates = await ReadProcedureStatesAsync(
                page.Where(c => c.Domain == MdfServiceSourceDomains.Procedure).Select(c => c.SourceId).ToList(),
                ct);

            var doctorIds = page.Where(c => c.DoctorId != Guid.Empty).Select(c => c.DoctorId).Distinct().ToList();
            var doctorNames = await _dbContext.MstDoctors
                .AsNoTracking()
                .Where(d => doctorIds.Contains(d.Id))
                .ToDictionaryAsync(d => d.Id, d => d.FullName, ct);

            var payers = new Dictionary<Guid, PayerRow>();
            if (includePayer)
            {
                var encounterIds = page.Select(c => c.EncounterId).Distinct().ToList();
                var guarantors = await _dbContext.RegPatientEncounterGuarantors
                    .AsNoTracking()
                    .Where(g => encounterIds.Contains(g.EncounterId) && g.IsActive && !g.IsDelete)
                    .OrderByDescending(g => g.IsPrimary)
                    .ThenBy(g => g.Priority)
                    .Select(g => new
                    {
                        g.EncounterId,
                        g.PaymentType,
                        Name = g.InsuranceProvider != null ? g.InsuranceProvider.InsuranceProviderName : g.PaymentSourceNameSnapshot
                    })
                    .ToListAsync(ct);

                foreach (var g in guarantors)
                {
                    payers.TryAdd(g.EncounterId, new PayerRow(PayerKindOf(g.PaymentType), g.Name));
                }
            }

            var result = new List<UnbilledServiceItemResponse>(page.Count);
            foreach (var candidate in page)
            {
                var state = candidate.State
                    ?? procedureStates.GetValueOrDefault(candidate.SourceId)
                    ?? DescribeProcedureState(null);
                payers.TryGetValue(candidate.EncounterId, out var payer);

                result.Add(new UnbilledServiceItemResponse
                {
                    SourceId = candidate.SourceId,
                    SourceDomain = candidate.Domain,
                    ServiceName = candidate.Name,
                    ServiceDate = candidate.ServiceDate,
                    PayeeReferenceId = candidate.DoctorId != Guid.Empty ? candidate.DoctorId : null,
                    PayeeName = candidate.DoctorId != Guid.Empty ? doctorNames.GetValueOrDefault(candidate.DoctorId) : candidate.PayeeName,
                    BillingState = state.State,
                    BillingStateNote = state.Note,
                    InvoiceNumber = state.InvoiceNumber,
                    InvoiceStatus = state.InvoiceStatus,
                    EstimatedBaseAmount = candidate.EstimatedAmount,
                    PayerKind = payer?.Kind,
                    PayerName = payer?.Name
                });
            }

            return result;
        }

        private async Task<Dictionary<Guid, BillingStateInfo>> ReadProcedureStatesAsync(List<Guid> procedureIds, CancellationToken ct)
        {
            var states = new Dictionary<Guid, BillingStateInfo>();
            if (procedureIds.Count == 0)
            {
                return states;
            }

            var idStrings = procedureIds.Select(id => id.ToString().ToLower()).ToList();
            var invoiceItems = await _dbContext.BilInvoiceItems
                .AsNoTracking()
                .Where(i => !i.IsDelete &&
                            i.Status == BillingInvoiceItemStatuses.Active &&
                            i.SourceDomain == MdfServiceSourceDomains.Procedure &&
                            idStrings.Contains(i.SourceDetailId.ToLower()))
                .Select(i => new { SourceId = i.SourceDetailId.ToLower(), i.Invoice.InvoiceNumber, i.Invoice.Status })
                .ToListAsync(ct);
            var bySource = invoiceItems
                .GroupBy(i => i.SourceId)
                .ToDictionary(g => g.Key, g => g.Select(i => (i.InvoiceNumber, i.Status)).ToList());

            foreach (var id in procedureIds)
            {
                bySource.TryGetValue(id.ToString().ToLower(), out var invoices);
                states[id] = DescribeProcedureState(invoices);
            }

            return states;
        }

        /// <summary>
        /// Invoice yang sudah diselesaikan lewat write-off diutamakan; bila tidak ada, invoice yang masih terbuka; bila tidak ada
        /// baris tagihan sama sekali, tindakan belum ditagih.
        /// </summary>
        private static BillingStateInfo DescribeProcedureState(List<(string InvoiceNumber, string Status)>? invoices)
        {
            if (invoices is { Count: > 0 })
            {
                foreach (var (invoiceNumber, status) in invoices)
                {
                    if (status == BillingInvoiceStatuses.SettledByWriteOff)
                    {
                        return DescribeInvoiceState(invoiceNumber, status);
                    }
                }

                return DescribeInvoiceState(invoices[0].InvoiceNumber, invoices[0].Status);
            }

            return new BillingStateInfo(
                MdfUnbilledBillingStates.NotInInvoice,
                "Tindakan sudah selesai dikerjakan tetapi belum menjadi baris tagihan. Jasa dihitung setelah tagihannya final.",
                null,
                null);
        }

        private static BillingStateInfo DescribeInvoiceState(string invoiceNumber, string invoiceStatus) =>
            invoiceStatus == BillingInvoiceStatuses.SettledByWriteOff
                ? new BillingStateInfo(
                    MdfUnbilledBillingStates.SettledByWriteOff,
                    $"Tagihan {invoiceNumber} diselesaikan lewat write-off. Mesin jasa hanya membaca invoice Final atau Closed, jadi layanan ini belum ikut hitungan jasa.",
                    invoiceNumber,
                    invoiceStatus)
                : new BillingStateInfo(
                    MdfUnbilledBillingStates.InvoiceNotFinal,
                    $"Layanan sudah masuk tagihan {invoiceNumber} (status {invoiceStatus}). Jasa dihitung setelah tagihan final.",
                    invoiceNumber,
                    invoiceStatus);

        // =====================================================================
        // Pembantu
        // =====================================================================

        private static string? NormalizeDomain(string? value)
        {
            var normalized = value?.Trim().ToUpperInvariant();
            return normalized is MdfServiceSourceDomains.Procedure
                or MdfServiceSourceDomains.Laboratory
                or MdfServiceSourceDomains.Consultation
                or MdfServiceSourceDomains.PhysicianVisit
                or MdfServiceSourceDomains.Optical
                or MdfServiceSourceDomains.OperatingRoom
                ? normalized
                : null;
        }

        /// <summary>Konteks sumber Billing untuk domain yang dibaca lewat efek penagihan; null bila domain tidak lewat jembatan itu.</summary>
        private static string? ContextOf(string domain) => domain switch
        {
            MdfServiceSourceDomains.Laboratory => BillingSourceContract.LaboratorySourceContext,
            MdfServiceSourceDomains.Consultation => BillingSourceContract.ConsultationSourceContext,
            MdfServiceSourceDomains.PhysicianVisit => BillingSourceContract.PhysicianVisitSourceContext,
            MdfServiceSourceDomains.Optical => BillingSourceContract.OpticalSourceContext,
            _ => null
        };

        private static DateOnly ToJakartaDate(DateTime utc)
        {
            var asUtc = utc.Kind == DateTimeKind.Local ? utc.ToUniversalTime() : DateTime.SpecifyKind(utc, DateTimeKind.Utc);
            return DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(asUtc, AsiaJakartaTimeZone));
        }

        private static string PayerKindOf(EncounterPaymentType type) => type switch
        {
            EncounterPaymentType.Insurance => "INSURANCE",
            EncounterPaymentType.CompanyGuarantor => "COMPANY_GUARANTOR",
            _ => "CASH"
        };

        private static PagedResult<UnbilledServiceItemResponse> EmptyPage(int pageNumber, int pageSize) => new()
        {
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalData = 0,
            TotalPage = 0,
            Items = new List<UnbilledServiceItemResponse>()
        };

        private sealed record ProcedureRow(
            Guid Id,
            Guid EncounterId,
            Guid DoctorId,
            string Name,
            DateTime ProcedureDateTime,
            decimal EstimatedAmount);

        private sealed record BridgedRow(
            Guid EffectId,
            string SourceContext,
            DateTime OccurredAt,
            BillingInvoiceSyncStatus SyncStatus,
            Guid? InvoiceItemId,
            Guid EncounterId,
            Guid SourceAggregateId,
            Guid? SourceItemId);

        private sealed record InvoiceItemRow(Guid Id, string ItemStatus, string InvoiceNumber, string InvoiceStatus);

        private sealed record LabOrderRow(
            Guid Id,
            string OrderNumber,
            Guid? ExaminerDoctorId,
            LabOrderStatus OrderStatus,
            bool IsDelete,
            DateTime? CompletedAt,
            DateTime? RequestedAt);

        private sealed record BillingStateInfo(string State, string Note, string? InvoiceNumber, string? InvoiceStatus);

        private sealed record Candidate(
            string Domain,
            Guid SourceId,
            Guid EncounterId,
            string Name,
            DateOnly ServiceDate,
            Guid DoctorId,
            decimal? EstimatedAmount,
            BillingStateInfo? State,
            IReadOnlyCollection<Guid>? WorkforceIds = null,
            string? PayeeName = null);

        private sealed record OpticalExamRow(
            Guid Id,
            string ExamNumber,
            OptRefractionExamStatus Status,
            DateTime? FinalizedAt,
            Guid ExaminerWorkforceId);

        private sealed record OperatingRoomRow(
            Guid Id,
            string CaseNumber,
            Guid EncounterId,
            Guid PrimarySurgeonId,
            string Indication,
            DateTime CompletedAt);

        private sealed record PayerRow(string Kind, string? Name);
    }
}
