using System.Globalization;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.HealthServices.BloodBankManagement.Models;
using QuilvianSystemBackend.Areas.HealthServices.ClinicalManagement.Models;
using QuilvianSystemBackend.Areas.HealthServices.ClinicalManagement.Services;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Operational.Constants;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Models;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Enums;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Services;
using QuilvianSystemBackend.Areas.HealthServices.OperatingRoomManagement.Enums;
using QuilvianSystemBackend.Areas.HealthServices.OperatingRoomManagement.Models;
using QuilvianSystemBackend.Areas.HealthServices.OpticalManagement.Enums;
using QuilvianSystemBackend.Areas.HealthServices.OpticalManagement.Models;
using QuilvianSystemBackend.Areas.HealthServices.PharmacyManagement.Enums;
using QuilvianSystemBackend.Areas.HealthServices.RadiologyManagement.Enums;
using QuilvianSystemBackend.Areas.HealthServices.RadiologyManagement.Models;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Services;

/// <summary>
/// Menetapkan harga item invoice dari katalog tarif untuk fakta pelayanan Rawat Jalan
/// (<c>RJ-E2E-DEC-006</c>, <c>02-backend-architecture.md</c> V2.7.4).
///
/// Jumlah berasal dari fakta klinis (kebenaran klinis); harga berasal dari <see cref="MstTariff"/>
/// yang berlaku pada waktu pelayanan (kebenaran finansial). Harga yang dikirim modul klinis di
/// <c>TariffSnapshot</c> sengaja tidak dibaca. Bila tarif tidak ditemukan, resolver tidak pernah
/// mengarang Rp0 — hasilnya penolakan yang diteruskan ke antrean rekonsiliasi.
/// </summary>
public sealed class BillingSourceTariffResolver
{
    private readonly ApplicationDbContext _dbContext;

    public BillingSourceTariffResolver(ApplicationDbContext dbContext) => _dbContext = dbContext;

    public async Task<BillingTariffResolution> ResolveAsync(
        BillingTariffResolutionRequest request,
        CancellationToken cancellationToken)
    {
        return request.SourceDomain switch
        {
            BillingBridgeSourceDomains.Procedure => await ResolveProcedureAsync(request, cancellationToken),
            BillingBridgeSourceDomains.Laboratory => await ResolveLaboratoryAsync(request, cancellationToken),
            BillingBridgeSourceDomains.Radiology => await ResolveRadiologyAsync(request, cancellationToken),
            BillingBridgeSourceDomains.Consultation => await ResolveConsultationAsync(request, cancellationToken),
            BillingBridgeSourceDomains.Pharmacy => await ResolvePharmacyAsync(request, cancellationToken),
            BillingBridgeSourceDomains.OperatingRoom => await ResolveOperatingRoomAsync(request, cancellationToken),
            BillingBridgeSourceDomains.EquipmentUsage => await ResolveEquipmentUsageAsync(request, cancellationToken),
            BillingBridgeSourceDomains.BloodBank => await ResolveBloodBankAsync(request, cancellationToken),
            BillingBridgeSourceDomains.Consumable => await ResolveConsumableAsync(request, cancellationToken),
            BillingBridgeSourceDomains.Optical => await ResolveOpticalAsync(request, cancellationToken),
            BillingBridgeSourceDomains.PhysicianVisit => await ResolvePhysicianVisitAsync(request, cancellationToken),
            _ => BillingTariffResolution.Pending(
                BillingBridgeCodes.SourcePendingSupport,
                $"Penetapan tarif untuk {request.SourceDomain} belum tersedia pada jembatan.")
        };
    }

    private Task<BillingTariffResolution> ResolveEquipmentUsageAsync(BillingTariffResolutionRequest request, CancellationToken cancellationToken)
    {
        return Task.FromResult(BillingTariffResolution.NotBillable(
            BillingBridgeCodes.NotBillable,
            "Fitur pemakaian alat medis terpisah telah dinonaktifkan; pemakaian alkes ditagihkan melalui jalur Farmasi (Obat/Alkes)."));
    }

    /// <summary>
    /// Tindakan Bank Darah (<c>BE-BKC-FIX-018</c>, K-06, <c>DEC-BD-016</c>): satu baris per tindakan
    /// selesai, berapa pun kantongnya. Harga dibaca ulang dari <see cref="MstTariff"/> yang berlaku
    /// pada waktu tindakan — rujukan tarif yang dibekukan Bank Darah dipakai lebih dulu, lalu tarif
    /// tindakan rujukannya — bukan dari <c>TariffAmountSnapshot</c> klinis, sama seperti sumber lain.
    /// </summary>
    private async Task<BillingTariffResolution> ResolveBloodBankAsync(
        BillingTariffResolutionRequest request,
        CancellationToken cancellationToken)
    {
        if (request.SourceItemId is not { } procedureId || procedureId == Guid.Empty)
            return BillingTariffResolution.Rejected(BillingBridgeCodes.SourceNotFound, "Tindakan Bank Darah tidak dikenali.");

        var procedure = await _dbContext.Set<BbkBloodBankProcedure>().AsNoTracking()
            .Where(x => x.Id == procedureId && x.BloodOrderId == request.SourceAggregateId && !x.IsDelete)
            .Select(x => new { x.TariffId, x.ProcedureRefId, x.PatientClassId })
            .FirstOrDefaultAsync(cancellationToken);
        if (procedure is null)
            return BillingTariffResolution.Rejected(BillingBridgeCodes.SourceNotFound, "Tindakan Bank Darah sumber tidak ditemukan.");

        var patientClassId = procedure.PatientClassId != Guid.Empty ? procedure.PatientClassId : request.PatientClassId;
        var selection = await FindTariffSelectionAsync(
            procedure.TariffId, procedure.ProcedureRefId, request.EncounterClinicId,
            patientClassId, request.OccurredAt, cancellationToken);
        return BuildFromSelection(selection, 1m);
    }

    /// <summary>
    /// Pemakaian obat/BMHP tanpa resep (<c>BE-BKC-FIX-017</c>, K-04): satu baris per butir pemakaian,
    /// jumlah dari fakta (jumlah yang benar-benar dicatat, atau sisa setelah retur), harga dari tarif
    /// obat/alkes yang berlaku pada waktu pemakaian. Pemakaian yang menempel pada resep tidak
    /// pernah ditagih dari sini — penyerahan resep sudah ditagih lewat sumber resep.
    /// </summary>
    private async Task<BillingTariffResolution> ResolveConsumableAsync(
        BillingTariffResolutionRequest request,
        CancellationToken cancellationToken)
    {
        if (request.SourceItemId is not { } itemId || itemId == Guid.Empty)
            return BillingTariffResolution.Rejected(BillingBridgeCodes.SourceNotFound, "Butir pemakaian tidak dikenali.");

        var item = await _dbContext.PhmDrugUsageItems.AsNoTracking()
            .Where(x => x.Id == itemId && x.DrugUsageId == request.SourceAggregateId && !x.IsDelete)
            .Select(x => new { x.DrugId, x.Quantity, x.DrugUsage!.PrescriptionId, x.DrugUsage.Status })
            .FirstOrDefaultAsync(cancellationToken);
        if (item is null)
            return BillingTariffResolution.Rejected(BillingBridgeCodes.SourceNotFound, "Butir pemakaian obat sumber tidak ditemukan.");
        if (item.PrescriptionId is not null)
            return BillingTariffResolution.NotBillable(BillingBridgeCodes.NotBillable,
                "Pemakaian ini adalah penyerahan resep; tagihannya mengikuti resep.");
        if (item.Status is not (DrugUsageStatus.NotBilled or DrugUsageStatus.Billed))
            return BillingTariffResolution.Rejected(BillingBridgeCodes.SourceRejected,
                "Pemakaian belum dicatat; draft tidak ditagihkan.");

        var tariff = await FindDrugTariffAsync(
            null, item.DrugId, request.EncounterClinicId, request.PatientClassId,
            request.OccurredAt, cancellationToken);
        if (tariff is null)
            return BillingTariffResolution.Rejected(
                BillingBridgeCodes.TariffNotFound,
                "Tarif obat/alkes pemakaian ini belum tersedia pada tanggal pemakaian. Lengkapi tarif, lalu kirim ulang.");

        return Build(tariff, request.FactQuantity is > 0 ? request.FactQuantity.Value : item.Quantity);
    }

    /// <summary>
    /// Optik (<c>BE-OPT-030</c>, <c>INT-OPT-04</c>, <c>OPT-APR-001</c>/<c>011</c>). Jenis fakta menentukan sumber harga:
    /// <list type="bullet">
    /// <item>pemeriksaan refraksi — tarif tindakan <c>SourceItemId</c> ("Pemeriksaan Refraksi"), jumlah 1;</item>
    /// <item>barang pesanan — tarif obat/alkes dari <c>DrugId</c> baris pesanan (<see cref="FindDrugTariffAsync"/>),
    /// jumlah dari fakta atau baris.</item>
    /// </list>
    /// Optik tidak pernah menyimpan harga (<c>QBE-ENT-003</c>); harga selalu dibaca di sini pada tanggal pelayanan.
    /// </summary>
    private async Task<BillingTariffResolution> ResolveOpticalAsync(
        BillingTariffResolutionRequest request,
        CancellationToken cancellationToken)
    {
        if (request.EffectType == BillingSourceContract.OpticalExamChargeEffectType)
        {
            if (request.SourceItemId is not { } procedureId || procedureId == Guid.Empty)
                return BillingTariffResolution.Rejected(BillingBridgeCodes.SourceNotFound,
                    "Tindakan pemeriksaan refraksi tidak dikenali pada fakta Optik.");

            var examStatus = await _dbContext.Set<OptRefractionExam>().AsNoTracking()
                .Where(x => x.Id == request.SourceAggregateId && !x.IsDelete)
                .Select(x => (OptRefractionExamStatus?)x.Status)
                .FirstOrDefaultAsync(cancellationToken);
            if (examStatus is null)
                return BillingTariffResolution.Rejected(BillingBridgeCodes.SourceNotFound, "Pemeriksaan refraksi sumber tidak ditemukan.");
            if (examStatus != OptRefractionExamStatus.Final)
                return BillingTariffResolution.Rejected(BillingBridgeCodes.SourceRejected,
                    "Pemeriksaan refraksi belum final; pemeriksaan yang belum final tidak ditagihkan.");

            var examSelection = await FindTariffSelectionAsync(
                null, procedureId, request.EncounterClinicId, request.PatientClassId, request.OccurredAt, cancellationToken);
            return BuildFromSelection(examSelection, 1m);
        }

        if (request.EffectType != BillingSourceContract.OpticalItemChargeEffectType)
            return BillingTariffResolution.Rejected(BillingBridgeCodes.SourceRejected, "Jenis fakta Optik tidak dikenali.");

        if (request.SourceItemId is not { } itemId || itemId == Guid.Empty)
            return BillingTariffResolution.Rejected(BillingBridgeCodes.SourceNotFound, "Baris pesanan Optik tidak dikenali.");

        var item = await _dbContext.Set<OptOrderItem>().AsNoTracking()
            .Where(x => x.Id == itemId && x.OrderId == request.SourceAggregateId && !x.IsDelete)
            .Select(x => new { x.DrugId, x.Quantity, x.Order!.IsRemake })
            .FirstOrDefaultAsync(cancellationToken);
        if (item is null)
            return BillingTariffResolution.Rejected(BillingBridgeCodes.SourceNotFound, "Baris pesanan Optik sumber tidak ditemukan.");

        // Remake garansi tidak ditagih (INT-OPT-04 "Tidak diterbitkan"). Optik memang tidak menerbitkannya;
        // penjagaan ini memastikan fakta yang terlanjur terbit tidak menjadi tagihan.
        if (item.IsRemake)
            return BillingTariffResolution.NotBillable(BillingBridgeCodes.NotBillable,
                "Pesanan remake garansi tidak ditagihkan.");

        var tariff = await FindDrugTariffAsync(
            null, item.DrugId, request.EncounterClinicId, request.PatientClassId, request.OccurredAt, cancellationToken);
        if (tariff is null)
            return BillingTariffResolution.Rejected(
                BillingBridgeCodes.TariffNotFound,
                "Tarif barang Optik ini belum tersedia pada tanggal pesanan. Lengkapi tarif, lalu kirim ulang.");

        return Build(tariff, request.FactQuantity is > 0 ? request.FactQuantity.Value : item.Quantity);
    }

    private async Task<BillingTariffResolution> ResolveProcedureAsync(
        BillingTariffResolutionRequest request,
        CancellationToken cancellationToken)
    {
        var procedure = await _dbContext.Set<TrxPatientProcedure>().AsNoTracking()
            .Where(x => x.Id == request.SourceAggregateId)
            .Select(x => new { x.TariffId, x.ProcedureId, x.ClinicId, x.Quantity, x.IsFreeOfCharge, x.IsBillable })
            .FirstOrDefaultAsync(cancellationToken);
        if (procedure is null)
            return BillingTariffResolution.Rejected(BillingBridgeCodes.SourceNotFound, "Tindakan sumber tidak ditemukan.");

        // Tindakan gratis atau yang ditandai tidak ditagihkan memang tidak masuk invoice.
        if (procedure.IsFreeOfCharge || !procedure.IsBillable)
            return BillingTariffResolution.NotBillable(BillingBridgeCodes.NotBillable, "Tindakan ditandai gratis atau tidak ditagihkan.");

        var quantity = request.FactQuantity is > 0 ? request.FactQuantity.Value : procedure.Quantity;
        var selection = await FindTariffSelectionAsync(
            procedure.TariffId, procedure.ProcedureId, procedure.ClinicId ?? request.EncounterClinicId,
            request.PatientClassId, request.OccurredAt, cancellationToken);
        return BuildFromSelection(selection, quantity);
    }

    private async Task<BillingTariffResolution> ResolveLaboratoryAsync(
        BillingTariffResolutionRequest request,
        CancellationToken cancellationToken)
    {
        var examination = await _dbContext.Set<LabExamination>().AsNoTracking()
            .Where(x => x.Id == request.SourceItemId)
            .Select(x => new { x.TariffId, x.ProcedureId })
            .FirstOrDefaultAsync(cancellationToken);

        Guid? procedureId = examination?.ProcedureId;
        Guid? tariffId = examination?.TariffId;

        if (examination is null)
        {
            var orderedProc = await _dbContext.Set<LabOrderedProcedure>().AsNoTracking()
                .Where(x => x.Id == request.SourceItemId || (x.LabOrderId == request.SourceAggregateId && x.ProcedureId == request.SourceItemId))
                .Select(x => new { x.ProcedureId })
                .FirstOrDefaultAsync(cancellationToken);

            if (orderedProc != null)
            {
                procedureId = orderedProc.ProcedureId;
            }
            else
            {
                var order = await _dbContext.Set<LabOrder>().AsNoTracking()
                    .Where(x => x.Id == request.SourceAggregateId || x.Id == request.SourceItemId)
                    .Select(x => new { x.ProcedureId })
                    .FirstOrDefaultAsync(cancellationToken);

                if (order != null)
                {
                    procedureId = order.ProcedureId;
                }
            }
        }

        if (procedureId is null)
            return BillingTariffResolution.Rejected(BillingBridgeCodes.SourceNotFound, "Pemeriksaan laboratorium sumber tidak ditemukan.");

        var selection = await FindTariffSelectionAsync(
            tariffId, procedureId.Value, request.EncounterClinicId,
            request.PatientClassId, request.OccurredAt, cancellationToken);
        return BuildFromSelection(selection, 1m);
    }

    private async Task<BillingTariffResolution> ResolveRadiologyAsync(
        BillingTariffResolutionRequest request,
        CancellationToken cancellationToken)
    {
        var study = await _dbContext.Set<RadStudy>().AsNoTracking()
            .Where(x => x.Id == request.SourceItemId)
            .Select(x => new { x.RadOrderId, x.RepeatCause })
            .FirstOrDefaultAsync(cancellationToken);

        Guid? procedureId = null;
        if (study != null)
        {
            // RJ-BIL-GATE-DEC-004: pengulangan karena kesalahan rumah sakit tidak menambah tagihan pasien.
            if (study.RepeatCause == RadRepeatCause.InternalHospitalError)
                return BillingTariffResolution.NotBillable(
                    BillingBridgeCodes.RepeatInternalError,
                    "Pengulangan pemeriksaan karena kesalahan rumah sakit tidak ditagihkan.");

            procedureId = await _dbContext.Set<RadOrder>().AsNoTracking()
                .Where(x => x.Id == study.RadOrderId)
                .Select(x => (Guid?)x.ProcedureId)
                .FirstOrDefaultAsync(cancellationToken);
        }
        else
        {
            procedureId = await _dbContext.Set<RadOrder>().AsNoTracking()
                .Where(x => x.Id == request.SourceAggregateId || x.Id == request.SourceItemId)
                .Select(x => (Guid?)x.ProcedureId)
                .FirstOrDefaultAsync(cancellationToken);
        }

        if (procedureId is null)
            return BillingTariffResolution.Rejected(BillingBridgeCodes.SourceNotFound, "Order atau study radiologi sumber tidak ditemukan.");

        // Tarif radiologi dipilih lewat MstTariffSelector (aturan yang sama dengan pratinjau harga Booking
        // Radiologi): kelas pasien dan klinik kunjungan, paling spesifik menang. Dua tarif sama spesifik dengan
        // harga berbeda TIDAK dipilih diam-diam; efeknya masuk antrean rekonsiliasi sampai master dibereskan.
        var candidates = await EffectiveTariffs(request.OccurredAt)
            .Where(x => x.ProcedureId == procedureId.Value
                && (x.ClinicId == null || x.ClinicId == request.EncounterClinicId)
                && (x.PatientClassId == null || x.PatientClassId == request.PatientClassId))
            .ToListAsync(cancellationToken);

        var selection = MstTariffSelector.Select(candidates, request.PatientClassId, request.EncounterClinicId);
        if (selection.Status == MstTariffSelectionStatus.Ambiguous)
            return BillingTariffResolution.Rejected(
                BillingBridgeCodes.TariffAmbiguous,
                "Terdapat lebih dari satu tarif radiologi dengan harga berbeda untuk pemeriksaan dan kelas pasien ini " +
                $"({string.Join(", ", selection.Tied.Select(x => x.TariffCode))}). Rapikan master tarif, lalu kirim ulang.");

        return Build(selection.Chosen, 1m);
    }

    /// <summary>
    /// Jasa konsultasi — urutan <c>RJ-E2E-DEC-012</c> dilengkapi <c>RJ-E2E-DEC-023</c>:
    /// (1) <see cref="MstDoctorServiceRule"/> aktif dan berlaku untuk dokter, klinik, dan kelas
    /// pasien yang memiliki <c>TariffId</c> tarif konsultasi; (1b) tindakan konsultasi rule itu
    /// (<c>ProcedureId</c>) → tarif konsultasi tindakan tersebut untuk kelas pasien; (2) <see cref="MstTariff"/> ber-<c>IsConsultationFee</c>
    /// untuk klinik + kelas pasien; (3) ber-<c>IsConsultationFee</c> untuk klinik saja.
    /// <c>MstPatientClass.DefaultConsultationFee</c> sengaja tidak dipakai karena bukan tarif katalog.
    /// </summary>
    private async Task<BillingTariffResolution> ResolveConsultationAsync(
        BillingTariffResolutionRequest request,
        CancellationToken cancellationToken)
    {
        var consultation = await _dbContext.Set<TrxDoctorConsultation>().AsNoTracking()
            .Where(x => x.Id == request.SourceAggregateId)
            .Select(x => new { x.DoctorId, x.ClinicId })
            .FirstOrDefaultAsync(cancellationToken);
        if (consultation is null)
            return BillingTariffResolution.Rejected(BillingBridgeCodes.SourceNotFound, "Konsultasi sumber tidak ditemukan.");

        var clinicId = consultation.ClinicId ?? request.EncounterClinicId;
        var at = request.OccurredAt;

        // (1) Aturan layanan dokter. Rule ber-klinik/kelas kosong berlaku umum untuk dokter itu;
        // yang paling spesifik menang.
        var ruleTariffIds = await _dbContext.Set<MstDoctorServiceRule>().AsNoTracking()
            .Where(x => x.DoctorId == consultation.DoctorId
                // Aturan Visite menetapkan tarif visite rawat inap, bukan tarif konsultasi.
                && x.RuleType != DoctorServiceRuleType.Visit
                && (x.TariffId != null || x.ProcedureId != null)
                && x.IsActive && !x.IsDelete && !x.IsCancel
                && x.RuleStatus == DoctorServiceRuleStatus.Active
                && (x.EffectiveStartDate == null || x.EffectiveStartDate <= at)
                && (x.EffectiveEndDate == null || at < x.EffectiveEndDate)
                && (x.ClinicId == null || x.ClinicId == clinicId)
                && (x.PatientClassId == null || x.PatientClassId == request.PatientClassId))
            .Select(x => new { x.TariffId, x.ProcedureId, Score = (x.ClinicId != null ? 2 : 0) + (x.PatientClassId != null ? 1 : 0), x.RuleCode })
            .ToListAsync(cancellationToken);

        foreach (var rule in ruleTariffIds.OrderByDescending(x => x.Score).ThenBy(x => x.RuleCode, StringComparer.Ordinal))
        {
            // Tarif yang dipakai wajib tarif konsultasi — rule yang salah menunjuk tarif lain
            // (mis. pemeriksaan) tidak boleh menagihkan harga itu sebagai jasa konsultasi.
            if (rule.TariffId is { } ruleTariffId)
            {
                var ruleTariff = await EffectiveTariffs(at)
                    .FirstOrDefaultAsync(x => x.Id == ruleTariffId && x.IsConsultationFee, cancellationToken);
                if (ruleTariff is not null)
                    return Build(ruleTariff, 1m);
            }

            // (1b) RJ-E2E-DEC-023: tarif konsultasi di master ditautkan ke tindakan konsultasi +
            // kelas pasien. Rule layanan dokter menunjuk tindakan itu lewat ProcedureId.
            if (rule.ProcedureId is { } ruleProcedureId)
            {
                var procedureTariffs = await EffectiveTariffs(at)
                    .Where(x => x.IsConsultationFee && x.ProcedureId == ruleProcedureId
                        && (x.PatientClassId == null || x.PatientClassId == request.PatientClassId))
                    .ToListAsync(cancellationToken);
                var procedureSelection = MstTariffSelector.SelectKeepingLegacyOrder(
                    procedureTariffs, x => x.PatientClassId != null ? 1 : 0);
                if (procedureSelection.Status == MstTariffSelectionStatus.Ambiguous)
                    return AmbiguousRejection(procedureSelection);
                if (procedureSelection.Chosen is not null)
                    return Build(procedureSelection.Chosen, 1m);
            }
        }

        // (2) dan (3) Tarif konsultasi klinik: dengan kelas pasien lebih dulu, lalu klinik saja.
        if (clinicId is not null)
        {
            var clinicTariffs = await EffectiveTariffs(at)
                .Where(x => x.IsConsultationFee && x.ClinicId == clinicId
                    && (x.PatientClassId == null || x.PatientClassId == request.PatientClassId))
                .ToListAsync(cancellationToken);
            var clinicSelection = MstTariffSelector.SelectKeepingLegacyOrder(
                clinicTariffs, x => x.PatientClassId != null ? 1 : 0);
            if (clinicSelection.Status == MstTariffSelectionStatus.Ambiguous)
                return AmbiguousRejection(clinicSelection);
            if (clinicSelection.Chosen is not null)
                return Build(clinicSelection.Chosen, 1m);
        }

        return Build(null, 1m);
    }

    /// <summary>
    /// Visite dokter rawat inap (<c>MF-DEC-026</c>, <c>MF-DEC-028</c>). Tarifnya hanya berasal dari
    /// Aturan Layanan Dokter berjenis <see cref="DoctorServiceRuleType.Visit"/> milik dokter itu:
    /// <c>TariffId</c>, atau <c>ProcedureId</c> → tarif tindakan visite menurut kelas pasien.
    /// Aturan ber-kelas dan ber-klinik yang cocok menang atas aturan umum.
    /// <list type="bullet">
    /// <item><description>Dokter tanpa aturan Visite → tidak ditagih (bukan kesalahan).</description></item>
    /// <item><description>Aturan ada tetapi tarifnya tidak berlaku untuk kelas itu → antrean "tarif belum ada".</description></item>
    /// <item><description>Dua aturan sama spesifik dengan harga berbeda → antrean rekonsiliasi, tidak dipilih diam-diam.</description></item>
    /// </list>
    /// </summary>
    private async Task<BillingTariffResolution> ResolvePhysicianVisitAsync(
        BillingTariffResolutionRequest request,
        CancellationToken cancellationToken)
    {
        // SourceAggregateId = perawatan rawat inap, SourceItemId = kunci (dokter, tanggal WIB).
        var visits = await _dbContext.CliPhysicianVisits.AsNoTracking()
            .Where(x => x.InpEpisodeId == request.SourceAggregateId && !x.IsDelete)
            .Select(x => new { x.DoctorId, x.VisitDateTime })
            .ToListAsync(cancellationToken);
        var visit = visits
            .Where(x => PhysicianVisitBillingKey.Create(request.SourceAggregateId, x.DoctorId, x.VisitDateTime)
                == request.SourceItemId)
            .OrderBy(x => x.VisitDateTime)
            .FirstOrDefault();
        if (visit is null)
            return BillingTariffResolution.Rejected(BillingBridgeCodes.SourceNotFound, "Visite sumber tidak ditemukan.");

        var at = request.OccurredAt;
        var rules = await _dbContext.Set<MstDoctorServiceRule>().AsNoTracking()
            .Where(x => x.DoctorId == visit.DoctorId
                && x.RuleType == DoctorServiceRuleType.Visit
                && (x.TariffId != null || x.ProcedureId != null)
                && x.IsActive && !x.IsDelete && !x.IsCancel
                && x.RuleStatus == DoctorServiceRuleStatus.Active
                && (x.EffectiveStartDate == null || x.EffectiveStartDate <= at)
                && (x.EffectiveEndDate == null || at < x.EffectiveEndDate)
                && (x.ClinicId == null || x.ClinicId == request.EncounterClinicId)
                && (x.PatientClassId == null || x.PatientClassId == request.PatientClassId))
            .Select(x => new { x.TariffId, x.ProcedureId, Score = (x.ClinicId != null ? 2 : 0) + (x.PatientClassId != null ? 1 : 0) })
            .ToListAsync(cancellationToken);
        if (rules.Count == 0)
            return BillingTariffResolution.NotBillable(BillingBridgeCodes.NotBillable,
                "Dokter ini belum punya Aturan Layanan Dokter jenis Visite untuk kelas pasien; visite tidak ditagih.");

        foreach (var level in rules.GroupBy(x => x.Score).OrderByDescending(x => x.Key))
        {
            var chosen = new List<MstTariff>();
            foreach (var rule in level)
            {
                MstTariff? tariff = null;
                if (rule.TariffId is { } tariffId)
                {
                    tariff = await EffectiveTariffs(at).FirstOrDefaultAsync(
                        x => x.Id == tariffId && (x.PatientClassId == null || x.PatientClassId == request.PatientClassId),
                        cancellationToken);
                }

                if (tariff is null && rule.ProcedureId is { } procedureId)
                {
                    var ruleSelection = await FindTariffSelectionAsync(null, procedureId, request.EncounterClinicId,
                        request.PatientClassId, at, cancellationToken);
                    if (ruleSelection.Status == MstTariffSelectionStatus.Ambiguous)
                        return AmbiguousRejection(ruleSelection);
                    tariff = ruleSelection.Chosen;
                }

                if (tariff is not null) chosen.Add(tariff);
            }

            if (chosen.Count == 0) continue;
            if (chosen.Select(x => x.NormalPrice).Distinct().Count() > 1)
                return BillingTariffResolution.Rejected(BillingBridgeCodes.TariffAmbiguous,
                    "Terdapat lebih dari satu aturan Visite dengan harga berbeda untuk dokter dan kelas pasien ini " +
                    $"({string.Join(", ", chosen.Select(x => x.TariffCode).Distinct())}). Rapikan Aturan Layanan Dokter, lalu kirim ulang.");

            return await BuildPhysicianVisitAsync(
                chosen.OrderBy(x => x.TariffCode, StringComparer.Ordinal).First(),
                visit.DoctorId, visit.VisitDateTime, cancellationToken);
        }

        return Build(null, 1m);
    }

    /// <summary>Keterangan baris memuat dokter dan tanggal supaya kasir tidak menambahkannya lagi secara manual.</summary>
    private async Task<BillingTariffResolution> BuildPhysicianVisitAsync(
        MstTariff tariff,
        Guid doctorId,
        DateTime visitDateTime,
        CancellationToken cancellationToken)
    {
        var doctorName = await _dbContext.Set<QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.Models.MstDoctor>()
            .AsNoTracking()
            .Where(x => x.Id == doctorId)
            .Select(x => x.FullName)
            .FirstOrDefaultAsync(cancellationToken);
        var date = HospitalTimeZone.ToLocal(visitDateTime).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
        var description = $"{tariff.TariffName.Trim()} — {doctorName} ({date})";

        return BillingTariffResolution.Resolved(
            tariff.Id, tariff.TariffCategoryId, Truncate(description, 250), 1m, tariff.NormalPrice);
    }

    /// <summary>
    /// Resep — satu item invoice per resep (clearance farmasi membaca satu item <c>PHARMACY</c>
    /// per resep). Harganya Σ(jumlah × <c>NormalPrice</c>) per item obat; tarif item dicari dari
    /// (1) <c>PhmPrescriptionItem.TariffId</c>, lalu (2) <see cref="MstTariff.DrugId"/> = obat.
    /// Tahap 1 memakai jumlah yang diresepkan untuk item yang tidak dihentikan; tahap 2 memakai
    /// jumlah yang benar-benar diserahkan (<see cref="BillingTariffResolutionRequest.DispensedQuantities"/>).
    /// Satu obat tanpa tarif membuat seluruh resep masuk antrean — tidak pernah ditagih sebagian.
    /// <para>
    /// Racikan (<c>BE-BKC-FIX-015</c>, keputusan pemilik K-02, 12 Oktober 2026): setiap bahan
    /// racikan aktif ditagih <c>PricingQuantity</c> × tarif obat bahan itu — nilai yang sama dengan
    /// yang selama ini ditagih jalur langsung lewat <c>TotalPrice</c> resep. Jasa racik belum
    /// ditagih. Penyerahan per bahan belum dicatat Farmasi, sehingga bahan racikan ikut ditagih
    /// pada tahap yang sedang berlaku (tahap 1 rawat jalan/IGD; tahap 2 rawat inap, yaitu saat
    /// resepnya diserahkan) dengan jumlah yang diresepkan. Retur bahan racikan memakai adjustment
    /// manual.
    /// </para>
    /// </summary>
    private async Task<BillingTariffResolution> ResolvePharmacyAsync(
        BillingTariffResolutionRequest request,
        CancellationToken cancellationToken)
    {
        var prescription = await _dbContext.PhmPrescriptions.AsNoTracking()
            .Where(x => x.Id == request.SourceAggregateId)
            .Select(x => new { x.PrescriptionNumber })
            .FirstOrDefaultAsync(cancellationToken);
        if (prescription is null)
            return BillingTariffResolution.Rejected(BillingBridgeCodes.SourceNotFound, "Resep sumber tidak ditemukan.");

        var compoundIngredients = await (
                from ingredient in _dbContext.PhmPrescriptionCompoundItems.AsNoTracking()
                join compound in _dbContext.PhmPrescriptionCompounds.AsNoTracking()
                    on ingredient.PrescriptionCompoundId equals compound.Id
                where compound.PrescriptionId == request.SourceAggregateId
                    && compound.IsActive && !compound.IsDelete && !compound.IsCancel
                    && ingredient.IsActive && !ingredient.IsDelete && !ingredient.IsCancel
                orderby compound.CompoundName, ingredient.DrugNameSnapshot
                select new { ingredient.DrugId, ingredient.TariffId, ingredient.PricingQuantity, ingredient.DrugNameSnapshot, compound.CompoundName })
            .ToListAsync(cancellationToken);

        var items = await _dbContext.PhmPrescriptionItems.AsNoTracking()
            .Where(x => x.PrescriptionId == request.SourceAggregateId && !x.IsDelete)
            .OrderBy(x => x.SortOrder)
            .Select(x => new { x.Id, x.DrugId, x.TariffId, x.Quantity, x.IsActive, x.IsStopped, x.DrugNameSnapshot })
            .ToListAsync(cancellationToken);

        var dispensed = request.DispensedQuantities;
        var total = 0m;
        MstTariff? firstTariff = null;
        foreach (var item in items)
        {
            var quantity = dispensed is null
                ? (item.IsActive && !item.IsStopped ? item.Quantity : 0m)
                : dispensed.GetValueOrDefault(item.Id);
            if (quantity <= 0) continue;

            var tariff = await FindDrugTariffAsync(
                item.TariffId, item.DrugId, request.EncounterClinicId, request.PatientClassId,
                request.OccurredAt, cancellationToken);
            if (tariff is null)
                return BillingTariffResolution.Rejected(
                    BillingBridgeCodes.TariffNotFound,
                    Truncate($"Tarif obat {item.DrugNameSnapshot} belum tersedia pada tanggal pelayanan. " +
                        "Seluruh resep ditahan; lengkapi tarif, lalu kirim ulang.", 1000));

            firstTariff ??= tariff;
            total += quantity * tariff.NormalPrice;
        }

        foreach (var ingredient in compoundIngredients)
        {
            if (ingredient.PricingQuantity <= 0) continue;

            var tariff = await FindDrugTariffAsync(
                ingredient.TariffId, ingredient.DrugId, request.EncounterClinicId, request.PatientClassId,
                request.OccurredAt, cancellationToken);
            if (tariff is null)
                return BillingTariffResolution.Rejected(
                    BillingBridgeCodes.TariffNotFound,
                    Truncate($"Tarif bahan racikan {ingredient.DrugNameSnapshot} ({ingredient.CompoundName}) belum tersedia " +
                        "pada tanggal pelayanan. Seluruh resep ditahan; lengkapi tarif, lalu kirim ulang.", 1000));

            firstTariff ??= tariff;
            total += ingredient.PricingQuantity * tariff.NormalPrice;
        }

        if (firstTariff is null)
            return BillingTariffResolution.Rejected(BillingBridgeCodes.SourceRejected, "Resep tidak memuat obat yang dapat ditagih.");

        var drugNamesList = items.Where(x => x.IsActive && !x.IsStopped && !string.IsNullOrWhiteSpace(x.DrugNameSnapshot))
            .Select(x => x.DrugNameSnapshot)
            .Concat(compoundIngredients.Select(x => $"{x.CompoundName} ({x.DrugNameSnapshot})"))
            .Distinct()
            .ToList();

        var labelText = drugNamesList.Count > 0
            ? $"{string.Join(", ", drugNamesList)} — Resep {prescription.PrescriptionNumber}"
            : $"Resep {prescription.PrescriptionNumber}";

        return BillingTariffResolution.Resolved(
            null,
            firstTariff.TariffCategoryId,
            Truncate(labelText, 250),
            1m,
            decimal.Round(total, 2, MidpointRounding.AwayFromZero));
    }

    /// <summary>
    /// Komponen biaya Kamar Operasi (<c>BE-RWI-179</c>, <c>RWI-DEC-196</c>, backend 12.7). Butirnya
    /// dikenali dari <c>SourceItemId</c>:
    /// <list type="bullet">
    /// <item><description>catatan anestesi → tarif ber-<c>SurgeryComponentType = AnesthesiaService</c>;</description></item>
    /// <item><description>catatan operasi → tarif ber-<c>SurgeryComponentType = OperatingRoomRent</c>;</description></item>
    /// <item><description>pemakaian bahan → tarif ber-<c>DrugId</c> = item bahan.</description></item>
    /// </list>
    /// Jumlah fakta untuk anestesi dan sewa kamar adalah durasi dalam menit; tarif <c>PerHour</c>
    /// mengubahnya menjadi jam menurut <c>ChargeRounding</c> (dibulatkan ke atas, atau proporsional
    /// dua desimal). Contoh: operasi 95 menit, sewa kamar Rp500.000/jam bulat ke atas → 2 jam →
    /// Rp1.000.000; proporsional → 1,58 jam → Rp790.000. Tanpa tarif → "tarif belum ada"
    /// (<c>TARIFF_NOT_FOUND</c>) dan invoice tidak dapat difinalkan (<c>BIL-FIN-021</c>).
    /// </summary>
    private async Task<BillingTariffResolution> ResolveOperatingRoomAsync(
        BillingTariffResolutionRequest request,
        CancellationToken cancellationToken)
    {
        if (request.SourceItemId is not { } itemId || itemId == Guid.Empty)
            return BillingTariffResolution.Rejected(BillingBridgeCodes.SourceNotFound, "Komponen biaya operasi tidak dikenali.");

        var at = request.OccurredAt;

        var isAnesthesia = await _dbContext.Set<OprAnesthesiaRecord>().AsNoTracking()
            .AnyAsync(x => x.Id == itemId && x.OprCaseId == request.SourceAggregateId, cancellationToken);
        var isRoomRent = !isAnesthesia && await _dbContext.Set<OprExecutionRecord>().AsNoTracking()
            .AnyAsync(x => x.Id == itemId && x.OprCaseId == request.SourceAggregateId, cancellationToken);

        if (isAnesthesia || isRoomRent)
        {
            var componentType = isAnesthesia
                ? MstSurgeryComponentType.AnesthesiaService
                : MstSurgeryComponentType.OperatingRoomRent;
            var candidates = await EffectiveTariffs(at)
                .Where(x => x.SurgeryComponentType == componentType
                    && (x.ClinicId == null || x.ClinicId == request.EncounterClinicId)
                    && (x.PatientClassId == null || x.PatientClassId == request.PatientClassId))
                .ToListAsync(cancellationToken);
            var tariff = candidates
                .OrderByDescending(x => (x.ClinicId != null ? 2 : 0) + (x.PatientClassId != null ? 1 : 0))
                .ThenBy(x => x.TariffCode, StringComparer.Ordinal)
                .FirstOrDefault();
            if (tariff is null)
                return BillingTariffResolution.Rejected(
                    BillingBridgeCodes.TariffNotFound,
                    isAnesthesia
                        ? "Tarif jasa anestesi belum ada untuk kelas pasien ini. Lengkapi tarif komponen operasi, lalu kirim ulang."
                        : "Tarif sewa kamar operasi belum ada untuk kelas pasien ini. Lengkapi tarif komponen operasi, lalu kirim ulang.");

            if (tariff.ChargeBasis != MstTariffChargeBasis.PerHour)
                return Build(tariff, 1m);

            var minutes = request.FactQuantity ?? 0m;
            if (minutes <= 0)
                return BillingTariffResolution.Rejected(BillingBridgeCodes.SourceRejected,
                    "Durasi operasi tidak tersedia, sehingga tarif per jam tidak dapat dihitung.");

            var hours = minutes / 60m;
            var billedHours = tariff.ChargeRounding == MstEquipmentRoundingRule.Proportional
                ? decimal.Round(hours, 2, MidpointRounding.AwayFromZero)
                : decimal.Ceiling(hours);
            return Build(tariff, billedHours <= 0 ? 0.01m : billedHours);
        }

        var usage = await _dbContext.Set<OprMaterialUsage>().AsNoTracking()
            .Where(x => x.Id == itemId && x.OprCaseId == request.SourceAggregateId && !x.IsDelete)
            .Select(x => new { x.ExternalItemId, x.Quantity, x.Outcome })
            .FirstOrDefaultAsync(cancellationToken);
        if (usage is null)
            return BillingTariffResolution.Rejected(BillingBridgeCodes.SourceNotFound, "Komponen biaya operasi sumber tidak ditemukan.");
        if (usage.Outcome != OprMaterialOutcome.Used)
            return BillingTariffResolution.NotBillable(BillingBridgeCodes.NotBillable, "Bahan yang tidak terpakai tidak ditagihkan.");

        var drugTariff = await FindDrugTariffAsync(
            null, usage.ExternalItemId, request.EncounterClinicId, request.PatientClassId, at, cancellationToken);
        if (drugTariff is null)
            return BillingTariffResolution.Rejected(
                BillingBridgeCodes.TariffNotFound,
                "Tarif bahan atau implan operasi belum ada pada tanggal pelayanan. Lengkapi tarif, lalu kirim ulang.");

        var quantity = request.FactQuantity is > 0 ? request.FactQuantity.Value : usage.Quantity;
        return Build(drugTariff, quantity);
    }

    private async Task<MstTariff?> FindDrugTariffAsync(
        Guid? directTariffId,
        Guid drugId,
        Guid? clinicId,
        Guid? patientClassId,
        DateTime occurredAt,
        CancellationToken cancellationToken)
    {
        var effective = EffectiveTariffs(occurredAt);

        if (directTariffId is { } tariffId && tariffId != Guid.Empty)
        {
            var direct = await effective.FirstOrDefaultAsync(x => x.Id == tariffId, cancellationToken);
            if (direct is not null) return direct;
        }

        var candidates = await effective
            .Where(x => x.DrugId == drugId
                && (x.ClinicId == null || x.ClinicId == clinicId)
                && (x.PatientClassId == null || x.PatientClassId == patientClassId))
            .ToListAsync(cancellationToken);

        return candidates
            .OrderByDescending(x => (x.ClinicId != null ? 2 : 0) + (x.PatientClassId != null ? 1 : 0))
            .ThenBy(x => x.TariffCode, StringComparer.Ordinal)
            .FirstOrDefault();
    }

    private static string Truncate(string value, int max) => value.Length <= max ? value : value[..max];

    /// <summary>
    /// Tarif langsung (bila sumber sudah menyimpannya) menang; bila tidak ada atau tidak berlaku,
    /// dicari berdasarkan tindakan dengan urutan paling spesifik: klinik dan kelas pasien, lalu
    /// salah satunya, lalu umum. Seri diputus dengan kode tarif supaya hasilnya deterministik.
    /// </summary>
    private async Task<MstTariffSelection> FindTariffSelectionAsync(
        Guid? directTariffId,
        Guid procedureId,
        Guid? clinicId,
        Guid? patientClassId,
        DateTime occurredAt,
        CancellationToken cancellationToken)
    {
        var effective = EffectiveTariffs(occurredAt);

        if (directTariffId is { } tariffId && tariffId != Guid.Empty)
        {
            var direct = await effective.FirstOrDefaultAsync(x => x.Id == tariffId, cancellationToken);
            if (direct is not null)
                return new MstTariffSelection(MstTariffSelectionStatus.Resolved, direct, new[] { direct });
        }

        var candidates = await effective
            .Where(x => x.ProcedureId == procedureId
                && (x.ClinicId == null || x.ClinicId == clinicId)
                && (x.PatientClassId == null || x.PatientClassId == patientClassId))
            .ToListAsync(cancellationToken);

        // Tarif legacy tetap diputus lewat urutan kode (perilaku lama); seri yang memuat tarif berbasis komponen ditolak
        // sebagai TARIFF_AMBIGUOUS, tidak ditebak (FIN Fase 4 / BIL-BE-01).
        return MstTariffSelector.SelectKeepingLegacyOrder(candidates);
    }

    private static BillingTariffResolution BuildFromSelection(MstTariffSelection selection, decimal quantity) =>
        selection.Status == MstTariffSelectionStatus.Ambiguous
            ? AmbiguousRejection(selection)
            : Build(selection.Chosen, quantity);

    private static BillingTariffResolution AmbiguousRejection(MstTariffSelection selection) =>
        BillingTariffResolution.Rejected(
            BillingBridgeCodes.TariffAmbiguous,
            "Terdapat lebih dari satu tarif yang berlaku dan sama spesifik untuk pelayanan ini, dan salah satunya berbasis komponen " +
            $"({string.Join(", ", selection.Tied.Select(x => x.TariffCode))}). Rapikan master tarif (tutup tarif yang tumpang tindih), " +
            "lalu kirim ulang.");

    private IQueryable<MstTariff> EffectiveTariffs(DateTime occurredAt) =>
        _dbContext.Set<MstTariff>().AsNoTracking()
            .Where(x => x.IsActive && !x.IsDelete && !x.IsCancel
                && (x.EffectiveStartDate == null || x.EffectiveStartDate <= occurredAt)
                && (x.EffectiveEndDate == null || occurredAt < x.EffectiveEndDate));

    private static BillingTariffResolution Build(MstTariff? tariff, decimal quantity)
    {
        if (tariff is null)
            return BillingTariffResolution.Rejected(
                BillingBridgeCodes.TariffNotFound,
                "Tarif untuk pelayanan ini belum tersedia pada tanggal pelayanan. Lengkapi tarif, lalu kirim ulang.");
        if (quantity <= 0)
            return BillingTariffResolution.Rejected(BillingBridgeCodes.SourceRejected, "Jumlah pelayanan tidak sah.");

        var description = tariff.TariffName.Trim();
        return BillingTariffResolution.Resolved(
            tariff.Id,
            tariff.TariffCategoryId,
            description.Length > 250 ? description[..250] : description,
            quantity,
            tariff.NormalPrice);
    }
}

public sealed record BillingTariffResolutionRequest(
    string SourceDomain,
    Guid SourceAggregateId,
    Guid? SourceItemId,
    decimal? FactQuantity,
    Guid? EncounterClinicId,
    Guid? PatientClassId,
    DateTime OccurredAt,
    IReadOnlyDictionary<Guid, decimal>? DispensedQuantities = null,
    // Jenis fakta. Hanya dibaca sumber yang punya lebih dari satu jenis fakta (Optik, BE-OPT-030).
    string? EffectType = null);

public enum BillingTariffResolutionKind
{
    Resolved = 1,
    NotBillable = 2,
    Rejected = 3,
    Pending = 4
}

public sealed record BillingTariffResolution(
    BillingTariffResolutionKind Kind,
    Guid? TariffId,
    Guid CategoryId,
    string Description,
    decimal Quantity,
    decimal UnitPrice,
    string? Code,
    string? Message)
{
    public static BillingTariffResolution Resolved(Guid? tariffId, Guid categoryId, string description, decimal quantity, decimal unitPrice) =>
        new(BillingTariffResolutionKind.Resolved, tariffId, categoryId, description, quantity, unitPrice, null, null);

    public static BillingTariffResolution NotBillable(string code, string message) =>
        new(BillingTariffResolutionKind.NotBillable, null, Guid.Empty, string.Empty, 0, 0, code, message);

    public static BillingTariffResolution Rejected(string code, string message) =>
        new(BillingTariffResolutionKind.Rejected, null, Guid.Empty, string.Empty, 0, 0, code, message);

    public static BillingTariffResolution Pending(string code, string message) =>
        new(BillingTariffResolutionKind.Pending, null, Guid.Empty, string.Empty, 0, 0, code, message);
}
