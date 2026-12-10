using System.Globalization;
using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Services;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Enums;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Services.Logging;

namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Services
{
    /// <summary>
    /// Dokumen hasil untuk pasien (<c>AGG-LAB-04</c>; <c>02-backend-architecture.md</c> 34.1, 34.4;
    /// <c>LAB-API-v1</c> <c>r51</c> 46.2).
    ///
    /// <para>
    /// <b>BE-LAB-105:</b> <see cref="GetPreviewAsync"/>. <b>BE-LAB-106:</b> terbit versi 1
    /// (<see cref="TryIssueFirstVersionAsync"/>, <see cref="EnsureIssuedAsync"/>), ringkasan
    /// (<see cref="GetSummaryAsync"/>), dan berkas versi untuk cetak/unduh
    /// (<see cref="GetVersionFileAsync"/>). <b>BE-LAB-41:</b> persiapan WhatsApp
    /// (<see cref="GetWhatsAppPreparationAsync"/>), salinan bersandi (<see cref="GetWhatsAppFileAsync"/>),
    /// dan catat kirim (<see cref="RecordDeliveryAsync"/>). <b>BE-LAB-107:</b> persetujuan kedua
    /// (<see cref="DecideApprovalAsync"/>).
    /// </para>
    ///
    /// <para>
    /// <b>Terbit versi 1</b> (34.10 no. 1): sesudah <c>complete</c> berhasil commit, dan sebagai
    /// pemulihan saat pembaca dokumen pertama kali membuka order — order yang sudah <i>Selesai</i>
    /// sebelum fitur ini memperoleh versi 1 tanpa pengisian data lama. Kegagalan terbit tidak pernah
    /// dilempar ke pemanggil: dicatat, lalu gerbang memberi <c>DocumentNotReady</c> sampai pembacaan
    /// berikut berhasil. Berkas ditulis <b>sebelum</b> commit dan dihapus bila commit gagal.
    /// </para>
    /// </summary>
    public sealed class LabPatientResultDocumentService
    {
        internal const string DisciplineNotSupportedCode = LabPatientDeliveryGate.DisciplineNotSupported;
        internal const string NothingReleasedCode = "NothingReleased";
        internal const string VersionSupersededCode = "VersionSuperseded";
        internal const string PatientPhoneMissingCode = "PatientPhoneMissing";
        internal const string PatientPhoneInvalidCode = "PatientPhoneInvalid";
        internal const string PatientBirthDateMissingCode = "PatientBirthDateMissing";
        internal const string DuplicateRequestCode = "DuplicateRequest";
        internal const string ApprovalNotRequiredCode = "ApprovalNotRequired";
        internal const string ApproverIsReleaserCode = "ApproverIsReleaser";
        internal const string AlreadyApprovedCode = "AlreadyApproved";

        private const string LogCategory = "HealthServices.LaboratoryManagement";
        private const int FailureNoteMaxLength = 500;
        private const int ApprovalReasonMaxLength = 1000;

        private readonly ApplicationDbContext _dbContext;
        private readonly LabPatientResultContentReader _contentReader;
        private readonly LabPatientResultPdfRenderer _renderer;
        private readonly LabPatientResultFileStore _fileStore;
        private readonly HospitalSiteProfileQueryService _hospitalSites;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IConfiguration _configuration;
        private readonly LoggerService _loggerService;

        public LabPatientResultDocumentService(
            ApplicationDbContext dbContext,
            LabPatientResultContentReader contentReader,
            LabPatientResultPdfRenderer renderer,
            LabPatientResultFileStore fileStore,
            HospitalSiteProfileQueryService hospitalSites,
            IHttpContextAccessor httpContextAccessor,
            IConfiguration configuration,
            LoggerService loggerService)
        {
            _dbContext = dbContext;
            _contentReader = contentReader;
            _renderer = renderer;
            _fileStore = fileStore;
            _hospitalSites = hospitalSites;
            _httpContextAccessor = httpContextAccessor;
            _configuration = configuration;
            _loggerService = loggerService;
        }

        // =================================================================
        // Preview — BE-LAB-105
        // =================================================================

        /// <summary>
        /// <i>Preview</i> satu order (<c>LAB-DEC-287</c>, <c>AC-358</c>, <c>VAL-180</c>): hanya hasil
        /// dirilis, bertanda air, tanpa QR, tanpa nomor dokumen; dikunci dari pengeditan tanpa sandi.
        ///
        /// <para>
        /// <b>Tidak melewati gerbang penyerahan</b> — dapat dibuka sebelum order Selesai maupun sebelum
        /// disiplin diaktifkan. <b>Tidak disimpan</b> dan bukan versi (34.9). Tidak menulis apa pun.
        /// </para>
        ///
        /// Urutan penolakan: order tidak ada → <c>404</c>; disiplin Patologi Anatomi atau kosong →
        /// <c>409</c> <c>DisciplineNotSupported</c> (fail-closed, sama dengan gerbang 34.4 urutan 1);
        /// nol pemeriksaan dirilis → <c>409</c> <c>NothingReleased</c>.
        /// </summary>
        public async Task<LabPatientResultFile> GetPreviewAsync(
            Guid labOrderId,
            CancellationToken cancellationToken = default)
        {
            var order = await _dbContext.LabOrders
                .AsNoTracking()
                .Where(x => x.Id == labOrderId && !x.IsDelete)
                .Select(x => new { x.Discipline })
                .FirstOrDefaultAsync(cancellationToken)
                ?? throw new KeyNotFoundException("Pesanan laboratorium tidak ditemukan.");

            EnsureDisciplineSupported(order.Discipline);

            var content = await _contentReader.ReadAsync(labOrderId, cancellationToken);

            if (content.ReleasedCount == 0)
            {
                throw new LabPatientResultConflictException(
                    NothingReleasedCode, "Belum ada hasil yang dirilis pada order ini.");
            }

            var pdf = _renderer.LockForEditing(_renderer.RenderPreview(content));

            return new LabPatientResultFile(pdf, $"Preview-{FileNameStem(content.LabReportNumber, content.OrderNumber)}.pdf");
        }

        /// <summary>
        /// Gerbang 34.4 urutan 1 — disiplin kosong (pesanan lama) atau tidak dikenal tidak ditebak.
        /// Patologi Anatomi dilayani sejak S4e (<c>LAB-DEC-323</c>). Pesan sama dengan <see cref="LabPatientDeliveryGate"/>.
        /// </summary>
        internal static void EnsureDisciplineSupported(LabDiscipline? discipline)
        {
            var verdict = LabPatientDeliveryGate.Evaluate(new LabPatientDeliverySnapshot(
                Guid.Empty, discipline, LabOrderStatus.Completed, Guid.Empty, 1, true, false, null, null));

            if (verdict.BlockReasonCode == LabPatientDeliveryGate.DisciplineNotSupported)
            {
                throw new LabPatientResultConflictException(verdict.BlockReasonCode, verdict.BlockReason!);
            }
        }

        // =================================================================
        // Terbit versi 1 — BE-LAB-106 (34.1; LAB-STATE-v1 r13 15.2)
        // =================================================================

        /// <summary>
        /// Dipanggil <c>LabOrderService.CompleteAsync</c> <b>sesudah</b> commit penyelesaian. Tidak pernah
        /// melempar: kegagalan dicatat dan tidak mengubah respons <c>complete</c> (<c>LAB-DEC-183</c>
        /// butir 5). <c>true</c> bila sesudahnya versi berlaku ada.
        /// </summary>
        public async Task<bool> TryIssueFirstVersionAsync(Guid labOrderId, CancellationToken cancellationToken = default)
        {
            var issued = await EnsureIssuedAsync(labOrderId, cancellationToken);

            if (!issued && !IsVerificationBaseUrlConfigured())
            {
                // Bukan galat: alamat verifikasi wajib ada sebelum QR pertama beredar (34.10 no. 12).
                // Versi terbit pada pembacaan pertama sesudah alamat dikonfigurasi.
                await _loggerService.WarningAsync(
                    LogCategory,
                    "LabPatientResult.Issue",
                    $"Dokumen hasil order {labOrderId} belum diterbitkan: alamat verifikasi QR belum dikonfigurasi.");
            }

            return issued;
        }

        /// <summary>
        /// Menerbitkan versi 1 bila order PK/Mikrobiologi sudah <i>Selesai</i> dan belum punya versi
        /// berlaku — <b>idempoten</b>: dua panggilan, atau dua permintaan bersamaan, menghasilkan satu
        /// dokumen dan satu versi (index unik tersaring <c>LabOrderId</c> dan <c>(DocumentId,
        /// VersionNumber)</c>). Tidak pernah melempar selain pembatalan; <c>true</c> bila sesudahnya versi
        /// berlaku ada.
        /// </summary>
        public async Task<bool> EnsureIssuedAsync(Guid labOrderId, CancellationToken cancellationToken = default)
        {
            var order = await _dbContext.LabOrders
                .AsNoTracking()
                .Where(x => x.Id == labOrderId && !x.IsDelete)
                .Select(x => new
                {
                    x.OrderNumber,
                    x.LabReportNumber,
                    x.Discipline,
                    x.OrderStatus,
                    HasDocument = _dbContext.LabPatientResultDocuments.Any(d => d.LabOrderId == x.Id && !d.IsDelete)
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (order is null ||
                order.OrderStatus != LabOrderStatus.Completed ||
                order.Discipline is not (LabDiscipline.ClinicalPathology
                    or LabDiscipline.Microbiology
                    or LabDiscipline.AnatomicalPathology))
            {
                return false;
            }

            if (order.HasDocument)
            {
                return await HasCurrentVersionAsync(labOrderId, cancellationToken);
            }

            var baseUrl = _configuration[LabPatientDeliverySettingService.VerificationBaseUrlKey]?.Trim().TrimEnd('/');

            if (string.IsNullOrEmpty(baseUrl))
            {
                return false;
            }

            LabPatientResultStoredFile? stored = null;
            LabPatientResultDocument? document = null;
            LabPatientResultVersion? version = null;

            try
            {
                var content = await _contentReader.ReadAsync(labOrderId, cancellationToken);

                if (content.ReleasedCount == 0)
                {
                    throw new InvalidOperationException("Order Selesai tanpa hasil dirilis; dokumen tidak diterbitkan.");
                }

                const int versionNumber = 1;
                var issuedAt = DateTime.UtcNow;
                var token = NewVerificationToken();
                var documentNumber = $"{FileNameStem(order.LabReportNumber, order.OrderNumber)}-V{versionNumber}";

                var pdf = _renderer.LockForEditing(_renderer.RenderFinal(
                    content,
                    new LabPatientResultRenderVersion(documentNumber, versionNumber, issuedAt, $"{baseUrl}/{token}")));

                stored = await _fileStore.SaveAsync(pdf, issuedAt, cancellationToken);

                // Satu SaveChanges = satu transaksi: dokumen + versi. Terbit adalah tindakan sistem —
                // tidak ada kolom pelaku (34.6, peringatan 13.7).
                document = new LabPatientResultDocument
                {
                    LabOrderId = labOrderId,
                    Discipline = order.Discipline.Value,
                    CurrentVersionNumber = versionNumber,
                    CreateDateTime = issuedAt
                };

                version = new LabPatientResultVersion
                {
                    DocumentId = document.Id,
                    VersionNumber = versionNumber,
                    DocumentNumber = documentNumber,
                    Status = LabPatientResultVersionStatus.Current,
                    IssuedAt = issuedAt,
                    VerificationToken = token,
                    StoragePath = stored.RelativePath,
                    FileSha256 = stored.Sha256,
                    FileSizeBytes = stored.SizeBytes,
                    CreateDateTime = issuedAt
                };

                _dbContext.LabPatientResultDocuments.Add(document);
                _dbContext.LabPatientResultVersions.Add(version);
                await _dbContext.SaveChangesAsync(cancellationToken);

                // Token tidak pernah dicatat (34.11).
                await _loggerService.InfoAsync(
                    LogCategory,
                    "LabPatientResult.Issue",
                    $"Dokumen hasil order {order.OrderNumber} versi {versionNumber} terbit ({documentNumber}).");

                return true;
            }
            catch (OperationCanceledException)
            {
                Rollback(stored, document, version);
                throw;
            }
            catch (Exception ex)
            {
                Rollback(stored, document, version);

                // Permintaan lain yang bersamaan sudah menerbitkan — bentrok index unik, bukan kegagalan.
                if (ex is DbUpdateException && await HasCurrentVersionAsync(labOrderId, cancellationToken))
                {
                    return true;
                }

                await _loggerService.ErrorAsync(
                    LogCategory,
                    "LabPatientResult.Issue",
                    $"Dokumen hasil order {order.OrderNumber} gagal diterbitkan: {ex.GetType().Name}.",
                    ex);

                return false;
            }
        }

        private void Rollback(
            LabPatientResultStoredFile? stored,
            LabPatientResultDocument? document,
            LabPatientResultVersion? version)
        {
            if (stored is not null)
            {
                _fileStore.Delete(stored.RelativePath);
            }

            // Lepas baris yang gagal dari pelacak, supaya simpan berikutnya pada permintaan yang sama
            // tidak mencoba menyisipkannya lagi.
            if (version is not null) _dbContext.Entry(version).State = EntityState.Detached;
            if (document is not null) _dbContext.Entry(document).State = EntityState.Detached;
        }

        private Task<bool> HasCurrentVersionAsync(Guid labOrderId, CancellationToken cancellationToken) =>
            _dbContext.LabPatientResultVersions
                .AsNoTracking()
                .AnyAsync(v => !v.IsDelete &&
                               v.Status == LabPatientResultVersionStatus.Current &&
                               !v.Document!.IsDelete &&
                               v.Document.LabOrderId == labOrderId,
                    cancellationToken);

        /// <summary>Token verifikasi: 32 byte acak, base64url tanpa padding (<c>INV-79</c>) — 43 karakter.</summary>
        internal static string NewVerificationToken() =>
            Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))
                .TrimEnd('=')
                .Replace('+', '-')
                .Replace('/', '_');

        private bool IsVerificationBaseUrlConfigured() =>
            !string.IsNullOrWhiteSpace(_configuration[LabPatientDeliverySettingService.VerificationBaseUrlKey]);

        // =================================================================
        // Ringkasan — BE-LAB-106 (r51 46.2)
        // =================================================================

        /// <summary>
        /// Ringkasan dokumen satu order: versi, gerbang, angka Terkirim, <i>Perlu kirim ulang</i>,
        /// riwayat kirim dan persetujuan. Menerbitkan versi 1 bila order Selesai dan belum ada.
        /// Selalu <c>200</c> bagi order yang ada — gerbang tertutup dinyatakan di respons. Token tidak
        /// pernah dikirim.
        /// </summary>
        public async Task<LabPatientResultSummaryResponse> GetSummaryAsync(
            Guid labOrderId,
            CancellationToken cancellationToken = default)
        {
            await EnsureOrderExistsAsync(labOrderId, cancellationToken);
            await EnsureIssuedAsync(labOrderId, cancellationToken);

            var snapshot = (await LabPatientDeliverySnapshotReader.ReadAsync(_dbContext, [labOrderId], cancellationToken))[labOrderId];
            var verdict = LabPatientDeliveryGate.Evaluate(snapshot);

            var versions = await _dbContext.LabPatientResultVersions
                .AsNoTracking()
                .Where(v => !v.IsDelete && !v.Document!.IsDelete && v.Document.LabOrderId == labOrderId)
                .OrderByDescending(v => v.VersionNumber)
                .Select(v => new LabPatientResultVersionResponse
                {
                    VersionNumber = v.VersionNumber,
                    DocumentNumber = v.DocumentNumber,
                    Status = v.Status.ToString(),
                    IssuedAt = v.IssuedAt,
                    SupersededAt = v.SupersededAt
                })
                .ToListAsync(cancellationToken);

            var deliveries = await _dbContext.LabPatientResultDeliveries
                .AsNoTracking()
                .Where(d => !d.IsDelete && !d.Document!.IsDelete && d.Document.LabOrderId == labOrderId)
                .OrderByDescending(d => d.RecordedAt)
                .Select(d => new
                {
                    d.Id,
                    d.ResultVersion!.VersionNumber,
                    d.Channel,
                    d.Outcome,
                    d.FailureReason,
                    d.FailureNote,
                    d.DestinationSnapshot,
                    RecordedByName = _dbContext.Users
                        .Where(u => u.Id == d.RecordedByUserId)
                        .Select(u => u.DisplayName ?? u.UserName ?? u.Email ?? u.UserCode)
                        .FirstOrDefault(),
                    d.RecordedAt
                })
                .ToListAsync(cancellationToken);

            var approvals = await _dbContext.LabPatientResultApprovals
                .AsNoTracking()
                .Where(a => !a.IsDelete && !a.ResultVersion!.Document!.IsDelete && a.ResultVersion.Document.LabOrderId == labOrderId)
                .OrderByDescending(a => a.DecidedAt)
                .Select(a => new LabPatientResultApprovalResponse
                {
                    Id = a.Id,
                    VersionNumber = a.ResultVersion!.VersionNumber,
                    Decision = a.Decision.ToString(),
                    Reason = a.Reason,
                    DecidedByName = _dbContext.Users
                        .Where(u => u.Id == a.DecidedByUserId)
                        .Select(u => u.DisplayName ?? u.UserName ?? u.Email ?? u.UserCode)
                        .FirstOrDefault(),
                    DecidedAt = a.DecidedAt
                })
                .ToListAsync(cancellationToken);

            // 34.10 no. 10 — nomor pasien kini, ternormalkan lalu tersamar bagi setiap pembaca hasil.
            var contact = await ReadPatientContactAsync(labOrderId, cancellationToken);

            return new LabPatientResultSummaryResponse
            {
                LabOrderId = labOrderId,
                Discipline = snapshot.Discipline?.ToString(),
                CurrentVersion = versions.FirstOrDefault(v => v.Status == nameof(LabPatientResultVersionStatus.Current)),
                Versions = versions,
                Gate = new LabPatientDeliveryGateResponse
                {
                    CanDeliver = verdict.CanDeliver,
                    BlockReasonCode = verdict.BlockReasonCode,
                    BlockReason = verdict.BlockReason
                },
                RequiresSensitiveApproval = snapshot.HasSensitiveProcedure,
                // LAB-STATE-v1 r13 15.3 — turunan dari catatan, satu rumus dengan daftar pantau
                // (LabPatientDeliverySnapshotReader), bukan kolom.
                SentCount = snapshot.SentCount,
                NeedsResend = snapshot.NeedsResend,
                // Kosong/tidak sah → null (LAB-DEC-292), tidak ditebak.
                DestinationMasked = MaskPhone(LabWhatsAppNumberNormalizer.Normalize(contact.WhatsAppNumber)),
                Deliveries = deliveries.Select(d => new LabPatientResultDeliveryResponse
                {
                    Id = d.Id,
                    VersionNumber = d.VersionNumber,
                    Channel = d.Channel.ToString(),
                    Outcome = d.Outcome.ToString(),
                    FailureReason = d.FailureReason?.ToString(),
                    FailureNote = d.FailureNote,
                    DestinationMasked = MaskPhone(d.DestinationSnapshot),
                    RecordedByName = d.RecordedByName,
                    RecordedAt = d.RecordedAt
                }).ToList(),
                Approvals = approvals
            };
        }

        /// <summary>
        /// Nomor tersamar bagi setiap pembaca (34.10 no. 10): empat angka awal, <c>****</c>, empat
        /// angka akhir — <c>6281234567890</c> → <c>6281****7890</c>. Nomor terlalu pendek disamarkan seluruhnya.
        /// </summary>
        internal static string? MaskPhone(string? normalized)
        {
            if (string.IsNullOrWhiteSpace(normalized)) return null;

            var nomor = normalized.Trim();
            return nomor.Length < 9 ? "****" : $"{nomor[..4]}****{nomor[^4..]}";
        }

        // =================================================================
        // Berkas versi — cetak dan unduh — BE-LAB-106 (r51 46.2; LAB-DEC-185; 34.10 no. 5)
        // =================================================================

        /// <summary>
        /// PDF versi dari arsip — tanpa sandi, dikunci dari pengeditan — untuk cetak atau unduh. Tidak
        /// dibangkitkan ulang. Dicatat: pelaku (oleh pencatat), nomor order, versi, tujuan — tanpa data
        /// pasien dan tanpa token.
        ///
        /// <para>
        /// Urutan: order tidak ada <c>404</c> → <c>purpose</c> <c>422</c> → terbit bila perlu → gerbang
        /// urutan 1–3 <c>409</c> → versi tidak ada <c>404</c> → versi bukan berlaku <c>409</c>
        /// <c>VersionSuperseded</c> (<c>VAL-170</c>) → gerbang urutan 4–5 <c>409</c> (<c>VAL-167</c>).
        /// </para>
        /// </summary>
        public async Task<LabPatientResultFile> GetVersionFileAsync(
            Guid labOrderId,
            int versionNumber,
            string? purpose,
            CancellationToken cancellationToken = default)
        {
            var orderNumber = await EnsureOrderExistsAsync(labOrderId, cancellationToken);

            var tujuan = purpose?.Trim().ToLowerInvariant() switch
            {
                "print" => LabPatientResultFilePurpose.Print,
                "download" => LabPatientResultFilePurpose.Download,
                _ => throw new LabPatientResultValidationException("Pilih tujuan berkas: print atau download.")
            };

            var version = await ResolveDeliverableVersionAsync(labOrderId, versionNumber, cancellationToken);
            var content = await ReadArchiveAsync(orderNumber, version, "LabPatientResult.Print", cancellationToken);

            // LAB-DEC-185 — isi di teks pesan (LoggerService mengabaikan payload); pelaku diisi pencatat.
            var aksi = tujuan == LabPatientResultFilePurpose.Print ? "dicetak" : "diunduh";
            await _loggerService.AuditAsync(
                LogCategory,
                tujuan == LabPatientResultFilePurpose.Print ? "LabPatientResult.Print" : "LabPatientResult.Download",
                $"Dokumen hasil order {orderNumber} versi {version.VersionNumber} {aksi}.");

            return new LabPatientResultFile(
                content,
                $"{FileNameStem(version.DocumentNumber, version.DocumentNumber)}.pdf",
                Inline: tujuan == LabPatientResultFilePurpose.Print);
        }

        // =================================================================
        // WhatsApp manual — BE-LAB-41 (r51 46.2; 34.4 penjaga 6–8; LAB-DEC-282, 290, 292)
        // =================================================================

        /// <summary>
        /// Bahan membuka WhatsApp: nomor ternormalkan dari data induk, teks pesan tanpa nama pasien dan
        /// tanpa hasil (34.10 no. 9), versi berlaku, nama berkas. Tidak menulis catatan; tidak dicatat
        /// (PERM 21.3 — yang dicatat berkasnya).
        ///
        /// Urutan: order tidak ada <c>404</c> → terbit bila perlu → gerbang 1–5 <c>409</c>
        /// (<c>VAL-167</c>) → nomor kosong/tidak sah <c>409</c> (<c>VAL-168</c>) → tanggal lahir kosong
        /// <c>409</c> (<c>VAL-169</c>).
        /// </summary>
        public async Task<LabPatientResultWhatsAppPreparationResponse> GetWhatsAppPreparationAsync(
            Guid labOrderId,
            CancellationToken cancellationToken = default)
        {
            await EnsureOrderExistsAsync(labOrderId, cancellationToken);
            await EnsureIssuedAsync(labOrderId, cancellationToken);

            var snapshot = (await LabPatientDeliverySnapshotReader.ReadAsync(_dbContext, [labOrderId], cancellationToken))[labOrderId];
            var verdict = LabPatientDeliveryGate.Evaluate(snapshot);

            if (!verdict.CanDeliver)
            {
                throw new LabPatientResultConflictException(verdict.BlockReasonCode!, verdict.BlockReason!);
            }

            var (destination, _) = await RequirePatientContactAsync(labOrderId, cancellationToken);

            var documentNumber = await _dbContext.LabPatientResultVersions
                .AsNoTracking()
                .Where(v => v.Id == snapshot.CurrentVersionId)
                .Select(v => v.DocumentNumber)
                .FirstAsync(cancellationToken);

            return new LabPatientResultWhatsAppPreparationResponse
            {
                VersionNumber = snapshot.CurrentVersionNumber!.Value,
                Destination = destination,
                MessageText = BuildWhatsAppMessage(await ReadHospitalNameAsync(cancellationToken), documentNumber),
                FileName = $"{FileNameStem(documentNumber, documentNumber)}.pdf"
            };
        }

        /// <summary>
        /// Teks pesan 34.10 no. 9. Tanpa nama pasien (nomor bisa ternyata milik orang lain), tanpa hasil,
        /// dan tanpa tanggal lahir — hanya petunjuk bentuk sandinya. Nama rumah sakit dari profil situs
        /// utama; bila tidak tersedia, bagian itu dilewati, tidak ditebak.
        /// </summary>
        internal static string BuildWhatsAppMessage(string? hospitalName, string documentNumber)
        {
            var laboratorium = string.IsNullOrWhiteSpace(hospitalName)
                ? "Laboratorium"
                : $"Laboratorium {hospitalName.Trim()}";

            return $"Yth. Pasien, berikut hasil pemeriksaan {laboratorium} nomor {documentNumber}. " +
                   "Berkas dilindungi sandi: tanggal lahir pasien 8 angka (HHBBTTTT).";
        }

        /// <summary>
        /// Salinan PDF versi untuk dikirim lewat WhatsApp: dibangkitkan dari <b>arsip</b> saat diminta (isi,
        /// nomor, dan versi sama), dikunci sandi pembuka tanggal lahir <c>HHBBTTTT</c> dan dari pengeditan
        /// (<c>LAB-DEC-290</c>). <b>Tidak disimpan.</b> Sandi tidak dikirim ke layar dan tidak dicatat.
        ///
        /// Urutan: <see cref="GetVersionFileAsync"/> tanpa <c>purpose</c>, lalu <c>VAL-168</c> → <c>VAL-169</c>.
        /// </summary>
        public async Task<LabPatientResultFile> GetWhatsAppFileAsync(
            Guid labOrderId,
            int versionNumber,
            CancellationToken cancellationToken = default)
        {
            var orderNumber = await EnsureOrderExistsAsync(labOrderId, cancellationToken);
            var version = await ResolveDeliverableVersionAsync(labOrderId, versionNumber, cancellationToken);
            var (_, birthDate) = await RequirePatientContactAsync(labOrderId, cancellationToken);

            var archive = await ReadArchiveAsync(orderNumber, version, "LabPatientResult.WhatsAppFile", cancellationToken);
            var copy = _renderer.LockForEditing(archive, birthDate.ToString("ddMMyyyy", CultureInfo.InvariantCulture));

            // Tanpa nomor tujuan dan tanpa sandi (PERM 21.3, 34.11).
            await _loggerService.AuditAsync(
                LogCategory,
                "LabPatientResult.WhatsAppFile",
                $"Salinan WhatsApp dokumen hasil order {orderNumber} versi {version.VersionNumber} disiapkan.");

            return new LabPatientResultFile(
                copy,
                $"{FileNameStem(version.DocumentNumber, version.DocumentNumber)}.pdf",
                Inline: false);
        }

        // =================================================================
        // Catat kirim — BE-LAB-41 (r51 46.2; VAL 25.1 urutan catat kirim)
        // =================================================================

        /// <summary>
        /// Mencatat hasil satu upaya kirim manual: <i>Terkirim</i> atau <i>Gagal</i> beralasan
        /// (<c>LAB-DEC-283</c>). Satu sisipan; catatan tidak pernah diubah (<c>INV-75</c>). Nomor tujuan
        /// disalin sebagai snapshot ternormalkan (<c>LAB-DEC-282</c>, <c>292</c>). Tanpa batas jumlah
        /// (<c>LAB-DEC-281</c>).
        ///
        /// <para>
        /// Urutan (<c>LAB-VAL-v1</c> <c>r23</c> 25.1): order tidak ada <c>404</c> → isian <c>VAL-171</c>/
        /// <c>VAL-172</c> <c>422</c> → id ganda <c>VAL-172</c> (isi sama → catatan lama, <c>Created =
        /// false</c>; isi beda → <c>409</c>) → versi/gerbang sama dengan <see cref="GetVersionFileAsync"/>
        /// (<c>VAL-167</c>, <c>VAL-170</c>) → <c>VAL-168</c> → <c>VAL-169</c>. Id ganda dinilai sebelum
        /// gerbang supaya kiriman ulang atas catatan sah tetap <c>200</c> walau gerbang tertutup sesudahnya.
        /// </para>
        /// </summary>
        public async Task<LabPatientResultDeliveryRecordResult> RecordDeliveryAsync(
            Guid labOrderId,
            RecordLabPatientResultDeliveryRequest request,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            var orderNumber = await EnsureOrderExistsAsync(labOrderId, cancellationToken);
            var isian = ParseDeliveryRequest(request);

            var ganda = await FindDuplicateAsync(labOrderId, isian, cancellationToken);
            if (ganda is not null)
            {
                return new LabPatientResultDeliveryRecordResult(await ReadDeliveryAsync(ganda.Value, cancellationToken), Created: false);
            }

            var version = await ResolveDeliverableVersionAsync(labOrderId, isian.VersionNumber, cancellationToken);
            var (destination, _) = await RequirePatientContactAsync(labOrderId, cancellationToken);
            var actorUserId = RequireCurrentUserId();
            var now = DateTime.UtcNow;

            var delivery = new LabPatientResultDelivery
            {
                DocumentId = version.DocumentId,
                VersionId = version.VersionId,
                Channel = LabPatientResultDeliveryChannel.WhatsAppManual,
                Outcome = isian.Outcome,
                FailureReason = isian.FailureReason,
                FailureNote = isian.FailureNote,
                DestinationSnapshot = destination,
                RecordedByUserId = actorUserId,
                RecordedAt = now,
                ClientRequestId = isian.ClientRequestId,
                CreateDateTime = now,
                CreateBy = actorUserId
            };

            _dbContext.LabPatientResultDeliveries.Add(delivery);

            try
            {
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException)
            {
                // Dua klik bersamaan dengan id sama: index unik tersaring ClientRequestId menolak yang
                // kalah — nilai ulang seperti kiriman ulang biasa.
                _dbContext.Entry(delivery).State = EntityState.Detached;

                var pemenang = await FindDuplicateAsync(labOrderId, isian, cancellationToken);
                if (pemenang is null) throw;

                return new LabPatientResultDeliveryRecordResult(await ReadDeliveryAsync(pemenang.Value, cancellationToken), Created: false);
            }

            // Isi di teks pesan; tanpa nomor tujuan dan tanpa keterangan (34.11, PERM 21.3).
            var hasil = isian.Outcome == LabPatientResultDeliveryOutcome.Sent
                ? "Terkirim"
                : $"Gagal ({isian.FailureReason})";
            await _loggerService.AuditAsync(
                LogCategory,
                "LabPatientResult.Delivery",
                $"Pengiriman hasil {orderNumber} versi {version.VersionNumber} dicatat {hasil} oleh pengguna {actorUserId}.");

            return new LabPatientResultDeliveryRecordResult(await ReadDeliveryAsync(delivery.Id, cancellationToken), Created: true);
        }

        private sealed record DeliveryInput(
            int VersionNumber,
            LabPatientResultDeliveryOutcome Outcome,
            LabPatientResultDeliveryFailureReason? FailureReason,
            string? FailureNote,
            Guid ClientRequestId);

        /// <summary><c>VAL-171</c> lalu <c>VAL-172</c> (isian) — seluruhnya <c>422</c>, sebelum basis data dibaca.</summary>
        private static DeliveryInput ParseDeliveryRequest(RecordLabPatientResultDeliveryRequest request)
        {
            var outcome = request.Outcome?.Trim().ToLowerInvariant() switch
            {
                "sent" => LabPatientResultDeliveryOutcome.Sent,
                "failed" => LabPatientResultDeliveryOutcome.Failed,
                _ => throw new LabPatientResultValidationException("Pilih hasil pengiriman: Terkirim atau Gagal.")
            };

            var reasonText = string.IsNullOrWhiteSpace(request.FailureReason) ? null : request.FailureReason.Trim();
            var note = string.IsNullOrWhiteSpace(request.FailureNote) ? null : request.FailureNote.Trim();

            LabPatientResultDeliveryFailureReason? reason = null;

            if (outcome == LabPatientResultDeliveryOutcome.Sent)
            {
                if (reasonText is not null || note is not null)
                {
                    throw new LabPatientResultValidationException("Pengiriman berhasil tidak memerlukan alasan gagal.");
                }
            }
            else
            {
                reason = reasonText?.ToLowerInvariant() switch
                {
                    "notregisteredonwhatsapp" => LabPatientResultDeliveryFailureReason.NotRegisteredOnWhatsApp,
                    "patientrefused" => LabPatientResultDeliveryFailureReason.PatientRefused,
                    "other" => LabPatientResultDeliveryFailureReason.Other,
                    _ => throw new LabPatientResultValidationException("Pilih alasan pengiriman gagal.")
                };

                if (reason == LabPatientResultDeliveryFailureReason.Other && note is null)
                {
                    throw new LabPatientResultValidationException("Tuliskan keterangan untuk alasan Lainnya.");
                }
            }

            if (note is not null && note.Length > FailureNoteMaxLength)
            {
                throw new LabPatientResultValidationException($"Keterangan maksimal {FailureNoteMaxLength} karakter.");
            }

            if (request.ClientRequestId == Guid.Empty)
            {
                throw new LabPatientResultValidationException("Permintaan tidak memiliki penanda unik.");
            }

            return new DeliveryInput(request.VersionNumber, outcome, reason, note, request.ClientRequestId);
        }

        /// <summary>
        /// <c>VAL-172</c>: id yang sudah tercatat. Isi sama (order, versi, hasil, alasan, keterangan) →
        /// id catatan lama; isi beda → <c>409</c> <c>DuplicateRequest</c>; belum tercatat → <c>null</c>.
        /// </summary>
        private async Task<Guid?> FindDuplicateAsync(Guid labOrderId, DeliveryInput isian, CancellationToken cancellationToken)
        {
            var lama = await _dbContext.LabPatientResultDeliveries
                .AsNoTracking()
                .Where(d => !d.IsDelete && d.ClientRequestId == isian.ClientRequestId)
                .Select(d => new
                {
                    d.Id,
                    d.Document!.LabOrderId,
                    d.ResultVersion!.VersionNumber,
                    d.Outcome,
                    d.FailureReason,
                    d.FailureNote
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (lama is null) return null;

            var sama = lama.LabOrderId == labOrderId &&
                       lama.VersionNumber == isian.VersionNumber &&
                       lama.Outcome == isian.Outcome &&
                       lama.FailureReason == isian.FailureReason &&
                       string.Equals(lama.FailureNote, isian.FailureNote, StringComparison.Ordinal);

            return sama
                ? lama.Id
                : throw new LabPatientResultConflictException(
                    DuplicateRequestCode, "Permintaan ini sudah tercatat dengan isi berbeda. Muat ulang lalu coba lagi.");
        }

        private async Task<LabPatientResultDeliveryResponse> ReadDeliveryAsync(Guid deliveryId, CancellationToken cancellationToken)
        {
            var d = await _dbContext.LabPatientResultDeliveries
                .AsNoTracking()
                .Where(x => x.Id == deliveryId)
                .Select(x => new
                {
                    x.Id,
                    x.ResultVersion!.VersionNumber,
                    x.Channel,
                    x.Outcome,
                    x.FailureReason,
                    x.FailureNote,
                    x.DestinationSnapshot,
                    RecordedByName = _dbContext.Users
                        .Where(u => u.Id == x.RecordedByUserId)
                        .Select(u => u.DisplayName ?? u.UserName ?? u.Email ?? u.UserCode)
                        .FirstOrDefault(),
                    x.RecordedAt
                })
                .FirstAsync(cancellationToken);

            return new LabPatientResultDeliveryResponse
            {
                Id = d.Id,
                VersionNumber = d.VersionNumber,
                Channel = d.Channel.ToString(),
                Outcome = d.Outcome.ToString(),
                FailureReason = d.FailureReason?.ToString(),
                FailureNote = d.FailureNote,
                // Snapshot tersamar bagi setiap pembaca (34.10 no. 10).
                DestinationMasked = MaskPhone(d.DestinationSnapshot),
                RecordedByName = d.RecordedByName,
                RecordedAt = d.RecordedAt
            };
        }

        // =================================================================
        // Persetujuan kedua — BE-LAB-107 (r51 46.2; VAL-173..177; STATE r13 15.2)
        // =================================================================

        /// <summary>
        /// Keputusan penyetuju kedua atas <b>satu versi</b> order yang memuat pemeriksaan sensitif
        /// (<c>LAB-DEC-182</c>, <c>294</c>, <c>297</c>). Satu sisipan; keputusan tidak pernah diubah
        /// (<c>INV-74</c>) — gerbang membaca keputusan <b>terbaru</b> versi berlaku. Penolakan tidak final:
        /// dapat disusul persetujuan; persetujuan final (<c>VAL-177</c>, 34.10 no. 11).
        ///
        /// <para>
        /// Urutan: order tidak ada <c>404</c> → isian <c>VAL-175</c> <c>422</c> → terbit bila perlu →
        /// gerbang 1–3 <c>409</c> (<c>VAL-176</c>) → versi tidak ada <c>404</c> → versi digantikan
        /// <c>409</c> (<c>VAL-170</c>) → tanpa pemeriksaan sensitif <c>409</c> (<c>VAL-173</c>) → penyetuju
        /// adalah perilis salah satu pemeriksaan order <c>409</c> (<c>VAL-174</c>) → sudah disetujui
        /// <c>409</c> (<c>VAL-177</c>). Aktivasi disiplin <b>tidak</b> disyaratkan — persetujuan boleh
        /// mendahului aktivasi.
        /// </para>
        /// </summary>
        public async Task<LabPatientResultApprovalResponse> DecideApprovalAsync(
            Guid labOrderId,
            int versionNumber,
            DecideLabPatientResultApprovalRequest request,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            var orderNumber = await EnsureOrderExistsAsync(labOrderId, cancellationToken);

            var decision = request.Decision?.Trim().ToLowerInvariant() switch
            {
                "approved" => LabPatientResultApprovalDecision.Approved,
                "rejected" => LabPatientResultApprovalDecision.Rejected,
                _ => throw new LabPatientResultValidationException("Pilih keputusan: Setujui atau Tolak.")
            };

            var reason = string.IsNullOrWhiteSpace(request.Reason) ? null : request.Reason.Trim();

            if (decision == LabPatientResultApprovalDecision.Rejected && reason is null)
            {
                throw new LabPatientResultValidationException("Tuliskan alasan penolakan.");
            }

            if (reason is not null && reason.Length > ApprovalReasonMaxLength)
            {
                throw new LabPatientResultValidationException($"Alasan maksimal {ApprovalReasonMaxLength} karakter.");
            }

            var (version, snapshot, _) = await ResolveCurrentVersionAsync(labOrderId, versionNumber, cancellationToken);

            if (!snapshot.HasSensitiveProcedure)
            {
                throw new LabPatientResultConflictException(
                    ApprovalNotRequiredCode, "Order ini tidak memuat pemeriksaan sensitif; persetujuan tidak diperlukan.");
            }

            var actorUserId = RequireCurrentUserId();

            // LAB-DEC-297 — perilis pemeriksaan MANA PUN pada order, bukan hanya pemeriksaan sensitif
            // (jebakan 6aw.5). Pemeriksaan batal ikut diperiksa: fail-closed.
            var isReleaser = await _dbContext.LabExaminations
                .AsNoTracking()
                .AnyAsync(e => e.LabOrderId == labOrderId && !e.IsDelete && e.ReleasedByUserId == actorUserId, cancellationToken);

            if (isReleaser)
            {
                throw new LabPatientResultConflictException(
                    ApproverIsReleaserCode, "Penyetuju tidak boleh perilis hasil pada order ini.");
            }

            // Keputusan terbaru VERSI ITU (bukan versi lain — persetujuan menempel pada satu versi).
            var latest = await _dbContext.LabPatientResultApprovals
                .AsNoTracking()
                .Where(a => a.VersionId == version.VersionId && !a.IsDelete)
                .OrderByDescending(a => a.DecidedAt)
                .Select(a => (LabPatientResultApprovalDecision?)a.Decision)
                .FirstOrDefaultAsync(cancellationToken);

            if (latest == LabPatientResultApprovalDecision.Approved)
            {
                throw new LabPatientResultConflictException(AlreadyApprovedCode, "Versi ini sudah disetujui.");
            }

            var now = DateTime.UtcNow;
            var approval = new LabPatientResultApproval
            {
                VersionId = version.VersionId,
                Decision = decision,
                Reason = reason,
                DecidedByUserId = actorUserId,
                DecidedAt = now,
                CreateDateTime = now,
                CreateBy = actorUserId
            };

            _dbContext.LabPatientResultApprovals.Add(approval);
            await _dbContext.SaveChangesAsync(cancellationToken);

            // Tanpa alasan (PERM 21.3, 34.11).
            await _loggerService.AuditAsync(
                LogCategory,
                "LabPatientResult.Approve",
                $"Penyerahan hasil {orderNumber} versi {version.VersionNumber} " +
                $"{(decision == LabPatientResultApprovalDecision.Approved ? "disetujui" : "ditolak")} oleh pengguna {actorUserId}.");

            return await _dbContext.LabPatientResultApprovals
                .AsNoTracking()
                .Where(a => a.Id == approval.Id)
                .Select(a => new LabPatientResultApprovalResponse
                {
                    Id = a.Id,
                    VersionNumber = a.ResultVersion!.VersionNumber,
                    Decision = a.Decision.ToString(),
                    Reason = a.Reason,
                    DecidedByName = _dbContext.Users
                        .Where(u => u.Id == a.DecidedByUserId)
                        .Select(u => u.DisplayName ?? u.UserName ?? u.Email ?? u.UserCode)
                        .FirstOrDefault(),
                    DecidedAt = a.DecidedAt
                })
                .FirstAsync(cancellationToken);
        }

        // =================================================================
        // Penolong bersama tindakan penyerahan
        // =================================================================

        /// <summary>Versi yang lolos penjaga tindakan penyerahan atas satu nomor versi.</summary>
        private sealed record DeliverableVersion(
            Guid VersionId,
            Guid DocumentId,
            int VersionNumber,
            string DocumentNumber,
            string StoragePath);

        /// <summary>
        /// Penjaga bersama berkas versi, salinan WhatsApp, dan catat kirim — satu urutan: terbit bila
        /// perlu → gerbang 1–3 <c>409</c> → versi tidak ada <c>404</c> → versi bukan berlaku <c>409</c>
        /// <c>VersionSuperseded</c> (<c>VAL-170</c>) → gerbang 4–5 <c>409</c> (<c>VAL-167</c>).
        /// </summary>
        private async Task<DeliverableVersion> ResolveDeliverableVersionAsync(
            Guid labOrderId,
            int versionNumber,
            CancellationToken cancellationToken)
        {
            var (version, _, verdict) = await ResolveCurrentVersionAsync(labOrderId, versionNumber, cancellationToken);

            if (!verdict.CanDeliver)
            {
                throw new LabPatientResultConflictException(verdict.BlockReasonCode!, verdict.BlockReason!);
            }

            return version;
        }

        /// <summary>
        /// Penjaga versi berlaku tanpa gerbang 4–5: terbit bila perlu → gerbang 1–3 <c>409</c>
        /// (<c>VAL-176</c>) → versi tidak ada <c>404</c> → versi bukan berlaku <c>409</c>
        /// <c>VersionSuperseded</c> (<c>VAL-170</c>). Dipakai tindakan penyerahan (lewat
        /// <see cref="ResolveDeliverableVersionAsync"/>) dan persetujuan — yang justru diberikan selama gerbang
        /// tertutup karena menunggu persetujuan atau disiplin belum diaktifkan.
        /// </summary>
        private async Task<(DeliverableVersion Version, LabPatientDeliverySnapshot Snapshot, LabPatientDeliveryVerdict Verdict)> ResolveCurrentVersionAsync(
            Guid labOrderId,
            int versionNumber,
            CancellationToken cancellationToken)
        {
            await EnsureIssuedAsync(labOrderId, cancellationToken);

            var snapshot = (await LabPatientDeliverySnapshotReader.ReadAsync(_dbContext, [labOrderId], cancellationToken))[labOrderId];
            var verdict = LabPatientDeliveryGate.Evaluate(snapshot);

            if (verdict.BlockReasonCode is LabPatientDeliveryGate.DisciplineNotSupported
                or LabPatientDeliveryGate.OrderNotCompleted
                or LabPatientDeliveryGate.DocumentNotReady)
            {
                throw new LabPatientResultConflictException(verdict.BlockReasonCode, verdict.BlockReason!);
            }

            var version = await _dbContext.LabPatientResultVersions
                .AsNoTracking()
                .Where(v => !v.IsDelete &&
                            v.VersionNumber == versionNumber &&
                            !v.Document!.IsDelete &&
                            v.Document.LabOrderId == labOrderId)
                .Select(v => new { v.Id, v.DocumentId, v.VersionNumber, v.DocumentNumber, v.Status, v.StoragePath })
                .FirstOrDefaultAsync(cancellationToken)
                ?? throw new KeyNotFoundException("Versi dokumen hasil tidak ditemukan.");

            if (version.Status != LabPatientResultVersionStatus.Current)
            {
                throw new LabPatientResultConflictException(
                    VersionSupersededCode,
                    $"Versi {version.VersionNumber} sudah digantikan versi {snapshot.CurrentVersionNumber}. Gunakan versi terbaru.");
            }

            return (
                new DeliverableVersion(version.Id, version.DocumentId, version.VersionNumber, version.DocumentNumber, version.StoragePath),
                snapshot,
                verdict);
        }

        /// <summary>Isi berkas arsip; berkas hilang → galat tercatat, tidak pernah PDF kosong.</summary>
        private async Task<byte[]> ReadArchiveAsync(
            string orderNumber,
            DeliverableVersion version,
            string action,
            CancellationToken cancellationToken)
        {
            try
            {
                return await _fileStore.ReadAsync(version.StoragePath, cancellationToken);
            }
            catch (FileNotFoundException ex)
            {
                await _loggerService.ErrorAsync(
                    LogCategory,
                    action,
                    $"Berkas arsip dokumen hasil order {orderNumber} versi {version.VersionNumber} tidak ditemukan.",
                    ex);
                throw new InvalidOperationException("Berkas dokumen hasil tidak ditemukan di arsip. Hubungi admin.", ex);
            }
        }

        private sealed record PatientContact(string? WhatsAppNumber, DateTime? BirthDate);

        /// <summary>Nomor WhatsApp dan tanggal lahir data induk pasien order, lewat kunjungan (34.2).</summary>
        private async Task<PatientContact> ReadPatientContactAsync(Guid labOrderId, CancellationToken cancellationToken)
        {
            var pasien = await _dbContext.MstPatients
                .AsNoTracking()
                .Where(p => _dbContext.LabOrders.Any(o =>
                    o.Id == labOrderId && o.Encounter != null && o.Encounter!.PatientId == p.Id))
                .Select(p => new { p.WhatsAppNumber, p.BirthDate })
                .FirstOrDefaultAsync(cancellationToken);

            return new PatientContact(pasien?.WhatsAppNumber, pasien?.BirthDate);
        }

        /// <summary>
        /// Penjaga 34.4 urutan 6–8 (<c>VAL-168</c>, <c>VAL-169</c>) — khusus kirim WhatsApp, bukan bagian
        /// gerbang. Nomor gagal dinormalkan diperlakukan sama dengan kosong (<c>LAB-DEC-292</c>).
        /// </summary>
        private async Task<(string Destination, DateTime BirthDate)> RequirePatientContactAsync(
            Guid labOrderId,
            CancellationToken cancellationToken)
        {
            var contact = await ReadPatientContactAsync(labOrderId, cancellationToken);

            if (string.IsNullOrWhiteSpace(contact.WhatsAppNumber))
            {
                throw new LabPatientResultConflictException(
                    PatientPhoneMissingCode, "Nomor WhatsApp pasien belum tercatat — perbarui di data pasien.");
            }

            var destination = LabWhatsAppNumberNormalizer.Normalize(contact.WhatsAppNumber)
                ?? throw new LabPatientResultConflictException(
                    PatientPhoneInvalidCode, "Nomor WhatsApp pasien tidak valid — perbarui di data pasien.");

            if (contact.BirthDate is null)
            {
                throw new LabPatientResultConflictException(
                    PatientBirthDateMissingCode, "Tanggal lahir pasien belum tercatat — perbarui di data pasien.");
            }

            return (destination, contact.BirthDate.Value);
        }

        private async Task<string?> ReadHospitalNameAsync(CancellationToken cancellationToken)
        {
            var profil = await _hospitalSites.GetMainSiteProfileAsync(cancellationToken);
            return profil.IsAvailable ? profil.SiteName : null;
        }

        private Guid RequireCurrentUserId()
        {
            var user = _httpContextAccessor.HttpContext?.User;
            var value = user?.FindFirstValue(ClaimTypes.NameIdentifier) ??
                        user?.FindFirstValue("user_id");

            // Pelaku wajib orang nyata — FK ke pengguna (02-backend-architecture.md 13.7).
            return Guid.TryParse(value, out var userId) && userId != Guid.Empty
                ? userId
                : throw new UnauthorizedAccessException("Pengguna tidak dikenali.");
        }

        private async Task<string> EnsureOrderExistsAsync(Guid labOrderId, CancellationToken cancellationToken) =>
            await _dbContext.LabOrders
                .AsNoTracking()
                .Where(x => x.Id == labOrderId && !x.IsDelete)
                .Select(x => x.OrderNumber)
                .FirstOrDefaultAsync(cancellationToken)
            ?? throw new KeyNotFoundException("Pesanan laboratorium tidak ditemukan.");

        /// <summary>
        /// Dasar nama berkas dan nomor dokumen (34.10 no. 7): nomor cetak, cadangan nomor order. Tanpa
        /// nama pasien (34.11); karakter selain huruf, angka, <c>-</c>, <c>_</c>, <c>.</c> menjadi <c>-</c>.
        /// </summary>
        private static string FileNameStem(string? labReportNumber, string orderNumber)
        {
            var dasar = string.IsNullOrWhiteSpace(labReportNumber) ? orderNumber : labReportNumber.Trim();
            var aman = new string(dasar.Select(c => char.IsLetterOrDigit(c) || c is '-' or '_' or '.' ? c : '-').ToArray());
            return string.IsNullOrWhiteSpace(aman) ? "hasil-laboratorium" : aman;
        }
    }

    /// <summary>Tujuan berkas versi (34.10 no. 5) — satu aksi <c>LabPatientResult : Print</c> untuk keduanya.</summary>
    public enum LabPatientResultFilePurpose
    {
        Print = 1,
        Download = 2
    }

    /// <summary>
    /// Berkas PDF yang dilayani endpoint dokumen hasil pasien. <see cref="Inline"/> = dibuka di peramban
    /// (preview, cetak); <c>false</c> = lampiran unduhan. Bukan kontrak JSON.
    /// </summary>
    public sealed record LabPatientResultFile(byte[] Content, string FileName, bool Inline = true);

    /// <summary>
    /// Hasil catat kirim: <see cref="Created"/> <c>true</c> = baris baru (<c>201</c>); <c>false</c> =
    /// kiriman ulang dengan <c>clientRequestId</c> dan isi sama — catatan lama, nol baris baru (<c>200</c>,
    /// <c>VAL-172</c>).
    /// </summary>
    public sealed record LabPatientResultDeliveryRecordResult(LabPatientResultDeliveryResponse Delivery, bool Created);
}
