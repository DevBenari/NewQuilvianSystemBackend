using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Models;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.MasterData.Models;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Services
{
    /// <summary>Masukan penentuan jalur bayar untuk satu hasil jasa (MDF-DES-024).</summary>
    /// <param name="ServiceFeeId">Id hasil jasa (MdfServiceFee.Id).</param>
    /// <param name="PayeeType">Jenis penerima: Doctor atau Workforce (MdfPayeeTypes).</param>
    /// <param name="PayeeReferenceId">Doctor = MstDoctor.Id; Workforce = MstWorkforceProfile.Id.</param>
    /// <param name="PeriodEnd">Tanggal akhir periode hasil jasa; status kepegawaian dibaca per tanggal ini.</param>
    public sealed record MedicalFeePaymentRouteRequest(Guid ServiceFeeId, string PayeeType, Guid PayeeReferenceId, DateOnly PeriodEnd);

    /// <summary>
    /// Hasil penentuan jalur bayar satu hasil jasa. Tidak menyimpan apa pun; pemanggil (persetujuan periode, pengalihan
    /// penyerahan) menyalinnya ke hasil jasa lewat <see cref="ApplyTo"/> di dalam transaksinya sendiri.
    /// </summary>
    /// <param name="ServiceFeeId">Id hasil jasa.</param>
    /// <param name="PaymentRoute">FINANCE_AP, PAYROLL, atau HELD (MdfPaymentRoutes).</param>
    /// <param name="Reason">Alasan berbahasa Indonesia tanpa nama orang, paling panjang 300 karakter.</param>
    /// <param name="IsEmployee">true = pegawai per tanggal akhir periode; false = bukan pegawai; null = tidak dapat ditentukan.</param>
    /// <param name="WorkforceProfileId">Profil tenaga kerja penerima; null bila penerima tidak ditemukan di HR.</param>
    /// <param name="EmploymentStatusIdAtPeriodEnd">Status kepegawaian yang dipakai (salinan, tanpa FK).</param>
    /// <param name="EmploymentTypeIdAtPeriodEnd">Tipe kepegawaian yang dipakai (salinan, tanpa FK).</param>
    public sealed record MedicalFeePaymentRouteResult(
        Guid ServiceFeeId,
        string PaymentRoute,
        string Reason,
        bool? IsEmployee,
        Guid? WorkforceProfileId,
        Guid? EmploymentStatusIdAtPeriodEnd,
        Guid? EmploymentTypeIdAtPeriodEnd,
        string Cause = MdfRouteCauses.NotEmployee,
        string? AdministrativeDoctorCategory = null,
        bool? PayrollEligibleAtPeriodEnd = null)
    {
        /// <summary>Menyalin jalur, alasan, waktu penetapan, dan salinan status/tipe kepegawaian ke hasil jasa yang dilacak pemanggil.</summary>
        public void ApplyTo(MdfServiceFee fee, DateTime determinedAtUtc)
        {
            if (fee.Id != ServiceFeeId)
            {
                throw new InvalidOperationException("Hasil penentuan jalur bayar tidak cocok dengan hasil jasa yang akan diisi.");
            }

            fee.PaymentRoute = PaymentRoute;
            fee.PaymentRouteReason = Reason;
            fee.PaymentRouteDeterminedAt = determinedAtUtc;
            fee.EmploymentStatusIdAtPeriodEnd = EmploymentStatusIdAtPeriodEnd;
            fee.EmploymentTypeIdAtPeriodEnd = EmploymentTypeIdAtPeriodEnd;
            fee.PaymentRouteCause = Cause;
            fee.AdministrativeDoctorCategory = AdministrativeDoctorCategory;
            // Penentuan oleh sistem menggantikan keputusan manual sebelumnya; keputusan manual tidak pernah lewat jalur ini.
            fee.PaymentRouteDecidedBy = null;
        }
    }

    /// <summary>
    /// Kesalahan sistem: hasil jasa tidak mendapat jalur bayar yang sah saat periode disetujui (MDF-VAL-1.2 9.2).
    /// Bukan kesalahan isian petugas, sehingga dipetakan ke 500 dan seluruh persetujuan dibatalkan.
    /// </summary>
    public sealed class MedicalFeePaymentRouteException : Exception
    {
        public MedicalFeePaymentRouteException(string message) : base(message)
        {
        }
    }

    /// <summary>
    /// Menentukan jalur bayar setiap hasil jasa menurut MDF-DES-024 (MF-DEC-021).
    ///
    /// Aturan:
    /// 1. Pegawai = status kepegawaian <c>IsActiveEmployment = true</c> DAN tipe kepegawaian <c>IsPayrollEligible = true</c>,
    ///    keduanya per tanggal akhir periode.
    /// 2. Status dan tipe per tanggal akhir periode dibaca dari riwayat HR (WfpEmploymentHistory) yang aktif, per atribut:
    ///    a. baris terakhir dengan EffectiveDate &lt;= PeriodEnd yang memuat id baru;
    ///    b. bila tidak ada, id lama pada baris pertama SESUDAH PeriodEnd (keadaan sebelum perubahan itu);
    ///    c. bila tidak ada keduanya, data HR saat ini (MstDoctor/MstEmployee).
    /// 3. Pegawai dengan profil payroll aktif → PAYROLL; pegawai tanpa profil payroll aktif → HELD; bukan pegawai → FINANCE_AP.
    ///    Syarat profil payroll aktif disalin persis dari PayrollMedicalFeeIntakeService:
    ///    <c>!IsDelete &amp;&amp; IsActive &amp;&amp; IsPayrollEligible &amp;&amp; PayrollStatus == "Active"</c>.
    /// 4. Gagal-tertutup: penerima yang tidak ditemukan di HR, atau status/tipe kepegawaiannya tidak ditemukan di data induk,
    ///    → HELD dengan alasan, tidak pernah FINANCE_AP (MDF-VAL-1.2 9.4).
    /// 5. Fase 6 (HR-BE-01..03, DEC-11/12): pegawai berstatus AKTIF dengan tipe yang tidak berhak payroll TIDAK lagi otomatis
    ///    FINANCE_AP. FINANCE_AP otomatis hanya untuk dokter Luar RS yang valid (sumber tenaga kerja IsExternal DAN kesepakatan bagi
    ///    hasil Active yang mencakup akhir periode dengan kontrak belum berakhir); selain itu HELD dengan penyebab terstruktur
    ///    (<see cref="MdfRouteCauses"/>). Identitas ganda atau tidak lengkap → HELD. Kategori RS/Luar RS dipisah dari jalur
    ///    (<see cref="MdfDoctorCategories"/>) dan dibaca dari data HR SAAT INI (sumber tenaga kerja tidak punya riwayat).
    ///
    /// BACA-SAJA: seluruh kueri AsNoTracking, tidak membuka transaksi, tidak menulis tabel HR, Payroll, atau Medical Fee.
    /// Jumlah kueri tetap (paling banyak sembilan, satu per sumber) berapa pun jumlah hasil jasanya.
    /// </summary>
    public class MedicalFeePaymentRouteResolver
    {
        /// <summary>Disalin persis dari syarat profil payroll PayrollMedicalFeeIntakeService.</summary>
        private const string ActivePayrollStatus = "Active";
        private const int ReasonMaxLength = 300;
        private static readonly string[] MonthNames =
            { "Jan", "Feb", "Mar", "Apr", "Mei", "Jun", "Jul", "Agu", "Sep", "Okt", "Nov", "Des" };

        private readonly ApplicationDbContext _dbContext;

        public MedicalFeePaymentRouteResolver(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        private sealed record DoctorRow(Guid Id, Guid WorkforceProfileId, Guid EmploymentStatusId, Guid EmploymentTypeId, Guid? WorkerSourceId, bool IsActive, DateTime CreateDateTime);
        private sealed record EmployeeRow(Guid WorkforceProfileId, Guid EmploymentStatusId, Guid EmploymentTypeId, bool IsActive, DateTime CreateDateTime);
        private sealed record HrPerson(Guid WorkforceProfileId, Guid? CurrentStatusId, Guid? CurrentTypeId, bool IsDoctor = false, Guid? WorkerSourceId = null, bool HasIdentityConflict = false);
        private sealed record AgreementWindow(string PayeeType, Guid PayeeReferenceId, DateOnly Start, DateOnly? End, DateTime? ContractEnd);
        private sealed record HistoryRow(
            Guid WorkforceProfileId,
            DateTime EffectiveDate,
            DateTime CreateDateTime,
            Guid? OldStatusId,
            Guid? NewStatusId,
            Guid? OldTypeId,
            Guid? NewTypeId);
        private sealed record AttributeAtDate(Guid? Id, string? HistoryNote);
        private sealed record EmploymentAtDate(AttributeAtDate Status, AttributeAtDate Type);

        /// <summary>Menentukan jalur seluruh hasil jasa satu periode.</summary>
        public Task<IReadOnlyDictionary<Guid, MedicalFeePaymentRouteResult>> ResolveAsync(
            IEnumerable<MdfServiceFee> fees, DateOnly periodEnd, CancellationToken ct = default)
        {
            var requests = fees
                .Select(f => new MedicalFeePaymentRouteRequest(f.Id, f.PayeeType, f.PayeeReferenceId, periodEnd))
                .ToList();
            return ResolveAsync(requests, ct);
        }

        /// <summary>
        /// Menentukan jalur untuk hasil jasa yang boleh berasal dari beberapa periode (tanggal akhir periode per baris).
        /// Kunci kamus = ServiceFeeId. Id ganda pada masukan dihitung sekali. Aman dipanggil dengan daftar kosong.
        /// </summary>
        public async Task<IReadOnlyDictionary<Guid, MedicalFeePaymentRouteResult>> ResolveAsync(
            IReadOnlyCollection<MedicalFeePaymentRouteRequest> requests, CancellationToken ct = default)
        {
            var items = requests.GroupBy(r => r.ServiceFeeId).Select(g => g.First()).ToList();
            var results = new Dictionary<Guid, MedicalFeePaymentRouteResult>(items.Count);
            if (items.Count == 0)
            {
                return results;
            }

            var people = await LoadPeopleAsync(items, ct);
            people = await MarkIdentityConflictsAsync(people, ct);
            var workforceIds = people.Values.Select(p => p.WorkforceProfileId).Distinct().ToList();
            var histories = await LoadHistoriesAsync(workforceIds, ct);

            var positions = new Dictionary<Guid, EmploymentAtDate>(people.Count);
            foreach (var item in items)
            {
                if (people.TryGetValue(item.ServiceFeeId, out var person))
                {
                    histories.TryGetValue(person.WorkforceProfileId, out var rows);
                    positions[item.ServiceFeeId] = ResolveEmploymentAtDate(person, rows ?? new List<HistoryRow>(), item.PeriodEnd);
                }
            }

            var statusIds = positions.Values.Where(p => p.Status.Id.HasValue).Select(p => p.Status.Id!.Value).Distinct().ToList();
            var typeIds = positions.Values.Where(p => p.Type.Id.HasValue).Select(p => p.Type.Id!.Value).Distinct().ToList();

            var statusFlags = statusIds.Count == 0
                ? new Dictionary<Guid, bool>()
                : await _dbContext.MstEmploymentStatuses.AsNoTracking()
                    .Where(s => !s.IsDelete && statusIds.Contains(s.Id))
                    .Select(s => new { s.Id, s.IsActiveEmployment })
                    .ToDictionaryAsync(s => s.Id, s => s.IsActiveEmployment, ct);
            var typeFlags = typeIds.Count == 0
                ? new Dictionary<Guid, bool>()
                : await _dbContext.MstEmploymentTypes.AsNoTracking()
                    .Where(t => !t.IsDelete && typeIds.Contains(t.Id))
                    .Select(t => new { t.Id, t.IsPayrollEligible })
                    .ToDictionaryAsync(t => t.Id, t => t.IsPayrollEligible, ct);
            var activePayrollProfiles = workforceIds.Count == 0
                ? new HashSet<Guid>()
                : (await _dbContext.PrlPayrolls.AsNoTracking()
                    .Where(p => !p.IsDelete && p.IsActive && p.IsPayrollEligible && p.PayrollStatus == ActivePayrollStatus
                        && workforceIds.Contains(p.WorkforceProfileId))
                    .Select(p => p.WorkforceProfileId)
                    .Distinct()
                    .ToListAsync(ct)).ToHashSet();

            var externalSources = await LoadExternalSourcesAsync(people.Values, ct);
            var agreements = await LoadAgreementWindowsAsync(items, ct);

            foreach (var item in items)
            {
                people.TryGetValue(item.ServiceFeeId, out var person);
                positions.TryGetValue(item.ServiceFeeId, out var position);
                results[item.ServiceFeeId] = Decide(item, person, position, statusFlags, typeFlags, activePayrollProfiles, externalSources, agreements);
            }

            return results;
        }

        /// <summary>
        /// Penerima per hasil jasa: Doctor = MstDoctor.Id; Workforce = MstWorkforceProfile.Id, dicari di MstEmployee lebih dulu,
        /// lalu MstDoctor (urutan sama dengan PayrollMedicalFeeIntakeService). Satu kueri per tabel.
        /// </summary>
        private async Task<Dictionary<Guid, HrPerson>> LoadPeopleAsync(List<MedicalFeePaymentRouteRequest> items, CancellationToken ct)
        {
            var doctorIds = items.Where(i => i.PayeeType == MdfPayeeTypes.Doctor).Select(i => i.PayeeReferenceId).Distinct().ToList();
            var workforceIds = items.Where(i => i.PayeeType != MdfPayeeTypes.Doctor).Select(i => i.PayeeReferenceId).Distinct().ToList();

            var doctors = await _dbContext.MstDoctors.AsNoTracking()
                .Where(d => !d.IsDelete && (doctorIds.Contains(d.Id) || workforceIds.Contains(d.WorkforceProfileId)))
                .Select(d => new DoctorRow(d.Id, d.WorkforceProfileId, d.EmploymentStatusId, d.EmploymentTypeId, d.WorkerSourceId, d.IsActive, d.CreateDateTime))
                .ToListAsync(ct);
            var employees = workforceIds.Count == 0
                ? new List<EmployeeRow>()
                : await _dbContext.MstEmployees.AsNoTracking()
                    .Where(e => !e.IsDelete && workforceIds.Contains(e.WorkforceProfileId))
                    .Select(e => new EmployeeRow(e.WorkforceProfileId, e.EmploymentStatusId, e.EmploymentTypeId, e.IsActive, e.CreateDateTime))
                    .ToListAsync(ct);

            // Data ganda per profil tenaga kerja adalah anomali HR; pilih yang aktif dan terbaru agar hasilnya stabil.
            var doctorsById = doctors.GroupBy(d => d.Id).ToDictionary(g => g.Key, g => g.First());
            var doctorsByWorkforce = doctors
                .GroupBy(d => d.WorkforceProfileId)
                .ToDictionary(g => g.Key, g => g.OrderByDescending(d => d.IsActive).ThenByDescending(d => d.CreateDateTime).First());
            var employeesByWorkforce = employees
                .GroupBy(e => e.WorkforceProfileId)
                .ToDictionary(g => g.Key, g => g.OrderByDescending(e => e.IsActive).ThenByDescending(e => e.CreateDateTime).First());

            var people = new Dictionary<Guid, HrPerson>(items.Count);
            foreach (var item in items)
            {
                if (item.PayeeType == MdfPayeeTypes.Doctor)
                {
                    if (doctorsById.TryGetValue(item.PayeeReferenceId, out var doctor))
                    {
                        people[item.ServiceFeeId] = new HrPerson(doctor.WorkforceProfileId, NullIfEmpty(doctor.EmploymentStatusId), NullIfEmpty(doctor.EmploymentTypeId), true, NullIfEmpty(doctor.WorkerSourceId));
                    }
                }
                else if (employeesByWorkforce.TryGetValue(item.PayeeReferenceId, out var employee))
                {
                    people[item.ServiceFeeId] = new HrPerson(item.PayeeReferenceId, NullIfEmpty(employee.EmploymentStatusId), NullIfEmpty(employee.EmploymentTypeId));
                }
                else if (doctorsByWorkforce.TryGetValue(item.PayeeReferenceId, out var workforceDoctor))
                {
                    people[item.ServiceFeeId] = new HrPerson(item.PayeeReferenceId, NullIfEmpty(workforceDoctor.EmploymentStatusId), NullIfEmpty(workforceDoctor.EmploymentTypeId), true, NullIfEmpty(workforceDoctor.WorkerSourceId));
                }
            }

            return people;
        }

        /// <summary>
        /// HR-BE-02: lebih dari satu baris dokter (atau pegawai) aktif untuk satu profil tenaga kerja adalah anomali HR; hasil
        /// pemilihan "yang terbaru" tidak boleh menentukan jalur uang, jadi penerima itu ditahan (fail-closed).
        /// </summary>
        private async Task<Dictionary<Guid, HrPerson>> MarkIdentityConflictsAsync(Dictionary<Guid, HrPerson> people, CancellationToken ct)
        {
            var profileIds = people.Values.Where(p => p.WorkforceProfileId != Guid.Empty).Select(p => p.WorkforceProfileId).Distinct().ToList();
            if (profileIds.Count == 0)
            {
                return people;
            }

            var duplicateDoctorProfiles = (await _dbContext.MstDoctors.AsNoTracking()
                .Where(d => !d.IsDelete && d.IsActive && profileIds.Contains(d.WorkforceProfileId))
                .GroupBy(d => d.WorkforceProfileId)
                .Select(g => new { g.Key, Count = g.Count() })
                .Where(g => g.Count > 1)
                .Select(g => g.Key)
                .ToListAsync(ct)).ToHashSet();
            var duplicateEmployeeProfiles = (await _dbContext.MstEmployees.AsNoTracking()
                .Where(e => !e.IsDelete && e.IsActive && profileIds.Contains(e.WorkforceProfileId))
                .GroupBy(e => e.WorkforceProfileId)
                .Select(g => new { g.Key, Count = g.Count() })
                .Where(g => g.Count > 1)
                .Select(g => g.Key)
                .ToListAsync(ct)).ToHashSet();

            if (duplicateDoctorProfiles.Count == 0 && duplicateEmployeeProfiles.Count == 0)
            {
                return people;
            }

            return people.ToDictionary(
                kv => kv.Key,
                kv => kv.Value.IsDoctor
                    ? (duplicateDoctorProfiles.Contains(kv.Value.WorkforceProfileId) ? kv.Value with { HasIdentityConflict = true } : kv.Value)
                    : (duplicateEmployeeProfiles.Contains(kv.Value.WorkforceProfileId) ? kv.Value with { HasIdentityConflict = true } : kv.Value));
        }

        /// <summary>Sumber tenaga kerja dokter -> apakah eksternal (MstWorkerSource.IsExternal). Sumber yang tidak ditemukan tidak masuk hasil.</summary>
        private async Task<IReadOnlyDictionary<Guid, bool>> LoadExternalSourcesAsync(IEnumerable<HrPerson> people, CancellationToken ct)
        {
            var sourceIds = people.Where(p => p.IsDoctor && p.WorkerSourceId.HasValue).Select(p => p.WorkerSourceId!.Value).Distinct().ToList();
            if (sourceIds.Count == 0)
            {
                return new Dictionary<Guid, bool>();
            }

            return await _dbContext.MstWorkerSources.AsNoTracking()
                .Where(s => !s.IsDelete && sourceIds.Contains(s.Id))
                .Select(s => new { s.Id, s.IsExternal })
                .ToDictionaryAsync(s => s.Id, s => s.IsExternal, ct);
        }

        /// <summary>Kesepakatan bagi hasil Active milik penerima beserta akhir kontraknya; dievaluasi per tanggal akhir periode di Decide.</summary>
        private async Task<IReadOnlyList<AgreementWindow>> LoadAgreementWindowsAsync(List<MedicalFeePaymentRouteRequest> items, CancellationToken ct)
        {
            var payeeIds = items.Where(i => i.PayeeType == MdfPayeeTypes.Doctor).Select(i => i.PayeeReferenceId).Distinct().ToList();
            if (payeeIds.Count == 0)
            {
                return Array.Empty<AgreementWindow>();
            }

            return await _dbContext.MdfSharingAgreements.AsNoTracking()
                .Where(a => !a.IsDelete && a.Status == MdfSharingAgreementStatuses.Active
                    && a.PayeeType == MdfPayeeTypes.Doctor && payeeIds.Contains(a.PayeeReferenceId))
                .Select(a => new AgreementWindow(
                    a.PayeeType, a.PayeeReferenceId, a.EffectiveStart, a.EffectiveEnd,
                    a.SourceContractHistory != null ? a.SourceContractHistory.EndDate : (DateTime?)null))
                .ToListAsync(ct);
        }

        /// <summary>Riwayat kepegawaian yang aktif dan memuat perubahan status atau tipe, dikelompokkan per profil. Satu kueri.</summary>
        private async Task<Dictionary<Guid, List<HistoryRow>>> LoadHistoriesAsync(List<Guid> workforceIds, CancellationToken ct)
        {
            if (workforceIds.Count == 0)
            {
                return new Dictionary<Guid, List<HistoryRow>>();
            }

            var rows = await _dbContext.WfpEmploymentHistories.AsNoTracking()
                .Where(h => !h.IsDelete && !h.IsCancel && h.IsActive && workforceIds.Contains(h.WorkforceProfileId)
                    && (h.NewEmploymentStatusId != null || h.NewEmploymentTypeId != null
                        || h.OldEmploymentStatusId != null || h.OldEmploymentTypeId != null))
                .Select(h => new HistoryRow(
                    h.WorkforceProfileId,
                    h.EffectiveDate,
                    h.CreateDateTime,
                    h.OldEmploymentStatusId,
                    h.NewEmploymentStatusId,
                    h.OldEmploymentTypeId,
                    h.NewEmploymentTypeId))
                .ToListAsync(ct);

            return rows.GroupBy(r => r.WorkforceProfileId).ToDictionary(g => g.Key, g => g.ToList());
        }

        private static EmploymentAtDate ResolveEmploymentAtDate(HrPerson person, List<HistoryRow> rows, DateOnly periodEnd)
        {
            var status = ResolveAttribute(rows, periodEnd, r => r.NewStatusId, r => r.OldStatusId, person.CurrentStatusId);
            var type = ResolveAttribute(rows, periodEnd, r => r.NewTypeId, r => r.OldTypeId, person.CurrentTypeId);
            return new EmploymentAtDate(status, type);
        }

        /// <summary>Nilai satu atribut (status atau tipe) per tanggal akhir periode — urutan a, b, c pada keterangan kelas.</summary>
        private static AttributeAtDate ResolveAttribute(
            List<HistoryRow> rows,
            DateOnly periodEnd,
            Func<HistoryRow, Guid?> newValue,
            Func<HistoryRow, Guid?> oldValue,
            Guid? currentValue)
        {
            var before = rows
                .Where(r => DateOnly.FromDateTime(r.EffectiveDate) <= periodEnd && NullIfEmpty(newValue(r)).HasValue)
                .OrderByDescending(r => r.EffectiveDate)
                .ThenByDescending(r => r.CreateDateTime)
                .FirstOrDefault();
            if (before is not null)
            {
                return new AttributeAtDate(newValue(before), $"riwayat HR {FormatDate(DateOnly.FromDateTime(before.EffectiveDate))}");
            }

            var after = rows
                .Where(r => DateOnly.FromDateTime(r.EffectiveDate) > periodEnd && NullIfEmpty(oldValue(r)).HasValue)
                .OrderBy(r => r.EffectiveDate)
                .ThenBy(r => r.CreateDateTime)
                .FirstOrDefault();
            if (after is not null)
            {
                return new AttributeAtDate(oldValue(after), $"riwayat HR sebelum perubahan {FormatDate(DateOnly.FromDateTime(after.EffectiveDate))}");
            }

            return new AttributeAtDate(currentValue, null);
        }

        private static MedicalFeePaymentRouteResult Decide(
            MedicalFeePaymentRouteRequest item,
            HrPerson? person,
            EmploymentAtDate? position,
            IReadOnlyDictionary<Guid, bool> statusFlags,
            IReadOnlyDictionary<Guid, bool> typeFlags,
            IReadOnlySet<Guid> activePayrollProfiles,
            IReadOnlyDictionary<Guid, bool> externalSources,
            IReadOnlyList<AgreementWindow> agreements)
        {
            if (person is null || position is null)
            {
                return Result(item, MdfPaymentRoutes.Held, MdfRouteCauses.PersonNotFound,
                    "Penerima tidak ditemukan di data HR; ditahan sampai data HR dilengkapi", null, null, null, MdfDoctorCategories.Unclassified);
            }

            var category = ResolveCategory(person, externalSources);

            // HR-BE-02/03: identitas ganda tidak boleh menentukan jalur uang.
            if (person.HasIdentityConflict)
            {
                return Result(item, MdfPaymentRoutes.Held, MdfRouteCauses.IdentityConflict,
                    "Data HR ganda: lebih dari satu profil aktif untuk penerima ini; ditahan sampai HR menyatukan data",
                    null, person, position, category);
            }

            var date = FormatDate(item.PeriodEnd);
            var source = BuildSourceNote(position);
            var statusId = position.Status.Id;
            var typeId = position.Type.Id;

            if (!statusId.HasValue || !statusFlags.TryGetValue(statusId.Value, out var isActiveEmployment))
            {
                return Result(item, MdfPaymentRoutes.Held, MdfRouteCauses.StatusMissing,
                    $"Status kepegawaian per {date} tidak ditemukan di data HR{source}; ditahan sampai data HR dilengkapi",
                    null, person, position, category);
            }

            if (!isActiveEmployment)
            {
                return Result(item, MdfPaymentRoutes.FinanceAp, MdfRouteCauses.NotEmployee,
                    $"Bukan pegawai per {date}{source}; dibayar Finance", false, person, position, category);
            }

            if (!typeId.HasValue || !typeFlags.TryGetValue(typeId.Value, out var isPayrollEligible))
            {
                return Result(item, MdfPaymentRoutes.Held, MdfRouteCauses.TypeMissing,
                    $"Tipe kepegawaian per {date} tidak ditemukan di data HR{source}; ditahan sampai data HR dilengkapi",
                    null, person, position, category);
            }

            if (!isPayrollEligible)
            {
                // DEC-12: pegawai aktif yang tipenya tidak berhak payroll tidak otomatis dianggap dokter luar.
                if (person.IsDoctor && category == MdfDoctorCategories.External)
                {
                    return HasValidAgreement(item, agreements)
                        ? Result(item, MdfPaymentRoutes.FinanceAp, MdfRouteCauses.ExternalDoctorValidated,
                            $"Dokter Luar RS per {date}{source} dengan kesepakatan dan kontrak berlaku; dibayar Finance",
                            false, person, position, category, false)
                        : Result(item, MdfPaymentRoutes.Held, MdfRouteCauses.ExternalContractInvalid,
                            $"Dokter Luar RS per {date}{source}, tetapi tidak ada kesepakatan bagi hasil aktif dengan kontrak berlaku; ditahan sampai kontrak dilengkapi",
                            true, person, position, category, false);
                }

                var (cause, why) = person.IsDoctor
                    ? category == MdfDoctorCategories.Hospital
                        ? (MdfRouteCauses.HospitalNonPayrollType, "dokter RS dengan tipe kepegawaian yang tidak berhak payroll")
                        : (MdfRouteCauses.CategoryUnclassified, "sumber tenaga kerja dokter belum diisi di HR sehingga belum dapat dikategorikan RS/Luar RS")
                    : (MdfRouteCauses.NonPayrollUnvalidated, "tipe kepegawaian tidak berhak payroll");
                return Result(item, MdfPaymentRoutes.Held, cause,
                    $"Pegawai aktif per {date}{source}: {why}; ditahan sampai ada keputusan HR dan Finance",
                    true, person, position, category, false);
            }

            if (person.WorkforceProfileId == Guid.Empty)
            {
                return Result(item, MdfPaymentRoutes.Held, MdfRouteCauses.IdentityIncomplete,
                    $"Pegawai per {date}{source}; profil tenaga kerja belum terhubung di data HR",
                    true, person, position, category, true);
            }

            return activePayrollProfiles.Contains(person.WorkforceProfileId)
                ? Result(item, MdfPaymentRoutes.Payroll, MdfRouteCauses.PayrollActive,
                    $"Pegawai per {date}{source}; dibayar bersama gaji", true, person, position, category, true)
                : Result(item, MdfPaymentRoutes.Held, MdfRouteCauses.PayrollProfileInactive,
                    $"Pegawai per {date}{source}; profil payroll belum aktif", true, person, position, category, true);
        }

        /// <summary>RS/Luar RS dari sumber tenaga kerja dokter (HR). Sumber kosong atau tidak ditemukan = belum terklasifikasi, bukan RS.</summary>
        private static string ResolveCategory(HrPerson person, IReadOnlyDictionary<Guid, bool> externalSources)
        {
            if (!person.IsDoctor)
            {
                return MdfDoctorCategories.NotApplicable;
            }

            if (!person.WorkerSourceId.HasValue || !externalSources.TryGetValue(person.WorkerSourceId.Value, out var isExternal))
            {
                return MdfDoctorCategories.Unclassified;
            }

            return isExternal ? MdfDoctorCategories.External : MdfDoctorCategories.Hospital;
        }

        /// <summary>Kesepakatan Active penerima mencakup akhir periode dan kontrak sumbernya belum berakhir pada tanggal itu.</summary>
        private static bool HasValidAgreement(MedicalFeePaymentRouteRequest item, IReadOnlyList<AgreementWindow> agreements) =>
            agreements.Any(a => a.PayeeType == item.PayeeType
                && a.PayeeReferenceId == item.PayeeReferenceId
                && a.Start <= item.PeriodEnd
                && (a.End is null || a.End >= item.PeriodEnd)
                && (a.ContractEnd is null || DateOnly.FromDateTime(a.ContractEnd.Value) >= item.PeriodEnd));

        private static MedicalFeePaymentRouteResult Result(
            MedicalFeePaymentRouteRequest item,
            string route,
            string cause,
            string reason,
            bool? isEmployee,
            HrPerson? person,
            EmploymentAtDate? position,
            string category,
            bool? payrollEligible = null)
        {
            var trimmed = reason.Length <= ReasonMaxLength ? reason : reason[..ReasonMaxLength];
            return new MedicalFeePaymentRouteResult(
                item.ServiceFeeId,
                route,
                trimmed,
                isEmployee,
                person?.WorkforceProfileId,
                position?.Status.Id,
                position?.Type.Id,
                cause,
                category,
                payrollEligible);
        }

        private static string BuildSourceNote(EmploymentAtDate position)
        {
            var status = position.Status.HistoryNote;
            var type = position.Type.HistoryNote;

            if (status is null && type is null)
            {
                return string.Empty;
            }

            if (status == type)
            {
                return $" ({status})";
            }

            if (type is null)
            {
                return $" (status: {status})";
            }

            return status is null ? $" (tipe: {type})" : $" (status: {status}; tipe: {type})";
        }

        /// <summary>Format tanggal Indonesia "31 Okt 2027", tidak bergantung pada culture server.</summary>
        private static string FormatDate(DateOnly date) => $"{date.Day} {MonthNames[date.Month - 1]} {date.Year}";

        private static Guid? NullIfEmpty(Guid? value) => value.HasValue && value.Value != Guid.Empty ? value : null;
    }
}
