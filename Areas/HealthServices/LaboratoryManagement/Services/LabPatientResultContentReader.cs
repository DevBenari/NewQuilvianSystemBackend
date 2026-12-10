using System.Globalization;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Services;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Enums;
using QuilvianSystemBackend.Areas.HealthServices.RegistrationManagement.Enums;
using QuilvianSystemBackend.Enums;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Services
{
    /// <summary>
    /// BE-LAB-105 — merakit isi lembar hasil untuk pasien satu order Patologi Klinik atau
    /// Mikrobiologi (<c>LAB-DEC-284</c>, bukti cetak <c>LAB-EVD-005</c>/<c>006</c>;
    /// <c>02-backend-architecture.md</c> 34.4).
    ///
    /// <para>
    /// <b>Hanya hasil DIRILIS</b> (<c>ReleasedAt</c> terisi, tidak batal dan tidak gugur) —
    /// aturan yang sama dengan <see cref="LabMedicalRecordDocumentSource"/>. Pemeriksaan yang belum
    /// dirilis hanya dihitung (<see cref="LabPatientResultContent.PendingCount"/>), isinya tidak
    /// pernah dibaca ke dokumen. Hasil dirilis terkunci (<c>VAL-143</c>), sehingga isi yang dirakit
    /// kapan pun dari hasil yang sama selalu sama (34.1).
    /// </para>
    ///
    /// <para>
    /// <b>Jumlah kueri tetap per order</b>, berapa pun pemeriksaannya: kepala order, pemeriksaan,
    /// rujukan saat hasil disimpan (Patologi Klinik), isolat beserta antibiogram (Mikrobiologi),
    /// nama pengesah, dan profil rumah sakit — tanpa kueri per pemeriksaan.
    /// </para>
    ///
    /// <para>
    /// Rujukan dan penanda Patologi Klinik dibaca lewat
    /// <see cref="LabExaminationService.ReadReferenceAtResultAsync"/> — aturan yang sama dengan
    /// halaman hasil, bukan salinan kedua.
    /// </para>
    /// </summary>
    public sealed class LabPatientResultContentReader
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly LabExaminationService _examinationService;
        private readonly HospitalSiteProfileQueryService _hospitalSites;

        public LabPatientResultContentReader(
            ApplicationDbContext dbContext,
            LabExaminationService examinationService,
            HospitalSiteProfileQueryService hospitalSites)
        {
            _dbContext = dbContext;
            _examinationService = examinationService;
            _hospitalSites = hospitalSites;
        }

        /// <summary>
        /// Isi dokumen satu order. <see cref="KeyNotFoundException"/> bila order tidak ada. Disiplin
        /// tidak dinilai di sini — pemanggil yang memutuskan (<c>VAL-180</c>, gerbang 34.4).
        /// </summary>
        public async Task<LabPatientResultContent> ReadAsync(
            Guid labOrderId,
            CancellationToken cancellationToken = default)
        {
            var kepala = await _dbContext.LabOrders
                .AsNoTracking()
                .Where(x => x.Id == labOrderId && !x.IsDelete)
                .Select(x => new
                {
                    x.Id,
                    x.OrderNumber,
                    x.LabReportNumber,
                    x.Discipline,
                    x.OrderStatus,
                    x.CompletedAt,
                    x.RequestedAt,
                    EncounterNumber = x.Encounter != null ? x.Encounter.EncounterNumber : null,
                    EncounterType = x.Encounter != null ? (EncounterType?)x.Encounter.EncounterType : null,
                    ServiceUnitName = x.Encounter != null && x.Encounter.ServiceUnit != null
                        ? x.Encounter.ServiceUnit.ServiceUnitName
                        : null,
                    ClinicName = x.Encounter != null && x.Encounter.Clinic != null
                        ? x.Encounter.Clinic.ClinicName
                        : null,
                    RoomName = x.Encounter != null && x.Encounter.Room != null
                        ? x.Encounter.Room.RoomName
                        : null,
                    PatientClassName = x.Encounter != null && x.Encounter.PatientClass != null
                        ? x.Encounter.PatientClass.PatientClassName
                        : null,
                    AgeText = x.Encounter != null ? x.Encounter.AgeTextAtEncounter : null,
                    EncounterDate = x.Encounter != null ? (DateTime?)x.Encounter.EncounterDate : null,
                    // Rumus nama dokter sama dengan kartu info halaman hasil (LabOrderService, r48).
                    DoctorName = x.Encounter == null
                        ? null
                        : x.Encounter.Doctor != null
                            ? x.Encounter.Doctor.FullName
                            : x.Encounter.ReferralDoctor != null
                                ? x.Encounter.ReferralDoctor.DoctorName
                                : null,
                    Patient = x.Encounter == null
                        ? null
                        : _dbContext.MstPatients
                            .Where(p => p.Id == x.Encounter.PatientId)
                            .Select(p => new
                            {
                                p.FullName,
                                p.MedicalRecordNumber,
                                p.BirthDate,
                                p.Gender,
                                p.Address
                            })
                            .FirstOrDefault(),
                    Setting = _dbContext.LabDisciplineSettings
                        .Where(s => s.Discipline == x.Discipline && !s.IsDelete && s.IsActive)
                        .Select(s => new { s.ConsultantLabel, s.ConsultantName, s.StandingNote })
                        .FirstOrDefault()
                })
                .FirstOrDefaultAsync(cancellationToken)
                ?? throw new KeyNotFoundException("Pesanan laboratorium tidak ditemukan.");

            var pemeriksaan = await _dbContext.LabExaminations
                .AsNoTracking()
                .Where(x => x.LabOrderId == labOrderId &&
                            !x.IsDelete &&
                            x.ExaminationStatus != LabExaminationStatus.Cancelled &&
                            x.ExaminationStatus != LabExaminationStatus.Voided)
                .OrderBy(x => x.CreateDateTime)
                .ThenBy(x => x.ProcedureNameSnapshot)
                .Select(x => new ExaminationRow
                {
                    Id = x.Id,
                    ProcedureName = x.ProcedureNameSnapshot ?? (x.Procedure != null ? x.Procedure.ProcedureName : null),
                    GroupName = x.Procedure != null ? x.Procedure.ProcedureGroupName : null,
                    CategoryName = x.Procedure != null ? x.Procedure.ProcedureCategoryName : null,
                    ReleasedAt = x.ReleasedAt,
                    FinalizedAt = x.FinalizedAt,
                    ValidatedByUserId = x.ValidatedAt != null ? x.ValidatedByUserId : null,
                    ReleasedByUserId = x.ReleasedAt != null ? x.ReleasedByUserId : null,
                    ResultNumeric = x.ResultNumeric,
                    ResultUnitSnapshot = x.ResultUnitSnapshot,
                    HasOption = x.ResultOptionId != null,
                    MicrobiologyFinding = x.MicrobiologyFinding,
                    ResultQualifier = x.ResultQualifier,
                    CultureType = x.CultureType,
                    SusceptibilityMethod = x.SusceptibilityMethod,
                    SpecimenName = x.Specimen == null
                        ? null
                        : x.Specimen.SpecimenType != null && !x.Specimen.SpecimenType.IsOtherBucket
                            ? x.Specimen.SpecimenType.SpecimenTypeName
                            : x.Specimen.SpecimenTypeOtherNote ?? x.Specimen.SpecimenDescription ??
                              (x.Specimen.SpecimenType != null ? x.Specimen.SpecimenType.SpecimenTypeName : null),
                    ReceivedAt = x.Specimen != null ? x.Specimen.PhysicallyReceivedAt : null
                })
                .ToListAsync(cancellationToken);

            var dirilis = pemeriksaan.Where(x => x.ReleasedAt.HasValue).ToList();
            var dirilisIds = dirilis.Select(x => x.Id).ToList();

            var content = new LabPatientResultContent
            {
                LabOrderId = kepala.Id,
                OrderNumber = kepala.OrderNumber,
                LabReportNumber = kepala.LabReportNumber,
                Discipline = kepala.Discipline,
                OrderStatus = kepala.OrderStatus,
                ConsultantLabel = kepala.Setting?.ConsultantLabel,
                ConsultantName = kepala.Setting?.ConsultantName,
                StandingNote = kepala.Setting?.StandingNote,
                PatientName = kepala.Patient?.FullName,
                MedicalRecordNumber = kepala.Patient?.MedicalRecordNumber,
                GenderText = GenderLabel(kepala.Patient?.Gender),
                BirthDate = kepala.Patient?.BirthDate,
                AgeText = kepala.AgeText ?? AgeFromBirthDate(kepala.Patient?.BirthDate, kepala.EncounterDate),
                PatientAddress = kepala.Patient?.Address,
                EncounterNumber = kepala.EncounterNumber,
                UnitText = UnitLabel(
                    kepala.EncounterType, kepala.ServiceUnitName, kepala.ClinicName, kepala.RoomName, kepala.PatientClassName),
                DoctorName = kepala.DoctorName,
                RequestedAt = kepala.RequestedAt,
                // LAB-DEC-118 — Tanggal Terima = penerimaan fisik di laboratorium, bukan pengambilan.
                ReceivedAt = dirilis.Where(x => x.ReceivedAt.HasValue).Select(x => x.ReceivedAt).Min(),
                // Tanggal Selesai: order Selesai memakai waktu selesai order; sebelum itu (Preview)
                // jatuh ke pernyataan selesai hasil terakhir yang dirilis — sama dengan ruas cetak
                // Mikrobiologi (PrintCompletedAt = FinalizedAt).
                CompletedAt = kepala.CompletedAt ??
                              dirilis.Select(x => x.FinalizedAt ?? x.ReleasedAt).Max(),
                SpecimenNames = dirilis
                    .Select(x => x.SpecimenName)
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Select(x => x!.Trim())
                    .Distinct()
                    .ToList(),
                ProcedureNames = dirilis
                    .Select(x => x.ProcedureName)
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Select(x => x!.Trim())
                    .Distinct()
                    .ToList(),
                ReleasedCount = dirilis.Count,
                PendingCount = pemeriksaan.Count - dirilis.Count
            };

            if (dirilis.Count == 0)
            {
                content.Hospital = await ReadHospitalAsync(cancellationToken);
                return content;
            }

            if (kepala.Discipline == LabDiscipline.ClinicalPathology)
            {
                var rujukan = await _examinationService.ReadReferenceAtResultAsync(dirilisIds, cancellationToken);

                content.ClinicalItems = dirilis
                    .Select(x =>
                    {
                        rujukan.TryGetValue(x.Id, out var r);
                        return new LabPatientResultClinicalItem
                        {
                            GroupName = Clean(x.GroupName),
                            SubGroupName = Clean(x.CategoryName),
                            ProcedureName = Clean(x.ProcedureName) ?? "-",
                            ValueText = x.HasOption
                                ? r?.OptionName
                                : x.ResultNumeric.HasValue ? FormatNumber(x.ResultNumeric.Value) : null,
                            Unit = Clean(x.ResultUnitSnapshot),
                            ReferenceText = x.HasOption
                                ? r?.NormalOptionsText
                                : FormatRange(r?.NormalLow, r?.NormalHigh),
                            Flag = r?.Flag
                        };
                    })
                    .ToList();
            }
            else if (kepala.Discipline == LabDiscipline.Microbiology)
            {
                var isolat = await _dbContext.LabMicrobiologyIsolates
                    .AsNoTracking()
                    .Where(x => dirilisIds.Contains(x.LabExaminationId) && !x.IsDelete)
                    .OrderBy(x => x.OrganismNameSnapshot)
                    .Select(x => new
                    {
                        x.LabExaminationId,
                        x.OrganismNameSnapshot,
                        x.IsSusceptibilityTested,
                        x.Note,
                        Susceptibilities = x.Susceptibilities
                            .Where(s => !s.IsDelete)
                            .OrderBy(s => s.AntibioticNameSnapshot)
                            .Select(s => new LabPatientResultSusceptibilityItem
                            {
                                AntibioticName = s.AntibioticNameSnapshot,
                                DiscContentUg = s.DiscContentUgSnapshot,
                                BreakpointLowerMm = s.BreakpointLowerMmSnapshot,
                                BreakpointUpperMm = s.BreakpointUpperMmSnapshot,
                                ZoneDiameterMm = s.ZoneDiameterMm,
                                Concentration = s.Concentration,
                                ConcentrationUnit = s.ConcentrationUnit != null ? s.ConcentrationUnit.MeasurementSymbol : null,
                                Result = s.Result
                            })
                            .ToList()
                    })
                    .ToListAsync(cancellationToken);

                var isolatPerPemeriksaan = isolat
                    .GroupBy(x => x.LabExaminationId)
                    .ToDictionary(g => g.Key, g => g.ToList());

                content.MicrobiologyItems = dirilis
                    .Select(x => new LabPatientResultMicrobiologyItem
                    {
                        ProcedureName = Clean(x.ProcedureName) ?? "-",
                        SpecimenName = Clean(x.SpecimenName),
                        Finding = x.MicrobiologyFinding,
                        Qualifier = x.ResultQualifier,
                        CultureType = x.CultureType,
                        SusceptibilityMethod = x.SusceptibilityMethod,
                        Isolates = isolatPerPemeriksaan.TryGetValue(x.Id, out var daftar)
                            ? daftar.Select(i => new LabPatientResultIsolateItem
                            {
                                OrganismName = i.OrganismNameSnapshot,
                                IsSusceptibilityTested = i.IsSusceptibilityTested,
                                Note = Clean(i.Note),
                                Susceptibilities = i.IsSusceptibilityTested ? i.Susceptibilities : []
                            }).ToList()
                            : []
                    })
                    .ToList();
            }
            else if (kepala.Discipline == LabDiscipline.AnatomicalPathology)
            {
                // S4e (36.10 butir 7): isian laporan TERRILIS menurut urutan formulir. Tingkat temuan
                // (FindingStatus) sengaja tidak dibaca — tidak pernah dicetak (LAB-DEC-325).
                content.PathologyItems = await _dbContext.LabPathologyReportValues
                    .AsNoTracking()
                    .Where(v => !v.IsDelete &&
                                v.LabPathologyReport != null &&
                                !v.LabPathologyReport.IsDelete &&
                                v.LabPathologyReport.LabOrderId == labOrderId &&
                                v.LabPathologyReport.ReleasedAt != null &&
                                v.Value != "")
                    .OrderBy(v => v.LabPathologyParameter != null ? v.LabPathologyParameter.SortOrder : int.MaxValue)
                    .ThenBy(v => v.ParameterNameSnapshot)
                    .Select(v => new LabPatientResultPathologyItem
                    {
                        ParameterName = v.ParameterNameSnapshot,
                        Value = v.Value
                    })
                    .ToListAsync(cancellationToken);
            }

            // LAB-DEC-120 — pengesah adalah pemvalidasi dan perilis yang TERCATAT, tidak pernah
            // pencetak. Satu kueri; rumus nama sama dengan halaman hasil (BE-LAB-76).
            var pelakuIds = dirilis
                .SelectMany(x => new[] { x.ValidatedByUserId, x.ReleasedByUserId })
                .Where(x => x.HasValue && x.Value != Guid.Empty)
                .Select(x => x!.Value)
                .Distinct()
                .ToList();

            var nama = pelakuIds.Count == 0
                ? new Dictionary<Guid, string?>()
                : await _dbContext.Users
                    .AsNoTracking()
                    .Where(u => pelakuIds.Contains(u.Id))
                    .Select(u => new { u.Id, Name = u.DisplayName ?? u.UserName ?? u.Email ?? u.UserCode })
                    .ToDictionaryAsync(x => x.Id, x => (string?)x.Name, cancellationToken);

            content.ValidatorNames = NamesOf(dirilis.Select(x => x.ValidatedByUserId), nama);
            content.AuthorizerNames = NamesOf(dirilis.Select(x => x.ReleasedByUserId), nama);
            content.Hospital = await ReadHospitalAsync(cancellationToken);

            return content;
        }

        private async Task<LabPatientResultHospital> ReadHospitalAsync(CancellationToken cancellationToken)
        {
            // HospitalSiteProfileQueryService tidak pernah menebak: tanpa satu situs utama aktif,
            // kop dicetak tanpa identitas (NFR-RWA-11), bukan nama yang ditanam di program.
            var profil = await _hospitalSites.GetMainSiteProfileAsync(cancellationToken);

            return new LabPatientResultHospital
            {
                Name = profil.IsAvailable ? profil.SiteName : null,
                AddressLines = profil.IsAvailable ? profil.AddressLines : [],
                PhoneNumber = profil.IsAvailable ? profil.PhoneNumber : null,
                Email = profil.IsAvailable ? profil.Email : null
            };
        }

        private static List<string> NamesOf(IEnumerable<Guid?> ids, IReadOnlyDictionary<Guid, string?> nama) =>
            ids
                .Where(x => x.HasValue && nama.ContainsKey(x.Value))
                .Select(x => nama[x!.Value])
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => x!.Trim())
                .Distinct()
                .ToList();

        private static string? Clean(string? text) => string.IsNullOrWhiteSpace(text) ? null : text.Trim();

        private static readonly CultureInfo Indonesia = CultureInfo.GetCultureInfo("id-ID");

        /// <summary>Angka hasil dan rujukan: koma desimal, tanpa nol berlebih (<c>16,3</c>, <c>1,25</c>).</summary>
        internal static string FormatNumber(decimal value) => value.ToString("0.####", Indonesia);

        /// <summary>
        /// Rentang rujukan: <c>13,0 - 17,0</c> → <c>13 - 17</c>; hanya batas bawah → <c>≥ 3,5</c>;
        /// hanya batas atas → <c>≤ 200</c>. Arah tanda mengikuti penanda: di bawah batas bawah =
        /// <c>L</c>, di atas batas atas = <c>H</c>.
        /// </summary>
        internal static string? FormatRange(decimal? low, decimal? high) => (low, high) switch
        {
            ({ } l, { } h) => $"{FormatNumber(l)} - {FormatNumber(h)}",
            ({ } l, null) => $"≥ {FormatNumber(l)}",
            (null, { } h) => $"≤ {FormatNumber(h)}",
            _ => null
        };

        private static string? GenderLabel(Gender? gender) => gender switch
        {
            Gender.Male => "Laki-laki",
            Gender.Female => "Perempuan",
            _ => null
        };

        private static string? AgeFromBirthDate(DateTime? birthDate, DateTime? at)
        {
            if (birthDate is not DateTime lahir || at is not DateTime saat)
            {
                return null;
            }

            var tahun = saat.Year - lahir.Year;
            if (saat.Date < lahir.Date.AddYears(tahun)) tahun--;

            return tahun >= 0 ? $"{tahun} Tahun" : null;
        }

        /// <summary>Unit pelayanan beserta poliklinik atau kelas/kamar — <c>Rawat Inap (VVIP / VVIP 907)</c>.</summary>
        private static string? UnitLabel(
            EncounterType? type,
            string? serviceUnit,
            string? clinic,
            string? room,
            string? patientClass)
        {
            var utama = Clean(serviceUnit) ?? type switch
            {
                EncounterType.Outpatient => "Rawat Jalan",
                EncounterType.Emergency => "Gawat Darurat",
                EncounterType.Inpatient => "Rawat Inap",
                EncounterType.MedicalCheckup => "Medical Check Up",
                EncounterType.Telemedicine => "Telemedisin",
                _ => null
            };

            var rincian = Clean(room) is { } kamar
                ? string.Join(" / ", new[] { Clean(patientClass), kamar }.Where(x => x != null))
                : Clean(clinic);

            if (utama == null) return rincian;
            return rincian == null ? utama : $"{utama} ({rincian})";
        }

        private sealed class ExaminationRow
        {
            public Guid Id { get; init; }
            public string? ProcedureName { get; init; }
            public string? GroupName { get; init; }
            public string? CategoryName { get; init; }
            public DateTime? ReleasedAt { get; init; }
            public DateTime? FinalizedAt { get; init; }
            public Guid? ValidatedByUserId { get; init; }
            public Guid? ReleasedByUserId { get; init; }
            public decimal? ResultNumeric { get; init; }
            public string? ResultUnitSnapshot { get; init; }
            public bool HasOption { get; init; }
            public LabMicrobiologyFinding? MicrobiologyFinding { get; init; }
            public LabResultQualifier? ResultQualifier { get; init; }
            public LabCultureType? CultureType { get; init; }
            public LabSusceptibilityMethod? SusceptibilityMethod { get; init; }
            public string? SpecimenName { get; init; }
            public DateTime? ReceivedAt { get; init; }
        }
    }

    // =====================================================================
    // Isi dokumen — bukan kontrak API, tidak pernah dikirim sebagai JSON. Dipakai
    // LabPatientResultPdfRenderer (BE-LAB-105) dan penerbit versi (BE-LAB-106).
    // =====================================================================

    /// <summary>Isi lembar hasil untuk pasien satu order — hanya hasil dirilis.</summary>
    public sealed class LabPatientResultContent
    {
        public Guid LabOrderId { get; init; }
        public string OrderNumber { get; init; } = string.Empty;
        /// <summary>Nomor cetak per disiplin (<c>LAB-DEC-117</c>) — <c>No. Lab</c> pada lembar.</summary>
        public string? LabReportNumber { get; init; }
        public LabDiscipline? Discipline { get; init; }
        public LabOrderStatus OrderStatus { get; init; }

        public LabPatientResultHospital Hospital { get; set; } = new();
        public string? ConsultantLabel { get; init; }
        public string? ConsultantName { get; init; }
        /// <summary>Kalimat baku disiplin (<c>LAB-DEC-127</c>) — dicetak di Catatan.</summary>
        public string? StandingNote { get; init; }

        public string? PatientName { get; init; }
        public string? MedicalRecordNumber { get; init; }
        public string? GenderText { get; init; }
        public DateTime? BirthDate { get; init; }
        public string? AgeText { get; init; }
        public string? PatientAddress { get; init; }
        public string? EncounterNumber { get; init; }
        public string? UnitText { get; init; }
        public string? DoctorName { get; init; }

        public DateTime? RequestedAt { get; init; }
        public DateTime? ReceivedAt { get; init; }
        public DateTime? CompletedAt { get; init; }
        public List<string> SpecimenNames { get; init; } = [];
        public List<string> ProcedureNames { get; init; } = [];

        public int ReleasedCount { get; init; }
        /// <summary>Pemeriksaan tak-batal yang belum dirilis — dihitung, isinya tidak dimuat.</summary>
        public int PendingCount { get; init; }

        public List<LabPatientResultClinicalItem> ClinicalItems { get; set; } = [];
        public List<LabPatientResultMicrobiologyItem> MicrobiologyItems { get; set; } = [];
        /// <summary>Isian laporan Patologi Anatomi terrilis, urut formulir — tanpa tingkat temuan.</summary>
        public List<LabPatientResultPathologyItem> PathologyItems { get; set; } = [];

        /// <summary>Pemvalidasi tercatat — <c>Validasi oleh</c>.</summary>
        public List<string> ValidatorNames { get; set; } = [];
        /// <summary>Perilis tercatat — <c>Otorisasi oleh</c> / <c>Petugas Otorisasi</c>.</summary>
        public List<string> AuthorizerNames { get; set; } = [];
    }

    public sealed class LabPatientResultHospital
    {
        public string? Name { get; init; }
        public IReadOnlyList<string> AddressLines { get; init; } = [];
        public string? PhoneNumber { get; init; }
        public string? Email { get; init; }
    }

    /// <summary>Satu baris tabel Patologi Klinik — JENIS PEMERIKSAAN | HASIL | SATUAN | NILAI RUJUKAN.</summary>
    public sealed class LabPatientResultClinicalItem
    {
        public string? GroupName { get; init; }
        public string? SubGroupName { get; init; }
        public string ProcedureName { get; init; } = string.Empty;
        public string? ValueText { get; init; }
        public string? Unit { get; init; }
        public string? ReferenceText { get; init; }
        public LabReferenceFlag? Flag { get; init; }
    }

    /// <summary>Satu isian laporan Patologi Anatomi — ISIAN | HASIL (36.10 butir 7).</summary>
    public sealed class LabPatientResultPathologyItem
    {
        public string ParameterName { get; init; } = string.Empty;
        public string Value { get; init; } = string.Empty;
    }

    /// <summary>Satu pemeriksaan Mikrobiologi yang dirilis.</summary>
    public sealed class LabPatientResultMicrobiologyItem
    {
        public string ProcedureName { get; init; } = string.Empty;
        public string? SpecimenName { get; init; }
        public LabMicrobiologyFinding? Finding { get; init; }
        public LabResultQualifier? Qualifier { get; init; }
        public LabCultureType? CultureType { get; init; }
        public LabSusceptibilityMethod? SusceptibilityMethod { get; init; }
        public List<LabPatientResultIsolateItem> Isolates { get; init; } = [];
    }

    public sealed class LabPatientResultIsolateItem
    {
        public string OrganismName { get; init; } = string.Empty;
        public bool IsSusceptibilityTested { get; init; }
        public string? Note { get; init; }
        public List<LabPatientResultSusceptibilityItem> Susceptibilities { get; init; } = [];
    }

    public sealed class LabPatientResultSusceptibilityItem
    {
        public string AntibioticName { get; init; } = string.Empty;
        public int? DiscContentUg { get; init; }
        public int? BreakpointLowerMm { get; init; }
        public int? BreakpointUpperMm { get; init; }
        public int? ZoneDiameterMm { get; init; }
        public decimal? Concentration { get; init; }
        public string? ConcentrationUnit { get; init; }
        public LabSusceptibilityResult Result { get; init; }
    }
}
