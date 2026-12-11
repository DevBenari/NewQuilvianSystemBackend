using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Models;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Services.Logging;
using System.Data;
using System.Globalization;

namespace QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Services;

/// <summary>
/// Tarif Ambulans: mengelola enam slot tarif tetap (AMB-ANT/JMP-01..03) pada Master Tarif kategori AMBULANCE.
/// Layar Master Tarif umum membuat kode tarif otomatis (TF-RSMMC-*), sehingga kode AMB-* yang dibaca layar Biaya Ambulans
/// pada Menu Pembayaran hanya dapat dibuat lewat service ini. Yang disimpan tetap baris <c>MstTariff</c> biasa
/// (harga di <c>NormalPrice</c>); tidak ada tabel baru dan tidak ada nominal bawaan: harga diisi petugas yang berwenang.
///
/// Kategori AMBULANCE dibuat bila belum ada, dengan <c>IsCoveredByInsuranceDefault = false</c> (biaya ambulans tidak
/// diasumsikan ditanggung penjamin sampai pemilik proses memutuskan). Keputusan itu dinyalakan lewat pengaturan Cakupan
/// Penjamin (<see cref="BillingAmbulanceCoverageSettingService"/>), bukan dengan mengubah bawaan di sini.
/// </summary>
public sealed class BillingAmbulanceTariffService
{
    private const string LogCategory = "HealthServices.BillingManagement.Billing";

    private readonly ApplicationDbContext _dbContext;
    private readonly LoggerService _loggerService;

    public BillingAmbulanceTariffService(ApplicationDbContext dbContext, LoggerService loggerService)
    {
        _dbContext = dbContext;
        _loggerService = loggerService;
    }

    public sealed class AmbulanceTariffValidationException(string message) : Exception(message);

    public sealed class AmbulanceTariffConflictException(string message) : Exception(message);

    public async Task<AmbulanceTariffOverviewResponse> GetOverviewAsync(CancellationToken cancellationToken)
    {
        var category = await FindCategoryAsync(cancellationToken);
        var codes = BillingAmbulanceCatalog.TariffSlots.Select(x => x.Code).ToList();

        var tariffs = await _dbContext.MstTariffs.AsNoTracking()
            .IgnoreQueryFilters()
            .Where(x => !x.IsDelete && codes.Contains(x.TariffCode))
            .ToListAsync(cancellationToken);

        var now = DateTime.UtcNow;
        var items = BillingAmbulanceCatalog.TariffSlots
            .Select(slot => MapSlot(
                slot,
                tariffs.FirstOrDefault(t => string.Equals(t.TariffCode, slot.Code, StringComparison.OrdinalIgnoreCase)),
                category,
                now))
            .ToList();

        return new AmbulanceTariffOverviewResponse
        {
            TariffCategoryCode = BillingAmbulanceCatalog.TariffCategoryCode,
            TariffCategoryName = BillingAmbulanceCatalog.TariffCategoryName,
            CategoryExists = category is { IsDelete: false },
            CategoryIsActive = category is { IsDelete: false, IsActive: true },
            Items = items
        };
    }

    public async Task<AmbulanceTariffSlotResponse> CreateAsync(
        string tariffCode,
        SaveAmbulanceTariffRequest request,
        Guid actorUserId,
        CancellationToken cancellationToken)
    {
        var slot = ResolveSlot(tariffCode);
        Validate(request);

        await using var transaction = await _dbContext.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);

        // Kode tarif unik di seluruh tabel (termasuk baris yang sudah dihapus lunak): tolak dengan pesan yang jelas.
        var existing = await _dbContext.MstTariffs.AsNoTracking().IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.TariffCode == slot.Code, cancellationToken);
        if (existing is not null)
            throw new AmbulanceTariffConflictException(existing.IsDelete
                ? $"Kode tarif {slot.Code} sudah pernah dipakai dan terhapus; hubungi administrator data untuk memulihkannya."
                : $"Tarif {slot.Code} sudah ada. Ubah lewat tombol Atur pada baris tarif.");

        var category = await FindCategoryAsync(cancellationToken);
        var now = DateTime.UtcNow;

        if (category is { IsDelete: true })
            throw new AmbulanceTariffConflictException(
                $"Kategori tarif {BillingAmbulanceCatalog.TariffCategoryCode} sudah pernah dipakai dan terhapus; hubungi administrator data untuk memulihkannya.");

        if (category is null)
        {
            category = new MstTariffCategory
            {
                Id = Guid.NewGuid(),
                TariffCategoryCode = BillingAmbulanceCatalog.TariffCategoryCode,
                TariffCategoryName = BillingAmbulanceCatalog.TariffCategoryName,
                Description = "Tarif perjalanan ambulans (antar/jemput) per kategori jarak dan wilayah.",
                // Biaya ambulans tidak diasumsikan ditanggung penjamin; keputusan cakupan ada pada pemilik proses.
                IsCoveredByInsuranceDefault = false,
                SortOrder = 0,
                IsActive = true,
                CreateDateTime = now,
                CreateBy = actorUserId,
                IsDelete = false,
                IsCancel = false
            };
            _dbContext.MstTariffCategories.Add(category);
        }
        else if (!category.IsActive)
        {
            throw new AmbulanceTariffValidationException(
                $"Kategori tarif {BillingAmbulanceCatalog.TariffCategoryName} sedang nonaktif. Aktifkan lebih dulu di Kategori Tarif.");
        }

        var tariff = new MstTariff
        {
            Id = Guid.NewGuid(),
            TariffCode = slot.Code,
            TariffName = slot.Name,
            TariffCategoryId = category.Id,
            NormalPrice = request.NormalPrice,
            EffectiveStartDate = request.EffectiveStartDate?.Date,
            EffectiveEndDate = request.EffectiveEndDate?.Date,
            IsTaxable = request.IsTaxable,
            SortOrder = slot.SortOrder,
            Description = "Dikelola dari halaman Tarif Ambulans.",
            IsActive = request.IsActive,
            CreateDateTime = now,
            CreateBy = actorUserId,
            IsDelete = false,
            IsCancel = false
        };
        _dbContext.MstTariffs.Add(tariff);

        await _dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        await _loggerService.AuditAsync(LogCategory, "AmbulanceTariff.Create",
            "Slot tarif ambulans dibuat.", new
            {
                TariffId = tariff.Id,
                tariff.TariffCode,
                tariff.NormalPrice,
                tariff.IsActive,
                tariff.IsTaxable,
                ActorUserId = actorUserId
            });

        return MapSlot(slot, tariff, category, now);
    }

    public async Task<AmbulanceTariffSlotResponse> UpdateAsync(
        string tariffCode,
        SaveAmbulanceTariffRequest request,
        Guid actorUserId,
        CancellationToken cancellationToken)
    {
        var slot = ResolveSlot(tariffCode);
        Validate(request);

        var category = await FindCategoryAsync(cancellationToken);
        var tariff = await _dbContext.MstTariffs
            .FirstOrDefaultAsync(x => x.TariffCode == slot.Code && !x.IsDelete, cancellationToken)
            ?? throw new KeyNotFoundException($"Tarif {slot.Code} belum dibuat.");

        if (category is null || category.IsDelete || tariff.TariffCategoryId != category.Id)
            throw new AmbulanceTariffConflictException(
                $"Tarif {slot.Code} tidak berada pada kategori {BillingAmbulanceCatalog.TariffCategoryName}; periksa di Master Tarif.");

        var previousPrice = tariff.NormalPrice;
        var previousActive = tariff.IsActive;
        var now = DateTime.UtcNow;

        tariff.NormalPrice = request.NormalPrice;
        tariff.IsActive = request.IsActive;
        tariff.IsTaxable = request.IsTaxable;
        tariff.EffectiveStartDate = request.EffectiveStartDate?.Date;
        tariff.EffectiveEndDate = request.EffectiveEndDate?.Date;
        tariff.UpdateDateTime = now;
        tariff.UpdateBy = actorUserId;

        await _dbContext.SaveChangesAsync(cancellationToken);

        // Perjalanan yang sudah dicatat menyimpan harga saat itu (item invoice dan BilAmbulanceTrip); perubahan harga
        // di sini hanya berlaku untuk perjalanan berikutnya.
        await _loggerService.AuditAsync(LogCategory, "AmbulanceTariff.Update",
            "Slot tarif ambulans diubah.", new
            {
                TariffId = tariff.Id,
                tariff.TariffCode,
                PreviousPrice = previousPrice,
                tariff.NormalPrice,
                PreviousActive = previousActive,
                tariff.IsActive,
                tariff.IsTaxable,
                ActorUserId = actorUserId
            });

        return MapSlot(slot, tariff, category, now);
    }

    private static (string Code, string Name, int SortOrder) ResolveSlot(string? tariffCode)
    {
        var code = (tariffCode ?? string.Empty).Trim().ToUpperInvariant();
        var slot = BillingAmbulanceCatalog.TariffSlots.FirstOrDefault(x => x.Code == code);
        if (slot.Code is null)
            throw new KeyNotFoundException("Kode tarif ambulans tidak dikenal.");
        return slot;
    }

    private static void Validate(SaveAmbulanceTariffRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.NormalPrice < 0m)
            throw new AmbulanceTariffValidationException("Harga tidak boleh kurang dari 0.");
        if (decimal.Round(request.NormalPrice, 2) != request.NormalPrice)
            throw new AmbulanceTariffValidationException("Harga maksimal dua angka desimal.");
        if (request.IsActive && request.NormalPrice <= 0m)
            throw new AmbulanceTariffValidationException("Tarif yang diaktifkan harus berharga lebih dari 0.");
        if (request.EffectiveStartDate.HasValue && request.EffectiveEndDate.HasValue
            && request.EffectiveEndDate.Value.Date < request.EffectiveStartDate.Value.Date)
            throw new AmbulanceTariffValidationException("Tanggal akhir berlaku tidak boleh lebih kecil dari tanggal mulai berlaku.");
    }

    private Task<MstTariffCategory?> FindCategoryAsync(CancellationToken cancellationToken) =>
        _dbContext.MstTariffCategories.AsNoTracking().IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.TariffCategoryCode == BillingAmbulanceCatalog.TariffCategoryCode, cancellationToken);

    private static AmbulanceTariffSlotResponse MapSlot(
        (string Code, string Name, int SortOrder) slot,
        MstTariff? tariff,
        MstTariffCategory? category,
        DateTime now)
    {
        var classification = BillingAmbulanceCatalog.TariffClassification[slot.Code];
        var response = new AmbulanceTariffSlotResponse
        {
            TariffCode = slot.Code,
            DefaultName = slot.Name,
            ServiceDirection = classification.ServiceDirection,
            ServiceDirectionLabel = BillingAmbulanceCatalog.ServiceDirectionLabels[classification.ServiceDirection],
            DistanceCategory = classification.DistanceCategory,
            DistanceCategoryLabel = BillingAmbulanceCatalog.DistanceCategoryLabels[classification.DistanceCategory],
            SortOrder = slot.SortOrder,
            IsConfigured = tariff is not null
        };

        if (tariff is null)
        {
            response.StatusNote = "Belum dibuat di Master Tarif.";
            return response;
        }

        response.TariffId = tariff.Id;
        response.TariffName = tariff.TariffName;
        response.NormalPrice = tariff.NormalPrice;
        response.IsActive = tariff.IsActive;
        response.IsTaxable = tariff.IsTaxable;
        response.EffectiveStartDate = tariff.EffectiveStartDate;
        response.EffectiveEndDate = tariff.EffectiveEndDate;
        response.UpdatedAt = tariff.UpdateDateTime ?? tariff.CreateDateTime;

        var today = now.Date;
        if (category is null || category.IsDelete || tariff.TariffCategoryId != category.Id)
            response.StatusNote = "Tidak berada pada kategori Layanan Ambulans.";
        else if (!category.IsActive)
            response.StatusNote = "Kategori Layanan Ambulans nonaktif.";
        else if (!tariff.IsActive)
            response.StatusNote = "Tarif nonaktif.";
        else if (tariff.NormalPrice <= 0m)
            response.StatusNote = "Harga belum diisi.";
        else if (tariff.EffectiveStartDate.HasValue && tariff.EffectiveStartDate.Value.Date > today)
            response.StatusNote = $"Belum berlaku, mulai {tariff.EffectiveStartDate.Value.ToString("dd MMM yyyy", CultureInfo.GetCultureInfo("id-ID"))}.";
        else if (tariff.EffectiveEndDate.HasValue && tariff.EffectiveEndDate.Value.Date < today)
            response.StatusNote = $"Sudah kedaluwarsa sejak {tariff.EffectiveEndDate.Value.ToString("dd MMM yyyy", CultureInfo.GetCultureInfo("id-ID"))}.";
        else
            response.IsUsable = true;

        return response;
    }
}
