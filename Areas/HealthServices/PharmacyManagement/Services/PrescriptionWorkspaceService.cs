using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.HealthServices.ClinicalManagement.Services;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;
using QuilvianSystemBackend.Areas.HealthServices.PharmacyManagement.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.PharmacyManagement.Enums;
using QuilvianSystemBackend.Areas.HealthServices.PharmacyManagement.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Models;

namespace QuilvianSystemBackend.Areas.HealthServices.PharmacyManagement.Services
{
    public class PrescriptionWorkspaceService
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly InsuranceCoverageService _insuranceCoverageService;
        private readonly PrescriptionAggregateService _aggregateService;
        private readonly PrescriptionFinancialClearanceService _financialClearanceService;
        private readonly CompoundCalculationService _compoundCalculationService = new();
        private readonly PrescriptionCompoundInstructionService _instructionService;

        public PrescriptionWorkspaceService(
            ApplicationDbContext dbContext,
            InsuranceCoverageService insuranceCoverageService,
            PrescriptionAggregateService aggregateService,
            PrescriptionFinancialClearanceService financialClearanceService)
        {
            _dbContext = dbContext;
            _insuranceCoverageService = insuranceCoverageService;
            _aggregateService = aggregateService;
            _financialClearanceService = financialClearanceService;
            _instructionService = new PrescriptionCompoundInstructionService(dbContext);
        }

        public async Task<PrescriptionWorkspaceResponse?> GetAsync(
            Guid prescriptionId,
            Guid actorUserId,
            CancellationToken cancellationToken = default)
        {
            // Surat clearance yang belum tersalin dikonsumsi lebih dulu, di dalam proses, saat
            // dibutuhkan (PHA-API-CLEARANCE-v1). Resep yang tagihannya sudah beres karena itu
            // sudah berpindah ke antrean apoteker ketika layar ini terbaca — tanpa petugas
            // menekan apa pun, dan tanpa tombol sinkronisasi yang mengundang kebiasaan
            // menekannya sampai hasilnya menyenangkan.
            await _financialClearanceService.ConsumeForPrescriptionAsync(
                prescriptionId, actorUserId, cancellationToken);

            var entity = await BuildWorkspaceQuery()
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == prescriptionId && !x.IsDelete, cancellationToken);

            if (entity == null)
            {
                return null;
            }

            var response = MapWorkspace(entity);
            await FillCompoundInstructionsAsync(response.Compounds, cancellationToken);
            response.FinancialClearance =
                await _financialClearanceService.DescribeAsync(entity.Id, cancellationToken);

            return response;
        }

        public async Task<PrescriptionWorkspaceResponse?> GetByConsultationAsync(
            Guid consultationId,
            Guid actorUserId,
            CancellationToken cancellationToken = default)
        {
            // Identitas resepnya dicari lebih dulu dengan bacaan ringan, supaya konsumsi surat
            // berjalan SEBELUM isinya dibaca. Bila urutannya dibalik, keadaan pemenuhan yang
            // terbaca layar bisa tertinggal satu langkah dari keadaan yang baru saja berubah.
            var prescriptionId = await _dbContext.Set<PhmPrescription>().AsNoTracking()
                .Where(x => x.ConsultationId == consultationId && !x.IsDelete && !x.IsCancel)
                .OrderByDescending(x => x.CreateDateTime)
                .Select(x => (Guid?)x.Id)
                .FirstOrDefaultAsync(cancellationToken);

            return prescriptionId == null
                ? null
                : await GetAsync(prescriptionId.Value, actorUserId, cancellationToken);
        }

        public async Task<AutosavePrescriptionWorkspaceResponse> AutosaveAsync(
            Guid prescriptionId,
            AutosavePrescriptionWorkspaceRequest request,
            Guid actorUserId,
            CancellationToken cancellationToken = default)
        {
            await _aggregateService.EnsureEditableAsync(prescriptionId, cancellationToken);

            var prescription = await _dbContext.Set<PhmPrescription>()
                .FirstAsync(x => x.Id == prescriptionId && !x.IsDelete, cancellationToken);

            if (request.ExpectedUpdatedAt.HasValue &&
                prescription.UpdateDateTime.HasValue &&
                prescription.UpdateDateTime.Value != request.ExpectedUpdatedAt.Value)
            {
                throw new PrescriptionAutosaveConflictException(
                    "Data resep telah berubah di sesi lain. Muat ulang workspace sebelum menyimpan kembali.");
            }

            var now = DateTime.UtcNow;
            await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);

            var hasil = await ApplyWorkspaceChangesAsync(
                prescription,
                request,
                actorUserId,
                now,
                cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            return hasil;
        }

        /// <summary>
        /// Menyimpan isi resep pada transaksi yang <b>sudah berjalan</b> milik pemanggil -
        /// <c>ISSUE-DOK-001</c> <c>ISS-03</c>.
        /// </summary>
        /// <remarks>
        /// <para>
        /// Dipakai saat resep baru lahir bersama obatnya lewat <c>POST /prescriptions</c>. Pembuatan
        /// header sudah berjalan di dalam transaksinya sendiri, sehingga jalur ini sengaja tidak
        /// membuka transaksi baru: membukanya akan bentrok dengan transaksi yang sedang aktif.
        /// </para>
        /// <para>
        /// Pemeriksaan kelayakan sunting dan pemeriksaan konkurensi tidak diulang di sini karena
        /// resepnya baru saja dibuat pada transaksi yang sama - belum ada sesi lain yang mungkin
        /// menyentuhnya. Keduanya tetap berlaku pada jalur autosave.
        /// </para>
        /// </remarks>
        public Task<AutosavePrescriptionWorkspaceResponse> ApplyDraftContentAsync(
            PhmPrescription prescription,
            IReadOnlyCollection<AutosavePrescriptionItemRequest> items,
            IReadOnlyCollection<AutosavePrescriptionCompoundRequest> compounds,
            Guid actorUserId,
            DateTime now,
            CancellationToken cancellationToken = default)
        {
            var request = new AutosavePrescriptionWorkspaceRequest
            {
                PrescriptionDateTime = prescription.PrescriptionDateTime,
                ClinicalNote = prescription.ClinicalNote,
                DoctorInstruction = prescription.DoctorInstruction,
                Items = items.ToList(),
                Compounds = compounds.ToList()
            };

            return ApplyWorkspaceChangesAsync(
                prescription,
                request,
                actorUserId,
                now,
                cancellationToken);
        }

        /// <summary>
        /// Badan penyimpanan isi resep tanpa mengelola transaksi - <c>ISSUE-DOK-001</c> <c>ISS-03</c>.
        /// </summary>
        /// <remarks>
        /// Pemanggilnya yang memegang transaksi. Jalur autosave dan jalur pembuatan resep memakai
        /// method yang sama persis supaya hanya ada satu tempat yang tahu cara menuliskan obat,
        /// racikan, dan agregatnya.
        /// </remarks>
        private async Task<AutosavePrescriptionWorkspaceResponse> ApplyWorkspaceChangesAsync(
            PhmPrescription prescription,
            AutosavePrescriptionWorkspaceRequest request,
            Guid actorUserId,
            DateTime now,
            CancellationToken cancellationToken)
        {
            var prescriptionId = prescription.Id;

            prescription.PrescriptionDateTime = request.PrescriptionDateTime ?? prescription.PrescriptionDateTime;
            prescription.ClinicalNote = NormalizeText(request.ClinicalNote);
            prescription.DoctorInstruction = NormalizeText(request.DoctorInstruction);
            prescription.UpdateDateTime = now;
            prescription.UpdateBy = actorUserId;

            await RemoveEntitiesAsync(prescriptionId, request, actorUserId, now, cancellationToken);

            var itemResults = new List<AutosaveEntityIdResponse>();
            foreach (var itemRequest in request.Items)
            {
                var item = await UpsertRegularItemAsync(
                    prescription,
                    itemRequest,
                    actorUserId,
                    now,
                    cancellationToken);

                itemResults.Add(new AutosaveEntityIdResponse
                {
                    RequestId = itemRequest.Id,
                    SavedId = item.Id
                });
            }

            var compoundResults = new List<AutosaveCompoundIdResponse>();
            foreach (var compoundRequest in request.Compounds)
            {
                var compound = await UpsertCompoundAsync(
                    prescription,
                    compoundRequest,
                    actorUserId,
                    now,
                    cancellationToken);

                var compoundResult = new AutosaveCompoundIdResponse
                {
                    RequestId = compoundRequest.Id,
                    SavedId = compound.Id
                };

                foreach (var itemRequest in compoundRequest.Items)
                {
                    var item = await UpsertCompoundItemAsync(
                        prescription,
                        compound,
                        itemRequest,
                        actorUserId,
                        now,
                        cancellationToken);

                    compoundResult.ItemIds.Add(new AutosaveEntityIdResponse
                    {
                        RequestId = itemRequest.Id,
                        SavedId = item.Id
                    });
                }

                compoundResults.Add(compoundResult);
            }

            await _dbContext.SaveChangesAsync(cancellationToken);

            var aggregate = await _aggregateService.RebuildAsync(
                prescriptionId,
                actorUserId,
                now,
                cancellationToken);

            return new AutosavePrescriptionWorkspaceResponse
            {
                PrescriptionId = prescriptionId,
                SavedAt = now,
                UpdatedAt = now,
                Summary = new PrescriptionWorkspaceSummaryResponse
                {
                    RegularItemCount = aggregate.RegularItemCount,
                    CompoundCount = aggregate.CompoundCount,
                    CompoundIngredientCount = aggregate.CompoundIngredientCount,
                    TotalItemCount = aggregate.TotalItemCount,
                    TotalPrice = aggregate.TotalPrice,
                    CoveredAmount = aggregate.CoveredAmount,
                    PatientPayAmount = aggregate.PatientPayAmount,
                    IsNeedApproval = aggregate.IsNeedApproval,
                    IsApproved = aggregate.IsApproved
                },
                ItemIds = itemResults,
                CompoundIds = compoundResults
            };
        }

        private IQueryable<PhmPrescription> BuildWorkspaceQuery()
        {
            return _dbContext.Set<PhmPrescription>()
                .Include(x => x.Encounter)
                .Include(x => x.Consultation)
                .Include(x => x.Patient)
                .Include(x => x.Doctor)
                .Include(x => x.ServiceUnit)
                .Include(x => x.Clinic)
                .Include(x => x.Items.Where(i => !i.IsDelete && !i.IsCancel && i.IsActive))
                .Include(x => x.Compounds.Where(c => !c.IsDelete && !c.IsCancel && c.IsActive))
                    .ThenInclude(x => x.Items.Where(i => !i.IsDelete && !i.IsCancel && i.IsActive));
        }

        private async Task RemoveEntitiesAsync(
            Guid prescriptionId,
            AutosavePrescriptionWorkspaceRequest request,
            Guid actorUserId,
            DateTime now,
            CancellationToken cancellationToken)
        {
            if (request.RemovedItemIds.Count > 0)
            {
                var items = await _dbContext.Set<PhmPrescriptionItem>()
                    .Where(x => request.RemovedItemIds.Contains(x.Id) &&
                                x.PrescriptionId == prescriptionId &&
                                !x.IsDelete)
                    .ToListAsync(cancellationToken);

                foreach (var item in items)
                    SoftDelete(item, actorUserId, now);
            }

            if (request.RemovedCompoundItemIds.Count > 0)
            {
                var items = await _dbContext.Set<PhmPrescriptionCompoundItem>()
                    .Include(x => x.PrescriptionCompound)
                    .Where(x => request.RemovedCompoundItemIds.Contains(x.Id) &&
                                x.PrescriptionCompound != null &&
                                x.PrescriptionCompound.PrescriptionId == prescriptionId &&
                                !x.IsDelete)
                    .ToListAsync(cancellationToken);

                foreach (var item in items)
                    SoftDelete(item, actorUserId, now);
            }

            if (request.RemovedCompoundIds.Count > 0)
            {
                var compounds = await _dbContext.Set<PhmPrescriptionCompound>()
                    .Include(x => x.Items)
                    .Where(x => request.RemovedCompoundIds.Contains(x.Id) &&
                                x.PrescriptionId == prescriptionId &&
                                !x.IsDelete)
                    .ToListAsync(cancellationToken);

                foreach (var compound in compounds)
                {
                    foreach (var item in compound.Items.Where(x => !x.IsDelete))
                        SoftDelete(item, actorUserId, now);
                    SoftDelete(compound, actorUserId, now);
                }
            }
        }

        private async Task<PhmPrescriptionItem> UpsertRegularItemAsync(
            PhmPrescription prescription,
            AutosavePrescriptionItemRequest request,
            Guid actorUserId,
            DateTime now,
            CancellationToken cancellationToken)
        {
            var drug = await GetDrugAsync(request.DrugId, false, cancellationToken);

            var doseUnitMeasurementId = ResolveMeasurementId(
                request.DoseUnitMeasurementId,
                drug.DefaultDoseUnitMeasurementId,
                drug.BaseUnitMeasurementId,
                drug.DispenseUnitMeasurementId);

            var dispenseUnitMeasurementId = ResolveMeasurementId(
                request.DispenseUnitMeasurementId,
                drug.DispenseUnitMeasurementId,
                drug.BaseUnitMeasurementId,
                drug.DefaultDoseUnitMeasurementId);

            if (!doseUnitMeasurementId.HasValue)
                throw new InvalidOperationException(
                    $"Satuan dosis untuk obat {drug.DrugName} belum dikonfigurasi.");

            if (!dispenseUnitMeasurementId.HasValue)
                throw new InvalidOperationException(
                    $"Satuan pemberian untuk obat {drug.DrugName} belum dikonfigurasi.");

            var doseUnit = await GetMeasurementAsync(doseUnitMeasurementId, cancellationToken);
            var dispenseUnit = await GetMeasurementAsync(dispenseUnitMeasurementId, cancellationToken);
            var coverage = await _insuranceCoverageService.ResolveDrugAsync(
                prescription.EncounterId,
                drug.Id,
                request.Quantity,
                prescription.PrescriptionDateTime,
                cancellationToken);

            if (!coverage.IsValid)
                throw new InvalidOperationException(coverage.ErrorMessage ?? "Coverage obat tidak dapat dihitung.");

            PhmPrescriptionItem entity;
            if (request.Id.HasValue && request.Id.Value != Guid.Empty)
            {
                entity = await _dbContext.Set<PhmPrescriptionItem>()
                    .FirstOrDefaultAsync(x => x.Id == request.Id.Value &&
                                              x.PrescriptionId == prescription.Id &&
                                              !x.IsDelete,
                        cancellationToken)
                    ?? throw new InvalidOperationException("Item resep tidak ditemukan.");
            }
            else
            {
                entity = new PhmPrescriptionItem
                {
                    Id = Guid.NewGuid(),
                    PrescriptionId = prescription.Id,
                    CreateDateTime = now,
                    CreateBy = actorUserId,
                    IsActive = true
                };
                _dbContext.Set<PhmPrescriptionItem>().Add(entity);
            }

            ApplyDrugSnapshot(entity, drug);
            entity.DrugId = drug.Id;
            entity.Dose = request.Dose;
            entity.DoseUnitMeasurementId = doseUnitMeasurementId;
            entity.DoseUnitNameSnapshot = doseUnit?.MeasurementName;
            entity.DoseUnitSymbolSnapshot = doseUnit?.MeasurementSymbol;
            entity.FrequencyCode = NormalizeText(request.FrequencyCode);
            entity.FrequencyText = NormalizeText(request.FrequencyText);
            entity.FrequencyPerDay = request.FrequencyPerDay;
            entity.DurationValue = request.DurationValue;
            entity.DurationUnit = NormalizeText(request.DurationUnit);
            entity.IsAsNeeded = request.IsAsNeeded;
            entity.AdministrationTime = NormalizeText(request.AdministrationTime);
            entity.Signa = NormalizeText(request.Signa);
            entity.AdministrationInstruction = NormalizeText(request.AdministrationInstruction);
            entity.DoctorNote = NormalizeText(request.DoctorNote);
            entity.Quantity = request.Quantity;
            entity.DispenseUnitMeasurementId = dispenseUnitMeasurementId;
            entity.DispenseUnitNameSnapshot = dispenseUnit?.MeasurementName;
            entity.DispenseUnitSymbolSnapshot = dispenseUnit?.MeasurementSymbol;
            entity.SortOrder = request.SortOrder;
            ApplyCoverage(entity, coverage);
            entity.UpdateDateTime = now;
            entity.UpdateBy = actorUserId;
            entity.IsDelete = false;
            entity.IsCancel = false;

            return entity;
        }

        private async Task FillCompoundInstructionsAsync(
            List<PrescriptionWorkspaceCompoundResponse> compounds,
            CancellationToken cancellationToken)
        {
            var (available, byCompound) = await _instructionService.LoadAsync(
                compounds.Select(x => x.Id).ToList(),
                cancellationToken);

            foreach (var compound in compounds)
            {
                compound.IsStructuredInstructionAvailable = available;
                compound.CompoundingInstructions = byCompound.TryGetValue(compound.Id, out var list)
                    ? list
                    : new();
                // FIN-24: tampilkan catatan manual saja; instruksi terstruktur sudah ada di daftar.
                compound.CompoundingInstruction = PrescriptionCompoundInstructionService.ExtractManualNote(
                    compound.CompoundingInstruction, compound.CompoundingInstructions);
            }
        }

        private async Task<PhmPrescriptionCompound> UpsertCompoundAsync(
            PhmPrescription prescription,
            AutosavePrescriptionCompoundRequest request,
            Guid actorUserId,
            DateTime now,
            CancellationToken cancellationToken)
        {
            var packageUnit = await GetMeasurementAsync(
                request.PackageUnitMeasurementId,
                cancellationToken);
            var doseUnit = await GetMeasurementAsync(
                request.DoseUnitMeasurementId,
                cancellationToken);
            var finalQuantityUnit = await ResolveMeasurementAsync(
                request.FinalQuantityMeasurementId,
                request.FinalQuantityUnitName,
                cancellationToken);

            ValidateCompoundHeader(request, finalQuantityUnit);

            PhmPrescriptionCompound entity;
            var isNewCompound = !(request.Id.HasValue && request.Id.Value != Guid.Empty);

            // Keputusan 06: validasi instruksi terstruktur sebelum racikan diubah. Galat melempar
            // InvalidOperationException sehingga transaksi autosave tidak di-commit.
            var instructionError = await _instructionService.ValidateAsync(
                isNewCompound ? null : request.Id,
                request.CompoundingInstructions,
                cancellationToken);
            if (instructionError != null)
                throw new InvalidOperationException(instructionError);

            if (!isNewCompound)
            {
                entity = await _dbContext.Set<PhmPrescriptionCompound>()
                    .FirstOrDefaultAsync(x => x.Id == request.Id.Value &&
                                              x.PrescriptionId == prescription.Id &&
                                              !x.IsDelete,
                        cancellationToken)
                    ?? throw new InvalidOperationException("Racikan tidak ditemukan.");
            }
            else
            {
                entity = new PhmPrescriptionCompound
                {
                    Id = Guid.NewGuid(),
                    PrescriptionId = prescription.Id,
                    CreateDateTime = now,
                    CreateBy = actorUserId,
                    IsActive = true
                };
                _dbContext.Set<PhmPrescriptionCompound>().Add(entity);
            }

            entity.CompoundName = request.CompoundName.Trim();
            entity.CompoundForm = NormalizeText(request.CompoundForm);
            entity.CalculationMode = request.CalculationMode;
            entity.TotalPackage = request.TotalPackage;
            entity.PackageUnitMeasurementId = packageUnit?.Id;
            entity.PackageUnitNameSnapshot = packageUnit?.MeasurementName;
            entity.PackageUnitSymbolSnapshot = packageUnit?.MeasurementSymbol;
            entity.FinalQuantity = request.FinalQuantity;
            entity.FinalQuantityMeasurementId = finalQuantityUnit?.Id;
            entity.FinalQuantityUnitNameSnapshot = finalQuantityUnit?.MeasurementName
                ?? NormalizeText(request.FinalQuantityUnitName);
            entity.FinalQuantityUnitSymbolSnapshot = finalQuantityUnit?.MeasurementSymbol;
            entity.DosePerUse = request.DosePerUse;
            entity.DoseUnitMeasurementId = doseUnit?.Id;
            entity.DoseUnitNameSnapshot = doseUnit?.MeasurementName;
            entity.DoseUnitSymbolSnapshot = doseUnit?.MeasurementSymbol;
            entity.FrequencyCode = NormalizeText(request.FrequencyCode);
            entity.FrequencyText = NormalizeText(request.FrequencyText);
            entity.FrequencyPerDay = request.FrequencyPerDay;
            entity.DurationValue = request.DurationValue;
            entity.DurationUnit = NormalizeText(request.DurationUnit);
            entity.IsAsNeeded = request.IsAsNeeded;
            entity.AdministrationTime = NormalizeText(request.AdministrationTime);
            entity.Signa = NormalizeText(request.Signa);
            entity.CompoundingInstruction = NormalizeText(request.CompoundingInstruction);
            entity.AdministrationInstruction = NormalizeText(request.AdministrationInstruction);
            entity.DoctorNote = NormalizeText(request.DoctorNote);
            entity.SortOrder = request.SortOrder;
            entity.UpdateDateTime = now;
            entity.UpdateBy = actorUserId;
            entity.IsDelete = false;
            entity.IsCancel = false;

            var finalInstructions = await _instructionService.ApplyAsync(
                entity.Id,
                isNewCompound,
                request.CompoundingInstructions,
                actorUserId,
                now,
                cancellationToken);

            // FIN-24: kolom teks menyimpan instruksi terstruktur + catatan manual agar aplikasi lama tetap
            // membaca seluruh informasi.
            if (finalInstructions != null)
            {
                var legacyText = PrescriptionCompoundInstructionService.ComposeLegacyText(
                    finalInstructions, NormalizeText(request.CompoundingInstruction));
                if (PrescriptionCompoundInstructionService.IsLegacyTextTooLong(legacyText))
                    throw new InvalidOperationException(PrescriptionCompoundInstructionService.LegacyTextTooLongMessage);
                entity.CompoundingInstruction = legacyText;
            }

            return entity;
        }

        private async Task<PhmPrescriptionCompoundItem> UpsertCompoundItemAsync(
            PhmPrescription prescription,
            PhmPrescriptionCompound compound,
            AutosavePrescriptionCompoundItemRequest request,
            Guid actorUserId,
            DateTime now,
            CancellationToken cancellationToken)
        {
            var drug = await GetDrugAsync(request.DrugId, true, cancellationToken);
            var parsedStrength = _compoundCalculationService.ParseStrength(drug.Strength);

            PhmPrescriptionCompoundItem? existingEntity = null;
            if (request.Id.HasValue && request.Id.Value != Guid.Empty)
            {
                existingEntity = await _dbContext.Set<PhmPrescriptionCompoundItem>()
                    .FirstOrDefaultAsync(x =>
                        x.Id == request.Id.Value &&
                        x.PrescriptionCompoundId == compound.Id &&
                        !x.IsDelete,
                        cancellationToken)
                    ?? throw new InvalidOperationException("Bahan racikan tidak ditemukan.");
            }

            var quantityUnitMeasurementId = ResolveMeasurementId(
                request.QuantityUnitMeasurementId,
                drug.BaseUnitMeasurementId,
                drug.DispenseUnitMeasurementId,
                drug.DefaultDoseUnitMeasurementId);

            if (!quantityUnitMeasurementId.HasValue)
                throw new InvalidOperationException(
                    $"Satuan bahan racikan untuk obat {drug.DrugName} belum dikonfigurasi.");

            var quantityUnit = await GetMeasurementAsync(
                quantityUnitMeasurementId,
                cancellationToken);

            var targetUnit = await ResolveMeasurementAsync(
                request.TargetUnitMeasurementId ?? drug.StrengthMeasurementId,
                request.TargetUnitName ?? parsedStrength.StrengthUnitToken,
                cancellationToken);

            var sourceStrengthUnit = await ResolveMeasurementAsync(
                request.SourceStrengthMeasurementId ?? drug.StrengthMeasurementId,
                request.SourceStrengthUnitName ?? parsedStrength.StrengthUnitToken,
                cancellationToken);

            var sourceContentMeasurementId = request.SourceContentUnitMeasurementId;
            if (!sourceContentMeasurementId.HasValue &&
                string.IsNullOrWhiteSpace(parsedStrength.SourceContentUnitToken) &&
                string.IsNullOrWhiteSpace(request.SourceContentUnitName))
            {
                sourceContentMeasurementId = quantityUnit.Id;
            }

            var sourceContentUnit = await ResolveMeasurementAsync(
                sourceContentMeasurementId,
                request.SourceContentUnitName ?? parsedStrength.SourceContentUnitToken,
                cancellationToken) ?? quantityUnit;

            var sourceStrengthValue = request.SourceStrengthValue
                ?? drug.StrengthValue
                ?? parsedStrength.StrengthValue;
            var sourceContentQuantity = request.SourceContentQuantity
                ?? parsedStrength.SourceContentQuantity;

            CompoundCalculationRequest BuildCalculationRequest(decimal? verifiedQuantity)
                => new()
                {
                    CompoundCalculationMode = compound.CalculationMode,
                    IngredientCalculationMode = request.CalculationMode,
                    IngredientRole = request.IngredientRole,
                    TotalPackage = compound.TotalPackage,
                    FinalQuantity = compound.FinalQuantity,
                    FinalQuantityUnit = ToUnitDescriptor(
                        compound.FinalQuantityMeasurementId,
                        compound.FinalQuantityUnitNameSnapshot,
                        compound.FinalQuantityUnitSymbolSnapshot),
                    LegacyAmountPerPackage = request.AmountPerPackage,
                    LegacyTotalQuantity = request.TotalQuantity,
                    TargetValue = request.TargetValue,
                    TargetUnit = ToUnitDescriptor(targetUnit),
                    TargetConcentrationUnit = request.TargetConcentrationUnit,
                    SourceStrengthValue = sourceStrengthValue,
                    SourceStrengthUnit = ToUnitDescriptor(sourceStrengthUnit),
                    SourceContentQuantity = sourceContentQuantity,
                    SourceContentUnit = ToUnitDescriptor(sourceContentUnit),
                    VerifiedSourceQuantity = verifiedQuantity,
                    AllowFractionalSource = drug.IsAllowFractionalDispense,
                    IsQuantitySufficientToFinal = request.IsQuantitySufficientToFinal,
                    RequiresManualStrengthVerification =
                        parsedStrength.RequiresManualVerification
                };

            // Kalkulasi awal selalu memakai quantity teoritis. Verified quantity
            // hanya dipertahankan bila formula klinis tidak berubah.
            var preliminaryCalculation = _compoundCalculationService.Calculate(
                BuildCalculationRequest(verifiedQuantity: null));

            if (!preliminaryCalculation.IsValid)
                throw new InvalidOperationException(
                    preliminaryCalculation.ErrorMessage ??
                    "Kalkulasi bahan racikan tidak valid.");

            var preserveVerifiedQuantity =
                existingEntity?.VerifiedSourceQuantity is > 0 &&
                IsExistingVerificationCompatible(
                    existingEntity,
                    request,
                    preliminaryCalculation,
                    quantityUnit,
                    targetUnit,
                    sourceStrengthValue,
                    sourceStrengthUnit,
                    sourceContentQuantity,
                    sourceContentUnit);

            var calculation = preserveVerifiedQuantity
                ? _compoundCalculationService.Calculate(
                    BuildCalculationRequest(existingEntity!.VerifiedSourceQuantity))
                : preliminaryCalculation;

            if (!calculation.IsValid)
                throw new InvalidOperationException(
                    calculation.ErrorMessage ??
                    "Kalkulasi bahan racikan tidak valid.");

            var coverage = await _insuranceCoverageService.ResolveDrugAsync(
                prescription.EncounterId,
                drug.Id,
                calculation.PricingQuantity,
                prescription.PrescriptionDateTime,
                cancellationToken);

            if (!coverage.IsValid)
                throw new InvalidOperationException(
                    coverage.ErrorMessage ??
                    "Coverage bahan racikan tidak dapat dihitung.");

            PhmPrescriptionCompoundItem entity;
            if (existingEntity != null)
            {
                entity = existingEntity;
            }
            else
            {
                var duplicate = await _dbContext.Set<PhmPrescriptionCompoundItem>()
                    .AnyAsync(x =>
                        x.PrescriptionCompoundId == compound.Id &&
                        x.DrugId == drug.Id &&
                        !x.IsDelete &&
                        !x.IsCancel,
                        cancellationToken);

                if (duplicate)
                    throw new InvalidOperationException(
                        $"Obat {drug.DrugName} sudah ada pada racikan ini.");

                entity = new PhmPrescriptionCompoundItem
                {
                    Id = Guid.NewGuid(),
                    PrescriptionCompoundId = compound.Id,
                    CreateDateTime = now,
                    CreateBy = actorUserId,
                    IsActive = true
                };
                _dbContext.Set<PhmPrescriptionCompoundItem>().Add(entity);
            }

            var verificationWasInvalidated =
                existingEntity?.VerifiedSourceQuantity is > 0 &&
                !preserveVerifiedQuantity;

            ApplyDrugSnapshot(entity, drug);
            entity.DrugId = drug.Id;
            entity.CalculationMode = calculation.IngredientCalculationMode;
            entity.IngredientRole = request.IngredientRole;
            entity.TargetValue = request.TargetValue;
            entity.TargetUnitMeasurementId = targetUnit?.Id;
            entity.TargetUnitNameSnapshot = targetUnit?.MeasurementName
                ?? NormalizeText(request.TargetUnitName);
            entity.TargetUnitSymbolSnapshot = targetUnit?.MeasurementSymbol;
            entity.TargetConcentrationUnit = NormalizeText(
                request.TargetConcentrationUnit);
            entity.CalculatedActiveAmount = calculation.CalculatedActiveAmount;
            entity.CalculatedActiveUnitMeasurementId =
                calculation.CalculatedActiveUnit?.Id;
            entity.CalculatedActiveUnitNameSnapshot =
                calculation.CalculatedActiveUnit?.Name;
            entity.CalculatedActiveUnitSymbolSnapshot =
                calculation.CalculatedActiveUnit?.Symbol;
            entity.SourceStrengthValue = sourceStrengthValue;
            entity.SourceStrengthMeasurementId = sourceStrengthUnit?.Id;
            entity.SourceStrengthUnitNameSnapshot = sourceStrengthUnit?.MeasurementName
                ?? NormalizeText(request.SourceStrengthUnitName);
            entity.SourceStrengthUnitSymbolSnapshot =
                sourceStrengthUnit?.MeasurementSymbol;
            entity.SourceContentQuantity = sourceContentQuantity;
            entity.SourceContentUnitMeasurementId = sourceContentUnit?.Id;
            entity.SourceContentUnitNameSnapshot = sourceContentUnit?.MeasurementName
                ?? NormalizeText(request.SourceContentUnitName);
            entity.SourceContentUnitSymbolSnapshot =
                sourceContentUnit?.MeasurementSymbol;
            entity.TheoreticalSourceQuantity = calculation.TheoreticalSourceQuantity;
            entity.VerifiedSourceQuantity = preserveVerifiedQuantity
                ? existingEntity?.VerifiedSourceQuantity
                : null;
            entity.PricingQuantity = calculation.PricingQuantity;
            entity.IsQuantitySufficientToFinal =
                request.IsQuantitySufficientToFinal;
            entity.CalculationStatus = verificationWasInvalidated
                ? "PharmacyReverificationRequired"
                : calculation.CalculationStatus;

            var calculationWarnings = calculation.Warnings.ToList();
            if (verificationWasInvalidated)
            {
                calculationWarnings.Add(
                    "Verifikasi quantity farmasi dibatalkan karena formula klinis berubah.");
                entity.IsApproved = false;
                entity.ApprovedAt = null;
                entity.ApprovedByUserId = null;
                entity.ApprovalNote = null;
            }

            entity.CalculationNote = BuildCalculationNote(
                calculation.CalculationNote,
                parsedStrength.Warning,
                calculationWarnings);
            entity.AmountPerPackage = calculation.AmountPerPackage;
            entity.TotalQuantity = calculation.TotalQuantity;
            entity.QuantityUnitMeasurementId = quantityUnitMeasurementId;
            entity.QuantityUnitNameSnapshot = quantityUnit?.MeasurementName;
            entity.QuantityUnitSymbolSnapshot = quantityUnit?.MeasurementSymbol;
            entity.IngredientInstruction = NormalizeText(
                request.IngredientInstruction);
            entity.SortOrder = request.SortOrder;
            ApplyCoverage(entity, coverage);
            entity.UpdateDateTime = now;
            entity.UpdateBy = actorUserId;
            entity.IsDelete = false;
            entity.IsCancel = false;
            return entity;
        }

        private static bool IsExistingVerificationCompatible(
            PhmPrescriptionCompoundItem existing,
            AutosavePrescriptionCompoundItemRequest request,
            CompoundCalculationResult preliminaryCalculation,
            MstMeasurement quantityUnit,
            MstMeasurement? targetUnit,
            decimal? sourceStrengthValue,
            MstMeasurement? sourceStrengthUnit,
            decimal sourceContentQuantity,
            MstMeasurement? sourceContentUnit)
        {
            return
                existing.CalculationMode ==
                    preliminaryCalculation.IngredientCalculationMode &&
                existing.IngredientRole == request.IngredientRole &&
                DecimalEquals(existing.TargetValue, request.TargetValue) &&
                MeasurementEquals(
                    existing.TargetUnitMeasurementId,
                    existing.TargetUnitNameSnapshot,
                    existing.TargetUnitSymbolSnapshot,
                    targetUnit) &&
                DecimalEquals(existing.SourceStrengthValue, sourceStrengthValue) &&
                MeasurementEquals(
                    existing.SourceStrengthMeasurementId,
                    existing.SourceStrengthUnitNameSnapshot,
                    existing.SourceStrengthUnitSymbolSnapshot,
                    sourceStrengthUnit) &&
                DecimalEquals(existing.SourceContentQuantity, sourceContentQuantity) &&
                MeasurementEquals(
                    existing.SourceContentUnitMeasurementId,
                    existing.SourceContentUnitNameSnapshot,
                    existing.SourceContentUnitSymbolSnapshot,
                    sourceContentUnit) &&
                existing.QuantityUnitMeasurementId == quantityUnit.Id &&
                DecimalEquals(
                    existing.TheoreticalSourceQuantity,
                    preliminaryCalculation.TheoreticalSourceQuantity) &&
                DecimalEquals(
                    existing.AmountPerPackage,
                    preliminaryCalculation.AmountPerPackage) &&
                existing.IsQuantitySufficientToFinal ==
                    request.IsQuantitySufficientToFinal;
        }

        private static bool MeasurementEquals(
            Guid? existingId,
            string? existingName,
            string? existingSymbol,
            MstMeasurement? current)
        {
            if (current == null)
            {
                return !existingId.HasValue &&
                    string.IsNullOrWhiteSpace(existingName) &&
                    string.IsNullOrWhiteSpace(existingSymbol);
            }

            if (existingId.HasValue && existingId.Value == current.Id)
                return true;

            var existingToken = CompoundCalculationService.NormalizeUnitToken(
                existingSymbol ?? existingName);
            var currentToken = CompoundCalculationService.NormalizeUnitToken(
                current.MeasurementSymbol ?? current.MeasurementName);

            return !string.IsNullOrWhiteSpace(existingToken) &&
                string.Equals(
                    existingToken,
                    currentToken,
                    StringComparison.Ordinal);
        }

        private static bool DecimalEquals(decimal? left, decimal? right)
        {
            if (!left.HasValue && !right.HasValue) return true;
            if (!left.HasValue || !right.HasValue) return false;
            return Math.Abs(left.Value - right.Value) <= 0.0001m;
        }

        private async Task<MstDrug> GetDrugAsync(
            Guid drugId,
            bool mustAllowCompound,
            CancellationToken cancellationToken)
        {
            var drug = await _dbContext.Set<MstDrug>()
                .AsNoTracking()
                .Include(x => x.DrugCategory)
                .Include(x => x.StrengthMeasurement)
                .Include(x => x.BaseUnitMeasurement)
                .Include(x => x.DispenseUnitMeasurement)
                .Include(x => x.DefaultDoseUnitMeasurement)
                .FirstOrDefaultAsync(x => x.Id == drugId &&
                                          !x.IsDelete &&
                                          x.IsActive &&
                                          x.IsPrescribable,
                    cancellationToken)
                ?? throw new InvalidOperationException("Obat tidak ditemukan atau tidak dapat diresepkan.");

            if (mustAllowCompound && !drug.IsCompoundIngredientAllowed)
                throw new InvalidOperationException($"Obat {drug.DrugName} tidak diizinkan sebagai bahan racikan.");

            return drug;
        }

        private async Task<MstMeasurement?> GetMeasurementAsync(
            Guid? measurementId,
            CancellationToken cancellationToken)
        {
            if (!measurementId.HasValue || measurementId.Value == Guid.Empty)
                return null;

            return await _dbContext.Set<MstMeasurement>()
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == measurementId.Value &&
                                          !x.IsDelete &&
                                          x.IsActive &&
                                          x.IsForDrug,
                    cancellationToken)
                ?? throw new InvalidOperationException("Satuan obat tidak ditemukan atau tidak aktif.");
        }

        private async Task<MstMeasurement?> ResolveMeasurementAsync(
            Guid? measurementId,
            string? measurementNameOrSymbol,
            CancellationToken cancellationToken)
        {
            var byId = await GetMeasurementAsync(measurementId, cancellationToken);
            if (byId != null) return byId;

            var token = CompoundCalculationService.NormalizeUnitToken(
                measurementNameOrSymbol);
            if (string.IsNullOrWhiteSpace(token)) return null;

            var candidates = await _dbContext.Set<MstMeasurement>()
                .AsNoTracking()
                .Where(x => !x.IsDelete && x.IsActive && x.IsForDrug)
                .ToListAsync(cancellationToken);

            return candidates
                .OrderByDescending(x => string.Equals(
                    CompoundCalculationService.NormalizeUnitToken(x.MeasurementSymbol),
                    token,
                    StringComparison.Ordinal))
                .ThenBy(x => x.MeasurementName)
                .FirstOrDefault(x =>
                    string.Equals(
                        CompoundCalculationService.NormalizeUnitToken(x.MeasurementSymbol),
                        token,
                        StringComparison.Ordinal) ||
                    string.Equals(
                        CompoundCalculationService.NormalizeUnitToken(x.MeasurementName),
                        token,
                        StringComparison.Ordinal));
        }

        private static void ValidateCompoundHeader(
            AutosavePrescriptionCompoundRequest request,
            MstMeasurement? finalQuantityUnit)
        {
            if (request.CalculationMode is CompoundCalculationMode.FinalWeight or
                CompoundCalculationMode.FinalVolume)
            {
                if (!request.FinalQuantity.HasValue || request.FinalQuantity.Value <= 0)
                    throw new InvalidOperationException(
                        "Jumlah akhir racikan wajib diisi untuk mode berat atau volume akhir.");

                if (finalQuantityUnit == null &&
                    string.IsNullOrWhiteSpace(request.FinalQuantityUnitName))
                {
                    throw new InvalidOperationException(
                        "Satuan jumlah akhir racikan wajib diisi.");
                }
            }
        }

        private static CompoundUnitDescriptor? ToUnitDescriptor(
            MstMeasurement? measurement)
            => measurement == null
                ? null
                : CompoundUnitDescriptor.Create(
                    measurement.Id,
                    measurement.MeasurementName,
                    measurement.MeasurementSymbol);

        private static CompoundUnitDescriptor? ToUnitDescriptor(
            Guid? id,
            string? name,
            string? symbol)
            => CompoundUnitDescriptor.Create(id, name, symbol);

        private static string? BuildCalculationNote(
            string? calculationNote,
            string? parserWarning,
            IEnumerable<string>? warnings)
        {
            var notes = new List<string>();
            if (!string.IsNullOrWhiteSpace(calculationNote))
                notes.Add(calculationNote.Trim());
            if (!string.IsNullOrWhiteSpace(parserWarning))
                notes.Add(parserWarning.Trim());
            if (warnings != null)
                notes.AddRange(warnings.Where(x => !string.IsNullOrWhiteSpace(x)));

            return notes.Count == 0
                ? null
                : string.Join("; ", notes.Distinct(StringComparer.OrdinalIgnoreCase));
        }

        private static void ApplyDrugSnapshot(PhmPrescriptionItem entity, MstDrug drug)
        {
            entity.DrugCodeSnapshot = drug.DrugCode;
            entity.DrugNameSnapshot = drug.DrugName;
            entity.GenericNameSnapshot = drug.GenericName;
            entity.DrugCategoryNameSnapshot = drug.DrugCategory?.DrugCategoryName;
            entity.DrugFormSnapshot = drug.DrugForm;
            entity.StrengthSnapshot = drug.Strength;
            entity.RouteSnapshot = drug.Route;
            entity.IsFormularySnapshot = drug.IsFormulary;
            entity.IsGenericSnapshot = drug.IsGeneric;
            entity.IsAntibioticSnapshot = drug.IsAntibiotic;
            entity.IsNarcoticSnapshot = drug.IsNarcotic;
            entity.IsPsychotropicSnapshot = drug.IsPsychotropic;
            entity.IsHighAlertSnapshot = drug.IsHighAlert;
        }

        private static void ApplyDrugSnapshot(PhmPrescriptionCompoundItem entity, MstDrug drug)
        {
            entity.DrugCodeSnapshot = drug.DrugCode;
            entity.DrugNameSnapshot = drug.DrugName;
            entity.GenericNameSnapshot = drug.GenericName;
            entity.DrugCategoryNameSnapshot = drug.DrugCategory?.DrugCategoryName;
            entity.DrugFormSnapshot = drug.DrugForm;
            entity.StrengthSnapshot = drug.Strength;
            entity.RouteSnapshot = drug.Route;
            entity.IsFormularySnapshot = drug.IsFormulary;
            entity.IsGenericSnapshot = drug.IsGeneric;
            entity.IsAntibioticSnapshot = drug.IsAntibiotic;
            entity.IsNarcoticSnapshot = drug.IsNarcotic;
            entity.IsPsychotropicSnapshot = drug.IsPsychotropic;
            entity.IsHighAlertSnapshot = drug.IsHighAlert;
            entity.IsAllowFractionalSourceSnapshot = drug.IsAllowFractionalDispense;
        }

        private static void ApplyCoverage(PhmPrescriptionItem entity, InsuranceCoverageResult coverage)
        {
            entity.TariffId = coverage.TariffId;
            entity.InsuranceTariffId = coverage.InsuranceTariffId;
            entity.InsuranceCoverageRuleId = coverage.InsuranceCoverageRuleId;
            entity.HospitalUnitPrice = coverage.HospitalUnitPrice;
            entity.ContractUnitPrice = coverage.ContractUnitPrice;
            entity.UnitPrice = coverage.UnitPrice;
            entity.TotalPrice = coverage.TotalPrice;
            entity.PricingSource = coverage.PricingSource;
            entity.IsCoverageApplicable = coverage.IsCoverageApplicable;
            entity.IsCoveredByInsurance = coverage.IsCovered;
            entity.CoverageStatus = coverage.CoverageStatus;
            entity.CoveragePercent = coverage.CoveragePercent;
            entity.CoveredAmount = coverage.CoveredAmount;
            entity.PatientPayAmount = coverage.PatientPayAmount;
            entity.CoPaymentAmount = coverage.CoPaymentAmount;
            entity.IsNeedApproval = coverage.IsNeedApproval;
            if (!entity.IsNeedApproval) entity.IsApproved = false;
            entity.IsNeedGuaranteeLetter = coverage.IsNeedGuaranteeLetter;
            entity.IsAllowExcessPaymentByPatient = coverage.IsAllowExcessPaymentByPatient;
            entity.CoverageNote = coverage.CoverageNote;
        }

        private static void ApplyCoverage(PhmPrescriptionCompoundItem entity, InsuranceCoverageResult coverage)
        {
            entity.TariffId = coverage.TariffId;
            entity.InsuranceTariffId = coverage.InsuranceTariffId;
            entity.InsuranceCoverageRuleId = coverage.InsuranceCoverageRuleId;
            entity.HospitalUnitPrice = coverage.HospitalUnitPrice;
            entity.ContractUnitPrice = coverage.ContractUnitPrice;
            entity.UnitPrice = coverage.UnitPrice;
            entity.TotalPrice = coverage.TotalPrice;
            entity.PricingSource = coverage.PricingSource;
            entity.IsCoverageApplicable = coverage.IsCoverageApplicable;
            entity.IsCoveredByInsurance = coverage.IsCovered;
            entity.CoverageStatus = coverage.CoverageStatus;
            entity.CoveragePercent = coverage.CoveragePercent;
            entity.CoveredAmount = coverage.CoveredAmount;
            entity.PatientPayAmount = coverage.PatientPayAmount;
            entity.CoPaymentAmount = coverage.CoPaymentAmount;
            entity.IsNeedApproval = coverage.IsNeedApproval;
            if (!entity.IsNeedApproval) entity.IsApproved = false;
            entity.IsNeedGuaranteeLetter = coverage.IsNeedGuaranteeLetter;
            entity.IsAllowExcessPaymentByPatient = coverage.IsAllowExcessPaymentByPatient;
            entity.CoverageNote = coverage.CoverageNote;
        }

        private static void SoftDelete(IdentityModel entity, Guid actorUserId, DateTime now)
        {
            entity.IsDelete = true;
            entity.DeleteDateTime = now;
            entity.DeleteBy = actorUserId;
            entity.UpdateDateTime = now;
            entity.UpdateBy = actorUserId;
        }

        private static PrescriptionWorkspaceResponse MapWorkspace(PhmPrescription x)
        {
            return new PrescriptionWorkspaceResponse
            {
                PrescriptionId = x.Id,
                PrescriptionNumber = x.PrescriptionNumber,
                EncounterId = x.EncounterId,
                EncounterNumber = x.Encounter?.EncounterNumber ?? string.Empty,
                ConsultationId = x.ConsultationId,
                ConsultationNumber = x.Consultation?.ConsultationNumber ?? string.Empty,
                PatientId = x.PatientId,
                PatientName = x.Patient?.FullName ?? string.Empty,
                MedicalRecordNumber = x.Patient?.MedicalRecordNumber ?? string.Empty,
                DoctorId = x.DoctorId,
                DoctorName = x.Doctor?.FullName ?? string.Empty,
                ServiceUnitId = x.ServiceUnitId,
                ServiceUnitName = x.ServiceUnit?.ServiceUnitName ?? string.Empty,
                ClinicId = x.ClinicId,
                ClinicName = x.Clinic?.ClinicName,
                PaymentType = x.PaymentTypeSnapshot,
                PaymentTypeName = x.PaymentTypeSnapshot.ToString(),
                PaymentSourceName = x.PaymentSourceNameSnapshot,
                InsuranceProviderName = x.InsuranceProviderNameSnapshot,
                BenefitPlanName = x.BenefitPlanNameSnapshot,
                PatientClassName = x.PatientClassNameSnapshot,
                PrescriptionStatus = x.PrescriptionStatus,
                PaymentStatus = x.PaymentStatus,
                FulfillmentStatus = x.FulfillmentStatus,
                PrescriptionDateTime = x.PrescriptionDateTime,
                ClinicalNote = x.ClinicalNote,
                DoctorInstruction = x.DoctorInstruction,
                CanEdit = x.PrescriptionStatus == PrescriptionStatus.Draft &&
                          x.PaymentStatus == PrescriptionPaymentStatus.NotBilled &&
                          !x.IsCancel,
                LastUpdatedAt = x.UpdateDateTime,
                Consultation = new PrescriptionConsultationContextResponse
                {
                    ChiefComplaint = x.Consultation?.ChiefComplaint,
                    DiagnosisText = x.Consultation?.DiagnosisText,
                    PrimaryDiagnosisText = x.Consultation?.PrimaryDiagnosisText,
                    SecondaryDiagnosisText = x.Consultation?.SecondaryDiagnosisText,
                    Subjective = x.Consultation?.Subjective,
                    Objective = x.Consultation?.Objective,
                    Assessment = x.Consultation?.Assessment,
                    Plan = x.Consultation?.Plan,
                    Weight = x.Consultation?.Weight,
                    Height = x.Consultation?.Height,
                    BMI = x.Consultation?.BMI
                },
                Summary = new PrescriptionWorkspaceSummaryResponse
                {
                    RegularItemCount = x.RegularItemCount,
                    CompoundCount = x.CompoundCount,
                    CompoundIngredientCount = x.CompoundIngredientCount,
                    TotalItemCount = x.TotalItemCount,
                    TotalPrice = x.TotalPrice,
                    CoveredAmount = x.CoveredAmount,
                    PatientPayAmount = x.PatientPayAmount,
                    IsNeedApproval = x.IsNeedApproval,
                    IsApproved = x.IsApproved
                },
                Items = x.Items.OrderBy(i => i.SortOrder).ThenBy(i => i.CreateDateTime)
                    .Select(MapItem).ToList(),
                Compounds = x.Compounds.OrderBy(c => c.SortOrder).ThenBy(c => c.CreateDateTime)
                    .Select(MapCompound).ToList()
            };
        }

        private static PrescriptionWorkspaceItemResponse MapItem(PhmPrescriptionItem x) => new()
        {
            Id = x.Id,
            DrugId = x.DrugId,
            DrugCode = x.DrugCodeSnapshot,
            DrugName = x.DrugNameSnapshot,
            GenericName = x.GenericNameSnapshot,
            DrugForm = x.DrugFormSnapshot,
            Strength = x.StrengthSnapshot,
            Dose = x.Dose,
            DoseUnitMeasurementId = x.DoseUnitMeasurementId,
            DoseUnitName = x.DoseUnitNameSnapshot,
            DoseUnitSymbol = x.DoseUnitSymbolSnapshot,
            FrequencyCode = x.FrequencyCode,
            FrequencyText = x.FrequencyText,
            FrequencyPerDay = x.FrequencyPerDay,
            DurationValue = x.DurationValue,
            DurationUnit = x.DurationUnit,
            IsAsNeeded = x.IsAsNeeded,
            AdministrationTime = x.AdministrationTime,
            Signa = x.Signa,
            AdministrationInstruction = x.AdministrationInstruction,
            DoctorNote = x.DoctorNote,
            Quantity = x.Quantity,
            DispenseUnitMeasurementId = x.DispenseUnitMeasurementId,
            DispenseUnitName = x.DispenseUnitNameSnapshot,
            DispenseUnitSymbol = x.DispenseUnitSymbolSnapshot,
            TariffId = x.TariffId,
            InsuranceTariffId = x.InsuranceTariffId,
            InsuranceCoverageRuleId = x.InsuranceCoverageRuleId,
            PricingQuantity = x.Quantity,
            HospitalUnitPrice = x.HospitalUnitPrice,
            ContractUnitPrice = x.ContractUnitPrice,
            UnitPrice = x.UnitPrice,
            TotalPrice = x.TotalPrice,
            HospitalTotalPrice = Math.Round(
                x.HospitalUnitPrice * x.Quantity,
                2,
                MidpointRounding.AwayFromZero),
            PricingSource = x.PricingSource,
            IsCoverageApplicable = x.IsCoverageApplicable,
            IsCovered = x.IsCoveredByInsurance,
            CoverageStatus = x.CoverageStatus,
            CoveragePercent = x.CoveragePercent,
            CoveredAmount = x.CoveredAmount,
            PatientPayAmount = x.PatientPayAmount,
            CoPaymentAmount = x.CoPaymentAmount,
            IsNeedApproval = x.IsNeedApproval,
            IsApproved = x.IsApproved,
            IsNeedGuaranteeLetter = x.IsNeedGuaranteeLetter,
            CoverageNote = x.CoverageNote,
            SortOrder = x.SortOrder
        };

        private static PrescriptionWorkspaceCompoundResponse MapCompound(PhmPrescriptionCompound x) => new()
        {
            Id = x.Id,
            CompoundName = x.CompoundName,
            CompoundForm = x.CompoundForm,
            CalculationMode = x.CalculationMode,
            CalculationModeName = x.CalculationMode.ToString(),
            TotalPackage = x.TotalPackage,
            PackageUnitMeasurementId = x.PackageUnitMeasurementId,
            PackageUnitName = x.PackageUnitNameSnapshot,
            PackageUnitSymbol = x.PackageUnitSymbolSnapshot,
            FinalQuantity = x.FinalQuantity,
            FinalQuantityMeasurementId = x.FinalQuantityMeasurementId,
            FinalQuantityUnitName = x.FinalQuantityUnitNameSnapshot,
            FinalQuantityUnitSymbol = x.FinalQuantityUnitSymbolSnapshot,
            DosePerUse = x.DosePerUse,
            DoseUnitMeasurementId = x.DoseUnitMeasurementId,
            DoseUnitName = x.DoseUnitNameSnapshot,
            DoseUnitSymbol = x.DoseUnitSymbolSnapshot,
            FrequencyCode = x.FrequencyCode,
            FrequencyText = x.FrequencyText,
            FrequencyPerDay = x.FrequencyPerDay,
            DurationValue = x.DurationValue,
            DurationUnit = x.DurationUnit,
            IsAsNeeded = x.IsAsNeeded,
            AdministrationTime = x.AdministrationTime,
            Signa = x.Signa,
            CompoundingInstruction = x.CompoundingInstruction,
            AdministrationInstruction = x.AdministrationInstruction,
            DoctorNote = x.DoctorNote,
            IngredientCount = x.IngredientCount,
            TotalPrice = x.TotalPrice,
            CoveredAmount = x.CoveredAmount,
            PatientPayAmount = x.PatientPayAmount,
            IsNeedApproval = x.IsNeedApproval,
            IsApproved = x.IsApproved,
            IsNeedGuaranteeLetter = x.IsNeedGuaranteeLetter,
            SortOrder = x.SortOrder,
            Items = x.Items.OrderBy(i => i.SortOrder).ThenBy(i => i.CreateDateTime)
                .Select(MapCompoundItem).ToList()
        };

        private static PrescriptionWorkspaceCompoundItemResponse MapCompoundItem(PhmPrescriptionCompoundItem x) => new()
        {
            Id = x.Id,
            DrugId = x.DrugId,
            DrugCode = x.DrugCodeSnapshot,
            DrugName = x.DrugNameSnapshot,
            GenericName = x.GenericNameSnapshot,
            DrugForm = x.DrugFormSnapshot,
            Strength = x.StrengthSnapshot,
            IsAllowFractionalSource = x.IsAllowFractionalSourceSnapshot,
            CalculationMode = x.CalculationMode,
            CalculationModeName = x.CalculationMode.ToString(),
            IngredientRole = x.IngredientRole,
            IngredientRoleName = x.IngredientRole.ToString(),
            TargetValue = x.TargetValue,
            TargetUnitMeasurementId = x.TargetUnitMeasurementId,
            TargetUnitName = x.TargetUnitNameSnapshot,
            TargetUnitSymbol = x.TargetUnitSymbolSnapshot,
            TargetConcentrationUnit = x.TargetConcentrationUnit,
            CalculatedActiveAmount = x.CalculatedActiveAmount,
            CalculatedActiveUnitMeasurementId = x.CalculatedActiveUnitMeasurementId,
            CalculatedActiveUnitName = x.CalculatedActiveUnitNameSnapshot,
            CalculatedActiveUnitSymbol = x.CalculatedActiveUnitSymbolSnapshot,
            SourceStrengthValue = x.SourceStrengthValue,
            SourceStrengthMeasurementId = x.SourceStrengthMeasurementId,
            SourceStrengthUnitName = x.SourceStrengthUnitNameSnapshot,
            SourceStrengthUnitSymbol = x.SourceStrengthUnitSymbolSnapshot,
            SourceContentQuantity = x.SourceContentQuantity,
            SourceContentUnitMeasurementId = x.SourceContentUnitMeasurementId,
            SourceContentUnitName = x.SourceContentUnitNameSnapshot,
            SourceContentUnitSymbol = x.SourceContentUnitSymbolSnapshot,
            TheoreticalSourceQuantity = x.TheoreticalSourceQuantity,
            VerifiedSourceQuantity = x.VerifiedSourceQuantity,
            IsQuantitySufficientToFinal = x.IsQuantitySufficientToFinal,
            CalculationStatus = x.CalculationStatus,
            CalculationNote = x.CalculationNote,
            AmountPerPackage = x.AmountPerPackage,
            TotalQuantity = x.TotalQuantity,
            QuantityUnitMeasurementId = x.QuantityUnitMeasurementId,
            QuantityUnitName = x.QuantityUnitNameSnapshot,
            QuantityUnitSymbol = x.QuantityUnitSymbolSnapshot,
            IngredientInstruction = x.IngredientInstruction,
            TariffId = x.TariffId,
            InsuranceTariffId = x.InsuranceTariffId,
            InsuranceCoverageRuleId = x.InsuranceCoverageRuleId,
            PricingQuantity = x.PricingQuantity,
            HospitalUnitPrice = x.HospitalUnitPrice,
            ContractUnitPrice = x.ContractUnitPrice,
            UnitPrice = x.UnitPrice,
            TotalPrice = x.TotalPrice,
            HospitalTotalPrice = Math.Round(
                x.HospitalUnitPrice * x.PricingQuantity,
                2,
                MidpointRounding.AwayFromZero),
            PricingSource = x.PricingSource,
            IsCoverageApplicable = x.IsCoverageApplicable,
            IsCovered = x.IsCoveredByInsurance,
            CoverageStatus = x.CoverageStatus,
            CoveragePercent = x.CoveragePercent,
            CoveredAmount = x.CoveredAmount,
            PatientPayAmount = x.PatientPayAmount,
            CoPaymentAmount = x.CoPaymentAmount,
            IsNeedApproval = x.IsNeedApproval,
            IsApproved = x.IsApproved,
            IsNeedGuaranteeLetter = x.IsNeedGuaranteeLetter,
            CoverageNote = x.CoverageNote,
            SortOrder = x.SortOrder
        };

        private static Guid? ResolveMeasurementId(params Guid?[] candidates)
        {
            foreach (var candidate in candidates)
            {
                if (candidate.HasValue && candidate.Value != Guid.Empty)
                    return candidate.Value;
            }

            return null;
        }

        private static string? NormalizeText(string? value) =>
            string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    public class PrescriptionAutosaveConflictException : Exception
    {
        public PrescriptionAutosaveConflictException(string message) : base(message) { }
    }
}
