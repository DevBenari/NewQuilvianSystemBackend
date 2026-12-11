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
        Guid? EmploymentTypeIdAtPeriodEnd)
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
    ///
    /// BACA-SAJA: seluruh kueri AsNoTracking, tidak membuka transaksi, tidak menulis tabel HR, Payroll, atau Medical Fee.
    /// Jumlah kueri tetap (paling banyak enam, satu per sumber) berapa pun jumlah hasil jasanya.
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

        private sealed record DoctorRow(Guid Id, Guid WorkforceProfileId, Guid EmploymentStatusId, Guid EmploymentTypeId, bool IsActive, DateTime CreateDateTime);
        private sealed record EmployeeRow(Guid WorkforceProfileId, Guid EmploymentStatusId, Guid EmploymentTypeId, bool IsActive, DateTime CreateDateTime);
        private sealed record HrPerson(Guid WorkforceProfileId, Guid? CurrentStatusId, Guid? CurrentTypeId);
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

            foreach (var item in items)
            {
                people.TryGetValue(item.ServiceFeeId, out var person);
                positions.TryGetValue(item.ServiceFeeId, out var position);
                results[item.ServiceFeeId] = Decide(item, person, position, statusFlags, typeFlags, activePayrollProfiles);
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
                .Select(d => new DoctorRow(d.Id, d.WorkforceProfileId, d.EmploymentStatusId, d.EmploymentTypeId, d.IsActive, d.CreateDateTime))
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
                        people[item.ServiceFeeId] = new HrPerson(doctor.WorkforceProfileId, NullIfEmpty(doctor.EmploymentStatusId), NullIfEmpty(doctor.EmploymentTypeId));
                    }
                }
                else if (employeesByWorkforce.TryGetValue(item.PayeeReferenceId, out var employee))
                {
                    people[item.ServiceFeeId] = new HrPerson(item.PayeeReferenceId, NullIfEmpty(employee.EmploymentStatusId), NullIfEmpty(employee.EmploymentTypeId));
                }
                else if (doctorsByWorkforce.TryGetValue(item.PayeeReferenceId, out var workforceDoctor))
                {
                    people[item.ServiceFeeId] = new HrPerson(item.PayeeReferenceId, NullIfEmpty(workforceDoctor.EmploymentStatusId), NullIfEmpty(workforceDoctor.EmploymentTypeId));
                }
            }

            return people;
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
            IReadOnlySet<Guid> activePayrollProfiles)
        {
            if (person is null || position is null)
            {
                return Result(item, MdfPaymentRoutes.Held, "Penerima tidak ditemukan di data HR; ditahan sampai data HR dilengkapi", null, null, null);
            }

            var date = FormatDate(item.PeriodEnd);
            var source = BuildSourceNote(position);
            var statusId = position.Status.Id;
            var typeId = position.Type.Id;

            if (!statusId.HasValue || !statusFlags.TryGetValue(statusId.Value, out var isActiveEmployment))
            {
                return Result(item, MdfPaymentRoutes.Held,
                    $"Status kepegawaian per {date} tidak ditemukan di data HR{source}; ditahan sampai data HR dilengkapi",
                    null, person, position);
            }

            if (!isActiveEmployment)
            {
                return Result(item, MdfPaymentRoutes.FinanceAp, $"Bukan pegawai per {date}{source}; dibayar Finance", false, person, position);
            }

            if (!typeId.HasValue || !typeFlags.TryGetValue(typeId.Value, out var isPayrollEligible))
            {
                return Result(item, MdfPaymentRoutes.Held,
                    $"Tipe kepegawaian per {date} tidak ditemukan di data HR{source}; ditahan sampai data HR dilengkapi",
                    null, person, position);
            }

            if (!isPayrollEligible)
            {
                return Result(item, MdfPaymentRoutes.FinanceAp, $"Bukan pegawai per {date}{source}; dibayar Finance", false, person, position);
            }

            return activePayrollProfiles.Contains(person.WorkforceProfileId)
                ? Result(item, MdfPaymentRoutes.Payroll, $"Pegawai per {date}{source}; dibayar bersama gaji", true, person, position)
                : Result(item, MdfPaymentRoutes.Held, $"Pegawai per {date}{source}; profil payroll belum aktif", true, person, position);
        }

        private static MedicalFeePaymentRouteResult Result(
            MedicalFeePaymentRouteRequest item,
            string route,
            string reason,
            bool? isEmployee,
            HrPerson? person,
            EmploymentAtDate? position)
        {
            var trimmed = reason.Length <= ReasonMaxLength ? reason : reason[..ReasonMaxLength];
            return new MedicalFeePaymentRouteResult(
                item.ServiceFeeId,
                route,
                trimmed,
                isEmployee,
                person?.WorkforceProfileId,
                position?.Status.Id,
                position?.Type.Id);
        }

        /// <summary>
        /// Keterangan sumber data bila status atau tipe diambil dari riwayat HR, misalnya " (riwayat HR 15 Okt 2027)".
        /// Kosong bila keduanya dari data HR saat ini.
        /// </summary>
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
