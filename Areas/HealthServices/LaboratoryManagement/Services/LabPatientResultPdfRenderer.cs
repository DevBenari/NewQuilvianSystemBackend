using System.Globalization;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using QRCoder;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Enums;

namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Services
{
    /// <summary>
    /// BE-LAB-105 — templat lembar hasil untuk pasien (<c>LAB-EVD-005</c>, <c>LAB-EVD-006</c>;
    /// <c>CAP-P34-04</c>) dengan QuestPDF.
    ///
    /// <para>
    /// <b>Dua bentuk, satu isi.</b> <see cref="RenderPreview"/> bertanda air
    /// <see cref="PreviewWatermark"/> dan <b>tanpa QR</b> (<c>LAB-DEC-287</c>) — tidak pernah
    /// disimpan dan tidak dapat diserahkan. <see cref="RenderFinal"/> membawa nomor dokumen, versi,
    /// dan QR berisi alamat verifikasi (<c>LAB-DEC-140</c>; 34.10 no. 12) — dipakai penerbit versi
    /// (<c>BE-LAB-106</c>).
    /// </para>
    ///
    /// <para>
    /// <b>Kop dan blok identitas berulang di setiap halaman</b> (<c>LAB-DEC-110</c>), sebab
    /// keduanya berada di <c>Header</c>. Pengesah tercetak sekali, di akhir isi.
    /// </para>
    ///
    /// <para>
    /// Tidak ada data pasien di metadata PDF — judul berkas hanya nomor dokumen atau kata
    /// <i>Preview</i> (34.11).
    /// </para>
    /// </summary>
    public sealed class LabPatientResultPdfRenderer
    {
        /// <summary>Bunyi tanda air <i>Preview</i> (<c>LAB-DEC-287</c>, <c>AC-358</c>).</summary>
        public const string PreviewWatermark = "BELUM FINAL — bukan untuk pasien";

        private static readonly CultureInfo Indonesia = CultureInfo.GetCultureInfo("id-ID");

        /// <summary>
        /// <i>Preview</i> petugas: tanda air di setiap halaman, pita peringatan di kop, tanpa QR,
        /// tanpa nomor dokumen. <paramref name="printedAtUtc"/> kosong = sekarang.
        /// </summary>
        public byte[] RenderPreview(LabPatientResultContent content, DateTime? printedAtUtc = null)
        {
            ArgumentNullException.ThrowIfNull(content);

            return Render(content, version: null, qrPng: null, printedAtUtc ?? DateTime.UtcNow);
        }

        /// <summary>
        /// Dokumen final satu versi. QR wajib — alamat verifikasi kosong ditolak, supaya tidak ada
        /// dokumen final tanpa QR yang beredar (34.10 no. 12, fail-closed).
        /// </summary>
        public byte[] RenderFinal(LabPatientResultContent content, LabPatientResultRenderVersion version)
        {
            ArgumentNullException.ThrowIfNull(content);
            ArgumentNullException.ThrowIfNull(version);

            if (string.IsNullOrWhiteSpace(version.VerificationUrl))
            {
                throw new ArgumentException("Alamat verifikasi wajib bagi dokumen final.", nameof(version));
            }

            if (string.IsNullOrWhiteSpace(version.DocumentNumber))
            {
                throw new ArgumentException("Nomor dokumen wajib bagi dokumen final.", nameof(version));
            }

            return Render(content, version, BuildQrPng(version.VerificationUrl), version.IssuedAtUtc);
        }

        /// <summary>
        /// Mengunci PDF dari pengeditan dengan AES-256 (qpdf bawaan paket QuestPDF) — turunan pola
        /// <c>EncryptPdf</c> Payroll (<c>CAP-P34-02</c>): kunci pemilik acak per berkas, cetak
        /// diizinkan; <b>ubah</b>, salin, anotasi, susun, dan isi formulir tidak.
        /// <paramref name="userPassword"/> kosong = terbuka tanpa sandi (arsip, cetak, unduh); berisi =
        /// sandi pembuka salinan WhatsApp (<c>LAB-DEC-290</c>). Berkas temporer selalu dihapus di
        /// <c>finally</c>.
        ///
        /// <para>
        /// <b>Kenapa tidak lewat <c>DocumentOperation.Encrypt</c> seperti Payroll.</b> Opsi 256-bit
        /// publik QuestPDF 2026.7.1 tidak memuat izin <i>modify</i>; qpdf lalu membiarkan bit 4
        /// ("ubah dokumen") menyala, sehingga dokumen hasil <b>tetap dapat disunting</b> — terbukti pada
        /// uji <c>BE-LAB-105</c> (<c>/P -1332</c>). Job qpdf yang sama dipanggil langsung dengan
        /// <c>"modify": "none"</c> (<c>/P -1340</c>). Bila API qpdf QuestPDF tidak ditemukan (paket
        /// diganti), pemanggilan <b>gagal</b> — tidak pernah jatuh ke berkas tanpa kunci.
        /// </para>
        /// </summary>
        public byte[] LockForEditing(byte[] pdf, string? userPassword = null)
        {
            ArgumentNullException.ThrowIfNull(pdf);

            var workDir = Path.Combine(Path.GetTempPath(), "quilvian-lab-result");
            Directory.CreateDirectory(workDir);
            var input = Path.Combine(workDir, $"{Guid.NewGuid():N}.pdf");
            var output = Path.Combine(workDir, $"{Guid.NewGuid():N}.pdf");

            try
            {
                File.WriteAllBytes(input, pdf);

                var job = JsonSerializer.Serialize(new Dictionary<string, object>
                {
                    ["inputFile"] = input,
                    ["outputFile"] = output,
                    ["encrypt"] = new Dictionary<string, object>
                    {
                        // qpdf mewajibkan keduanya; string kosong = terbuka tanpa sandi.
                        ["userPassword"] = userPassword ?? string.Empty,
                        ["ownerPassword"] = Convert.ToHexString(RandomNumberGenerator.GetBytes(24)),
                        ["256bit"] = new Dictionary<string, string>
                        {
                            ["print"] = "full",
                            // none = tanpa ubah, anotasi, isi formulir, maupun susun halaman.
                            ["modify"] = "none",
                            ["extract"] = "n"
                        }
                    }
                });

                try
                {
                    QpdfExecuteJob.Value.Invoke(null, [job]);
                }
                catch (TargetInvocationException ex) when (ex.InnerException is not null)
                {
                    throw new InvalidOperationException("Dokumen hasil gagal dikunci dari pengeditan.", ex.InnerException);
                }

                return File.ReadAllBytes(output);
            }
            finally
            {
                TryDelete(input);
                TryDelete(output);
            }
        }

        /// <summary>
        /// <c>QuestPDF.Qpdf.QpdfAPI.ExecuteJob(string)</c> — mesin qpdf yang juga dipakai
        /// <c>DocumentOperation</c>. Versi paket dikunci di csproj; uji <c>BE-LAB-105</c> memeriksa bit
        /// izin hasilnya sehingga pergantian paket yang mengubah API ini tertangkap.
        /// </summary>
        private static readonly Lazy<MethodInfo> QpdfExecuteJob = new(() =>
            typeof(DocumentOperation).Assembly
                .GetType("QuestPDF.Qpdf.QpdfAPI")?
                .GetMethod("ExecuteJob", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, [typeof(string)])
            ?? throw new InvalidOperationException(
                "Mesin qpdf QuestPDF tidak ditemukan; dokumen hasil tidak dapat dikunci dari pengeditan."));

        // =================================================================
        // Templat
        // =================================================================

        private static byte[] Render(
            LabPatientResultContent content,
            LabPatientResultRenderVersion? version,
            byte[]? qrPng,
            DateTime printedAtUtc)
        {
            var isPreview = version is null;
            var isMicro = content.Discipline == LabDiscipline.Microbiology;
            var isPa = content.Discipline == LabDiscipline.AnatomicalPathology;

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(28);
                    page.DefaultTextStyle(x => x.FontSize(9));

                    if (isPreview)
                    {
                        page.Background()
                            .AlignCenter()
                            .AlignMiddle()
                            .Rotate(-35)
                            .Column(column =>
                            {
                                column.Item().AlignCenter().Text("BELUM FINAL")
                                    .FontSize(64).Bold().FontColor(Colors.Grey.Lighten2);
                                column.Item().AlignCenter().Text("bukan untuk pasien")
                                    .FontSize(32).FontColor(Colors.Grey.Lighten2);
                            });
                    }

                    page.Header().Element(header => ComposeHeader(header, content, version, qrPng, isMicro, isPa));

                    page.Content().PaddingTop(6).Column(column =>
                    {
                        if (isMicro)
                        {
                            ComposeMicrobiology(column, content);
                        }
                        else if (isPa)
                        {
                            ComposeAnatomicalPathology(column, content);
                        }
                        else
                        {
                            ComposeClinicalPathology(column, content);
                        }

                        if (isPreview && content.PendingCount > 0)
                        {
                            column.Item().PaddingTop(8).Text(
                                    $"{content.PendingCount} pemeriksaan lain pada order ini belum dirilis dan tidak dimuat pada Preview.")
                                .Italic().FontColor(Colors.Red.Darken2);
                        }

                        ComposeSignatures(column, content, printedAtUtc, isMicro);
                    });

                    page.Footer().Element(footer => ComposeFooter(footer, content, version));
                });
            })
            .WithMetadata(new DocumentMetadata
            {
                Title = version is null
                    ? "Preview hasil laboratorium — belum final"
                    : $"Hasil laboratorium {version.DocumentNumber}",
                Author = content.Hospital.Name ?? "Laboratorium",
                Subject = "Hasil pemeriksaan laboratorium",
                Creator = "Quilvian",
                Producer = "Quilvian"
            })
            .GeneratePdf();
        }

        private static void ComposeHeader(
            IContainer container,
            LabPatientResultContent content,
            LabPatientResultRenderVersion? version,
            byte[]? qrPng,
            bool isMicro,
            bool isPa)
        {
            container.Column(column =>
            {
                // Kop — identitas rumah sakit dari profil situs utama; QR di kanan (LAB-EVD-005 §4).
                column.Item().Row(row =>
                {
                    row.RelativeItem().Column(kop =>
                    {
                        kop.Item().Text(content.Hospital.Name ?? "Laboratorium").FontSize(12).Bold();

                        foreach (var line in content.Hospital.AddressLines)
                        {
                            kop.Item().Text(line).FontSize(8);
                        }

                        var kontak = string.Join(" · ", new[]
                        {
                            content.Hospital.PhoneNumber is { } telp ? $"Telp. {telp}" : null,
                            content.Hospital.Email
                        }.Where(x => !string.IsNullOrWhiteSpace(x)));

                        if (kontak.Length > 0)
                        {
                            kop.Item().Text(kontak).FontSize(8);
                        }
                    });

                    if (qrPng is not null)
                    {
                        row.ConstantItem(64).Image(qrPng);
                    }
                });

                column.Item().PaddingVertical(4).LineHorizontal(1);

                column.Item().AlignCenter().Text(
                        isMicro ? "LABORATORIUM MIKROBIOLOGI"
                        : isPa ? "HASIL PEMERIKSAAN PATOLOGI ANATOMI"
                        : "LABORATORIUM PATOLOGI KLINIK")
                    .FontSize(11).Bold();

                if (version is null)
                {
                    column.Item().AlignCenter().Text($"PREVIEW — {PreviewWatermark}")
                        .FontSize(9).Bold().FontColor(Colors.Red.Darken2);
                }

                // LAB-EVD-005 §4 — baris konsultan di bawah kop, di atas identitas (Patologi Klinik).
                if (!isMicro && !string.IsNullOrWhiteSpace(content.ConsultantName))
                {
                    column.Item().PaddingTop(2).Text($"Konsultan: {content.ConsultantName}").FontSize(8);
                }

                column.Item().PaddingTop(4).Element(x => ComposeIdentity(x, content, isMicro));
                column.Item().PaddingTop(4).LineHorizontal(0.5f);
            });
        }

        /// <summary>Blok identitas dua kolom — susunan ruas mengikuti lembar lapangan per disiplin.</summary>
        private static void ComposeIdentity(IContainer container, LabPatientResultContent content, bool isMicro)
        {
            var kiri = new List<(string Label, string? Value)>
            {
                ("No. Lab", content.LabReportNumber),
                ("Nama Pasien", content.PatientName)
            };

            if (!isMicro)
            {
                kiri.Add(("Alamat", content.PatientAddress));
            }

            kiri.Add(("Unit", content.UnitText));
            kiri.Add(("Nama Dokter", content.DoctorName));

            if (isMicro)
            {
                kiri.Add(("Bahan", content.SpecimenNames.Count == 0 ? null : string.Join(", ", content.SpecimenNames)));
                kiri.Add(("Pemeriksaan", content.ProcedureNames.Count == 0 ? null : string.Join(", ", content.ProcedureNames)));
            }

            var kanan = new List<(string Label, string? Value)>
            {
                ("No. Reg.", content.EncounterNumber),
                ("No. Rekam Medik", content.MedicalRecordNumber),
                ("Tgl. Lahir", content.BirthDate.HasValue ? content.BirthDate.Value.ToString("dd MMMM yyyy", Indonesia) : null),
                ("Usia", content.AgeText),
                ("Jenis Kelamin", content.GenderText),
                ("Tanggal Terima", FormatDateTime(content.ReceivedAt)),
                ("Tanggal Selesai", FormatDateTime(content.CompletedAt))
            };

            container.Row(row =>
            {
                row.RelativeItem().Element(x => ComposeLabelValues(x, kiri, 70));
                row.ConstantItem(12);
                row.RelativeItem().Element(x => ComposeLabelValues(x, kanan, 80));
            });
        }

        private static void ComposeLabelValues(IContainer container, IEnumerable<(string Label, string? Value)> rows, float labelWidth)
        {
            container.Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.ConstantColumn(labelWidth);
                    columns.ConstantColumn(8);
                    columns.RelativeColumn();
                });

                foreach (var (label, value) in rows)
                {
                    table.Cell().Text(label);
                    table.Cell().Text(":");
                    table.Cell().Text(string.IsNullOrWhiteSpace(value) ? "-" : value);
                }
            });
        }

        /// <summary>
        /// Tabel Patologi Klinik — JENIS PEMERIKSAAN | HASIL | SATUAN | NILAI RUJUKAN, berkelompok
        /// <c>HEMATOLOGI</c> → <c>Hematologi rutin</c> → butir (<c>LAB-EVD-005</c> §4). Penanda
        /// berupa huruf yang mendahului nilai, bukan warna (<c>LAB-FE-015</c>).
        /// </summary>
        private static void ComposeClinicalPathology(ColumnDescriptor column, LabPatientResultContent content)
        {
            column.Item().Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn(4);
                    columns.RelativeColumn(2);
                    columns.RelativeColumn(1.6f);
                    columns.RelativeColumn(2.4f);
                });

                table.Header(header =>
                {
                    foreach (var judul in new[] { "JENIS PEMERIKSAAN", "HASIL", "SATUAN", "NILAI RUJUKAN" })
                    {
                        header.Cell().BorderBottom(0.75f).PaddingBottom(3).Text(judul).Bold();
                    }
                });

                string? kelompok = null;
                string? subKelompok = null;

                foreach (var item in content.ClinicalItems)
                {
                    if (!string.Equals(item.GroupName, kelompok, StringComparison.OrdinalIgnoreCase))
                    {
                        kelompok = item.GroupName;
                        subKelompok = null;

                        if (kelompok is not null)
                        {
                            table.Cell().ColumnSpan(4).PaddingTop(5).Text(kelompok.ToUpper(Indonesia)).Bold();
                        }
                    }

                    if (!string.Equals(item.SubGroupName, subKelompok, StringComparison.OrdinalIgnoreCase))
                    {
                        subKelompok = item.SubGroupName;

                        if (subKelompok is not null)
                        {
                            table.Cell().ColumnSpan(4).PaddingLeft(8).PaddingTop(2).Text(subKelompok).SemiBold();
                        }
                    }

                    var indent = subKelompok is not null ? 16 : kelompok is not null ? 8 : 0;

                    table.Cell().PaddingLeft(indent).PaddingVertical(1.5f).Text(item.ProcedureName);
                    table.Cell().PaddingVertical(1.5f).Text(text =>
                    {
                        var penanda = FlagLetter(item.Flag);

                        if (penanda is not null)
                        {
                            text.Span($"{penanda} ").Bold();
                            text.Span(item.ValueText ?? "-").Bold();
                        }
                        else
                        {
                            text.Span(item.ValueText ?? "-");
                        }
                    });
                    table.Cell().PaddingVertical(1.5f).Text(item.Unit ?? "");
                    table.Cell().PaddingVertical(1.5f).Text(item.ReferenceText ?? "");
                }
            });

            if (content.ClinicalItems.Any(x => FlagLetter(x.Flag) is not null))
            {
                column.Item().PaddingTop(6).Text(
                        "H = di atas nilai rujukan · L = di bawah nilai rujukan · * = di luar nilai rujukan")
                    .FontSize(7.5f).Italic();
            }
        }

        /// <summary>
        /// Badan Patologi Anatomi (S4e, 36.10 butir 7): tabel dua kolom ISIAN | HASIL menurut urutan
        /// formulir; teks panjang dibungkus dan baris barunya dipertahankan. Tingkat temuan
        /// (Normal/Perlu Perhatian/Kritis) TIDAK dicetak (<c>LAB-DEC-325</c>).
        /// </summary>
        private static void ComposeAnatomicalPathology(ColumnDescriptor column, LabPatientResultContent content)
        {
            column.Item().Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn(1.6f);
                    columns.RelativeColumn(4.4f);
                });

                table.Header(header =>
                {
                    foreach (var judul in new[] { "ISIAN", "HASIL" })
                    {
                        header.Cell().BorderBottom(0.75f).PaddingBottom(3).Text(judul).Bold();
                    }
                });

                foreach (var item in content.PathologyItems)
                {
                    table.Cell().PaddingVertical(2).PaddingRight(6).Text(item.ParameterName).SemiBold();
                    table.Cell().PaddingVertical(2).Text(item.Value.Replace("\r\n", "\n"));
                }
            });
        }

        /// <summary>
        /// Badan Mikrobiologi (<c>LAB-EVD-005</c> §2, <c>LAB-EVD-006</c>). Label mengikuti jenis
        /// biakan (<c>LAB-DEC-116</c>, <c>124</c>): bakteri <c>IDENTITAS</c>, jamur
        /// <c>HASIL BIAKAN JAMUR</c> + <c>HASIL RESISTENSI ANTIJAMUR</c>. Bentuk antibiogram mengikuti
        /// metode: difusi cakram = tabel lima kolom; dilusi = daftar MIC bersatuan
        /// (<c>LAB-DEC-115</c>) dengan interpretasi kata penuh.
        /// </summary>
        private static void ComposeMicrobiology(ColumnDescriptor column, LabPatientResultContent content)
        {
            var banyak = content.MicrobiologyItems.Count > 1;
            var catatan = new List<string>();

            foreach (var item in content.MicrobiologyItems)
            {
                column.Item().PaddingTop(6).Column(blok =>
                {
                    if (banyak)
                    {
                        blok.Item().Text($"Pemeriksaan : {item.ProcedureName}").Bold();
                    }

                    blok.Item().PaddingTop(2).Text(text =>
                    {
                        text.Span("HASIL YANG DIPEROLEH : ").Bold();
                        text.Span(item.Qualifier switch
                        {
                            LabResultQualifier.Definitive => "DEFINITIF",
                            LabResultQualifier.Preliminary => "SEMENTARA",
                            _ => "-"
                        }).Bold();
                    });

                    if (item.Isolates.Count == 0)
                    {
                        blok.Item().PaddingTop(4).Text(text =>
                        {
                            text.Span(item.CultureType == LabCultureType.Fungal ? "HASIL BIAKAN JAMUR : " : "HASIL BIAKAN : ").Bold();
                            text.Span(FindingText(item.Finding) ?? "-");
                        });
                    }

                    foreach (var isolat in item.Isolates)
                    {
                        var jamur = item.CultureType == LabCultureType.Fungal;

                        blok.Item().PaddingTop(5).Text(text =>
                        {
                            text.Span(jamur ? "HASIL BIAKAN JAMUR : " : "IDENTITAS : ").Bold();
                            text.Span(isolat.OrganismName).Italic();
                        });

                        if (isolat.Note is not null)
                        {
                            catatan.Add(isolat.Note);
                        }

                        if (!isolat.IsSusceptibilityTested || isolat.Susceptibilities.Count == 0)
                        {
                            continue;
                        }

                        if (jamur)
                        {
                            blok.Item().PaddingTop(4).Text("HASIL RESISTENSI ANTIJAMUR :").Bold();
                        }
                        else
                        {
                            blok.Item().PaddingTop(4).Text("Kode : R = Resistant, I = Intermediate, S = Sensitive").FontSize(8);
                        }

                        if (item.SusceptibilityMethod == LabSusceptibilityMethod.DiscDiffusion)
                        {
                            blok.Item().PaddingTop(2).Element(x => ComposeDiscDiffusion(x, isolat));
                        }
                        else
                        {
                            foreach (var s in isolat.Susceptibilities)
                            {
                                var mic = s.Concentration.HasValue
                                    ? $" {LabPatientResultContentReader.FormatNumber(s.Concentration.Value)} {s.ConcentrationUnit}".TrimEnd()
                                    : "";

                                blok.Item().PaddingLeft(8).Text($"- {s.AntibioticName}{mic}   ( {ResultWord(s.Result)})");
                            }
                        }
                    }
                });
            }

            if (!string.IsNullOrWhiteSpace(content.StandingNote))
            {
                catatan.Insert(0, content.StandingNote.Trim());
            }

            column.Item().PaddingTop(8).Column(c =>
            {
                c.Item().Text("CATATAN :").Bold();

                if (catatan.Count == 0)
                {
                    c.Item().Text("-");
                }

                foreach (var baris in catatan)
                {
                    c.Item().Text(baris);
                }
            });
        }

        private static void ComposeDiscDiffusion(IContainer container, LabPatientResultIsolateItem isolat)
        {
            container.Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn(4);
                    columns.RelativeColumn(1);
                    columns.RelativeColumn(1.5f);
                    columns.RelativeColumn(1.3f);
                    columns.RelativeColumn(1.2f);
                });

                table.Header(header =>
                {
                    foreach (var judul in new[] { "ANTIBIOTIK", "UG", "R-S", "Zona / mm", "RESULT" })
                    {
                        header.Cell().BorderBottom(0.75f).PaddingBottom(2).Text(judul).Bold();
                    }
                });

                foreach (var s in isolat.Susceptibilities)
                {
                    table.Cell().PaddingVertical(1).Text(s.AntibioticName.ToUpper(Indonesia));
                    table.Cell().PaddingVertical(1).Text(s.DiscContentUg?.ToString(CultureInfo.InvariantCulture) ?? "");
                    table.Cell().PaddingVertical(1).Text(
                        s.BreakpointLowerMm.HasValue && s.BreakpointUpperMm.HasValue
                            ? $"{s.BreakpointLowerMm} - {s.BreakpointUpperMm}"
                            : "");
                    // LAB-DEC-128 — zona 0 adalah pengukuran sah dan dicetak 0, bukan dikosongkan.
                    table.Cell().PaddingVertical(1).Text(s.ZoneDiameterMm?.ToString(CultureInfo.InvariantCulture) ?? "");
                    table.Cell().PaddingVertical(1).Text(ResultLetter(s.Result)).Bold();
                }
            });
        }

        /// <summary>
        /// Pengesah — tidak pernah pencetak (<c>LAB-DEC-120</c>). Patologi Klinik: dua baris
        /// terpisah <c>Otorisasi oleh</c> dan <c>Validasi oleh</c> (empat mata, <c>LAB-DEC-003</c>).
        /// Mikrobiologi: kotak konsultan di kiri, <c>Tgl. Cetak</c> dan <c>Petugas Otorisasi</c> di kanan.
        /// </summary>
        private static void ComposeSignatures(
            ColumnDescriptor column,
            LabPatientResultContent content,
            DateTime printedAtUtc,
            bool isMicro)
        {
            var otorisasi = content.AuthorizerNames.Count == 0 ? "-" : string.Join(", ", content.AuthorizerNames);
            var validasi = content.ValidatorNames.Count == 0 ? "-" : string.Join(", ", content.ValidatorNames);
            var tglCetak = FormatDateTime(printedAtUtc) ?? "-";

            column.Item().PaddingTop(12).ShowEntire().Border(0.5f).Padding(6).Row(row =>
            {
                if (isMicro)
                {
                    row.RelativeItem().Column(kiri =>
                    {
                        kiri.Item().Text(string.IsNullOrWhiteSpace(content.ConsultantLabel) ? "Konsultan" : content.ConsultantLabel).Bold();
                        kiri.Item().PaddingTop(24).Text(string.IsNullOrWhiteSpace(content.ConsultantName) ? "-" : content.ConsultantName);
                    });
                    row.ConstantItem(10);
                    row.RelativeItem().Column(kanan =>
                    {
                        kanan.Item().Text($"Tgl. Cetak : {tglCetak}");
                        kanan.Item().PaddingTop(8).Text("Petugas Otorisasi :").Bold();
                        kanan.Item().Text(otorisasi);
                    });
                }
                else
                {
                    row.RelativeItem().Column(kiri =>
                    {
                        kiri.Item().Text(text =>
                        {
                            text.Span("Otorisasi oleh : ").Bold();
                            text.Span(otorisasi);
                        });
                        kiri.Item().PaddingTop(4).Text(text =>
                        {
                            text.Span("Validasi oleh : ").Bold();
                            text.Span(validasi);
                        });
                    });
                    row.ConstantItem(10);
                    row.ConstantItem(170).Column(kanan =>
                    {
                        kanan.Item().Text($"Tgl. Cetak : {tglCetak}");

                        if (!string.IsNullOrWhiteSpace(content.ConsultantLabel))
                        {
                            kanan.Item().PaddingTop(4).Text(content.ConsultantLabel).Bold();
                            kanan.Item().Text(string.IsNullOrWhiteSpace(content.ConsultantName) ? "-" : content.ConsultantName);
                        }
                    });
                }
            });

            if (isMicro)
            {
                column.Item().PaddingTop(4).Text(
                        "Bila ada hal yang perlu ditanyakan mengenai hasil ini, mohon menghubungi kembali dokter pengirim.")
                    .FontSize(7.5f).Italic();
            }
        }

        private static void ComposeFooter(IContainer container, LabPatientResultContent content, LabPatientResultRenderVersion? version)
        {
            container.BorderTop(0.5f).PaddingTop(3).Row(row =>
            {
                row.RelativeItem().Column(kiri =>
                {
                    kiri.Item().Text(version is null
                            ? $"No. Order {content.OrderNumber} · Preview — bukan dokumen hasil"
                            : $"No. Dokumen {version.DocumentNumber} · Versi {version.VersionNumber} · No. Order {content.OrderNumber}")
                        .FontSize(7.5f);

                    if (version is not null)
                    {
                        kiri.Item().Text("Pindai kode QR untuk memeriksa keaslian dan status dokumen ini.").FontSize(7);
                    }
                });

                row.ConstantItem(90).AlignRight().Text(text =>
                {
                    text.DefaultTextStyle(x => x.FontSize(7.5f));
                    text.Span("Halaman : ");
                    text.CurrentPageNumber();
                    text.Span(" / ");
                    text.TotalPages();
                });
            });
        }

        // =================================================================
        // Teks
        // =================================================================

        /// <summary>Penanda huruf (<c>LAB-FE-015</c>) — <c>H</c>, <c>L</c>; hasil pilihan di luar rujukan <c>*</c>.</summary>
        internal static string? FlagLetter(LabReferenceFlag? flag) => flag switch
        {
            LabReferenceFlag.High => "H",
            LabReferenceFlag.Low => "L",
            LabReferenceFlag.OutOfReference => "*",
            _ => null
        };

        private static string? FindingText(LabMicrobiologyFinding? finding) => finding switch
        {
            LabMicrobiologyFinding.Normal => "Normal",
            LabMicrobiologyFinding.Positive => "Positif",
            LabMicrobiologyFinding.Negative => "Negatif — tidak ada pertumbuhan",
            _ => null
        };

        private static string ResultLetter(LabSusceptibilityResult result) => result switch
        {
            LabSusceptibilityResult.Resistant => "R",
            LabSusceptibilityResult.Intermediate => "I",
            LabSusceptibilityResult.Sensitive => "S",
            _ => "-"
        };

        private static string ResultWord(LabSusceptibilityResult result) => result switch
        {
            LabSusceptibilityResult.Resistant => "Resistant",
            LabSusceptibilityResult.Intermediate => "Intermediate",
            LabSusceptibilityResult.Sensitive => "Sensitive",
            _ => "-"
        };

        /// <summary>
        /// Waktu tersimpan UTC, dicetak WIB (UTC+7, tanpa musim panas) — konvensi Laboratorium
        /// (<c>LabMedicalRecordDocumentSource.TulisWaktu</c>). Bentuk <c>LAB-EVD-006</c>:
        /// <c>28 Agustus 2026 / 16:10</c>.
        /// </summary>
        private static string? FormatDateTime(DateTime? utc) =>
            // ':' dikutip — pemisah jam budaya id-ID adalah titik (09.30), lembar lapangan memakai titik dua.
            utc?.AddHours(7).ToString("dd MMMM yyyy '/' HH':'mm", Indonesia);

        private static byte[] BuildQrPng(string payload)
        {
            using var generator = new QRCodeGenerator();
            using var data = generator.CreateQrCode(payload, QRCodeGenerator.ECCLevel.M);
            using var code = new PngByteQRCode(data);
            return code.GetGraphic(6);
        }

        private static void TryDelete(string path)
        {
            try
            {
                if (File.Exists(path)) File.Delete(path);
            }
            catch (IOException)
            {
                // Berkas sementara di folder temp; kegagalan hapus tidak boleh menggagalkan unduhan.
            }
        }
    }

    /// <summary>
    /// Identitas satu versi bagi <see cref="LabPatientResultPdfRenderer.RenderFinal"/> — diisi
    /// penerbit versi (<c>BE-LAB-106</c>). <see cref="VerificationUrl"/> =
    /// <c>{VerificationBaseUrl}/{token}</c> (34.10 no. 12); token tidak pernah dicetak sebagai teks.
    /// </summary>
    public sealed record LabPatientResultRenderVersion(
        string DocumentNumber,
        int VersionNumber,
        DateTime IssuedAtUtc,
        string VerificationUrl);
}
