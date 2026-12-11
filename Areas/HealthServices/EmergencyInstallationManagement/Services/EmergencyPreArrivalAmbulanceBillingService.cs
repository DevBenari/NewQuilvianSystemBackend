using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Dtos;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Models;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Services;
using QuilvianSystemBackend.Areas.HealthServices.EmergencyInstallationManagement.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.EmergencyInstallationManagement.Enums;
using QuilvianSystemBackend.Areas.HealthServices.EmergencyInstallationManagement.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Services.Logging;

namespace QuilvianSystemBackend.Areas.HealthServices.EmergencyInstallationManagement.Services
{
    /// <summary>
    /// Rencana biaya ambulans pada Reservasi Pra-Kedatangan IGD dan handoff-nya ke Billing.
    ///
    /// Prinsip: modul IGD TIDAK menghitung tarif, pajak, diskon, atau total. Validasi tarif dan pembuatan charge sepenuhnya
    /// memakai <see cref="BillingAmbulanceChargeService"/> yang sama dengan Menu Pembayaran (harga dari Master Tarif, satu
    /// perjalanan = satu item invoice, atomik, idempoten). Service ini hanya (1) menyimpan rencana terstruktur sebelum ada
    /// encounter, (2) mengirimnya ke Billing setelah encounter yang sah diketahui (check-in) atau saat dicoba ulang, dan
    /// (3) mencatat hasilnya apa adanya.
    ///
    /// Tidak ada HTTP ke endpoint sendiri: pemanggilan langsung ke service Billing. Kunci idempotensi rencana dibuat sekali
    /// dan dipakai setiap percobaan, jadi retry/klik ganda tidak pernah membuat charge kedua.
    /// </summary>
    public sealed class EmergencyPreArrivalAmbulanceBillingService
    {
        private const string LogCategory = "HealthServices.EmergencyInstallation";
        private const int MaxMessageLength = 500;

        private readonly ApplicationDbContext _dbContext;
        private readonly BillingAmbulanceChargeService _billing;
        private readonly LoggerService _loggerService;

        public EmergencyPreArrivalAmbulanceBillingService(
            ApplicationDbContext dbContext,
            BillingAmbulanceChargeService billing,
            LoggerService loggerService)
        {
            _dbContext = dbContext;
            _billing = billing;
            _loggerService = loggerService;
        }

        public sealed record PostOutcome(bool Succeeded, int StatusCode, string? Message);

        // ------------------------------------------------------------------------------------------------------------
        // Rencana pada Create / Update / Cancel reservasi (tidak memanggil SaveChanges: ikut SaveChanges pemanggil)
        // ------------------------------------------------------------------------------------------------------------

        /// <summary>
        /// Menyimpan atau memperbarui rencana dari request reservasi. Mengembalikan pesan penolakan (validasi Billing) atau
        /// null. <paramref name="request"/> null berarti klien lama/tidak mengirim rencana: rencana yang ada tidak diubah.
        /// </summary>
        public async Task<string?> ApplyPlanAsync(
            Guid reservationId,
            bool requiresAmbulance,
            EmergencyPreArrivalAmbulancePlanRequest? request,
            Guid actorUserId,
            CancellationToken cancellationToken)
        {
            var existing = await _dbContext.Set<EmgPreArrivalAmbulancePlan>()
                .FirstOrDefaultAsync(x => x.ReservationId == reservationId && !x.IsDelete, cancellationToken);
            var now = DateTime.UtcNow;

            if (!requiresAmbulance)
            {
                if (existing is not null)
                    MarkCancelled(existing, "Reservasi tidak lagi memerlukan ambulans.", actorUserId, now);
                return null;
            }

            if (request is null) return null;

            if (existing is { IntegrationStatus: EmergencyAmbulancePlanStatuses.Posted })
                return "Biaya ambulans sudah masuk Billing dan tidak dapat diubah dari reservasi. Gunakan koreksi resmi di Billing.";

            var method = string.IsNullOrWhiteSpace(request.BillingMethod)
                ? EmergencyAmbulanceBillingMethods.MergedWithIgd
                : request.BillingMethod.Trim().ToUpperInvariant();
            if (!EmergencyAmbulanceBillingMethods.IsKnown(method))
                return "Mekanisme penagihan ambulans tidak dikenal.";

            AmbulancePlanValidationResult validated;
            try
            {
                validated = await _billing.ValidatePlanAsync(
                    request.TariffId,
                    request.ServiceDirection,
                    request.DistanceCategory,
                    request.OriginLocation,
                    request.DestinationLocation,
                    request.DistanceKm,
                    request.Notes,
                    cancellationToken);
            }
            catch (BillingInvoiceValidationException exception)
            {
                return exception.Message;
            }

            var isSeparate = method == EmergencyAmbulanceBillingMethods.SeparateBilling;
            var status = isSeparate
                ? EmergencyAmbulancePlanStatuses.SeparateBillingManual
                : EmergencyAmbulancePlanStatuses.PendingRegistration;
            var message = isSeparate
                ? "Invoice mandiri belum didukung Billing (satu invoice per encounter); rencana tidak dikirim otomatis."
                : null;

            if (existing is null)
            {
                _dbContext.Set<EmgPreArrivalAmbulancePlan>().Add(new EmgPreArrivalAmbulancePlan
                {
                    Id = Guid.NewGuid(),
                    ReservationId = reservationId,
                    TariffId = validated.TariffId,
                    ServiceDirection = validated.ServiceDirection,
                    DistanceCategory = validated.DistanceCategory,
                    OriginLocation = validated.OriginLocation,
                    DestinationLocation = validated.DestinationLocation,
                    DistanceKm = validated.DistanceKm,
                    Notes = validated.Notes,
                    BillingMethod = method,
                    IntegrationStatus = status,
                    IntegrationMessage = message,
                    IdempotencyKey = Guid.NewGuid(),
                    CreateDateTime = now,
                    CreateBy = actorUserId,
                    IsDelete = false,
                    IsCancel = false
                });
                return null;
            }

            existing.TariffId = validated.TariffId;
            existing.ServiceDirection = validated.ServiceDirection;
            existing.DistanceCategory = validated.DistanceCategory;
            existing.OriginLocation = validated.OriginLocation;
            existing.DestinationLocation = validated.DestinationLocation;
            existing.DistanceKm = validated.DistanceKm;
            existing.Notes = validated.Notes;
            existing.BillingMethod = method;
            existing.IntegrationStatus = status;
            existing.IntegrationMessage = message;
            existing.UpdateDateTime = now;
            existing.UpdateBy = actorUserId;
            return null;
        }

        /// <summary>Pembatalan reservasi: rencana yang belum masuk Billing ikut dibatalkan (ikut SaveChanges pemanggil).</summary>
        public async Task CancelOnReservationCancelAsync(Guid reservationId, Guid actorUserId, CancellationToken cancellationToken)
        {
            var existing = await _dbContext.Set<EmgPreArrivalAmbulancePlan>()
                .FirstOrDefaultAsync(x => x.ReservationId == reservationId && !x.IsDelete, cancellationToken);
            if (existing is not null)
                MarkCancelled(existing, "Reservasi dibatalkan.", actorUserId, DateTime.UtcNow);
        }

        /// <summary>
        /// Check-in: mencatat encounter yang sah pada rencana (ikut transaksi check-in, tanpa SaveChanges). Pengiriman ke
        /// Billing dilakukan SESUDAH check-in tersimpan lewat <see cref="PostAsync"/>.
        /// </summary>
        public async Task LinkEncounterAsync(Guid reservationId, Guid encounterId, Guid actorUserId, CancellationToken cancellationToken)
        {
            var plan = await _dbContext.Set<EmgPreArrivalAmbulancePlan>()
                .FirstOrDefaultAsync(x => x.ReservationId == reservationId && !x.IsDelete
                    && x.IntegrationStatus != EmergencyAmbulancePlanStatuses.Posted
                    && x.IntegrationStatus != EmergencyAmbulancePlanStatuses.Cancelled, cancellationToken);
            if (plan is null) return;

            plan.EncounterId = encounterId;
            plan.UpdateDateTime = DateTime.UtcNow;
            plan.UpdateBy = actorUserId;
        }

        // ------------------------------------------------------------------------------------------------------------
        // Handoff ke Billing
        // ------------------------------------------------------------------------------------------------------------

        /// <summary>
        /// Mengirim rencana ke Billing. Aman dipanggil berulang: Posted = no-op sukses; kunci idempotensi yang sama dipakai
        /// untuk setiap percobaan. Kegagalan Billing dicatat sebagai FAILED (bukan sukses) dan tidak melempar.
        /// </summary>
        public async Task<PostOutcome> PostAsync(Guid reservationId, Guid actorUserId, CancellationToken cancellationToken)
        {
            var reservation = await _dbContext.Set<EmgPreArrivalReservation>()
                .AsNoTracking()
                .Where(x => x.Id == reservationId && !x.IsDelete)
                .Select(x => new { x.Id, x.PatientId, x.Status, x.ResultEmergencyVisitId })
                .FirstOrDefaultAsync(cancellationToken);
            if (reservation is null)
                return new PostOutcome(false, StatusCodes.Status404NotFound, "Reservasi pra-kedatangan tidak ditemukan.");

            var plan = await _dbContext.Set<EmgPreArrivalAmbulancePlan>()
                .FirstOrDefaultAsync(x => x.ReservationId == reservationId && !x.IsDelete, cancellationToken);
            if (plan is null)
                return new PostOutcome(false, StatusCodes.Status404NotFound, "Reservasi ini belum memiliki rencana biaya ambulans.");

            switch (plan.IntegrationStatus)
            {
                case EmergencyAmbulancePlanStatuses.Posted:
                    return new PostOutcome(true, StatusCodes.Status200OK, "Biaya ambulans sudah masuk Billing.");
                case EmergencyAmbulancePlanStatuses.Cancelled:
                    return new PostOutcome(false, StatusCodes.Status409Conflict, "Rencana biaya ambulans sudah dibatalkan.");
                case EmergencyAmbulancePlanStatuses.SeparateBillingManual:
                    return new PostOutcome(false, StatusCodes.Status409Conflict,
                        "Penagihan terpisah (invoice mandiri) belum didukung Billing. Tambahkan biaya ambulans dari Menu Pembayaran bila kebijakan menetapkannya digabung.");
            }

            if (reservation.Status != EmergencyPreArrivalStatus.Arrived
                || !reservation.ResultEmergencyVisitId.HasValue
                || !plan.EncounterId.HasValue)
                return new PostOutcome(false, StatusCodes.Status409Conflict,
                    "Biaya ambulans baru dapat dikirim ke Billing setelah pasien check-in dan encounter yang sah ditentukan.");

            // Keterkaitan reservasi, pasien, encounter, dan kunjungan IGD hasil check-in harus konsisten sebelum menagih.
            var planId = plan.Id;
            var encounterId = plan.EncounterId.Value;
            var visitId = reservation.ResultEmergencyVisitId.Value;
            var patientId = reservation.PatientId;
            var linkIsConsistent = await _dbContext.Set<EmgVisit>()
                .AsNoTracking()
                .AnyAsync(v => v.Id == visitId && !v.IsDelete && v.EncounterId == encounterId && v.PatientId == patientId, cancellationToken);
            if (!linkIsConsistent)
                return await FailAsync(planId, StatusCodes.Status409Conflict,
                    "Encounter pada rencana tidak sesuai dengan kunjungan IGD hasil check-in; periksa data sebelum dikirim ke Billing.",
                    actorUserId, cancellationToken);

            // Perjalanan yang sama bisa sudah tercatat: oleh percobaan sebelumnya (kunci sama) atau ditambahkan manual dari
            // Menu Pembayaran. Tautkan, jangan membuat charge kedua.
            var idempotencyKey = plan.IdempotencyKey;
            var direction = plan.ServiceDirection;
            var category = plan.DistanceCategory;
            var km = plan.DistanceKm;
            var tariffId = plan.TariffId;
            var origin = plan.OriginLocation.ToLower();
            var destination = plan.DestinationLocation.ToLower();

            var existingTrip = await (
                    from trip in _dbContext.BilAmbulanceTrips.AsNoTracking()
                    join item in _dbContext.BilInvoiceItems.AsNoTracking() on trip.InvoiceItemId equals item.Id
                    where trip.EncounterId == encounterId
                        && !trip.IsDelete
                        && item.Status == BillingInvoiceItemStatuses.Active
                        && !_dbContext.Set<EmgPreArrivalAmbulancePlan>().Any(p => p.AmbulanceTripId == trip.Id && p.Id != planId)
                        && (trip.IdempotencyKey == idempotencyKey
                            || (trip.TariffId == tariffId
                                && trip.ServiceDirection == direction
                                && trip.DistanceCategory == category
                                && trip.DistanceKm == km
                                && trip.OriginLocation.ToLower() == origin
                                && trip.DestinationLocation.ToLower() == destination))
                    orderby (trip.IdempotencyKey == idempotencyKey ? 0 : 1), trip.CreateDateTime
                    select new { trip.Id, trip.InvoiceId, trip.InvoiceItemId, trip.IdempotencyKey })
                .FirstOrDefaultAsync(cancellationToken);

            if (existingTrip is not null)
            {
                var adopted = existingTrip.IdempotencyKey != idempotencyKey;
                await MarkPostedAsync(
                    planId,
                    existingTrip.InvoiceId,
                    existingTrip.InvoiceItemId,
                    existingTrip.Id,
                    adopted ? "Ditautkan ke perjalanan ambulans yang sudah tercatat di Billing." : null,
                    actorUserId,
                    cancellationToken);
                return new PostOutcome(true, StatusCodes.Status200OK, "Biaya ambulans sudah masuk Billing.");
            }

            var request = new AddAmbulanceChargeRequest
            {
                EncounterId = encounterId,
                TariffId = plan.TariffId,
                ServiceDirection = plan.ServiceDirection,
                DistanceCategory = plan.DistanceCategory,
                OriginLocation = plan.OriginLocation,
                DestinationLocation = plan.DestinationLocation,
                DistanceKm = plan.DistanceKm,
                Notes = plan.Notes,
                // Stabil dan non-kosong: korelasi mengikuti reservasi, sebab-akibat mengikuti rencana.
                CorrelationId = reservationId,
                CausationId = planId
            };

            try
            {
                var result = await _billing.AddAsync(request, idempotencyKey, actorUserId, cancellationToken);
                await MarkPostedAsync(
                    planId,
                    result.Trip.InvoiceId,
                    result.Trip.InvoiceItemId,
                    result.Trip.Id,
                    null,
                    actorUserId,
                    cancellationToken);
                return new PostOutcome(true, StatusCodes.Status200OK, "Biaya ambulans berhasil masuk Billing.");
            }
            catch (BillingInvoiceValidationException exception)
            {
                return await FailAsync(planId, StatusCodes.Status422UnprocessableEntity, exception.Message, actorUserId, cancellationToken);
            }
            catch (BillingInvoiceConflictException exception)
            {
                return await FailAsync(planId, StatusCodes.Status409Conflict, exception.Message, actorUserId, cancellationToken);
            }
            catch (KeyNotFoundException exception)
            {
                return await FailAsync(planId, StatusCodes.Status404NotFound, exception.Message, actorUserId, cancellationToken);
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                await _loggerService.ErrorAsync(LogCategory, "EmergencyPreArrival.AmbulanceBilling.Error",
                    "Pengiriman biaya ambulans ke Billing gagal tak terduga.", exception, new { ReservationId = reservationId, PlanId = planId });
                return await FailAsync(planId, StatusCodes.Status500InternalServerError,
                    "Biaya ambulans belum berhasil masuk Billing karena kesalahan sistem. Coba lagi; kunci yang sama mencegah tagihan ganda.",
                    actorUserId, cancellationToken);
            }
        }

        /// <summary>Melepas rencana yang belum masuk Billing (mis. biaya ditambahkan manual di Billing, atau tarif tidak lagi tersedia).</summary>
        public async Task<PostOutcome> ReleaseAsync(Guid reservationId, string reason, Guid actorUserId, CancellationToken cancellationToken)
        {
            var plan = await _dbContext.Set<EmgPreArrivalAmbulancePlan>()
                .FirstOrDefaultAsync(x => x.ReservationId == reservationId && !x.IsDelete, cancellationToken);
            if (plan is null)
                return new PostOutcome(false, StatusCodes.Status404NotFound, "Reservasi ini belum memiliki rencana biaya ambulans.");

            if (plan.IntegrationStatus == EmergencyAmbulancePlanStatuses.Posted)
                return new PostOutcome(false, StatusCodes.Status409Conflict,
                    "Biaya ambulans sudah masuk Billing. Koreksi lewat pembatalan item atau adjustment resmi di Billing.");
            if (plan.IntegrationStatus == EmergencyAmbulancePlanStatuses.Cancelled)
                return new PostOutcome(true, StatusCodes.Status200OK, "Rencana biaya ambulans sudah dibatalkan.");

            MarkCancelled(plan, $"Dilepas petugas: {reason.Trim()}", actorUserId, DateTime.UtcNow);
            await _dbContext.SaveChangesAsync(cancellationToken);

            await _loggerService.AuditAsync(LogCategory, "EmergencyPreArrival.AmbulanceBilling.Released",
                "Rencana biaya ambulans dilepas petugas.", new { ReservationId = reservationId, PlanId = plan.Id, ActorUserId = actorUserId });
            return new PostOutcome(true, StatusCodes.Status200OK, "Rencana biaya ambulans dilepas.");
        }

        // ------------------------------------------------------------------------------------------------------------
        // Tampilan
        // ------------------------------------------------------------------------------------------------------------

        public async Task AttachAsync(
            IReadOnlyCollection<EmergencyPreArrivalReservationResponse> responses,
            CancellationToken cancellationToken)
        {
            if (responses.Count == 0) return;

            var ids = responses.Select(x => x.Id).ToList();
            var rows = await (
                    from plan in _dbContext.Set<EmgPreArrivalAmbulancePlan>().AsNoTracking()
                    where ids.Contains(plan.ReservationId) && !plan.IsDelete
                    join tariff in _dbContext.MstTariffs.AsNoTracking() on plan.TariffId equals tariff.Id into tariffJoin
                    from tariff in tariffJoin.DefaultIfEmpty()
                    join invoice in _dbContext.BilInvoices.AsNoTracking() on plan.BillingInvoiceId equals (Guid?)invoice.Id into invoiceJoin
                    from invoice in invoiceJoin.DefaultIfEmpty()
                    join trip in _dbContext.BilAmbulanceTrips.AsNoTracking() on plan.AmbulanceTripId equals (Guid?)trip.Id into tripJoin
                    from trip in tripJoin.DefaultIfEmpty()
                    join item in _dbContext.BilInvoiceItems.AsNoTracking() on plan.BillingInvoiceItemId equals (Guid?)item.Id into itemJoin
                    from item in itemJoin.DefaultIfEmpty()
                    select new
                    {
                        Plan = plan,
                        TariffName = tariff != null ? tariff.TariffName : null,
                        CurrentPrice = tariff != null ? (decimal?)tariff.NormalPrice : null,
                        InvoiceNumber = invoice != null ? invoice.InvoiceNumber : null,
                        PostedPrice = trip != null ? (decimal?)trip.UnitPriceSnapshot : null,
                        PostedSource = trip != null ? trip.PricingSource : null,
                        PostedBasis = trip != null ? trip.PriceBasis : null,
                        PostedRegularPrice = trip != null ? trip.RegularUnitPriceSnapshot : null,
                        PostedPayerKind = trip != null ? trip.PayerKind : null,
                        PostedProviderName = trip != null ? trip.InsuranceProviderNameSnapshot : null,
                        PostedPlanCode = trip != null ? trip.BenefitPlanCodeSnapshot : null,
                        PostedContractCode = trip != null ? trip.InsuranceTariffCodeSnapshot : null,
                        HasTrip = trip != null,
                        ItemStatus = item != null ? item.Status : null
                    })
                .ToListAsync(cancellationToken);

            foreach (var row in rows)
            {
                var response = responses.FirstOrDefault(x => x.Id == row.Plan.ReservationId);
                if (response is null) continue;

                response.AmbulancePlan = new EmergencyPreArrivalAmbulancePlanResponse
                {
                    Id = row.Plan.Id,
                    TariffId = row.Plan.TariffId,
                    TariffName = row.TariffName,
                    CurrentUnitPrice = row.CurrentPrice,
                    PostedUnitPrice = row.PostedPrice,
                    // Perjalanan lama tanpa snapshot dibaca sebagai tarif RS tanpa kontrak.
                    PostedPricingSource = row.HasTrip ? row.PostedSource ?? "HOSPITAL_TARIFF" : null,
                    PostedPriceBasis = row.HasTrip ? row.PostedBasis ?? "HOSPITAL_PRICE" : null,
                    PostedRegularUnitPrice = row.HasTrip ? row.PostedRegularPrice ?? row.PostedPrice : null,
                    PostedPayerKind = row.HasTrip ? row.PostedPayerKind ?? "CASH" : null,
                    PostedInsuranceProviderName = row.PostedProviderName,
                    PostedBenefitPlanCode = row.PostedPlanCode,
                    PostedInsuranceTariffCode = row.PostedContractCode,
                    ServiceDirection = row.Plan.ServiceDirection,
                    DistanceCategory = row.Plan.DistanceCategory,
                    OriginLocation = row.Plan.OriginLocation,
                    DestinationLocation = row.Plan.DestinationLocation,
                    DistanceKm = row.Plan.DistanceKm,
                    Notes = row.Plan.Notes,
                    BillingMethod = row.Plan.BillingMethod,
                    IntegrationStatus = row.Plan.IntegrationStatus,
                    IntegrationStatusName = EmergencyAmbulancePlanStatuses.Label(row.Plan.IntegrationStatus),
                    IntegrationMessage = row.Plan.IntegrationMessage,
                    EncounterId = row.Plan.EncounterId,
                    BillingInvoiceId = row.Plan.BillingInvoiceId,
                    InvoiceNumber = row.InvoiceNumber,
                    BillingInvoiceItemId = row.Plan.BillingInvoiceItemId,
                    AmbulanceTripId = row.Plan.AmbulanceTripId,
                    BillingItemStatus = row.ItemStatus,
                    LastAttemptAt = row.Plan.LastAttemptAt,
                    PostedAt = row.Plan.PostedAt
                };
            }
        }

        // ------------------------------------------------------------------------------------------------------------
        // Internal
        // ------------------------------------------------------------------------------------------------------------

        private static void MarkCancelled(EmgPreArrivalAmbulancePlan plan, string message, Guid actorUserId, DateTime now)
        {
            if (plan.IntegrationStatus is EmergencyAmbulancePlanStatuses.Posted or EmergencyAmbulancePlanStatuses.Cancelled)
                return;

            plan.IntegrationStatus = EmergencyAmbulancePlanStatuses.Cancelled;
            plan.IntegrationMessage = Truncate(message);
            plan.UpdateDateTime = now;
            plan.UpdateBy = actorUserId;
        }

        private async Task MarkPostedAsync(
            Guid planId,
            Guid invoiceId,
            Guid invoiceItemId,
            Guid tripId,
            string? message,
            Guid actorUserId,
            CancellationToken cancellationToken)
        {
            // Entitas lain yang masih terlacak dari proses Billing tidak boleh ikut tersimpan: muat ulang rencana bersih.
            _dbContext.ChangeTracker.Clear();
            var plan = await _dbContext.Set<EmgPreArrivalAmbulancePlan>().FirstAsync(x => x.Id == planId, cancellationToken);
            var now = DateTime.UtcNow;

            plan.IntegrationStatus = EmergencyAmbulancePlanStatuses.Posted;
            plan.IntegrationMessage = message;
            plan.BillingInvoiceId = invoiceId;
            plan.BillingInvoiceItemId = invoiceItemId;
            plan.AmbulanceTripId = tripId;
            plan.LastAttemptAt = now;
            plan.PostedAt = now;
            plan.UpdateDateTime = now;
            plan.UpdateBy = actorUserId;
            await _dbContext.SaveChangesAsync(cancellationToken);

            // Alamat asal/tujuan sengaja tidak masuk log (dapat memuat alamat pasien).
            await _loggerService.AuditAsync(LogCategory, "EmergencyPreArrival.AmbulanceBilling.Posted",
                "Rencana biaya ambulans masuk Billing.", new
                {
                    plan.ReservationId,
                    PlanId = plan.Id,
                    TripId = tripId,
                    InvoiceId = invoiceId,
                    InvoiceItemId = invoiceItemId,
                    ActorUserId = actorUserId
                });
        }

        private async Task<PostOutcome> FailAsync(
            Guid planId,
            int statusCode,
            string message,
            Guid actorUserId,
            CancellationToken cancellationToken)
        {
            // Percobaan Billing yang gagal dapat meninggalkan entitas terlacak setengah jadi; buang sebelum menyimpan status.
            _dbContext.ChangeTracker.Clear();
            var plan = await _dbContext.Set<EmgPreArrivalAmbulancePlan>().FirstAsync(x => x.Id == planId, cancellationToken);
            var now = DateTime.UtcNow;

            plan.IntegrationStatus = EmergencyAmbulancePlanStatuses.Failed;
            plan.IntegrationMessage = Truncate(message);
            plan.LastAttemptAt = now;
            plan.UpdateDateTime = now;
            plan.UpdateBy = actorUserId;
            await _dbContext.SaveChangesAsync(cancellationToken);

            await _loggerService.WarningAsync(LogCategory, "EmergencyPreArrival.AmbulanceBilling.Failed",
                "Biaya ambulans belum berhasil masuk Billing.", new
                {
                    plan.ReservationId,
                    PlanId = plan.Id,
                    StatusCode = statusCode,
                    Message = plan.IntegrationMessage
                });

            return new PostOutcome(false, statusCode, plan.IntegrationMessage);
        }

        private static string Truncate(string value) =>
            value.Length <= MaxMessageLength ? value : value[..MaxMessageLength];
    }
}
