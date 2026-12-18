using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Enums;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Models;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Services
{
    /// <summary>
    /// Isi hasil per disiplin untuk koreksi hasil terrilis (<c>BE-LAB-125</c>, <c>S6</c>; arsitektur 38.4,
    /// kontrak <c>r55</c> 50.3): <b>potret</b> isi berlaku, <b>bandingkan</b> (<c>VAL-210</c>),
    /// <b>sahkan</b> (<c>VAL-209</c>), dan <b>terapkan</b> ke kolom hasil.
    ///
    /// <b>Aturan isi dipakai dari jalur simpan yang ada, bukan disalin</b> —
    /// <see cref="LabExaminationService.CheckResultAgainstBoundAsync"/> (PK),
    /// <see cref="LabMicrobiologyResultService.PrepareIsolatesAsync"/> (MB), dan
    /// <see cref="LabPathologyReportService.CheckReportContentAsync"/> (PA). Yang <b>tidak</b> dipakai adalah
    /// penjaga keadaan jalur simpan (<c>VAL-120</c>, <c>VAL-96</c>, <c>VAL-181</c>, <c>VAL-182</c>): hasil
    /// terrilis memang selalu sudah Final. Penjaga itu tetap berlaku utuh bagi simpan hasil biasa (<c>INV-101</c>).
    ///
    /// <b>Terapkan tidak pernah mengubah</b> fakta isian pertama, finalisasi, validasi, rilis beserta
    /// pengecualiannya, <c>ResultValueBoundId</c>, satuan tersalin, waktu periksa, kualifikasi hasil MB
    /// (<c>LAB-DEC-171</c>), status pemeriksaan, status pesanan, maupun fakta tagih (38.5 langkah 8, <c>INV-108</c>,
    /// <c>INV-116</c>). Penanda kritis dinilai pemanggil (38.5 langkah 9).
    ///
    /// Tidak bertransaksi dan tidak menyimpan: ikut unit kerja pemanggil (<c>LabResultCorrectionService</c>).
    /// </summary>
    public class LabResultContentCodec
    {
        /// <summary>Nomor skema JSON isi hasil.</summary>
        public const int SchemaVersion = 1;

        internal const string ShapeMissingMessage = "Isi hasil koreksi wajib diisi.";
        internal const string ShapeNotExactlyOneMessage = "Isi hasil koreksi harus memuat tepat satu bagian: Patologi Klinik, Mikrobiologi, atau Patologi Anatomi.";
        internal const string ShapeWrongPartMessage = "Bagian isi hasil koreksi tidak cocok dengan disiplin hasil ini.";
        internal const string UnknownDisciplineMessage = "Disiplin hasil ini tidak dikenali, sehingga isinya tidak dapat dikoreksi.";
        internal const string PathologyViaReportMessage = "Hasil Patologi Anatomi dikoreksi lewat laporannya, bukan lewat pemeriksaan.";
        internal const string QualifierNotAcceptedMessage = "Hasil Patologi Klinik tidak memakai kualifikasi hasil.";
        internal const string NoBoundMessage = "Hasil ini tidak memiliki batas nilai asal, sehingga isinya tidak dapat dikoreksi.";
        internal const string FindingStatusRequiredMessage = "Tingkat temuan wajib dipilih.";
        internal const string ClinicalPathologyInactiveMessage = "Pemeriksaan yang sudah gugur atau dibatalkan tidak dapat diisi hasilnya.";
        internal const string MicrobiologyInactiveMessage = "Pemeriksaan ini sudah tidak berjalan, hasilnya tidak dapat diisi.";

        private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        private readonly ApplicationDbContext _dbContext;
        private readonly LabMicrobiologyResultService _microbiologyResultService;
        private readonly LabPathologyReportService _pathologyReportService;

        public LabResultContentCodec(
            ApplicationDbContext dbContext,
            LabMicrobiologyResultService microbiologyResultService,
            LabPathologyReportService pathologyReportService)
        {
            _dbContext = dbContext;
            _microbiologyResultService = microbiologyResultService;
            _pathologyReportService = pathologyReportService;
        }

        // =================================================================
        // Potret
        // =================================================================

        /// <summary>
        /// Isi <b>tersimpan</b> sebuah pemeriksaan PK/MB, lengkap dengan ruas hanya-respons dari salinan nama.
        /// Isolat dibaca dari database — panggil sebelum <see cref="ApplyAsync(LabExamination, LabResultContent, DateTime, Guid, CancellationToken)"/>
        /// atau sesudah perubahan tersimpan.
        /// </summary>
        public async Task<LabResultContent> CaptureCurrentAsync(
            LabExamination examination,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(examination);

            var discipline = await ResolveDisciplineAsync(examination, cancellationToken);

            switch (discipline)
            {
                case LabDiscipline.ClinicalPathology:
                {
                    string? label = null;

                    if (examination.ResultOptionId is Guid optionId)
                    {
                        label = await _dbContext.Set<LabValueOption>()
                            .AsNoTracking()
                            .Where(x => x.Id == optionId)
                            .Select(x => x.OptionName)
                            .FirstOrDefaultAsync(cancellationToken);
                    }

                    return new LabResultContent
                    {
                        ClinicalPathology = new LabClinicalPathologyResultContent
                        {
                            ResultNumeric = examination.ResultNumeric,
                            ResultOptionId = examination.ResultOptionId,
                            ResultQualifier = examination.ResultQualifier,
                            ResultOptionLabel = label,
                            ResultUnit = examination.ResultUnitSnapshot
                        }
                    };
                }

                case LabDiscipline.Microbiology:
                {
                    var isolates = await _dbContext.LabMicrobiologyIsolates
                        .AsNoTracking()
                        .Include(x => x.Susceptibilities)
                        .Where(x => x.LabExaminationId == examination.Id && !x.IsDelete)
                        .ToListAsync(cancellationToken);

                    return new LabResultContent
                    {
                        Microbiology = new LabMicrobiologyResultContent
                        {
                            MicrobiologyFinding = examination.MicrobiologyFinding,
                            CultureType = examination.CultureType,
                            SusceptibilityMethod = examination.SusceptibilityMethod,
                            Isolates = isolates
                                .OrderBy(x => x.OrganismNameSnapshot, StringComparer.Ordinal)
                                .ThenBy(x => x.LabOrganismId)
                                .Select(x => new LabResultContentIsolate
                                {
                                    LabOrganismId = x.LabOrganismId,
                                    IsSusceptibilityTested = x.IsSusceptibilityTested,
                                    Note = x.Note,
                                    OrganismName = x.OrganismNameSnapshot,
                                    Susceptibilities = x.Susceptibilities
                                        .Where(s => !s.IsDelete)
                                        .OrderBy(s => s.AntibioticNameSnapshot, StringComparer.Ordinal)
                                        .ThenBy(s => s.LabAntibioticId)
                                        .Select(s => new LabResultContentSusceptibility
                                        {
                                            LabAntibioticId = s.LabAntibioticId,
                                            Concentration = s.Concentration,
                                            ConcentrationUnitId = s.ConcentrationUnitId,
                                            ZoneDiameterMm = s.ZoneDiameterMm,
                                            Result = s.Result,
                                            IsResultOverridden = s.IsResultOverridden,
                                            ResultOverrideReason = s.ResultOverrideReason,
                                            Note = s.Note,
                                            AntibioticName = s.AntibioticNameSnapshot
                                        })
                                        .ToList()
                                })
                                .ToList()
                        }
                    };
                }

                case LabDiscipline.AnatomicalPathology:
                    throw new InvalidOperationException(PathologyViaReportMessage);

                default:
                    throw new InvalidOperationException(UnknownDisciplineMessage);
            }
        }

        /// <summary>Isi <b>tersimpan</b> laporan Patologi Anatomi.</summary>
        public async Task<LabResultContent> CaptureCurrentAsync(
            LabPathologyReport report,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(report);

            var values = await _dbContext.LabPathologyReportValues
                .AsNoTracking()
                .Where(x => x.LabPathologyReportId == report.Id && !x.IsDelete)
                .OrderBy(x => x.ParameterNameSnapshot)
                .ThenBy(x => x.LabPathologyParameterId)
                .Select(x => new LabResultContentPathologyValue
                {
                    LabPathologyParameterId = x.LabPathologyParameterId,
                    Value = x.Value
                })
                .ToListAsync(cancellationToken);

            var conditionIds = await _dbContext.LabPathologyReportCriticalConditions
                .AsNoTracking()
                .Where(x => x.LabPathologyReportId == report.Id && !x.IsDelete)
                .Select(x => x.LabPathologyCriticalConditionId)
                .ToListAsync(cancellationToken);

            return new LabResultContent
            {
                Pathology = new LabPathologyResultContent
                {
                    FindingStatus = report.FindingStatus,
                    Values = values,
                    CriticalConditionIds = conditionIds.OrderBy(x => x).ToList()
                }
            };
        }

        // =================================================================
        // JSON skema 1
        // =================================================================

        /// <summary>JSON <c>{"schema": 1, …}</c>; ruas kosong tidak ditulis.</summary>
        public static string Serialize(LabResultContent content)
        {
            ArgumentNullException.ThrowIfNull(content);

            return JsonSerializer.Serialize(
                new ContentEnvelope
                {
                    Schema = SchemaVersion,
                    ClinicalPathology = content.ClinicalPathology,
                    Microbiology = content.Microbiology,
                    Pathology = content.Pathology
                },
                JsonOptions);
        }

        /// <summary>Membaca JSON isi hasil. Skema selain 1 ditolak.</summary>
        public static LabResultContent Deserialize(string json)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(json);

            var envelope = JsonSerializer.Deserialize<ContentEnvelope>(json, JsonOptions)
                ?? throw new InvalidOperationException("Isi hasil kosong.");

            if (envelope.Schema != SchemaVersion)
                throw new InvalidOperationException($"Skema isi hasil {envelope.Schema} tidak dikenal.");

            return new LabResultContent
            {
                ClinicalPathology = envelope.ClinicalPathology,
                Microbiology = envelope.Microbiology,
                Pathology = envelope.Pathology
            };
        }

        /// <summary>
        /// Salinan tanpa ruas hanya-respons (<c>resultOptionLabel</c>, <c>resultUnit</c>, <c>organismName</c>,
        /// <c>antibioticName</c>, <c>isCritical</c>) — untuk isi yang datang dari pemanggil.
        /// </summary>
        public static LabResultContent WithoutServerFields(LabResultContent content)
        {
            var salinan = Deserialize(Serialize(content));

            if (salinan.ClinicalPathology is { } pk)
            {
                pk.ResultOptionLabel = null;
                pk.ResultUnit = null;
            }

            foreach (var isolat in salinan.Microbiology?.Isolates ?? [])
            {
                isolat.OrganismName = null;
                isolat.IsCritical = null;

                foreach (var baris in isolat.Susceptibilities)
                    baris.AntibioticName = null;
            }

            return salinan;
        }

        // =================================================================
        // Bandingkan — VAL-210
        // =================================================================

        /// <summary>
        /// Apakah dua isi <b>sama persis</b> (<c>VAL-210</c>). Urutan isolat, urutan baris kepekaan, urutan nilai
        /// PA, dan urutan kondisi kritis tidak berpengaruh. Angka dibandingkan sebagai nilai (4,2 = 4,20); teks
        /// dirapikan seperti jalur simpan (spasi tepi dibuang, kosong = tidak diisi). Ruas hanya-respons dan
        /// <c>isResultOverridden</c> (ditentukan server) tidak dibandingkan.
        /// </summary>
        public static bool AreEqual(LabResultContent? a, LabResultContent? b)
        {
            if (a is null || b is null)
                return a is null && b is null;

            return string.Equals(Canonical(a), Canonical(b), StringComparison.Ordinal);
        }

        private static string Canonical(LabResultContent content)
        {
            var sb = new StringBuilder();

            if (content.ClinicalPathology is { } pk)
            {
                sb.Append("PK{")
                    .Append(Num(pk.ResultNumeric)).Append(',')
                    .Append(Id(pk.ResultOptionId)).Append(',')
                    .Append(Enum(pk.ResultQualifier))
                    .Append('}');
            }

            if (content.Microbiology is { } mb)
            {
                var isolat = (mb.Isolates ?? [])
                    .Select(i =>
                    {
                        var kepekaan = (i.Susceptibilities ?? [])
                            .Select(s => string.Join(',',
                                s.LabAntibioticId.ToString("N"),
                                Num(s.Concentration),
                                Id(s.ConcentrationUnitId),
                                s.ZoneDiameterMm?.ToString(CultureInfo.InvariantCulture) ?? "-",
                                Enum(s.Result),
                                Str(s.ResultOverrideReason),
                                Str(s.Note)))
                            .OrderBy(x => x, StringComparer.Ordinal);

                        return string.Join(',',
                            i.LabOrganismId.ToString("N"),
                            i.IsSusceptibilityTested ? "1" : "0",
                            Str(i.Note),
                            "[" + string.Join(';', kepekaan) + "]");
                    })
                    .OrderBy(x => x, StringComparer.Ordinal);

                sb.Append("MB{")
                    .Append(Enum(mb.MicrobiologyFinding)).Append(',')
                    .Append(Enum(mb.CultureType)).Append(',')
                    .Append(Enum(mb.SusceptibilityMethod)).Append(",[")
                    .Append(string.Join('|', isolat))
                    .Append("]}");
            }

            if (content.Pathology is { } pa)
            {
                var nilai = (pa.Values ?? [])
                    .Select(v => (v.LabPathologyParameterId, Value: Normalize(v.Value)))
                    .Where(v => v.Value is not null)
                    .Select(v => v.LabPathologyParameterId.ToString("N") + "=" + Str(v.Value))
                    .OrderBy(x => x, StringComparer.Ordinal);

                var kondisi = (pa.CriticalConditionIds ?? [])
                    .Distinct()
                    .Select(x => x.ToString("N"))
                    .OrderBy(x => x, StringComparer.Ordinal);

                sb.Append("PA{")
                    .Append(Enum(pa.FindingStatus)).Append(",[")
                    .Append(string.Join('|', nilai)).Append("],[")
                    .Append(string.Join('|', kondisi))
                    .Append("]}");
            }

            return sb.ToString();
        }

        private static string Num(decimal? value) =>
            value?.ToString("0.############################", CultureInfo.InvariantCulture) ?? "-";

        private static string Id(Guid? value) => value?.ToString("N") ?? "-";

        private static string Enum<T>(T? value) where T : struct, System.Enum =>
            value is null ? "-" : Convert.ToInt32(value.Value, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);

        // Dikutip JSON supaya pemisah di dalam catatan tidak dapat menyamarkan dua isi yang berbeda.
        private static string Str(string? value) => JsonSerializer.Serialize(Normalize(value));

        private static string? Normalize(string? value) =>
            string.IsNullOrWhiteSpace(value) ? null : value.Trim();

        // =================================================================
        // Sahkan — VAL-209
        // =================================================================

        /// <summary>
        /// Mengesahkan isi usulan untuk sebuah pemeriksaan PK/MB terhadap data induk <b>saat ini</b>. Tidak menulis
        /// apa pun. Gagal → <see cref="LabResultCorrectionValidationException"/> berpesan aturan asal.
        /// </summary>
        public Task ValidateAsync(
            LabExamination examination,
            LabResultContent content,
            CancellationToken cancellationToken = default) =>
            WithRuleMessageAsync(async () =>
            {
                ArgumentNullException.ThrowIfNull(examination);

                var discipline = await RequireExaminationPartAsync(examination, content, cancellationToken);

                if (discipline == LabDiscipline.ClinicalPathology)
                {
                    await PrepareClinicalPathologyAsync(examination, content.ClinicalPathology!, cancellationToken);
                    return;
                }

                await PrepareMicrobiologyAsync(examination, content.Microbiology!, cancellationToken);
            });

        /// <summary>Mengesahkan isi usulan untuk laporan Patologi Anatomi. Tidak menulis apa pun.</summary>
        public Task ValidateAsync(
            LabPathologyReport report,
            LabResultContent content,
            CancellationToken cancellationToken = default) =>
            WithRuleMessageAsync(async () =>
            {
                ArgumentNullException.ThrowIfNull(report);

                RequirePart(content, LabDiscipline.AnatomicalPathology);

                await PreparePathologyAsync(report, content.Pathology!, cancellationToken);
            });

        // =================================================================
        // Terapkan
        // =================================================================

        /// <summary>
        /// Mengganti kolom hasil pemeriksaan PK/MB dengan isi usulan — disahkan ulang lebih dulu. Hanya ruas isi,
        /// cap ubah, dan token <c>Version</c> yang berubah. Tidak menyimpan.
        /// </summary>
        public Task ApplyAsync(
            LabExamination examination,
            LabResultContent content,
            DateTime now,
            Guid actorUserId,
            CancellationToken cancellationToken = default) =>
            WithRuleMessageAsync(async () =>
            {
                ArgumentNullException.ThrowIfNull(examination);

                var discipline = await RequireExaminationPartAsync(examination, content, cancellationToken);

                if (discipline == LabDiscipline.ClinicalPathology)
                {
                    var pk = content.ClinicalPathology!;
                    var (bound, option) = await PrepareClinicalPathologyAsync(examination, pk, cancellationToken);

                    examination.ResultNumeric = bound.ResultForm == LabResultForm.Numeric ? pk.ResultNumeric : null;
                    examination.ResultOptionId = option?.Id;
                }
                else
                {
                    var mb = content.Microbiology!;
                    var isolates = await PrepareMicrobiologyAsync(examination, mb, cancellationToken);

                    await _microbiologyResultService.ReplaceIsolatesAsync(
                        examination, isolates, now, actorUserId, cancellationToken);

                    examination.MicrobiologyFinding = mb.MicrobiologyFinding;
                    examination.CultureType = mb.CultureType;
                    examination.SusceptibilityMethod = mb.SusceptibilityMethod;
                }

                examination.UpdateDateTime = now;
                examination.UpdateBy = actorUserId;
                examination.Version += 1;
            });

        /// <summary>
        /// Mengganti tingkat temuan, nilai, dan kondisi kritis laporan PA — disahkan ulang lebih dulu. Tidak menyimpan.
        /// </summary>
        public Task ApplyAsync(
            LabPathologyReport report,
            LabResultContent content,
            DateTime now,
            Guid actorUserId,
            CancellationToken cancellationToken = default) =>
            WithRuleMessageAsync(async () =>
            {
                ArgumentNullException.ThrowIfNull(report);

                RequirePart(content, LabDiscipline.AnatomicalPathology);

                var pa = content.Pathology!;
                var (form, values, conditions) = await PreparePathologyAsync(report, pa, cancellationToken);

                report.FindingStatus = pa.FindingStatus;

                await _pathologyReportService.WriteReportContentAsync(
                    report, form, values, conditions, now, actorUserId, cancellationToken);

                report.UpdateDateTime = now;
                report.UpdateBy = actorUserId;
                report.Version += 1;
            });

        // =================================================================
        // Pembantu
        // =================================================================

        private async Task<(LabValueBound Bound, LabValueOption? Option)> PrepareClinicalPathologyAsync(
            LabExamination examination,
            LabClinicalPathologyResultContent pk,
            CancellationToken cancellationToken)
        {
            // VAL-78.
            if (examination.ExaminationStatus is LabExaminationStatus.Voided or LabExaminationStatus.Cancelled)
                throw new LabResultCorrectionValidationException(ClinicalPathologyInactiveMessage);

            if (pk.ResultQualifier is not null)
                throw new LabResultCorrectionValidationException(QualifierNotAcceptedMessage);

            // 38.10 butir 4: batas nilai ASLI hasil ini, bukan batas yang berlaku sekarang.
            var bound = examination.ResultValueBoundId is Guid boundId
                ? await _dbContext.Set<LabValueBound>()
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == boundId, cancellationToken)
                : null;

            if (bound is null)
                throw new LabResultCorrectionValidationException(NoBoundMessage);

            var option = await LabExaminationService.CheckResultAgainstBoundAsync(
                _dbContext, bound, pk.ResultNumeric, pk.ResultOptionId, cancellationToken);

            return (bound, option);
        }

        private async Task<List<LabMicrobiologyIsolateRequest>> PrepareMicrobiologyAsync(
            LabExamination examination,
            LabMicrobiologyResultContent mb,
            CancellationToken cancellationToken)
        {
            // VAL-83.
            if (examination.ExaminationStatus is LabExaminationStatus.Voided or LabExaminationStatus.Cancelled)
                throw new LabResultCorrectionValidationException(MicrobiologyInactiveMessage);

            var isolates = (mb.Isolates ?? [])
                .Select(i => new LabMicrobiologyIsolateRequest
                {
                    LabOrganismId = i.LabOrganismId,
                    IsSusceptibilityTested = i.IsSusceptibilityTested,
                    Note = i.Note,
                    Susceptibilities = (i.Susceptibilities ?? [])
                        .Select(s => new LabIsolateSusceptibilityRequest
                        {
                            LabAntibioticId = s.LabAntibioticId,
                            Concentration = s.Concentration,
                            ConcentrationUnitId = s.ConcentrationUnitId,
                            ZoneDiameterMm = s.ZoneDiameterMm,
                            Result = s.Result,
                            ResultOverrideReason = s.ResultOverrideReason,
                            Note = s.Note
                        })
                        .ToList()
                })
                .ToList();

            // VAL-103, VAL-118, lalu VAL-85..VAL-87, VAL-112..VAL-117 — tanpa menyentuh DbContext.
            await _microbiologyResultService.EnsureFindingAndProfileAsync(
                examination, mb.MicrobiologyFinding, isolates.Count, cancellationToken);

            await _microbiologyResultService.PrepareIsolatesAsync(
                examination.Id, isolates, DateTime.UtcNow, Guid.Empty, cancellationToken);

            return isolates;
        }

        private async Task<(LabPathologyReportService.PathologyForm Form, List<LabPathologyReportValueRequest> Values, List<Guid> Conditions)>
            PreparePathologyAsync(
                LabPathologyReport report,
                LabPathologyResultContent pa,
                CancellationToken cancellationToken)
        {
            // VAL-92.
            var order = await _pathologyReportService.ResolveAnatomicalPathologyOrderAsync(
                report.LabOrderId, cancellationToken);

            if (pa.FindingStatus is null)
                throw new LabResultCorrectionValidationException(FindingStatusRequiredMessage);

            var values = (pa.Values ?? [])
                .Select(v => new LabPathologyReportValueRequest
                {
                    LabPathologyParameterId = v.LabPathologyParameterId,
                    Value = v.Value
                })
                .ToList();

            // VAL-94, VAL-93/VAL-99, VAL-201.
            var (form, conditions) = await _pathologyReportService.CheckReportContentAsync(
                order, pa.FindingStatus, values, pa.CriticalConditionIds, cancellationToken);

            // VAL-100.
            if (form.Fields.Count == 0)
                throw new LabResultCorrectionValidationException(LabPathologyReportService.UncategorizedOrderMessage);

            // VAL-95 — laporan terrilis selalu Final; isi penggantinya wajib tetap lengkap.
            var filled = values
                .Where(v => !string.IsNullOrWhiteSpace(v.Value))
                .Select(v => v.LabPathologyParameterId)
                .ToHashSet();

            LabPathologyReportService.EnsureRequiredFieldsFilled(form, filled);

            return (form, values, conditions);
        }

        private async Task<LabDiscipline> RequireExaminationPartAsync(
            LabExamination examination,
            LabResultContent content,
            CancellationToken cancellationToken)
        {
            var discipline = await ResolveDisciplineAsync(examination, cancellationToken);

            if (discipline is null)
                throw new LabResultCorrectionValidationException(UnknownDisciplineMessage);

            if (discipline == LabDiscipline.AnatomicalPathology)
                throw new LabResultCorrectionValidationException(PathologyViaReportMessage);

            RequirePart(content, discipline.Value);

            return discipline.Value;
        }

        /// <summary><c>VAL-209</c> bentuk: tepat satu bagian, dan bagian itu milik disiplin sasaran.</summary>
        private static void RequirePart(LabResultContent? content, LabDiscipline discipline)
        {
            if (content is null)
                throw new LabResultCorrectionValidationException(ShapeMissingMessage);

            var jumlah = (content.ClinicalPathology is null ? 0 : 1)
                + (content.Microbiology is null ? 0 : 1)
                + (content.Pathology is null ? 0 : 1);

            if (jumlah != 1)
                throw new LabResultCorrectionValidationException(ShapeNotExactlyOneMessage);

            var cocok = discipline switch
            {
                LabDiscipline.ClinicalPathology => content.ClinicalPathology is not null,
                LabDiscipline.Microbiology => content.Microbiology is not null,
                LabDiscipline.AnatomicalPathology => content.Pathology is not null,
                _ => false
            };

            if (!cocok)
                throw new LabResultCorrectionValidationException(ShapeWrongPartMessage);
        }

        private async Task<LabDiscipline?> ResolveDisciplineAsync(
            LabExamination examination,
            CancellationToken cancellationToken)
        {
            var discipline = LabExaminationService.ResolveDiscipline(examination);

            if (discipline is not null)
                return discipline;

            // Navigasi belum dimuat: baca dengan rumus yang sama (LAB-DEC-048).
            return await _dbContext.LabExaminations
                .AsNoTracking()
                .Where(x => x.Id == examination.Id)
                .Select(x => x.LabOrder!.Discipline ?? x.Procedure!.LabDiscipline)
                .FirstOrDefaultAsync(cancellationToken);
        }

        /// <summary>Galat aturan jalur simpan diteruskan sebagai <c>VAL-209</c> (<c>422</c>) berpesan aturan asal.</summary>
        private static async Task WithRuleMessageAsync(Func<Task> kerja)
        {
            try
            {
                await kerja();
            }
            catch (LabExaminationValidationException ex)
            {
                throw new LabResultCorrectionValidationException(ex.Message);
            }
            catch (LabMicrobiologyResultValidationException ex)
            {
                throw new LabResultCorrectionValidationException(ex.Message);
            }
            catch (LabSusceptibilityInterpretationException ex)
            {
                throw new LabResultCorrectionValidationException(ex.Message);
            }
            catch (LabPathologyReportValidationException ex)
            {
                throw new LabResultCorrectionValidationException(ex.Message);
            }
        }

        private sealed class ContentEnvelope
        {
            public int Schema { get; set; }

            public LabClinicalPathologyResultContent? ClinicalPathology { get; set; }

            public LabMicrobiologyResultContent? Microbiology { get; set; }

            public LabPathologyResultContent? Pathology { get; set; }
        }
    }
}
