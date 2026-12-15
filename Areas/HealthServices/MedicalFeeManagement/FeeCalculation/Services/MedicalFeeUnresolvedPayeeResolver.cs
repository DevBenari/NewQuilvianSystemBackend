using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Models;
using QuilvianSystemBackend.Areas.HealthServices.ClinicalManagement.Services;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Models;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.MasterData.Models;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Services
{
    /// <summary>
    /// Menelusuri identitas pelaksana jasa pada baris layanan belum terhitung (MdfUnresolvedService) untuk tautan "Perbaiki Mapping".
    ///
    /// Prinsip:
    /// 1. BACA-SAJA. Tidak menulis apa pun dan tidak mengubah data historis.
    /// 2. Identitas diturunkan dari catatan SUMBER lewat SourceDetailId, memakai aturan yang sama dengan
    ///    <see cref="MedicalFeeServiceSourceAdapter"/>. Satu Invoice Item TIDAK dipakai sebagai sumber identitas untuk Kamar Operasi,
    ///    karena satu kasus operasi punya beberapa anggota tim (satu Invoice Item, banyak pelaksana).
    ///    Pengecualian: entri bebas kasir (ADHOC / ADHOC_CATALOG) memang satu baris tagihan per pelaksana, sehingga
    ///    BilInvoiceItem itu sendiri adalah catatan sumbernya.
    /// 3. TIDAK menebak dokter dari nama, pasien, atau tarif. Bila sumber tidak ditemukan / pelaksana kosong, hasilnya
    ///    "Perlu Identifikasi Pelaksana" tanpa identitas.
    /// 4. Hasil mencerminkan keadaan catatan sumber SAAT INI, bukan saat deteksi. Bila catatan sudah berubah, hasilnya
    ///    SOURCE_NOT_FOUND dan petugas diminta memeriksa transaksi lalu menghitung ulang periode.
    /// </summary>
    public class MedicalFeeUnresolvedPayeeResolver
    {
        private const string NoteOprWithoutTeam =
            "Perlu Identifikasi Pelaksana: kasus operasi belum memiliki anggota tim operasi terdaftar. Lengkapi tim pada transaksi Kamar Operasi.";
        private const string NotePerformerMissing =
            "Perlu Identifikasi Pelaksana: pelaksana belum diisi pada transaksi sumber. Lengkapi pelaksana pada transaksi sumber, lalu hitung ulang periode.";
        private const string NoteSourceNotFound =
            "Perlu Identifikasi Pelaksana: catatan transaksi sumber tidak ditemukan atau sudah berubah sejak terdeteksi. Periksa transaksi sumber, lalu hitung ulang periode.";
        private const string NoteUnsupported =
            "Jenis sumber layanan ini tidak didukung untuk penelusuran pelaksana.";

        private readonly ApplicationDbContext _dbContext;

        public MedicalFeeUnresolvedPayeeResolver(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        /// <summary>Hasil penelusuran sementara per baris (sebelum nama dan kesepakatan dilengkapi).</summary>
        private sealed class SourcePayee
        {
            public string Resolution { get; init; } = MdfUnresolvedPayeeResolutions.SourceNotFound;
            public string? PayeeType { get; init; }
            public Guid? ReferenceId { get; init; }
            public string? Note { get; init; }
        }

        /// <summary>
        /// Mengisi bidang identitas pelaksana dan kesepakatan terkait pada item respons. Aman dipanggil dengan daftar kosong.
        /// Item yang tidak dapat ditelusuri tetap dikembalikan, dengan PayeeResolution dan catatan penjelasnya.
        /// </summary>
        public async Task EnrichAsync(IReadOnlyCollection<UnresolvedServiceItemResponse> items, CancellationToken ct = default)
        {
            if (items.Count == 0)
            {
                return;
            }

            var resolved = new Dictionary<Guid, SourcePayee>(items.Count);

            await ResolveProcedureAsync(items, resolved, ct);
            await ResolveLaboratoryAsync(items, resolved, ct);
            await ResolveOperatingRoomAsync(items, resolved, ct);
            await ResolveOpticalAsync(items, resolved, ct);
            await ResolveAdhocAsync(items, resolved, ct);
            await ResolveConsultationAsync(items, resolved, ct);
            await ResolvePhysicianVisitAsync(items, resolved, ct);

            foreach (var item in items)
            {
                if (!resolved.ContainsKey(item.Id))
                {
                    resolved[item.Id] = new SourcePayee
                    {
                        Resolution = MdfUnresolvedPayeeResolutions.UnsupportedSource,
                        Note = NoteUnsupported
                    };
                }
            }

            // Nama pelaksana (dua kueri, satu per jenis penerima)
            var doctorIds = resolved.Values
                .Where(r => r.Resolution == MdfUnresolvedPayeeResolutions.Resolved && r.PayeeType == MdfPayeeTypes.Doctor && r.ReferenceId.HasValue)
                .Select(r => r.ReferenceId!.Value)
                .Distinct()
                .ToList();
            var workforceIds = resolved.Values
                .Where(r => r.Resolution == MdfUnresolvedPayeeResolutions.Resolved && r.PayeeType == MdfPayeeTypes.Workforce && r.ReferenceId.HasValue)
                .Select(r => r.ReferenceId!.Value)
                .Distinct()
                .ToList();

            var doctorNames = doctorIds.Count == 0
                ? new Dictionary<Guid, string>()
                : await _dbContext.MstDoctors
                    .AsNoTracking()
                    .Where(d => !d.IsDelete && doctorIds.Contains(d.Id))
                    .ToDictionaryAsync(d => d.Id, d => d.FullName, ct);
            var workforceNames = workforceIds.Count == 0
                ? new Dictionary<Guid, string>()
                : await _dbContext.MstWorkforceProfiles
                    .AsNoTracking()
                    .Where(w => workforceIds.Contains(w.Id))
                    .ToDictionaryAsync(w => w.Id, w => w.DisplayName, ct);

            // Kesepakatan Aktif yang berlaku pada tanggal layanan (kriteria sama dengan mesin kalkulasi)
            var payeeIds = doctorIds.Concat(workforceIds).Distinct().ToList();
            var agreements = payeeIds.Count == 0
                ? new List<AgreementLite>()
                : await _dbContext.MdfSharingAgreements
                    .AsNoTracking()
                    .Where(a => !a.IsDelete &&
                                a.Status == MdfSharingAgreementStatuses.Active &&
                                payeeIds.Contains(a.PayeeReferenceId))
                    .Select(a => new AgreementLite
                    {
                        Id = a.Id,
                        AgreementNumber = a.AgreementNumber,
                        PayeeType = a.PayeeType,
                        PayeeReferenceId = a.PayeeReferenceId,
                        EffectiveStart = a.EffectiveStart,
                        EffectiveEnd = a.EffectiveEnd
                    })
                    .ToListAsync(ct);

            foreach (var item in items)
            {
                var source = resolved[item.Id];
                item.PayeeResolution = source.Resolution;
                item.PayeeResolutionNote = source.Note;

                if (source.Resolution != MdfUnresolvedPayeeResolutions.Resolved || !source.ReferenceId.HasValue)
                {
                    continue;
                }

                item.PayeeType = source.PayeeType;
                item.PayeeReferenceId = source.ReferenceId;
                item.PayeeName = source.PayeeType == MdfPayeeTypes.Doctor
                    ? doctorNames.GetValueOrDefault(source.ReferenceId.Value)
                    : workforceNames.GetValueOrDefault(source.ReferenceId.Value);

                var match = agreements
                    .Where(a => a.PayeeType == source.PayeeType &&
                                a.PayeeReferenceId == source.ReferenceId.Value &&
                                a.EffectiveStart <= item.ServiceDate &&
                                (a.EffectiveEnd == null || a.EffectiveEnd >= item.ServiceDate))
                    .OrderByDescending(a => a.EffectiveStart)
                    .FirstOrDefault();

                if (match != null)
                {
                    item.RelevantAgreementId = match.Id;
                    item.RelevantAgreementNumber = match.AgreementNumber;
                }
            }
        }

        /// <summary>Menandai item yang identitasnya sengaja tidak dikembalikan (pemanggil dibatasi hanya melihat datanya sendiri).</summary>
        public static void MarkNotAuthorized(IEnumerable<UnresolvedServiceItemResponse> items)
        {
            foreach (var item in items)
            {
                item.PayeeResolution = MdfUnresolvedPayeeResolutions.NotAuthorized;
            }
        }

        private sealed class AgreementLite
        {
            public Guid Id { get; init; }
            public string AgreementNumber { get; init; } = string.Empty;
            public string PayeeType { get; init; } = string.Empty;
            public Guid PayeeReferenceId { get; init; }
            public DateOnly EffectiveStart { get; init; }
            public DateOnly? EffectiveEnd { get; init; }
        }

        // =====================================================================
        // PROCEDURE — SourceDetailId = TrxPatientProcedure.Id, pelaksana = DoctorId (Doctor)
        // =====================================================================
        private async Task ResolveProcedureAsync(
            IReadOnlyCollection<UnresolvedServiceItemResponse> items,
            Dictionary<Guid, SourcePayee> resolved,
            CancellationToken ct)
        {
            var rows = items.Where(i => IsDomain(i, MdfServiceSourceDomains.Procedure)).ToList();
            if (rows.Count == 0) return;

            var ids = rows.Select(r => TryGuid(r.SourceDetailId)).Where(g => g.HasValue).Select(g => g!.Value).Distinct().ToList();
            var doctorBySource = ids.Count == 0
                ? new Dictionary<Guid, Guid>()
                : await _dbContext.TrxPatientProcedures
                    .AsNoTracking()
                    .Where(p => !p.IsDelete && ids.Contains(p.Id))
                    .Select(p => new { p.Id, p.DoctorId })
                    .ToDictionaryAsync(p => p.Id, p => p.DoctorId, ct);

            foreach (var row in rows)
            {
                var sourceId = TryGuid(row.SourceDetailId);
                if (!sourceId.HasValue || !doctorBySource.TryGetValue(sourceId.Value, out var doctorId))
                {
                    resolved[row.Id] = SourceNotFound();
                }
                else if (doctorId == Guid.Empty)
                {
                    resolved[row.Id] = PerformerMissing(NotePerformerMissing);
                }
                else
                {
                    resolved[row.Id] = Resolved(MdfPayeeTypes.Doctor, doctorId);
                }
            }
        }

        // =====================================================================
        // LABORATORY — SourceDetailId = "{LabOrder.Id}/{id baris tagihan}" (baris lama: LabOrder.Id saja),
        // pelaksana = ExaminerDoctorId (Doctor)
        // =====================================================================
        private async Task ResolveLaboratoryAsync(
            IReadOnlyCollection<UnresolvedServiceItemResponse> items,
            Dictionary<Guid, SourcePayee> resolved,
            CancellationToken ct)
        {
            var rows = items.Where(i => IsDomain(i, MdfServiceSourceDomains.Laboratory)).ToList();
            if (rows.Count == 0) return;

            static Guid? OrderId(string? sourceDetailId) => TryGuid((sourceDetailId ?? string.Empty).Split('/')[0]);

            var ids = rows.Select(r => OrderId(r.SourceDetailId)).Where(g => g.HasValue).Select(g => g!.Value).Distinct().ToList();
            var doctorBySource = ids.Count == 0
                ? new Dictionary<Guid, Guid?>()
                : await _dbContext.LabOrders
                    .AsNoTracking()
                    .Where(l => !l.IsDelete && ids.Contains(l.Id))
                    .Select(l => new { l.Id, l.ExaminerDoctorId })
                    .ToDictionaryAsync(l => l.Id, l => l.ExaminerDoctorId, ct);

            foreach (var row in rows)
            {
                var sourceId = OrderId(row.SourceDetailId);
                if (!sourceId.HasValue || !doctorBySource.TryGetValue(sourceId.Value, out var doctorId))
                {
                    resolved[row.Id] = SourceNotFound();
                }
                else if (!doctorId.HasValue || doctorId.Value == Guid.Empty)
                {
                    resolved[row.Id] = PerformerMissing(NotePerformerMissing);
                }
                else
                {
                    resolved[row.Id] = Resolved(MdfPayeeTypes.Doctor, doctorId.Value);
                }
            }
        }

        // =====================================================================
        // OPERATING_ROOM — SourceDetailId = "{OprCaseId}/{OprTeamMemberId}" (satu baris per anggota tim).
        // Kasus tanpa tim memakai SourceDetailId = "{OprCaseId}" saja (PERFORMER_MISSING).
        // WorkforceId anggota dipetakan ke MstDoctor bila profilnya milik dokter, selain itu Workforce.
        // =====================================================================
        private async Task ResolveOperatingRoomAsync(
            IReadOnlyCollection<UnresolvedServiceItemResponse> items,
            Dictionary<Guid, SourcePayee> resolved,
            CancellationToken ct)
        {
            var rows = items.Where(i => IsDomain(i, MdfServiceSourceDomains.OperatingRoom)).ToList();
            if (rows.Count == 0) return;

            var memberIds = new HashSet<Guid>();
            var parsed = new Dictionary<Guid, (Guid CaseId, Guid MemberId)?>();
            foreach (var row in rows)
            {
                var parts = (row.SourceDetailId ?? string.Empty).Split('/');
                if (parts.Length == 2 && Guid.TryParse(parts[0], out var caseId) && Guid.TryParse(parts[1], out var memberId))
                {
                    parsed[row.Id] = (caseId, memberId);
                    memberIds.Add(memberId);
                }
                else
                {
                    parsed[row.Id] = null;
                }
            }

            var memberList = memberIds.ToList();
            var members = memberList.Count == 0
                ? new Dictionary<Guid, (Guid CaseId, Guid WorkforceId, bool IsCurrent)>()
                : (await _dbContext.OprTeamMembers
                    .AsNoTracking()
                    .Where(m => !m.IsDelete && memberList.Contains(m.Id))
                    .Select(m => new { m.Id, m.OprCaseId, m.WorkforceId, m.IsCurrent })
                    .ToListAsync(ct))
                    .ToDictionary(m => m.Id, m => (CaseId: m.OprCaseId, WorkforceId: m.WorkforceId, IsCurrent: m.IsCurrent));

            var workforceIds = members.Values.Where(m => m.WorkforceId != Guid.Empty).Select(m => m.WorkforceId).Distinct().ToList();
            var doctorByWorkforce = await LoadDoctorByWorkforceAsync(workforceIds, ct);

            foreach (var row in rows)
            {
                var key = parsed[row.Id];
                if (!key.HasValue)
                {
                    // Tanpa "/": kasus yang belum punya anggota tim (SourceDetailId = OprCaseId).
                    resolved[row.Id] = Guid.TryParse(row.SourceDetailId, out _)
                        ? PerformerMissing(NoteOprWithoutTeam)
                        : SourceNotFound();
                    continue;
                }

                if (!members.TryGetValue(key.Value.MemberId, out var member) ||
                    member.CaseId != key.Value.CaseId ||
                    !member.IsCurrent)
                {
                    // Anggota tim sudah diganti / dikeluarkan sejak deteksi.
                    resolved[row.Id] = SourceNotFound();
                    continue;
                }

                if (member.WorkforceId == Guid.Empty)
                {
                    resolved[row.Id] = PerformerMissing(NotePerformerMissing);
                    continue;
                }

                resolved[row.Id] = doctorByWorkforce.TryGetValue(member.WorkforceId, out var doctorId)
                    ? Resolved(MdfPayeeTypes.Doctor, doctorId)
                    : Resolved(MdfPayeeTypes.Workforce, member.WorkforceId);
            }
        }

        // =====================================================================
        // OPTICAL — SourceDetailId = OptRefractionExam.Id, pelaksana = ExaminerWorkforceProfileId
        // (Sp.M yang punya data dokter = Doctor, selain itu Workforce — sama dengan adapter).
        // =====================================================================
        private async Task ResolveOpticalAsync(
            IReadOnlyCollection<UnresolvedServiceItemResponse> items,
            Dictionary<Guid, SourcePayee> resolved,
            CancellationToken ct)
        {
            var rows = items.Where(i => IsDomain(i, MdfServiceSourceDomains.Optical)).ToList();
            if (rows.Count == 0) return;

            var ids = rows.Select(r => TryGuid(r.SourceDetailId)).Where(g => g.HasValue).Select(g => g!.Value).Distinct().ToList();
            var examinerBySource = ids.Count == 0
                ? new Dictionary<Guid, Guid>()
                : await _dbContext.OptRefractionExams
                    .AsNoTracking()
                    .Where(x => !x.IsDelete && ids.Contains(x.Id))
                    .Select(x => new { x.Id, x.ExaminerWorkforceProfileId })
                    .ToDictionaryAsync(x => x.Id, x => x.ExaminerWorkforceProfileId, ct);

            var workforceIds = examinerBySource.Values.Where(w => w != Guid.Empty).Distinct().ToList();
            var doctorByWorkforce = await LoadDoctorByWorkforceAsync(workforceIds, ct);

            foreach (var row in rows)
            {
                var sourceId = TryGuid(row.SourceDetailId);
                if (!sourceId.HasValue || !examinerBySource.TryGetValue(sourceId.Value, out var workforceId))
                {
                    resolved[row.Id] = SourceNotFound();
                }
                else if (workforceId == Guid.Empty)
                {
                    resolved[row.Id] = PerformerMissing(NotePerformerMissing);
                }
                else
                {
                    resolved[row.Id] = doctorByWorkforce.TryGetValue(workforceId, out var doctorId)
                        ? Resolved(MdfPayeeTypes.Doctor, doctorId)
                        : Resolved(MdfPayeeTypes.Workforce, workforceId);
                }
            }
        }

        // =====================================================================
        // ADHOC / ADHOC_CATALOG — satu BilInvoiceItem per entri kasir, jadi baris tagihan itu sendiri adalah catatan
        // sumber pelaksana (PerformerType + PerformerReferenceId), dengan aturan yang sama dengan adapter.
        // =====================================================================
        private async Task ResolveAdhocAsync(
            IReadOnlyCollection<UnresolvedServiceItemResponse> items,
            Dictionary<Guid, SourcePayee> resolved,
            CancellationToken ct)
        {
            var rows = items
                .Where(i => IsDomain(i, MdfServiceSourceDomains.Adhoc) || IsDomain(i, MdfServiceSourceDomains.AdhocCatalog))
                .ToList();
            if (rows.Count == 0) return;

            var ids = rows.Where(r => r.InvoiceItemId.HasValue).Select(r => r.InvoiceItemId!.Value).Distinct().ToList();
            var invoiceItems = ids.Count == 0
                ? new Dictionary<Guid, (string? PerformerType, Guid? PerformerReferenceId)>()
                : (await _dbContext.BilInvoiceItems
                    .AsNoTracking()
                    .Where(i => !i.IsDelete && ids.Contains(i.Id))
                    .Select(i => new { i.Id, i.PerformerType, i.PerformerReferenceId })
                    .ToListAsync(ct))
                    .ToDictionary(i => i.Id, i => (i.PerformerType, i.PerformerReferenceId));

            foreach (var row in rows)
            {
                if (!row.InvoiceItemId.HasValue || !invoiceItems.TryGetValue(row.InvoiceItemId.Value, out var invoiceItem))
                {
                    resolved[row.Id] = SourceNotFound();
                    continue;
                }

                string? payeeType = null;
                if (string.Equals(invoiceItem.PerformerType, BillingPerformerTypes.Doctor, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(invoiceItem.PerformerType, "Doctor", StringComparison.OrdinalIgnoreCase))
                {
                    payeeType = MdfPayeeTypes.Doctor;
                }
                else if (string.Equals(invoiceItem.PerformerType, BillingPerformerTypes.Workforce, StringComparison.OrdinalIgnoreCase) ||
                         string.Equals(invoiceItem.PerformerType, "Workforce", StringComparison.OrdinalIgnoreCase))
                {
                    payeeType = MdfPayeeTypes.Workforce;
                }

                if (payeeType == null || !invoiceItem.PerformerReferenceId.HasValue || invoiceItem.PerformerReferenceId.Value == Guid.Empty)
                {
                    resolved[row.Id] = PerformerMissing(NotePerformerMissing);
                }
                else
                {
                    resolved[row.Id] = Resolved(payeeType, invoiceItem.PerformerReferenceId.Value);
                }
            }
        }

        // =====================================================================
        // CONSULTATION — SourceDetailId = TrxDoctorConsultation.Id, pelaksana = DoctorId (Doctor)
        // =====================================================================
        private async Task ResolveConsultationAsync(
            IReadOnlyCollection<UnresolvedServiceItemResponse> items,
            Dictionary<Guid, SourcePayee> resolved,
            CancellationToken ct)
        {
            var rows = items.Where(i => IsDomain(i, MdfServiceSourceDomains.Consultation)).ToList();
            if (rows.Count == 0) return;

            var ids = rows.Select(r => TryGuid(r.SourceDetailId)).Where(g => g.HasValue).Select(g => g!.Value).Distinct().ToList();
            var doctorBySource = ids.Count == 0
                ? new Dictionary<Guid, Guid>()
                : await _dbContext.TrxDoctorConsultations
                    .AsNoTracking()
                    .Where(c => !c.IsDelete && ids.Contains(c.Id))
                    .Select(c => new { c.Id, c.DoctorId })
                    .ToDictionaryAsync(c => c.Id, c => c.DoctorId, ct);

            foreach (var row in rows)
            {
                var sourceId = TryGuid(row.SourceDetailId);
                if (!sourceId.HasValue || !doctorBySource.TryGetValue(sourceId.Value, out var doctorId))
                {
                    resolved[row.Id] = SourceNotFound();
                }
                else if (doctorId == Guid.Empty)
                {
                    resolved[row.Id] = PerformerMissing(NotePerformerMissing);
                }
                else
                {
                    resolved[row.Id] = Resolved(MdfPayeeTypes.Doctor, doctorId);
                }
            }
        }

        // =====================================================================
        // PHYSICIAN_VISIT — SourceDetailId = kunci tagihan harian; dokter dibaca dari fakta klinis terakhirnya
        // =====================================================================
        private async Task ResolvePhysicianVisitAsync(
            IReadOnlyCollection<UnresolvedServiceItemResponse> items,
            Dictionary<Guid, SourcePayee> resolved,
            CancellationToken ct)
        {
            var rows = items.Where(i => IsDomain(i, MdfServiceSourceDomains.PhysicianVisit)).ToList();
            if (rows.Count == 0) return;

            var dayKeys = rows.Select(r => TryGuid(r.SourceDetailId)).Where(g => g.HasValue).Select(g => g!.Value).Distinct().ToList();
            var charges = await PhysicianVisitBillingSource.LoadAsync(_dbContext, dayKeys, ct);

            foreach (var row in rows)
            {
                var dayKey = TryGuid(row.SourceDetailId);
                if (!dayKey.HasValue || !charges.TryGetValue(dayKey.Value, out var charge) || charge.IsCancelled)
                {
                    resolved[row.Id] = SourceNotFound();
                }
                else if (charge.DoctorId == Guid.Empty)
                {
                    resolved[row.Id] = PerformerMissing(NotePerformerMissing);
                }
                else
                {
                    resolved[row.Id] = Resolved(MdfPayeeTypes.Doctor, charge.DoctorId);
                }
            }
        }

        // =====================================================================
        // Pembantu
        // =====================================================================

        /// <summary>WorkforceProfileId → MstDoctor.Id (profil milik dokter), aturan sama dengan adapter sumber.</summary>
        private async Task<Dictionary<Guid, Guid>> LoadDoctorByWorkforceAsync(List<Guid> workforceIds, CancellationToken ct)
        {
            if (workforceIds.Count == 0)
            {
                return new Dictionary<Guid, Guid>();
            }

            var doctors = await _dbContext.MstDoctors
                .AsNoTracking()
                .Where(d => !d.IsDelete && d.WorkforceProfileId != Guid.Empty && workforceIds.Contains(d.WorkforceProfileId))
                .Select(d => new { d.Id, d.WorkforceProfileId })
                .ToListAsync(ct);

            return doctors
                .GroupBy(d => d.WorkforceProfileId)
                .ToDictionary(g => g.Key, g => g.First().Id);
        }

        private static bool IsDomain(UnresolvedServiceItemResponse item, string domain) =>
            string.Equals(item.SourceDomain, domain, StringComparison.OrdinalIgnoreCase);

        private static Guid? TryGuid(string? value) =>
            Guid.TryParse(value, out var id) && id != Guid.Empty ? id : null;

        private static SourcePayee Resolved(string payeeType, Guid referenceId) => new()
        {
            Resolution = MdfUnresolvedPayeeResolutions.Resolved,
            PayeeType = payeeType,
            ReferenceId = referenceId
        };

        private static SourcePayee PerformerMissing(string note) => new()
        {
            Resolution = MdfUnresolvedPayeeResolutions.PerformerMissing,
            Note = note
        };

        private static SourcePayee SourceNotFound() => new()
        {
            Resolution = MdfUnresolvedPayeeResolutions.SourceNotFound,
            Note = NoteSourceNotFound
        };
    }
}
