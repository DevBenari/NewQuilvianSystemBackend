using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Services;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Operational.Constants;
using QuilvianSystemBackend.Areas.HealthServices.ClinicalManagement.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.ClinicalManagement.Enums;
using QuilvianSystemBackend.Areas.HealthServices.ClinicalManagement.Models;
using QuilvianSystemBackend.Areas.HealthServices.MedicalRecordManagement.Enums;
using QuilvianSystemBackend.Areas.HealthServices.MedicalRecordManagement.Services;
using QuilvianSystemBackend.Areas.HealthServices.OperatingRoomManagement.Models;
using QuilvianSystemBackend.Areas.HealthServices.PharmacyManagement.Enums;
using QuilvianSystemBackend.Areas.HealthServices.PharmacyManagement.Models;
using QuilvianSystemBackend.Areas.HealthServices.PharmacyManagement.Services;
using QuilvianSystemBackend.Areas.HealthServices.RegistrationManagement.Enums;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.HealthServices.ClinicalManagement.Services
{
    public class ConsultationFinalizationService
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly ConsultationValidationService _validationService;
        private readonly PrescriptionAggregateService _prescriptionAggregateService;
        private readonly PrescriptionWorkflowService _prescriptionWorkflowService;
        private readonly ClinicalMilestoneFactProducer _clinicalMilestoneFactProducer;
        private readonly BillingClinicalChargeBridgeService _chargeBridge;
        private readonly ClinicalDocumentIntegrityService _integrityService;
        private readonly PrescriptionStockReservationService _reservationService;

        public ConsultationFinalizationService(
            ApplicationDbContext dbContext,
            ConsultationValidationService validationService,
            PrescriptionAggregateService prescriptionAggregateService,
            PrescriptionWorkflowService prescriptionWorkflowService,
            ClinicalMilestoneFactProducer clinicalMilestoneFactProducer,
            BillingClinicalChargeBridgeService chargeBridge,
            ClinicalDocumentIntegrityService integrityService,
            PrescriptionStockReservationService reservationService)
        {
            _dbContext = dbContext;
            _validationService = validationService;
            _prescriptionAggregateService = prescriptionAggregateService;
            _prescriptionWorkflowService = prescriptionWorkflowService;
            _clinicalMilestoneFactProducer = clinicalMilestoneFactProducer;
            _chargeBridge = chargeBridge;
            _integrityService = integrityService;
            _reservationService = reservationService;
        }

        /// <summary>
        /// Memvalidasi lalu menyelesaikan satu konsultasi dokter beserta resep yang menyertainya.
        /// </summary>
        /// <param name="consultationId">Konsultasi yang diselesaikan.</param>
        /// <param name="request">Isi akhir catatan beserta peringatan yang sudah dikonfirmasi.</param>
        /// <param name="actorUserId">Pengguna yang menekan tombol selesai.</param>
        /// <param name="cancellationToken">Token pembatalan permintaan.</param>
        /// <param name="signatureDeviceInfo">
        /// Perangkat yang dipakai menandatangani, diambil pemanggil dari permintaan HTTP —
        /// `BE-RWI-038`, `RM-DEC-021`. Tidak pernah dari kiriman klien: nilai yang dikirim
        /// klien dapat dipalsukan dan kehilangan makna sebagai bukti.
        /// </param>
        /// <param name="signatureIpAddress">Alamat jaringan penanda tangan.</param>
        public async Task<ConsultationFinalizationOperationResult> FinalizeAsync(
            Guid consultationId,
            FinalizeDoctorConsultationRequest request,
            Guid actorUserId,
            CancellationToken cancellationToken = default,
            string? signatureDeviceInfo = null,
            string? signatureIpAddress = null)
        {
            // RJ-DOC-BE-001, kontrak RJ-DOC-COMPLETION-001@1.0.0 bagian 1.2. Actor selalu berasal
            // dari authentication context, tidak pernah dari payload. Bila klaimnya tidak dapat
            // dibaca, GetCurrentUserId mengembalikan Guid.Empty — dan konsultasi yang selesai
            // tanpa aktor yang dapat ditunjuk bukan audit trail, melainkan lubang audit.
            // Ditolak di boundary finalisasi, bukan disimpan sebagai aktor kosong.
            if (actorUserId == Guid.Empty)
                return ConsultationFinalizationOperationResult.Fail("Aktor penyelesaian konsultasi tidak dapat ditentukan.");

            var now = DateTime.UtcNow;
            await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);

            var consultation = await _dbContext.Set<TrxDoctorConsultation>()
                .Include(x => x.Queue)
                .Include(x => x.Encounter)
                .FirstOrDefaultAsync(x => x.Id == consultationId && !x.IsDelete, cancellationToken);

            if (consultation == null)
                return ConsultationFinalizationOperationResult.Fail("Konsultasi dokter tidak ditemukan.");

            if (request.ExpectedUpdatedAt.HasValue && consultation.UpdateDateTime.HasValue &&
                consultation.UpdateDateTime.Value.ToUniversalTime() != request.ExpectedUpdatedAt.Value.ToUniversalTime())
            {
                return ConsultationFinalizationOperationResult.Conflict("Data konsultasi telah berubah. Muat ulang sebelum menyelesaikan konsultasi.");
            }

            if (consultation.ConsultationStatus is DoctorConsultationStatus.Completed or DoctorConsultationStatus.Cancelled)
                return ConsultationFinalizationOperationResult.Fail("Status konsultasi tidak valid untuk finalisasi.");

            ApplyRequest(consultation, request);
            consultation.UpdateDateTime = now;
            consultation.UpdateBy = actorUserId;
            await _dbContext.SaveChangesAsync(cancellationToken);

            var prescriptions = await _dbContext.Set<PhmPrescription>()
                .Where(x => x.ConsultationId == consultationId && !x.IsDelete && !x.IsCancel && x.IsActive)
                .ToListAsync(cancellationToken);

            foreach (var prescription in prescriptions.Where(x => x.PrescriptionStatus == PrescriptionStatus.Draft))
            {
                await _prescriptionAggregateService.RebuildAsync(prescription.Id, actorUserId, now, cancellationToken);
            }

            var validation = await _validationService.ValidateAsync(consultationId, cancellationToken);
            if (validation.ErrorCount > 0)
            {
                await transaction.RollbackAsync(cancellationToken);
                return ConsultationFinalizationOperationResult.ValidationFailed(validation);
            }

            var acknowledged = new HashSet<string>(request.AcknowledgedWarningKeys ?? new List<string>(), StringComparer.OrdinalIgnoreCase);
            var missingWarnings = validation.Sections.SelectMany(x => x.Issues)
                .Where(x => x.Severity == ConsultationValidationSeverity.Warning && !acknowledged.Contains(x.IssueKey))
                .ToList();

            if (missingWarnings.Count > 0)
            {
                await transaction.RollbackAsync(cancellationToken);
                return ConsultationFinalizationOperationResult.WarningAcknowledgementRequired(validation);
            }

            var finalizedPrescriptionCount = 0;
            var finalizedPrescriptions = new List<PhmPrescription>();
            foreach (var prescription in prescriptions.Where(x => x.PrescriptionStatus == PrescriptionStatus.Draft))
            {
                var workflow = await _prescriptionWorkflowService.FinalizeFromConsultationAsync(prescription, actorUserId, now, cancellationToken);
                if (!workflow.IsSuccess)
                {
                    await transaction.RollbackAsync(cancellationToken);
                    return ConsultationFinalizationOperationResult.Fail(workflow.ErrorMessage ?? "Resep gagal difinalkan.");
                }
                /*
                 * PHA-DEC-066 butir 1. Penahanan stok atomik terjadi di sini, bukan saat
                 * Farmasi memproses. Kegagalannya menggagalkan finalisasi, sehingga resep
                 * tidak pernah diteruskan ke Billing tanpa stok yang sudah dijamin.
                 *
                 * Kunci idempotency diturunkan dari resepnya sendiri, bukan diacak: retry
                 * finalisasi membawa kunci yang sama dan karena itu tidak melahirkan
                 * penahanan kedua (butir 2).
                 *
                 * Tidak ada pembersihan manual ketika gagal. Seluruh blok ini berjalan di
                 * dalam satu transaksi yang di-rollback di baris berikutnya, jadi penahanan
                 * parsial tidak pernah tertinggal.
                 */
                var reservation = await _reservationService.ReserveForPrescriptionAsync(
                    prescription,
                    actorUserId,
                    now,
                    $"PHA-RSV:{prescription.Id}",
                    "CONSULTATION_FINALIZATION",
                    cancellationToken);

                if (!reservation.IsSuccess)
                {
                    await transaction.RollbackAsync(cancellationToken);
                    return ConsultationFinalizationOperationResult.Fail(
                        $"{reservation.Message} ({reservation.Code})");
                }

                finalizedPrescriptions.Add(prescription);
                finalizedPrescriptionCount++;
            }

            consultation.ConsultationStatus = DoctorConsultationStatus.Completed;
            consultation.CompletedAt = now;
            consultation.CompletedByUserId = actorUserId;
            consultation.DoctorNote = MergeNote(consultation.DoctorNote, request.FinalizationNote);
            consultation.UpdateDateTime = now;
            consultation.UpdateBy = actorUserId;

            if (consultation.Queue != null)
            {
                consultation.Queue.QueueStatus = QueueStatus.Completed;
                consultation.Queue.ConsultationCompletedAt = now;
                consultation.Queue.CompletedAt = now;
                consultation.Queue.CompletedByUserId = actorUserId;
                consultation.Queue.UpdateDateTime = now;
                consultation.Queue.UpdateBy = actorUserId;
            }

            // FIX-DOK-007-02 / ISSUE-DOK-007: Jangan mutasi EncounterStatus ke ConsultationCompleted
            // bila encounter adalah rawat inap (Inpatient). Status kunjungan rawat inap harus tetap aktif
            // (misal Admitted) sampai pasien dipulangkan secara resmi (discharge).
            if (consultation.Encounter != null &&
                !consultation.InpEpisodeId.HasValue &&
                consultation.Encounter.EncounterType != EncounterType.Inpatient)
            {
                consultation.Encounter.EncounterStatus = EncounterStatus.ConsultationCompleted;
                consultation.Encounter.UpdateDateTime = now;
                consultation.Encounter.UpdateBy = actorUserId;
            }

            var performedProcedures = await GetOutpatientDoctorProceduresAsync(consultation, now, cancellationToken);

            var finalizedProcedureCount = await _dbContext.Set<TrxPatientProcedure>()
                .CountAsync(x => x.ConsultationId == consultationId && !x.IsDelete && !x.IsCancel && x.IsActive, cancellationToken);

            // BE-RWI-038, RWI-AC-157. Catatan dokter yang selesai didaftarkan ke mesin keutuhan
            // rekam medis sebagai dokumen tertanda tangan, dengan penulis catatan sebagai
            // penanda tangannya.
            //
            // Pendaftaran ini berada DI DALAM transaksi finalisasi dengan sengaja. Bila ia
            // dipisah dan gagal, akan lahir catatan yang sudah final tetapi tidak punya baris
            // keutuhan — catatan yang tidak dapat disunting karena sudah selesai, sekaligus
            // tidak dapat dikoreksi karena mesin koreksi tidak mengenalnya. Itu persis keadaan
            // yang sedang ditutup task ini, jadi kegagalan pendaftaran WAJIB membatalkan
            // finalisasi.
            //
            // Penanda tangan adalah PENULIS catatan, bukan aktor yang menekan tombol selesai.
            // Keduanya biasanya orang yang sama, tetapi ketika berbeda, yang bertanggung jawab
            // atas isi catatan tetap penulisnya.
            var authorUserId = consultation.CreateBy != Guid.Empty ? consultation.CreateBy : actorUserId;

            try
            {
                await _integrityService.RegisterSignedAsync(
                    ClinicalDocumentKind.Consultation,
                    consultation.Id,
                    consultation.PatientId,
                    consultation.EncounterId,
                    authorUserId,
                    signatureDeviceInfo,
                    signatureIpAddress,
                    now,
                    cancellationToken);
            }
            catch (InvalidOperationException pendaftaranGagal)
            {
                // Kegagalannya dijawab sebagai penolakan permintaan, bukan kegagalan sistem,
                // supaya pengguna membaca sebabnya dan bukan layar galat kosong. Transaksi
                // dibatalkan lebih dulu, sehingga konsultasi tetap berstatus belum selesai.
                await transaction.RollbackAsync(cancellationToken);

                return ConsultationFinalizationOperationResult.Fail(
                    "Konsultasi tidak dapat diselesaikan karena pendaftaran catatan pada rekam " +
                    $"medis gagal: {pendaftaranGagal.Message}");
            }

            // MF-DEC-031. Tindakan yang dipilih dokter di poli dianggap sudah dikerjakan saat
            // konsultasinya difinalkan. Penandaannya sama dengan endpoint execute: status Completed
            // dan dokumen tindakan tertanda tangan pada SaveChanges yang sama, karena tindakan
            // Completed tidak dapat disunting lagi.
            foreach (var procedure in performedProcedures)
            {
                MarkAsPerformed(procedure, actorUserId, authorUserId, now);

                try
                {
                    await _integrityService.RegisterSignedAsync(
                        ClinicalDocumentKind.Procedure,
                        procedure.Id,
                        procedure.PatientId,
                        procedure.EncounterId,
                        authorUserId,
                        signatureDeviceInfo,
                        signatureIpAddress,
                        now,
                        cancellationToken);
                }
                catch (InvalidOperationException pendaftaranGagal)
                {
                    await transaction.RollbackAsync(cancellationToken);

                    return ConsultationFinalizationOperationResult.Fail(
                        $"Konsultasi tidak dapat diselesaikan karena pendaftaran tindakan {procedure.ProcedureNameSnapshot} " +
                        $"pada rekam medis gagal: {pendaftaranGagal.Message}");
                }
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            // RJ-BIL-BE-002. Milestone charge resep menurut RJ-BIL-DEC-002 adalah "resep
            // difinalkan bersama konsultasi dokter"; penyerahan obat adalah fulfillment dan
            // bukan pemicu charge.
            //
            // Penyerahan fakta dilakukan setelah commit. Konsultasi yang sudah sah tidak boleh
            // dibatalkan hanya karena Billing sedang tidak dapat dihubungi.
            var billingHandoffIssues = new List<string>();

            // RJ-E2E-DEC-001 (BE-RJE-007): jasa konsultasi ditagih saat konsultasi Completed lewat
            // finalisasi canonical ini — satu fakta per konsultasi. Tarifnya ditetapkan Billing
            // (RJ-E2E-DEC-012), sehingga fakta tidak membawa nominal apa pun.
            // FIX-DOK-007-03 / ISSUE-DOK-007: Jangan terbitkan jasa konsultasi rawat jalan
            // untuk kunjungan rawat inap atau catatan visite CPPT rawat inap.
            if (consultation.Encounter?.EncounterType != EncounterType.Emergency &&
                consultation.Encounter?.EncounterType != EncounterType.Inpatient &&
                !consultation.InpEpisodeId.HasValue)
            {
                var consultationEmission = await _clinicalMilestoneFactProducer.EmitChargeEligibilityAsync(
                    new ClinicalMilestoneFactRequest
                    {
                        SourceContext = BillingSourceContract.ConsultationSourceContext,
                        SourceAggregateId = consultation.Id,
                        EffectType = BillingSourceContract.ConsultationChargeEffectType,
                        EncounterId = consultation.EncounterId,
                        OccurredAt = now,
                        Quantity = 1m,
                        Unit = "KALI",
                        RuleSnapshot = JsonSerializer.Serialize(new
                        {
                            milestone = "ConsultationCompleted",
                            doctorId = consultation.DoctorId,
                            clinicId = consultation.ClinicId
                        }),
                        CorrelationId = consultationId
                    },
                    actorUserId,
                    cancellationToken);

                if (!consultationEmission.IsClinicallySafe)
                    billingHandoffIssues.Add($"Jasa konsultasi: {consultationEmission.Code}");
            }

            foreach (var prescription in finalizedPrescriptions)
            {
                var emission = await _clinicalMilestoneFactProducer.EmitChargeEligibilityAsync(
                    new ClinicalMilestoneFactRequest
                    {
                        SourceContext = BillingSourceContract.PrescriptionSourceContext,
                        SourceAggregateId = prescription.Id,
                        EffectType = BillingSourceContract.PrescriptionChargeEffectType,
                        EncounterId = prescription.EncounterId,
                        OccurredAt = now,
                        Quantity = prescription.TotalItemCount > 0 ? prescription.TotalItemCount : null,
                        Unit = prescription.TotalItemCount > 0 ? "ITEM" : null,
                        TariffSnapshot = BuildPrescriptionSnapshot(prescription),
                        // Tahap 1 obat dua tahap (RJ-E2E-DEC-005): Billing menagih jumlah yang diresepkan.
                        RuleSnapshot = JsonSerializer.Serialize(new
                        {
                            milestone = BillingSourceContract.PrescriptionMilestoneClinicalFinalization
                        }),
                        CorrelationId = consultationId
                    },
                    actorUserId,
                    cancellationToken);

                if (!emission.IsClinicallySafe)
                {
                    billingHandoffIssues.Add($"{prescription.PrescriptionNumber}: {emission.Code}");
                    continue;
                }

                // BE-BKC-FIX-015 / ISSUE-BKC-001 ISS-04: fakta di atas adalah SATU-SATUNYA jalur
                // tagihan resep. Folio meneruskannya ke invoice lewat jembatan (RJ-E2E-DEC-003)
                // dengan aturan tahap yang benar: tahap 1 PRESCRIBED untuk rawat jalan dan IGD,
                // menunggu diserahkan untuk rawat inap (INT-RWF-04), racikan menurut K-02.
                // Pengirim langsung PrescriptionBillingChargeProducer yang dulu dipanggil di sini
                // dihapus: ia menagih rawat inap sebelum diserahkan dan bertabrakan versi dengan
                // jembatan. Yang dilaporkan ke dokter kini hasil invoice yang sebenarnya.
                var chargeState = await _chargeBridge.GetChargeStateAsync(
                    BillingSourceContract.PrescriptionSourceContext, prescription.Id, null, cancellationToken);
                var chargeIssue = DescribeChargeIssue(chargeState, "resep");
                if (chargeIssue != null)
                    billingHandoffIssues.Add($"{prescription.PrescriptionNumber}: {chargeIssue}");
            }

            // MF-DEC-031. Fakta tindakan diterbitkan sesudah commit, sama seperti endpoint execute.
            // Tindakan gratis atau tidak billable tetap diterbitkan; Billing yang tidak menagihnya.
            foreach (var procedure in performedProcedures)
            {
                var emission = await _clinicalMilestoneFactProducer.EmitChargeEligibilityAsync(
                    PatientProcedureExecutionService.BuildProcedureFactRequest(procedure, now),
                    actorUserId,
                    cancellationToken);

                if (!emission.IsClinicallySafe)
                {
                    billingHandoffIssues.Add($"{procedure.ProcedureNameSnapshot}: {emission.Code}");
                    continue;
                }

                if (!procedure.IsBillable || procedure.IsFreeOfCharge)
                    continue;

                var chargeState = await _chargeBridge.GetChargeStateAsync(
                    BillingSourceContract.ProcedureSourceContext, procedure.Id, null, cancellationToken);
                var chargeIssue = DescribeChargeIssue(chargeState, "tindakan");
                if (chargeIssue != null)
                    billingHandoffIssues.Add($"{procedure.ProcedureNameSnapshot}: {chargeIssue}");
            }

            return ConsultationFinalizationOperationResult.Success(new ConsultationFinalizationResponse
            {
                ConsultationId = consultationId,
                CompletedAt = now,
                CompletedByUserId = actorUserId,
                FinalizedPrescriptionCount = finalizedPrescriptionCount,
                FinalizedProcedureCount = finalizedProcedureCount,
                BillingHandoffIssues = billingHandoffIssues,
                Validation = validation
            });
        }

        /// <summary>
        /// Tindakan pilihan dokter di rawat jalan yang diselesaikan bersama konsultasinya
        /// (<c>MF-DEC-031</c>). Tindakan rawat inap, IGD, MCU, telemedisin, operasi, paket, dan
        /// tindakan yang dijadwalkan nanti tidak ikut; masing-masing diselesaikan lewat alurnya
        /// sendiri.
        /// </summary>
        private async Task<List<TrxPatientProcedure>> GetOutpatientDoctorProceduresAsync(
            TrxDoctorConsultation consultation,
            DateTime now,
            CancellationToken cancellationToken)
        {
            if (consultation.Encounter?.EncounterType != EncounterType.Outpatient ||
                consultation.InpEpisodeId.HasValue)
            {
                return new List<TrxPatientProcedure>();
            }

            return await _dbContext.Set<TrxPatientProcedure>()
                .Where(x => x.ConsultationId == consultation.Id
                    && !x.IsDelete && !x.IsCancel && x.IsActive
                    && x.ProcedureSource == PatientProcedureSource.DoctorOrder
                    && x.ProcedureStatus == PatientProcedureStatus.Planned
                    && !x.IsExecuted
                    && x.InpEpisodeId == null
                    && !x.IsSurgeryRelated
                    && !x.IsPackageProcedure
                    && (x.ScheduledAt == null || x.ScheduledAt <= now)
                    && (!x.IsNeedApproval || x.IsApproved)
                    && !_dbContext.Set<OprCaseProcedure>()
                        .Any(o => o.PatientProcedureId == x.Id && !o.IsDelete))
                .ToListAsync(cancellationToken);
        }

        private static void MarkAsPerformed(
            TrxPatientProcedure procedure,
            Guid actorUserId,
            Guid performerUserId,
            DateTime now)
        {
            procedure.ProcedureStatus = PatientProcedureStatus.Completed;
            procedure.IsExecuted = true;
            procedure.ExecutedAt = now;
            procedure.ExecutedByUserId = actorUserId;
            procedure.PerformedAt = now;
            procedure.PerformedByUserId = performerUserId;
            procedure.StartedAt ??= now;
            procedure.CompletedAt = now;
            procedure.UpdateDateTime = now;
            procedure.UpdateBy = actorUserId;
        }

        /// <summary>
        /// Kalimat keluhan penagihan resep atau tindakan untuk dokter, atau <c>null</c> bila tidak ada yang perlu
        /// ditindaklanjuti. Resep rawat inap yang menunggu diserahkan (<c>NOT_CHARGED</c>) memang
        /// belum ditagih dan bukan keluhan.
        /// </summary>
        private static string? DescribeChargeIssue(BillingSourceChargeState state, string subject) => state.State switch
        {
            BillingSourceChargeStates.NeedsReview =>
                $"{state.Code ?? BillingBridgeCodes.SourceRejected} - {state.Message ?? $"Tagihan {subject} perlu ditinjau Billing."}",
            BillingSourceChargeStates.WaitingForBilling =>
                $"{state.Code ?? BillingBridgeCodes.TransientFailure} - Tagihan {subject} belum masuk invoice dan akan dicoba ulang otomatis.",
            BillingSourceChargeStates.NotReceived or BillingSourceChargeStates.NotSent =>
                $"Tagihan {subject} belum diterima Billing.",
            _ => null
        };

        /// <summary>
        /// Menyusun snapshot tarif klinis sebagai rujukan Billing.
        ///
        /// Sengaja hanya memuat harga kotor dan jumlah item. Pembagian tanggungan asuransi
        /// dan pasien tidak disertakan karena kepemilikan angka tersebut masih menjadi bahasan
        /// RJ-BIL-CONFLICT-001 dan cakupan RJ-BIL-BE-005.
        /// </summary>
        private static string BuildPrescriptionSnapshot(PhmPrescription prescription)
        {
            return JsonSerializer.Serialize(new
            {
                source = "ClinicalSnapshot",
                prescriptionNumber = prescription.PrescriptionNumber,
                totalPrice = prescription.TotalPrice,
                totalItemCount = prescription.TotalItemCount,
                regularItemCount = prescription.RegularItemCount,
                compoundCount = prescription.CompoundCount
            });
        }

        private static void ApplyRequest(TrxDoctorConsultation entity, FinalizeDoctorConsultationRequest request)
        {
            entity.ChiefComplaint = Normalize(request.ChiefComplaint) ?? entity.ChiefComplaint;
            entity.HistoryOfPresentIllness = Normalize(request.HistoryOfPresentIllness) ?? entity.HistoryOfPresentIllness;
            entity.PhysicalExamination = Normalize(request.PhysicalExamination) ?? entity.PhysicalExamination;
            entity.Subjective = Normalize(request.Subjective) ?? entity.Subjective;
            entity.Objective = Normalize(request.Objective) ?? entity.Objective;
            entity.Assessment = Normalize(request.Assessment) ?? entity.Assessment;
            entity.Plan = Normalize(request.Plan) ?? entity.Plan;
            entity.ProcedurePlan = Normalize(request.ProcedurePlan) ?? entity.ProcedurePlan;
            entity.PrescriptionPlan = Normalize(request.PrescriptionPlan) ?? entity.PrescriptionPlan;
            entity.SupportingExamPlan = Normalize(request.SupportingExamPlan) ?? entity.SupportingExamPlan;
            entity.ReferralPlan = Normalize(request.ReferralPlan) ?? entity.ReferralPlan;
            entity.EducationPlan = Normalize(request.EducationPlan) ?? entity.EducationPlan;
            entity.FollowUpDate = request.FollowUpDate ?? entity.FollowUpDate;
            entity.FollowUpNote = Normalize(request.FollowUpNote) ?? entity.FollowUpNote;
            entity.DoctorNote = Normalize(request.DoctorNote) ?? entity.DoctorNote;
        }

        private static string? Normalize(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        private static string? MergeNote(string? current, string? addition)
        {
            var note = Normalize(addition);
            if (note == null) return current;
            return string.IsNullOrWhiteSpace(current) ? note : $"{current}\nFinalisasi: {note}";
        }
    }

    public class ConsultationFinalizationOperationResult
    {
        public bool IsSuccess { get; private set; }
        public bool IsConflict { get; private set; }
        public bool RequiresWarningAcknowledgement { get; private set; }
        public string? ErrorMessage { get; private set; }
        public ConsultationFinalizationValidationResponse? Validation { get; private set; }
        public ConsultationFinalizationResponse? Data { get; private set; }

        public static ConsultationFinalizationOperationResult Success(ConsultationFinalizationResponse data) => new() { IsSuccess = true, Data = data, Validation = data.Validation };
        public static ConsultationFinalizationOperationResult Fail(string message) => new() { ErrorMessage = message };
        public static ConsultationFinalizationOperationResult Conflict(string message) => new() { IsConflict = true, ErrorMessage = message };
        public static ConsultationFinalizationOperationResult ValidationFailed(ConsultationFinalizationValidationResponse validation) => new() { ErrorMessage = "Konsultasi belum dapat diselesaikan.", Validation = validation };
        public static ConsultationFinalizationOperationResult WarningAcknowledgementRequired(ConsultationFinalizationValidationResponse validation) => new() { RequiresWarningAcknowledgement = true, ErrorMessage = "Konfirmasi seluruh peringatan sebelum menyelesaikan konsultasi.", Validation = validation };
    }
}
