using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Dtos;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Models;
using QuilvianSystemBackend.Areas.HealthServices.EmergencyInstallationManagement.Models;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;
using QuilvianSystemBackend.Helpers.QuilvianSystemBackend.Helpers;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Services.Logging;
using System.Data;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Services;

/// <summary>
/// Biaya Ambulans pada Menu Pembayaran. Memakai ulang Master Tarif (kategori AMBULANCE), sumber charge
/// ADHOC_CATALOG, dan seluruh mesin Billing yang ada (<see cref="BillingInvoiceService.UpsertChargeAsync"/>
/// -> kalkulasi, pajak, penjamin, diskon, pembulatan). Yang ditambahkan hanya: validasi tarif ambulans,
/// satu item invoice PER PERJALANAN (tidak digabung menjadi quantity), dan metadata perjalanan
/// (<see cref="BilAmbulanceTrip"/>) yang disimpan dalam transaksi yang sama dengan charge-nya.
///
/// Tidak ada nominal harga di sini dan tidak ada perhitungan total/pajak baru. Wilayah dan jarak adalah
/// pernyataan petugas: tidak diverifikasi sistem (RegionVerificationStatus = DECLARED_NOT_VERIFIED).
/// </summary>
public sealed class BillingAmbulanceChargeService
{
    private const string LogCategory = "HealthServices.BillingManagement.Billing";

    private const string RegionVerificationNote =
        "Wilayah dan jarak perjalanan adalah isian petugas dan belum diverifikasi sistem (belum ada referensi wilayah atau layanan jarak resmi).";

    private readonly ApplicationDbContext _dbContext;
    private readonly BillingInvoiceService _invoiceService;
    private readonly BillingAmbulancePriceResolver _priceResolver;
    private readonly BillingAmbulanceCoverageHintService _coverageHintService;
    private readonly LoggerService _loggerService;

    public BillingAmbulanceChargeService(
        ApplicationDbContext dbContext,
        BillingInvoiceService invoiceService,
        BillingAmbulancePriceResolver priceResolver,
        BillingAmbulanceCoverageHintService coverageHintService,
        LoggerService loggerService)
    {
        _dbContext = dbContext;
        _invoiceService = invoiceService;
        _priceResolver = priceResolver;
        _coverageHintService = coverageHintService;
        _loggerService = loggerService;
    }

    // Pilihan layar tanpa konteks kunjungan (mis. Reservasi Pra-Kedatangan): harga berstatus ESTIMATE.
    public Task<AmbulanceChargeOptionsResponse> GetOptionsAsync(CancellationToken cancellationToken) =>
        GetOptionsAsync(null, cancellationToken);

    // Pilihan layar: jenis layanan, kategori jarak, dan tarif aktif dari Master Tarif. Baca-saja. Dengan encounterId,
    // tiap tarif membawa keputusan harga backend (tarif RS vs harga kontrak penanggung kunjungan).
    public async Task<AmbulanceChargeOptionsResponse> GetOptionsAsync(Guid? encounterId, CancellationToken cancellationToken)
    {
        var allCodes = BillingAmbulanceCatalog.TariffClassification.Keys
            .Select(x => x.ToUpperInvariant())
            .OrderBy(x => x, StringComparer.Ordinal)
            .ToList();

        var response = new AmbulanceChargeOptionsResponse
        {
            TariffCategoryCode = BillingAmbulanceCatalog.TariffCategoryCode,
            TariffCategoryName = BillingAmbulanceCatalog.TariffCategoryName,
            ServiceDirections = BillingAmbulanceCatalog.ServiceDirectionLabels
                .Select(x => new AmbulanceOptionResponse { Value = x.Key, Label = x.Value })
                .ToList(),
            DistanceCategories =
            [
                new AmbulanceDistanceCategoryOptionResponse
                {
                    Value = BillingAmbulanceCatalog.DistanceNear,
                    Label = BillingAmbulanceCatalog.DistanceCategoryLabels[BillingAmbulanceCatalog.DistanceNear],
                    MinKmExclusive = 0m,
                    MaxKmInclusive = BillingAmbulanceCatalog.NearMaxKm
                },
                new AmbulanceDistanceCategoryOptionResponse
                {
                    Value = BillingAmbulanceCatalog.DistanceFar,
                    Label = BillingAmbulanceCatalog.DistanceCategoryLabels[BillingAmbulanceCatalog.DistanceFar],
                    MinKmExclusive = BillingAmbulanceCatalog.NearMaxKm,
                    MaxKmInclusive = BillingAmbulanceCatalog.FarMaxKm
                },
                new AmbulanceDistanceCategoryOptionResponse
                {
                    Value = BillingAmbulanceCatalog.DistanceOutsideJabodetabek,
                    Label = BillingAmbulanceCatalog.DistanceCategoryLabels[BillingAmbulanceCatalog.DistanceOutsideJabodetabek]
                }
            ],
            RegionVerificationNote = RegionVerificationNote
        };

        var category = await _dbContext.MstTariffCategories.AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.TariffCategoryCode == BillingAmbulanceCatalog.TariffCategoryCode
                    && !x.IsDelete && !x.IsCancel && x.IsActive,
                cancellationToken);
        if (category is null)
        {
            response.UnavailableTariffCodes = allCodes;
            return response;
        }

        response.IsCategoryConfigured = true;

        var now = DateTime.UtcNow;
        var tariffs = await _dbContext.MstTariffs.AsNoTracking()
            .Where(x => x.TariffCategoryId == category.Id
                && allCodes.Contains(x.TariffCode)
                && !x.IsDelete && !x.IsCancel && x.IsActive
                && x.NormalPrice > 0
                && (x.EffectiveStartDate == null || x.EffectiveStartDate <= now)
                && (x.EffectiveEndDate == null || now < x.EffectiveEndDate))
            .OrderBy(x => x.SortOrder).ThenBy(x => x.TariffCode)
            .ToListAsync(cancellationToken);

        var classified = tariffs
            .Where(x => BillingAmbulanceCatalog.TariffClassification.ContainsKey(x.TariffCode))
            .ToList();
        var pricing = await _priceResolver.ResolveManyAsync(encounterId, classified, null, cancellationToken);

        // Petunjuk tanggungan untuk penanggung Asuransi kunjungan (informasi; baca-saja). Tanpa kunjungan atau untuk
        // Tunai/Penjamin Perusahaan: kosong, karena penjelasan harganya sudah ada pada keputusan harga di atas.
        var coverageHints = encounterId.HasValue && encounterId.Value != Guid.Empty
            ? await _coverageHintService.GetForEncounterAsync(encounterId.Value, classified, null, cancellationToken)
            : new Dictionary<Guid, AmbulanceCoverageHintResponse>();

        var options = new List<AmbulanceTariffOptionResponse>();
        foreach (var tariff in classified)
        {
            var classification = BillingAmbulanceCatalog.TariffClassification[tariff.TariffCode];

            options.Add(new AmbulanceTariffOptionResponse
            {
                TariffId = tariff.Id,
                TariffCode = tariff.TariffCode,
                TariffName = tariff.TariffName,
                ServiceDirection = classification.ServiceDirection,
                DistanceCategory = classification.DistanceCategory,
                UnitPrice = tariff.NormalPrice,
                Pricing = pricing.GetValueOrDefault(tariff.Id),
                CoverageHint = coverageHints.GetValueOrDefault(tariff.Id)
            });
        }

        response.Tariffs = options;
        response.UnavailableTariffCodes = allCodes
            .Where(code => !options.Any(o => string.Equals(o.TariffCode, code, StringComparison.OrdinalIgnoreCase)))
            .ToList();
        return response;
    }

    // Riwayat perjalanan ambulans pada kunjungan, termasuk yang sudah dibatalkan (status dari item invoice).
    public async Task<IReadOnlyList<AmbulanceTripResponse>> GetTripsAsync(
        Guid encounterId,
        CancellationToken cancellationToken)
    {
        if (encounterId == Guid.Empty)
            throw new BillingInvoiceValidationException("EncounterId wajib diisi.");

        var rows = await (
                from trip in _dbContext.BilAmbulanceTrips.AsNoTracking()
                join item in _dbContext.BilInvoiceItems.AsNoTracking() on trip.InvoiceItemId equals item.Id
                where trip.EncounterId == encounterId && !trip.IsDelete
                orderby trip.CreateDateTime, trip.Id
                select new { trip, ItemStatus = item.Status, item.VoidReason })
            .ToListAsync(cancellationToken);

        var result = rows.Select(x => MapTrip(x.trip, x.ItemStatus, x.VoidReason)).ToList();

        // Tautan ke Reservasi Pra-Kedatangan IGD: hanya dari rencana yang menunjuk perjalanan ini (identifier terverifikasi).
        var tripIds = result.Select(x => x.Id).ToList();
        if (tripIds.Count > 0)
        {
            var links = await (
                    from plan in _dbContext.Set<EmgPreArrivalAmbulancePlan>().AsNoTracking()
                    join reservation in _dbContext.Set<EmgPreArrivalReservation>().AsNoTracking()
                        on plan.ReservationId equals reservation.Id
                    where plan.AmbulanceTripId != null && tripIds.Contains(plan.AmbulanceTripId.Value) && !plan.IsDelete
                    select new { TripId = plan.AmbulanceTripId.Value, ReservationId = reservation.Id, reservation.ReservationNumber })
                .ToListAsync(cancellationToken);

            foreach (var link in links)
            {
                var trip = result.FirstOrDefault(x => x.Id == link.TripId);
                if (trip is null) continue;
                trip.PreArrivalReservationId = link.ReservationId;
                trip.PreArrivalReservationNumber = link.ReservationNumber;
            }
        }

        return result;
    }

    public async Task<AddAmbulanceChargeResponse> AddAsync(
        AddAmbulanceChargeRequest request,
        Guid idempotencyKey,
        Guid actorUserId,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var input = Validate(request, idempotencyKey);
        var payloadHash = ComputePayloadHash(input);

        IDbContextTransaction? transaction = null;
        try
        {
            if (_dbContext.Database.IsRelational() && _dbContext.Database.CurrentTransaction == null)
            {
                // Charge dan metadata perjalanan harus tersimpan atau gagal bersama. UpsertChargeAsync bergabung
                // ke transaksi pemanggil bila sudah ada (pola yang sama dengan check-in MCU).
                transaction = await _dbContext.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
            }

            // Submit ulang dengan Idempotency-Key yang sama: kembalikan hasil sebelumnya, jangan membuat charge kedua.
            var prior = await _dbContext.BilAmbulanceTrips.AsNoTracking()
                .FirstOrDefaultAsync(x => x.IdempotencyKey == idempotencyKey, cancellationToken);
            if (prior is not null)
            {
                if (prior.PayloadHash != payloadHash)
                    throw new BillingInvoiceConflictException("Permintaan yang sama memiliki isi berbeda; gunakan permintaan baru.");

                var priorItem = await _dbContext.BilInvoiceItems.AsNoTracking()
                    .FirstAsync(x => x.Id == prior.InvoiceItemId, cancellationToken);
                var replayInvoice = await _invoiceService.GetDetailAsync(prior.InvoiceId, cancellationToken);
                replayInvoice.IsReplay = true;
                if (transaction is not null) await transaction.CommitAsync(cancellationToken);
                return new AddAmbulanceChargeResponse
                {
                    Invoice = replayInvoice,
                    Trip = MapTrip(prior, priorItem.Status, priorItem.VoidReason)
                };
            }

            var tariff = await ResolveTariffAsync(input, cancellationToken);

            // Keputusan harga (tarif RS vs harga kontrak penanggung kunjungan) selalu dari backend pada TANGGAL PELAYANAN
            // OPERASIONAL. Replay Idempotency-Key ditangani di atas SEBELUM resolver, jadi perubahan master kontrak tidak
            // pernah mengubah charge yang sudah tercatat. Kontrak tidak ada/ambigu/penanggung tak terverifikasi = TAHAN
            // (409), bukan dialihkan diam-diam ke tarif RS atau tunai.
            var serviceDate = AppDateTimeHelper.OperationalDate().Date;
            var pricing = await _priceResolver.ResolveAsync(input.EncounterId, tariff, serviceDate, cancellationToken);
            if (pricing.RequiresVerification || pricing.UnitPrice is not > 0m)
                throw new BillingInvoiceConflictException(
                    string.IsNullOrWhiteSpace(pricing.Message) ? BillingAmbulancePricingCodes.ContractMissingMessage : pricing.Message);
            var unitPrice = pricing.UnitPrice.Value;

            // Harga, nama, kategori, dan kuantitas (1 per perjalanan) selalu dari server. SourceDetailId diturunkan dari
            // Idempotency-Key supaya replay tercocokkan lewat BilChargeReceipt dan tidak pernah digabung dengan item lain.
            var sourceDetailId = idempotencyKey.ToString("N");
            var invoice = await _invoiceService.UpsertChargeAsync(
                new UpsertChargeRequest
                {
                    EncounterId = input.EncounterId,
                    SourceDomain = "ADHOC_CATALOG",
                    SourceDetailId = sourceDetailId,
                    SourceVersion = 1,
                    SourceStatus = "ADDED",
                    OccurredAt = DateTimeOffset.UtcNow,
                    CategoryId = tariff.TariffCategoryId,
                    TariffId = tariff.Id,
                    DescriptionSnapshot = tariff.TariffName,
                    Quantity = 1m,
                    UnitPrice = unitPrice,
                    DoctorShare = 0m,
                    ContractVersion = ContractBillingChargeSourceAdapter.ContractVersion,
                    CorrelationId = request.CorrelationId,
                    CausationId = request.CausationId
                },
                idempotencyKey,
                actorUserId,
                cancellationToken);

            var item = await _dbContext.BilInvoiceItems.AsNoTracking()
                .FirstOrDefaultAsync(
                    x => x.SourceDomain == "ADHOC_CATALOG" && x.SourceDetailId == sourceDetailId && !x.IsDelete,
                    cancellationToken)
                ?? throw new BillingInvoiceConflictException("Charge ambulans tidak ditemukan setelah disimpan; ulangi permintaan.");

            // Key yang pernah dipakai charge lain (mis. katalog umum) tidak boleh dibajak menjadi perjalanan.
            if (item.TariffId != tariff.Id
                || item.Status != BillingInvoiceItemStatuses.Active
                || await _dbContext.BilAmbulanceTrips.AnyAsync(x => x.InvoiceItemId == item.Id, cancellationToken))
                throw new BillingInvoiceConflictException("Idempotency-Key sudah dipakai oleh charge lain; gunakan permintaan baru.");

            var trip = new BilAmbulanceTrip
            {
                EncounterId = input.EncounterId,
                InvoiceId = item.InvoiceId,
                InvoiceItemId = item.Id,
                TariffId = tariff.Id,
                TariffCodeSnapshot = tariff.TariffCode,
                TariffNameSnapshot = tariff.TariffName,
                UnitPriceSnapshot = unitPrice,
                RegularUnitPriceSnapshot = pricing.RegularUnitPrice,
                PricingSource = pricing.PricingSource,
                PriceBasis = pricing.PriceBasis,
                InsuranceTariffId = pricing.InsuranceTariffId,
                InsuranceTariffCodeSnapshot = pricing.InsuranceTariffCode,
                PayerKind = pricing.PayerKind,
                InsuranceProviderId = pricing.InsuranceProviderId,
                InsuranceProviderNameSnapshot = pricing.PayerName,
                BenefitPlanCodeSnapshot = pricing.BenefitPlanCode,
                ServiceDate = serviceDate,
                ServiceDirection = input.ServiceDirection,
                DistanceCategory = input.DistanceCategory,
                OriginLocation = input.OriginLocation,
                DestinationLocation = input.DestinationLocation,
                DistanceKm = input.DistanceKm,
                Notes = input.Notes,
                RegionVerificationStatus = BillingAmbulanceCatalog.RegionDeclaredNotVerified,
                IdempotencyKey = idempotencyKey,
                PayloadHash = payloadHash,
                CorrelationId = request.CorrelationId,
                CreateDateTime = DateTime.UtcNow,
                CreateBy = actorUserId
            };
            _dbContext.BilAmbulanceTrips.Add(trip);
            await _dbContext.SaveChangesAsync(cancellationToken);

            if (transaction is not null) await transaction.CommitAsync(cancellationToken);

            // Lokasi asal/tujuan sengaja tidak masuk log audit (dapat memuat alamat pasien); jejaknya ada di BilAmbulanceTrip.
            await _loggerService.AuditAsync(LogCategory, "BillingAmbulance.AddTrip",
                "Perjalanan ambulans dicatat sebagai charge Billing.", new
                {
                    TripId = trip.Id,
                    trip.InvoiceId,
                    trip.InvoiceItemId,
                    trip.TariffCodeSnapshot,
                    trip.PricingSource,
                    trip.PriceBasis,
                    trip.PayerKind,
                    trip.InsuranceTariffId,
                    trip.InsuranceTariffCodeSnapshot,
                    trip.RegularUnitPriceSnapshot,
                    trip.UnitPriceSnapshot,
                    trip.ServiceDirection,
                    trip.DistanceCategory,
                    trip.DistanceKm,
                    trip.RegionVerificationStatus,
                    ActorUserId = actorUserId
                });

            return new AddAmbulanceChargeResponse
            {
                Invoice = invoice,
                Trip = MapTrip(trip, item.Status, item.VoidReason)
            };
        }
        catch (DbUpdateException exception)
        {
            if (transaction is not null) await transaction.RollbackAsync(CancellationToken.None);
            throw new BillingInvoiceConflictException(
                "Perjalanan ambulans tidak dapat disimpan karena permintaan yang sama sudah diproses.", exception);
        }
        catch
        {
            if (transaction is not null) await transaction.RollbackAsync(CancellationToken.None);
            throw;
        }
        finally
        {
            if (transaction is not null) await transaction.DisposeAsync();
        }
    }

    // Validasi minimum yang dapat dibuktikan di server. Kategori jarak diuji terhadap jarak yang diinput; wilayah
    // (Luar Jabodetabek) TIDAK dapat diuji karena belum ada referensi wilayah resmi.
    private static AmbulanceTripInput Validate(AddAmbulanceChargeRequest request, Guid idempotencyKey)
    {
        if (idempotencyKey == Guid.Empty)
            throw new BillingInvoiceValidationException("Idempotency-Key wajib diisi.");
        if (request.EncounterId == Guid.Empty)
            throw new BillingInvoiceValidationException("EncounterId wajib diisi.");
        if (request.TariffId == Guid.Empty)
            throw new BillingInvoiceValidationException("Tarif ambulans wajib dipilih.");
        if (request.CorrelationId == Guid.Empty || request.CausationId == Guid.Empty)
            throw new BillingInvoiceValidationException("CorrelationId dan CausationId wajib diisi.");

        return ValidateTrip(
            request.EncounterId,
            request.TariffId,
            request.ServiceDirection,
            request.DistanceCategory,
            request.OriginLocation,
            request.DestinationLocation,
            request.DistanceKm,
            request.Notes);
    }

    /// <summary>
    /// Aturan perjalanan saja (jenis layanan, kategori, lokasi, jarak, keterangan), tanpa syarat encounter/kunci
    /// idempotensi. Dipakai bersama oleh penambahan charge dan oleh rencana biaya ambulans Pra-Kedatangan IGD supaya
    /// aturannya satu sumber.
    /// </summary>
    private static AmbulanceTripInput ValidateTrip(
        Guid encounterId,
        Guid tariffId,
        string? serviceDirection,
        string? distanceCategory,
        string? originLocation,
        string? destinationLocation,
        decimal distanceKm,
        string? tripNotes)
    {
        var direction = (serviceDirection ?? string.Empty).Trim().ToUpperInvariant();
        if (!BillingAmbulanceCatalog.ServiceDirectionLabels.ContainsKey(direction))
            throw new BillingInvoiceValidationException("Jenis layanan ambulans harus Antar atau Jemput.");

        var category = (distanceCategory ?? string.Empty).Trim().ToUpperInvariant();
        if (!BillingAmbulanceCatalog.DistanceCategoryLabels.ContainsKey(category))
            throw new BillingInvoiceValidationException("Kategori jarak/wilayah ambulans tidak dikenal.");

        var origin = NormalizeText(originLocation);
        var destination = NormalizeText(destinationLocation);
        if (origin.Length == 0) throw new BillingInvoiceValidationException("Lokasi asal wajib diisi.");
        if (destination.Length == 0) throw new BillingInvoiceValidationException("Lokasi tujuan wajib diisi.");
        if (origin.Length > 250) throw new BillingInvoiceValidationException("Lokasi asal maksimal 250 karakter.");
        if (destination.Length > 250) throw new BillingInvoiceValidationException("Lokasi tujuan maksimal 250 karakter.");

        var notes = NormalizeText(tripNotes);
        if (notes.Length > 500) throw new BillingInvoiceValidationException("Keterangan tambahan maksimal 500 karakter.");

        var km = distanceKm;
        if (km <= 0m || km > BillingAmbulanceCatalog.MaxDistanceKm)
            throw new BillingInvoiceValidationException("Jarak perjalanan harus lebih dari 0 km.");
        if (decimal.Round(km, 2) != km)
            throw new BillingInvoiceValidationException("Jarak perjalanan maksimal dua angka desimal.");

        ValidateDistancePolicy(category, km);

        return new AmbulanceTripInput(
            encounterId,
            tariffId,
            direction,
            category,
            origin,
            destination,
            km,
            notes.Length == 0 ? null : notes);
    }

    /// <summary>
    /// Memvalidasi rencana perjalanan ambulans SEBELUM encounter ada (Reservasi Pra-Kedatangan IGD): aturan perjalanan
    /// yang sama dengan penambahan charge, plus tarif dari Master Tarif (aktif, berlaku, berharga, kategori AMBULANCE,
    /// sesuai jenis layanan dan kategori jarak). Tidak membuat charge, invoice, maupun baris apa pun.
    /// </summary>
    public async Task<AmbulancePlanValidationResult> ValidatePlanAsync(
        Guid tariffId,
        string? serviceDirection,
        string? distanceCategory,
        string? originLocation,
        string? destinationLocation,
        decimal distanceKm,
        string? notes,
        CancellationToken cancellationToken)
    {
        if (tariffId == Guid.Empty)
            throw new BillingInvoiceValidationException("Tarif ambulans wajib dipilih.");

        var input = ValidateTrip(
            Guid.Empty, tariffId, serviceDirection, distanceCategory, originLocation, destinationLocation, distanceKm, notes);
        var tariff = await ResolveTariffAsync(input, cancellationToken);

        return new AmbulancePlanValidationResult
        {
            TariffId = tariff.Id,
            TariffCode = tariff.TariffCode,
            TariffName = tariff.TariffName,
            UnitPrice = tariff.NormalPrice,
            ServiceDirection = input.ServiceDirection,
            DistanceCategory = input.DistanceCategory,
            OriginLocation = input.OriginLocation,
            DestinationLocation = input.DestinationLocation,
            DistanceKm = input.DistanceKm,
            Notes = input.Notes
        };
    }

    private static void ValidateDistancePolicy(string category, decimal km)
    {
        var shown = km.ToString("0.##", CultureInfo.GetCultureInfo("id-ID"));
        switch (category)
        {
            case BillingAmbulanceCatalog.DistanceNear when km > BillingAmbulanceCatalog.NearMaxKm:
                throw new BillingInvoiceValidationException(
                    $"Jarak {shown} km melebihi batas kategori Dekat (maksimal 20 km). Pilih kategori sesuai jarak.");

            case BillingAmbulanceCatalog.DistanceFar when km <= BillingAmbulanceCatalog.NearMaxKm:
                throw new BillingInvoiceValidationException(
                    $"Jarak {shown} km termasuk kategori Dekat (0–20 km). Kategori Jauh hanya untuk jarak lebih dari 20 sampai 30 km.");

            case BillingAmbulanceCatalog.DistanceFar when km > BillingAmbulanceCatalog.FarMaxKm:
                // Sengaja TIDAK dialihkan otomatis ke Luar Jabodetabek: tarif untuk perjalanan di dalam Jabodetabek
                // lebih dari 30 km belum disetujui, dan wilayah tujuan tidak dapat dipastikan oleh sistem.
                throw new BillingInvoiceValidationException(
                    $"Jarak {shown} km melebihi batas kategori Jauh (maksimal 30 km). Perjalanan di dalam Jabodetabek lebih dari 30 km belum memiliki tarif yang disetujui; " +
                    "kategori Luar Jabodetabek hanya untuk tujuan di luar Jabodetabek.");
        }
    }

    private async Task<MstTariff> ResolveTariffAsync(
        AmbulanceTripInput input,
        CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var tariff = await _dbContext.MstTariffs.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == input.TariffId && !x.IsDelete && !x.IsCancel && x.IsActive
                && (x.EffectiveStartDate == null || x.EffectiveStartDate <= now)
                && (x.EffectiveEndDate == null || now < x.EffectiveEndDate), cancellationToken)
            ?? throw new BillingInvoiceValidationException("Tarif tidak ditemukan, tidak aktif, atau sudah kedaluwarsa.");

        var isAmbulanceCategory = await _dbContext.MstTariffCategories.AsNoTracking()
            .AnyAsync(x => x.Id == tariff.TariffCategoryId
                && x.TariffCategoryCode == BillingAmbulanceCatalog.TariffCategoryCode
                && !x.IsDelete && !x.IsCancel && x.IsActive, cancellationToken);
        if (!isAmbulanceCategory)
            throw new BillingInvoiceValidationException("Tarif yang dipilih bukan tarif layanan ambulans.");

        if (!BillingAmbulanceCatalog.TariffClassification.TryGetValue(tariff.TariffCode, out var classification))
            throw new BillingInvoiceValidationException(
                $"Kode tarif {tariff.TariffCode} bukan tarif ambulans yang dikenal untuk layar ini.");

        if (classification.ServiceDirection != input.ServiceDirection
            || classification.DistanceCategory != input.DistanceCategory)
            throw new BillingInvoiceValidationException(
                "Tarif yang dipilih tidak sesuai dengan jenis layanan dan kategori jarak/wilayah.");

        if (tariff.NormalPrice <= 0m)
            throw new BillingInvoiceValidationException(
                $"Harga tarif {tariff.TariffCode} belum ditetapkan di Master Tarif.");

        return tariff;
    }

    private static AmbulanceTripResponse MapTrip(BilAmbulanceTrip trip, string itemStatus, string? voidReason) => new()
    {
        Id = trip.Id,
        EncounterId = trip.EncounterId,
        InvoiceId = trip.InvoiceId,
        InvoiceItemId = trip.InvoiceItemId,
        TariffId = trip.TariffId,
        TariffCode = trip.TariffCodeSnapshot,
        TariffName = trip.TariffNameSnapshot,
        UnitPrice = trip.UnitPriceSnapshot,
        // Perjalanan lama (sebelum snapshot ada) = harga reguler tanpa kontrak.
        PricingSource = trip.PricingSource ?? BillingAmbulancePricingCodes.SourceHospitalTariff,
        PriceBasis = trip.PriceBasis ?? BillingAmbulancePricingCodes.BasisHospitalPrice,
        RegularUnitPrice = trip.RegularUnitPriceSnapshot ?? trip.UnitPriceSnapshot,
        PayerKind = trip.PayerKind ?? BillingAmbulancePricingCodes.PayerCash,
        InsuranceProviderName = trip.InsuranceProviderNameSnapshot,
        BenefitPlanCode = trip.BenefitPlanCodeSnapshot,
        InsuranceTariffId = trip.InsuranceTariffId,
        InsuranceTariffCode = trip.InsuranceTariffCodeSnapshot,
        ServiceDate = trip.ServiceDate,
        ServiceDirection = trip.ServiceDirection,
        ServiceDirectionLabel = BillingAmbulanceCatalog.ServiceDirectionLabels.GetValueOrDefault(trip.ServiceDirection, trip.ServiceDirection),
        DistanceCategory = trip.DistanceCategory,
        DistanceCategoryLabel = BillingAmbulanceCatalog.DistanceCategoryLabels.GetValueOrDefault(trip.DistanceCategory, trip.DistanceCategory),
        OriginLocation = trip.OriginLocation,
        DestinationLocation = trip.DestinationLocation,
        DistanceKm = trip.DistanceKm,
        Notes = trip.Notes,
        RegionVerificationStatus = trip.RegionVerificationStatus,
        ItemStatus = itemStatus,
        VoidReason = voidReason,
        CreatedAt = trip.CreateDateTime,
        CreatedByUserId = trip.CreateBy
    };

    private static string NormalizeText(string? value) =>
        string.IsNullOrWhiteSpace(value) ? string.Empty : string.Join(' ', value.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

    // Hash isi perjalanan (tanpa Correlation/Causation): key yang sama dengan isi berbeda = konflik, bukan replay.
    private static string ComputePayloadHash(AmbulanceTripInput input)
    {
        var canonical = string.Join('|',
            input.EncounterId.ToString("N"),
            input.TariffId.ToString("N"),
            input.ServiceDirection,
            input.DistanceCategory,
            input.OriginLocation,
            input.DestinationLocation,
            input.DistanceKm.ToString(CultureInfo.InvariantCulture),
            input.Notes ?? string.Empty);
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(canonical)));
    }

    private sealed record AmbulanceTripInput(
        Guid EncounterId,
        Guid TariffId,
        string ServiceDirection,
        string DistanceCategory,
        string OriginLocation,
        string DestinationLocation,
        decimal DistanceKm,
        string? Notes);
}
