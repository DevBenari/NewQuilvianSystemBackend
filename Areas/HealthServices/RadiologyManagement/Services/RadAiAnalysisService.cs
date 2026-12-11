using System.Diagnostics;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using QuilvianSystemBackend.Areas.HealthServices.RadiologyManagement.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.RadiologyManagement.Enums;
using QuilvianSystemBackend.Areas.HealthServices.RadiologyManagement.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Services.Ai;
using QuilvianSystemBackend.Services.Logging;

namespace QuilvianSystemBackend.Areas.HealthServices.RadiologyManagement.Services
{
    /// <summary>
    /// Analisis AI atas gambar pesanan radiologi — tombol Proses dengan AI pada Form Hasil v1
    /// (<c>RAD-OPEN-014</c>; penyedia OpenAI diputuskan pemilik modul 2026-12-09).
    /// </summary>
    /// <remarks>
    /// <para>Empat pengaman yang disepakati:</para>
    /// <list type="number">
    /// <item><b>Hanya gambar dan informasi klinis yang dikirim.</b> Tanpa nama, No. RM, NIK, tanggal
    /// lahir, nama berkas, atau nomor pesanan. Informasi klinis yang memuat identitas pasien ditolak
    /// (<see cref="RadAiPrivacyGuard.FindIdentity"/>). Nama pemeriksaan ikut sebagai konteks.</item>
    /// <item><b>Hanya JPEG/PNG</b> — yang memang satu-satunya diterima Unggah Gambar; DICOM tidak.
    /// Metadata teks berkas dibuang sebelum dikirim (<see cref="RadAiPrivacyGuard.StripMetadata"/>).</item>
    /// <item><b>Isi tidak disimpan.</b> Gambar dibaca dari penyimpanan privat yang sudah ada; jawaban
    /// AI dikembalikan ke layar dan tidak ditulis ke basis data. Jejak hanya mencatat siapa, kapan,
    /// berapa gambar, dan model — di <c>RadTransitionHistory</c> pesanan dan log audit.</item>
    /// <item><b>Draf, bukan hasil.</b> Endpoint ini tidak menyimpan Hasil Pemeriksaan; dokter
    /// meninjau lalu menyimpan lewat Form Hasil seperti biasa.</item>
    /// </list>
    /// </remarks>
    public class RadAiAnalysisService
    {
        public const string HttpClientName = "RadiologyAi";

        internal const string Disclaimer =
            "Hasil AI adalah draf bantu, bukan diagnosis. Wajib ditinjau dan disahkan dokter radiologi sebelum disimpan.";

        private const int MaxClinicalInfoLength = 2000;
        private const long MaxTotalBytes = 20L * 1024 * 1024;
        private const string LogCategory = "RadiologyManagement";

        private const string SystemPrompt =
            "Anda asisten pembacaan citra radiologi untuk dokter spesialis radiologi di rumah sakit Indonesia. " +
            "Tugas Anda menyusun DRAF uraian temuan yang akan ditinjau dan dikoreksi dokter; Anda tidak menegakkan diagnosis. " +
            "Untuk setiap gambar: sebutkan jenis pemeriksaan/proyeksi yang tampak, uraikan temuan objektif secara sistematis " +
            "dengan istilah radiologi baku berbahasa Indonesia, lalu kesan singkat. Jangan mengarang temuan yang tidak terlihat; " +
            "bila gambar bukan citra radiologi, kualitasnya tidak memadai, atau tidak dapat dinilai, katakan demikian. " +
            "Jangan menyalin teks identitas apa pun yang mungkin tercetak pada gambar (nama, nomor, tanggal lahir). " +
            "Jawab HANYA dengan JSON berbentuk " +
            "{\"laporan\":[{\"gambar\":1,\"pemeriksaan\":\"...\",\"temuan\":\"...\",\"kesan\":\"...\"}]} " +
            "dengan satu butir per gambar sesuai nomor urut gambar.";

        private readonly ApplicationDbContext _dbContext;
        private readonly RadOrderImageService _radOrderImageService;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly AiSettingsOptions _options;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly LoggerService _loggerService;
        private readonly ILogger<RadAiAnalysisService> _logger;

        public RadAiAnalysisService(
            ApplicationDbContext dbContext,
            RadOrderImageService radOrderImageService,
            IHttpClientFactory httpClientFactory,
            IOptions<AiSettingsOptions> options,
            IHttpContextAccessor httpContextAccessor,
            LoggerService loggerService,
            ILogger<RadAiAnalysisService> logger)
        {
            _dbContext = dbContext;
            _radOrderImageService = radOrderImageService;
            _httpClientFactory = httpClientFactory;
            _options = options.Value;
            _httpContextAccessor = httpContextAccessor;
            _loggerService = loggerService;
            _logger = logger;
        }

        private sealed record PreparedImage(Guid ImageId, string FileName, string ContentType, byte[] Bytes);

        public async Task<RadOperationResult<RadAiAnalysisResponse>> AnalyzeAsync(
            Guid radOrderId,
            RadAiAnalysisRequest request,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            var endpoint = _options.IsConfigured ? _options.ResolveChatCompletionsUri() : null;
            if (endpoint == null)
            {
                return RadOperationResult<RadAiAnalysisResponse>.Validation(
                    RadErrorCodes.AiNotConfigured,
                    "Layanan AI radiologi belum dikonfigurasi. Hubungi admin.");
            }

            var order = await _dbContext.RadOrders
                .AsNoTracking()
                .Include(x => x.Procedure)
                .Include(x => x.Encounter!).ThenInclude(e => e.Patient)
                .FirstOrDefaultAsync(x => x.Id == radOrderId && !x.IsDelete, cancellationToken);

            if (order == null)
            {
                return RadOperationResult<RadAiAnalysisResponse>.NotFound(
                    RadErrorCodes.OrderNotFound, "Pesanan radiologi tidak ditemukan.");
            }

            if (order.IsCancel || order.OrderStatus is RadOrderStatus.Cancelled or RadOrderStatus.Rejected)
            {
                return RadOperationResult<RadAiAnalysisResponse>.Conflict(
                    RadErrorCodes.InvalidTransition,
                    "Pesanan yang dibatalkan atau ditolak tidak dapat dianalisis.");
            }

            // Pengaman 1 — informasi klinis tanpa identitas pasien.
            var clinicalInfo = (string.IsNullOrWhiteSpace(request.ClinicalInfo) ? order.ClinicalIndication : request.ClinicalInfo)?.Trim() ?? string.Empty;
            if (clinicalInfo.Length > MaxClinicalInfoLength)
            {
                return RadOperationResult<RadAiAnalysisResponse>.Validation(
                    RadErrorCodes.ValidationFailed,
                    $"Informasi klinis terlalu panjang, maksimal {MaxClinicalInfoLength:N0} huruf.");
            }

            var patient = order.Encounter?.Patient;
            if (patient != null)
            {
                var identitas = RadAiPrivacyGuard.FindIdentity(clinicalInfo, new RadAiPrivacyGuard.PatientIdentity(
                    patient.FullName, patient.NickName, patient.MedicalRecordNumber,
                    patient.IdentityNumber, patient.PhoneNumber, patient.BirthDate));

                if (identitas != null)
                {
                    return RadOperationResult<RadAiAnalysisResponse>.Validation(
                        RadErrorCodes.AiIdentityDetected,
                        $"Informasi klinis memuat {identitas}. Hapus identitas pasien sebelum dikirim ke AI.");
                }
            }

            // Pengaman 2 — gambar JPEG/PNG pesanan ini, metadata dibuang.
            var siap = await PrepareImagesAsync(radOrderId, request.ImageIds, cancellationToken);
            if (siap.Kind != RadOperationResultKind.Success)
            {
                return RadOperationResult<RadAiAnalysisResponse>.From(siap);
            }

            var images = siap.Value!;
            var examination = order.Procedure?.ProcedureName;
            var stopwatch = Stopwatch.StartNew();

            var jawaban = await CallProviderAsync(endpoint, images, examination, clinicalInfo, cancellationToken);
            stopwatch.Stop();

            var actorUserId = GetCurrentUserId();

            if (jawaban.Error != null)
            {
                await _loggerService.WarningAsync(
                    LogCategory,
                    "Order.AiAnalysisFailed",
                    $"Analisis AI pesanan {order.OrderNumber} gagal ({jawaban.Error}); {images.Count} gambar, model {_options.Model}, " +
                    $"{stopwatch.ElapsedMilliseconds} ms, oleh {actorUserId}.");

                return RadOperationResult<RadAiAnalysisResponse>.Validation(
                    RadErrorCodes.AiUnavailable,
                    "Layanan AI radiologi sedang tidak dapat memproses. Coba lagi beberapa saat, atau isi hasil secara manual.");
            }

            var response = BuildResponse(order.Id, jawaban.Model ?? _options.Model!, images, jawaban.Reports!);

            // Pengaman 3 — jejak tanpa isi.
            var now = DateTime.UtcNow;
            var status = order.OrderStatus.ToString();
            _dbContext.RadTransitionHistories.Add(new RadTransitionHistory
            {
                RadOrderId = order.Id,
                EncounterId = order.EncounterId,
                Scope = RadTransitionScope.RadOrder,
                Action = "Order.AiAnalyzed",
                FromStatus = status,
                ToStatus = status,
                ReasonNote = $"Analisis AI ({response.Model}) atas {images.Count} gambar.",
                ActorUserId = actorUserId,
                OccurredAt = now,
                CreateBy = actorUserId,
                CreateDateTime = now,
            });
            await _dbContext.SaveChangesAsync(cancellationToken);

            await _loggerService.AuditAsync(
                LogCategory,
                "Order.AiAnalyzed",
                $"Analisis AI pesanan {order.OrderNumber}: {images.Count} gambar dikirim ke {endpoint.Host}, model {response.Model}, " +
                $"{stopwatch.ElapsedMilliseconds} ms, oleh {actorUserId}.");

            response.AnalyzedAt = now;
            return RadOperationResult<RadAiAnalysisResponse>.Success(response);
        }

        private async Task<RadOperationResult<List<PreparedImage>>> PrepareImagesAsync(
            Guid radOrderId,
            List<Guid>? requestedIds,
            CancellationToken cancellationToken)
        {
            var max = _options.ResolveMaxRadiologyImages();
            var aktif = await _dbContext.RadOrderImages
                .AsNoTracking()
                .Where(x => x.RadOrderId == radOrderId && !x.IsDelete)
                .OrderBy(x => x.SortOrder)
                .Select(x => new { x.Id, x.OriginalFileName })
                .ToListAsync(cancellationToken);

            var dipilih = requestedIds is { Count: > 0 }
                ? requestedIds.Distinct().ToList()
                : aktif.Select(x => x.Id).ToList();

            if (dipilih.Count == 0)
            {
                return RadOperationResult<List<PreparedImage>>.Validation(
                    RadErrorCodes.AiImageSelectionInvalid,
                    "Unggah gambar radiologi terlebih dahulu sebelum diproses dengan AI.");
            }

            if (dipilih.Count > max)
            {
                return RadOperationResult<List<PreparedImage>>.Validation(
                    RadErrorCodes.AiImageSelectionInvalid,
                    $"Pilih paling banyak {max} gambar untuk satu kali analisis AI.");
            }

            var namaBerkas = aktif.ToDictionary(x => x.Id, x => x.OriginalFileName);
            if (dipilih.Any(id => !namaBerkas.ContainsKey(id)))
            {
                return RadOperationResult<List<PreparedImage>>.Validation(
                    RadErrorCodes.AiImageSelectionInvalid,
                    "Ada gambar yang dipilih bukan milik pesanan ini atau sudah dihapus.");
            }

            var hasil = new List<PreparedImage>(dipilih.Count);
            long total = 0;

            foreach (var imageId in dipilih)
            {
                var buka = await _radOrderImageService.OpenAsync(radOrderId, imageId, cancellationToken);
                if (!buka.IsSuccess || buka.Value == null)
                {
                    return RadOperationResult<List<PreparedImage>>.From(buka);
                }

                byte[] asli;
                await using (var stream = buka.Value.Stream)
                using (var buffer = new MemoryStream())
                {
                    await stream.CopyToAsync(buffer, cancellationToken);
                    asli = buffer.ToArray();
                }

                // Jenis dibaca ulang dari isi — metadata baris tidak dipercaya begitu saja.
                var jenis = RadOrderImageService.DetectImageType(asli);
                var bersih = jenis == null ? null : RadAiPrivacyGuard.StripMetadata(asli, jenis.Value.ContentType);
                if (bersih == null)
                {
                    return RadOperationResult<List<PreparedImage>>.Validation(
                        RadErrorCodes.AiImageSelectionInvalid,
                        $"Gambar {namaBerkas[imageId]} tidak dapat diproses AI (hanya JPG/PNG yang utuh). Unggah ulang gambarnya.");
                }

                total += bersih.LongLength;
                if (total > MaxTotalBytes)
                {
                    return RadOperationResult<List<PreparedImage>>.Validation(
                        RadErrorCodes.AiImageSelectionInvalid,
                        "Ukuran gambar yang dipilih terlalu besar untuk satu kali analisis (maksimal 20 MB). Pilih lebih sedikit gambar.");
                }

                hasil.Add(new PreparedImage(imageId, namaBerkas[imageId], jenis!.Value.ContentType, bersih));
            }

            return RadOperationResult<List<PreparedImage>>.Success(hasil);
        }

        private sealed record ProviderReport(int Index, string? Examination, string? Findings, string? Impression);

        private sealed record ProviderResult(string? Model, List<ProviderReport>? Reports, string? Error);

        private async Task<ProviderResult> CallProviderAsync(
            Uri endpoint,
            List<PreparedImage> images,
            string? examination,
            string clinicalInfo,
            CancellationToken cancellationToken)
        {
            var pengantar = new StringBuilder();
            pengantar.AppendLine($"Jumlah gambar: {images.Count}, diberi nomor urut 1 sampai {images.Count} sesuai urutan lampiran.");
            if (!string.IsNullOrWhiteSpace(examination))
                pengantar.AppendLine($"Pemeriksaan yang dipesan: {examination}.");
            pengantar.AppendLine(string.IsNullOrWhiteSpace(clinicalInfo)
                ? "Informasi klinis: tidak ada."
                : $"Informasi klinis: {clinicalInfo}");

            var content = new List<object> { new { type = "text", text = pengantar.ToString() } };
            content.AddRange(images.Select(img => (object)new
            {
                type = "image_url",
                image_url = new
                {
                    url = $"data:{img.ContentType};base64,{Convert.ToBase64String(img.Bytes)}",
                    detail = "high",
                },
            }));

            var body = new
            {
                model = _options.Model,
                response_format = new { type = "json_object" },
                messages = new object[]
                {
                    new { role = "system", content = SystemPrompt },
                    new { role = "user", content },
                },
            };

            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeout.CancelAfter(_options.ResolveTimeout());

            try
            {
                using var message = new HttpRequestMessage(HttpMethod.Post, endpoint)
                {
                    Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json"),
                };
                message.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                if (!string.IsNullOrWhiteSpace(_options.ApiKey))
                    message.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _options.ApiKey.Trim());

                var client = _httpClientFactory.CreateClient(HttpClientName);
                using var response = await client.SendAsync(message, timeout.Token);

                if (!response.IsSuccessStatusCode)
                {
                    // Badan galat penyedia tidak dicatat: bisa memantulkan sebagian isi permintaan.
                    _logger.LogWarning("Penyedia AI radiologi menjawab HTTP {StatusCode}.", (int)response.StatusCode);
                    return new ProviderResult(null, null, $"HTTP {(int)response.StatusCode}");
                }

                await using var stream = await response.Content.ReadAsStreamAsync(timeout.Token);
                using var json = await JsonDocument.ParseAsync(stream, cancellationToken: timeout.Token);
                return ParseProviderResponse(json.RootElement, images.Count);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (OperationCanceledException)
            {
                _logger.LogWarning("Penyedia AI radiologi melewati batas waktu {Seconds} detik.", _options.ResolveTimeout().TotalSeconds);
                return new ProviderResult(null, null, "batas waktu");
            }
            catch (Exception exception) when (exception is HttpRequestException or JsonException)
            {
                _logger.LogWarning("Penyedia AI radiologi tidak dapat dihubungi: {ErrorType}.", exception.GetType().Name);
                return new ProviderResult(null, null, exception.GetType().Name);
            }
        }

        private static ProviderResult ParseProviderResponse(JsonElement root, int imageCount)
        {
            var model = root.TryGetProperty("model", out var m) && m.ValueKind == JsonValueKind.String ? m.GetString() : null;

            if (!root.TryGetProperty("choices", out var choices) || choices.ValueKind != JsonValueKind.Array || choices.GetArrayLength() == 0)
                return new ProviderResult(model, null, "jawaban tanpa choices");

            var choice = choices[0];
            if (choice.TryGetProperty("finish_reason", out var finish) && finish.GetString() == "length")
                return new ProviderResult(model, null, "jawaban terpotong");

            if (!choice.TryGetProperty("message", out var message))
                return new ProviderResult(model, null, "jawaban tanpa message");

            if (message.TryGetProperty("refusal", out var refusal) && refusal.ValueKind == JsonValueKind.String &&
                !string.IsNullOrWhiteSpace(refusal.GetString()))
                return new ProviderResult(model, null, "penyedia menolak menganalisis");

            var text = message.TryGetProperty("content", out var c) && c.ValueKind == JsonValueKind.String ? c.GetString() : null;
            if (string.IsNullOrWhiteSpace(text))
                return new ProviderResult(model, null, "jawaban kosong");

            try
            {
                using var isi = JsonDocument.Parse(StripCodeFence(text));
                if (!TryGetPropertyIgnoreCase(isi.RootElement, "laporan", out var laporan) || laporan.ValueKind != JsonValueKind.Array)
                    return new ProviderResult(model, null, "JSON tanpa laporan");

                var reports = new List<ProviderReport>();
                var urut = 0;
                foreach (var item in laporan.EnumerateArray())
                {
                    urut++;
                    if (item.ValueKind != JsonValueKind.Object) continue;

                    var index = TryGetPropertyIgnoreCase(item, "gambar", out var g) && g.ValueKind == JsonValueKind.Number && g.TryGetInt32(out var n)
                        ? n
                        : urut;
                    if (index < 1 || index > imageCount) continue;

                    reports.Add(new ProviderReport(
                        index,
                        ReadString(item, "pemeriksaan"),
                        ReadString(item, "temuan"),
                        ReadString(item, "kesan")));
                }

                return reports.Count == 0
                    ? new ProviderResult(model, null, "laporan kosong")
                    : new ProviderResult(model, reports, null);
            }
            catch (JsonException)
            {
                return new ProviderResult(model, null, "isi bukan JSON");
            }
        }

        private static RadAiAnalysisResponse BuildResponse(
            Guid radOrderId,
            string model,
            List<PreparedImage> images,
            List<ProviderReport> reports)
        {
            var response = new RadAiAnalysisResponse
            {
                RadOrderId = radOrderId,
                Model = model,
                Disclaimer = Disclaimer,
            };

            var blok = new List<string>();
            for (var i = 0; i < images.Count; i++)
            {
                var report = reports.FirstOrDefault(r => r.Index == i + 1);
                var item = new RadAiImageFindingResponse
                {
                    ImageId = images[i].ImageId,
                    FileName = images[i].FileName,
                    Examination = report?.Examination,
                    Findings = report?.Findings ?? "AI tidak memberikan uraian untuk gambar ini.",
                    Impression = report?.Impression,
                };
                response.Images.Add(item);

                var baris = new List<string>
                {
                    images.Count > 1
                        ? $"Gambar {i + 1}{(string.IsNullOrWhiteSpace(item.Examination) ? string.Empty : $" — {item.Examination}")}"
                        : item.Examination ?? string.Empty,
                    $"Temuan: {item.Findings}",
                };
                if (!string.IsNullOrWhiteSpace(item.Impression))
                    baris.Add($"Kesan: {item.Impression}");

                blok.Add(string.Join("\n", baris.Where(b => !string.IsNullOrWhiteSpace(b))));
            }

            response.DraftText = string.Join("\n\n", blok);
            return response;
        }

        private static string StripCodeFence(string text)
        {
            var t = text.Trim();
            if (!t.StartsWith("```", StringComparison.Ordinal)) return t;

            var start = t.IndexOf('\n');
            var end = t.LastIndexOf("```", StringComparison.Ordinal);
            return start > 0 && end > start ? t[(start + 1)..end].Trim() : t;
        }

        private static string? ReadString(JsonElement item, string name) =>
            TryGetPropertyIgnoreCase(item, name, out var v) && v.ValueKind == JsonValueKind.String && !string.IsNullOrWhiteSpace(v.GetString())
                ? v.GetString()!.Trim()
                : null;

        private static bool TryGetPropertyIgnoreCase(JsonElement element, string name, out JsonElement value)
        {
            foreach (var property in element.EnumerateObject())
            {
                if (string.Equals(property.Name, name, StringComparison.OrdinalIgnoreCase))
                {
                    value = property.Value;
                    return true;
                }
            }

            value = default;
            return false;
        }

        private Guid GetCurrentUserId()
        {
            var raw = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(raw, out var id) ? id : Guid.Empty;
        }
    }
}
