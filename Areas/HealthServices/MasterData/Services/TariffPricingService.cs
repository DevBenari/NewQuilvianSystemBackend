using System.Globalization;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.HealthServices.MasterData.Services
{
    /// <summary>Status mapping Tindakan/Pelayanan ke Unit Cost (menu "Master Unit Cost") sebagaimana dilihat harga tarif.</summary>
    public static class TariffPricingMappingStatuses
    {
        /// <summary>Tarif UC ada, aktif, belum dihapus/dibatalkan, dan bernilai positif: aturan harga minimum berlaku.</summary>
        public const string MappedActive = "MAPPED_ACTIVE";

        /// <summary>Tidak ada Tarif UC untuk tindakan itu (atau sudah dihapus): harga tarif lama dipakai apa adanya.</summary>
        public const string NotMapped = "NOT_MAPPED";

        /// <summary>Tarif UC ada tetapi dinonaktifkan: tidak dipakai untuk validasi baru.</summary>
        public const string MappedInactive = "MAPPED_INACTIVE";

        /// <summary>Tarif UC ada tetapi datanya tidak dapat dipercaya (bernilai nol/negatif atau ganda).</summary>
        public const string MappingInvalid = "MAPPING_INVALID";
    }

    public static class TariffPricingSources
    {
        public const string UnitCostMarkup = "UNIT_COST_MARKUP";
        public const string LegacyPrice = "LEGACY_PRICE";

        /// <summary>Tarif berpricing mode <c>COMPONENT_BASED</c> (harga dari Unit Cost + komponen harga jual).</summary>
        public const string ComponentBased = "COMPONENT_BASED";
    }

    /// <summary>Hasil penilaian satu tarif terhadap Unit Cost. <c>BELOW_MINIMUM</c> dan <c>PERCENTAGE_MISSING</c> = "perlu evaluasi".</summary>
    public static class TariffPricingReviewStatuses
    {
        public const string NotApplicable = "NOT_APPLICABLE";
        public const string LegacyFallback = "LEGACY_FALLBACK";
        public const string Compliant = "COMPLIANT";
        public const string BelowMinimum = "BELOW_MINIMUM";
        public const string PercentageMissing = "PERCENTAGE_MISSING";
        public const string NotEvaluated = "NOT_EVALUATED";

        // Tarif COMPONENT_BASED (DEC-05: perubahan Unit Cost hanya menandai, tidak mengubah harga).
        /// <summary>Unit Cost terkini sama dengan potret saat harga komponen dihitung.</summary>
        public const string ComponentCurrent = "COMPONENT_CURRENT";

        /// <summary>Unit Cost berubah sejak harga komponen dihitung: perlu review repricing (harga TIDAK berubah otomatis).</summary>
        public const string UnitCostChanged = "UNIT_COST_CHANGED";

        /// <summary>Mapping Unit Cost tidak dapat dipakai (tidak ada, nonaktif, atau tidak valid) sehingga harga komponen tidak dapat diverifikasi.</summary>
        public const string UnitCostUnavailable = "UNIT_COST_UNAVAILABLE";
    }

    public static class TariffPricingErrorCodes
    {
        public const string ProfitPercentageRequired = "TARIFF_PROFIT_PERCENTAGE_REQUIRED";
        public const string ProfitPercentageInvalid = "TARIFF_PROFIT_PERCENTAGE_INVALID";
        public const string PriceBelowMinimum = "TARIFF_PRICE_BELOW_MINIMUM";
    }

    /// <summary>Alasan penolakan harga: kode galat, isian yang salah, dan pesan Indonesia siap tampil.</summary>
    public sealed record TariffPricingViolation(string Code, string Field, string Message);

    /// <summary>Potret mapping Unit Cost satu tindakan pada saat dibaca.</summary>
    public sealed record UnitCostMappingSnapshot(
        string Status,
        string Message,
        string? UnitCostTariffCode,
        decimal? UnitCostAmount);

    /// <summary>
    /// Satu-satunya tempat aturan "harga tarif tindakan tidak boleh di bawah Unit Cost + keuntungan". Controller memanggil
    /// layanan ini dan tidak menduplikasi rumusnya.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Rumus (markup di atas biaya, bukan margin):</b> <c>ProfitAmount = UnitCost x ProfitPercentage / 100</c>;
    /// <c>MinimumTariff = UnitCost + ProfitAmount</c>; harga normal harus <c>&gt;= MinimumTariff</c>. Seluruh hitungan memakai
    /// <see cref="decimal"/> (tanpa <c>double</c>). Tarif minimum dibulatkan KE ATAS ke rupiah penuh, sehingga tidak pernah
    /// lebih rendah dari nilai matematisnya dan selalu dapat diketik pada isian harga yang berupa bilangan bulat.
    /// </para>
    /// <para>
    /// <b>Cakupan:</b> hanya tarif yang punya <c>ProcedureId</c> dan tindakannya memiliki Tarif UC <c>MAPPED_ACTIVE</c>
    /// (dicari lewat kueri <c>ProcedureId</c> persis ke <c>MstUnitCostTariff</c>, bukan lewat nama dan bukan lewat pilihan/options).
    /// Selain itu harga tarif lama dipakai apa adanya; Unit Cost tidak pernah diganti 0 dan harga tidak pernah diubah otomatis.
    /// </para>
    /// <para>
    /// <b>Balapan dengan perubahan Unit Cost:</b> saat tarif disimpan, baris Tarif UC dikunci <c>FOR SHARE</c> di dalam transaksi
    /// penyimpanan (<paramref name="lockMapping"/>). Perubahan Unit Cost (UPDATE baris yang sama) menunggu transaksi tarif selesai,
    /// atau sudah selesai lebih dulu sehingga nilai terbarunya yang terbaca. Mapping yang belum ada tidak dapat dikunci; tarif yang
    /// disimpan pada celah itu akan terlihat sebagai "perlu evaluasi" begitu mapping terbentuk.
    /// </para>
    /// </remarks>
    public class TariffPricingService
    {
        /// <summary>
        /// Batas teknis kolom <c>numeric(7,2)</c>. BUKAN kebijakan bisnis: batas persentase keuntungan yang sah masih menunggu
        /// keputusan pemilik.
        /// </summary>
        public const decimal MaxProfitPercentage = 99_999.99m;

        private const string MappedMessage = "Unit Cost aktif. Harga normal minimal sebesar Unit Cost ditambah persentase keuntungan.";

        private const string NotMappedMessage =
            "Tindakan ini belum memiliki mapping Unit Cost. Harga tarif lama tetap digunakan sampai Unit Cost tersedia.";

        private const string DeletedMappingMessage =
            "Mapping Unit Cost tindakan ini sudah dihapus. Harga tarif lama tetap digunakan sampai Unit Cost tersedia.";

        private const string InactiveMappingMessage =
            "Mapping Unit Cost tindakan ini sedang nonaktif. Harga tarif lama tetap digunakan sampai mapping diaktifkan kembali.";

        private const string InvalidAmountMessage =
            "Tarif Unit Cost tindakan ini belum valid (bernilai nol atau tidak memiliki komponen aktif). " +
            "Harga tarif lama tetap digunakan sampai Unit Cost diperbaiki.";

        private const string DuplicateMappingMessage =
            "Ditemukan lebih dari satu mapping Unit Cost untuk tindakan ini. " +
            "Harga tarif lama tetap digunakan sampai data mapping dirapikan.";

        private readonly ApplicationDbContext _dbContext;

        public TariffPricingService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // ---------------------------------------------------------------- rumus (murni, tanpa akses data)

        /// <summary>Nominal keuntungan = Unit Cost x persentase / 100, dibulatkan ke atas pada dua desimal (hanya untuk tampilan).</summary>
        public static decimal CalculateProfitAmount(decimal unitCost, decimal profitPercentage)
            => Math.Ceiling(unitCost * profitPercentage / 100m * 100m) / 100m;

        /// <summary>
        /// Tarif minimum = Unit Cost + Unit Cost x persentase / 100, dibulatkan ke atas ke rupiah penuh.
        /// Contoh: Unit Cost 100.000 dan 25% menghasilkan 125.000; persentase 0 menghasilkan Unit Cost (naik ke rupiah penuh).
        /// </summary>
        public static decimal CalculateMinimumTariff(decimal unitCost, decimal profitPercentage)
            => Math.Ceiling(unitCost + unitCost * profitPercentage / 100m);

        /// <summary>Persentase sah: tidak negatif, paling banyak dua desimal, dan muat di kolom.</summary>
        public static bool IsValidPercentage(decimal profitPercentage)
            => profitPercentage >= 0m
               && profitPercentage <= MaxProfitPercentage
               && decimal.Round(profitPercentage, 2) == profitPercentage;

        /// <summary>
        /// Susun hasil penilaian dari potret mapping, persentase, dan harga usulan. Murni: tidak menyentuh basis data.
        /// <paramref name="proposedPrice"/> <c>null</c> berarti belum ada harga yang dinilai (mis. pratinjau tanpa harga).
        /// </summary>
        public static TariffPricingResponse BuildEvaluation(
            Guid procedureId,
            UnitCostMappingSnapshot mapping,
            decimal? profitPercentage,
            decimal? proposedPrice)
        {
            var isMapped = mapping.Status == TariffPricingMappingStatuses.MappedActive;

            var response = new TariffPricingResponse
            {
                ProcedureId = procedureId,
                MappingStatus = mapping.Status,
                MappingStatusMessage = mapping.Message,
                IsUnitCostMapped = isMapped,
                UnitCostTariffCode = mapping.UnitCostTariffCode,
                // Unit Cost dari mapping yang tidak aktif/tidak valid tidak pernah dipakai (dan tidak pernah diganti 0).
                UnitCostAmount = isMapped ? mapping.UnitCostAmount : null,
                ProfitPercentage = profitPercentage,
                ProposedPrice = proposedPrice,
                PricingSource = isMapped ? TariffPricingSources.UnitCostMarkup : TariffPricingSources.LegacyPrice,
                ReviewStatus = TariffPricingReviewStatuses.LegacyFallback
            };

            if (!isMapped || !mapping.UnitCostAmount.HasValue)
                return response;

            if (!profitPercentage.HasValue || !IsValidPercentage(profitPercentage.Value))
            {
                response.ReviewStatus = TariffPricingReviewStatuses.PercentageMissing;
                return response;
            }

            var unitCost = mapping.UnitCostAmount.Value;
            response.ProfitAmount = CalculateProfitAmount(unitCost, profitPercentage.Value);
            response.MinimumTariff = CalculateMinimumTariff(unitCost, profitPercentage.Value);

            if (!proposedPrice.HasValue)
            {
                response.ReviewStatus = TariffPricingReviewStatuses.NotEvaluated;
            }
            else if (proposedPrice.Value < response.MinimumTariff.Value)
            {
                response.IsBelowMinimum = true;
                response.ReviewStatus = TariffPricingReviewStatuses.BelowMinimum;
            }
            else
            {
                response.ReviewStatus = TariffPricingReviewStatuses.Compliant;
            }

            return response;
        }

        /// <summary>
        /// Status review tarif COMPONENT_BASED terhadap Unit Cost terkini (DEC-05): hanya menandai, tidak pernah mengubah harga.
        /// Potret kosong dianggap berubah (tidak dapat dibuktikan sama).
        /// </summary>
        public static string ReviewComponentBased(UnitCostMappingSnapshot mapping, decimal? snapshotUnitCost)
        {
            if (mapping.Status != TariffPricingMappingStatuses.MappedActive || !mapping.UnitCostAmount.HasValue)
                return TariffPricingReviewStatuses.UnitCostUnavailable;

            return snapshotUnitCost.HasValue && snapshotUnitCost.Value == mapping.UnitCostAmount.Value
                ? TariffPricingReviewStatuses.ComponentCurrent
                : TariffPricingReviewStatuses.UnitCostChanged;
        }

        // ---------------------------------------------------------------- validasi (murni)

        /// <summary>
        /// Validasi bentuk persentase yang dikirim klien, tidak peduli status mapping: negatif, lebih dari dua desimal, melebihi
        /// kapasitas kolom, atau diisi pada tarif yang bukan tarif tindakan.
        /// </summary>
        public static TariffPricingViolation? ValidatePercentageInput(decimal? profitPercentage, bool hasProcedure)
        {
            if (!profitPercentage.HasValue)
                return null;

            if (!hasProcedure)
            {
                return new TariffPricingViolation(
                    TariffPricingErrorCodes.ProfitPercentageInvalid,
                    "profitPercentage",
                    "Persentase keuntungan hanya dapat diisi untuk tarif yang terhubung ke tindakan.");
            }

            var value = profitPercentage.Value;

            if (value < 0m)
            {
                return new TariffPricingViolation(
                    TariffPricingErrorCodes.ProfitPercentageInvalid,
                    "profitPercentage",
                    "Persentase keuntungan tidak boleh negatif.");
            }

            if (decimal.Round(value, 2) != value)
            {
                return new TariffPricingViolation(
                    TariffPricingErrorCodes.ProfitPercentageInvalid,
                    "profitPercentage",
                    "Persentase keuntungan paling banyak dua angka di belakang koma.");
            }

            if (value > MaxProfitPercentage)
            {
                return new TariffPricingViolation(
                    TariffPricingErrorCodes.ProfitPercentageInvalid,
                    "profitPercentage",
                    $"Persentase keuntungan terlalu besar (maksimal {FormatPercentage(MaxProfitPercentage)}%).");
            }

            return null;
        }

        /// <summary>
        /// Terapkan aturan harga minimum pada hasil penilaian. Hanya berlaku bila mapping <c>MAPPED_ACTIVE</c>; selain itu
        /// <c>null</c> (harga tarif lama dipakai apa adanya).
        /// </summary>
        public static TariffPricingViolation? ValidatePrice(TariffPricingResponse evaluation)
        {
            if (!evaluation.IsUnitCostMapped)
                return null;

            if (!evaluation.ProfitPercentage.HasValue)
            {
                return new TariffPricingViolation(
                    TariffPricingErrorCodes.ProfitPercentageRequired,
                    "profitPercentage",
                    "Persentase keuntungan wajib diisi karena tindakan ini sudah memiliki Unit Cost aktif.");
            }

            if (!evaluation.MinimumTariff.HasValue || !evaluation.ProposedPrice.HasValue)
                return null;

            if (evaluation.ProposedPrice.Value >= evaluation.MinimumTariff.Value)
                return null;

            return new TariffPricingViolation(
                TariffPricingErrorCodes.PriceBelowMinimum,
                "normalPrice",
                $"Harga normal {FormatRupiah(evaluation.ProposedPrice.Value)} di bawah tarif minimum " +
                $"{FormatRupiah(evaluation.MinimumTariff.Value)} " +
                $"(Unit Cost {FormatRupiah(evaluation.UnitCostAmount ?? 0m)} + keuntungan {FormatPercentage(evaluation.ProfitPercentage.Value)}%).");
        }

        /// <summary>Isi <c>errors</c> respons 400: kode galat, isian yang salah, dan angka pembanding.</summary>
        public static TariffPricingErrorResponse ToErrorResponse(TariffPricingViolation violation, TariffPricingResponse? evaluation)
            => new()
            {
                ErrorCode = violation.Code,
                Field = violation.Field,
                Message = violation.Message,
                ProcedureId = evaluation?.ProcedureId,
                MappingStatus = evaluation?.MappingStatus,
                UnitCostTariffCode = evaluation?.UnitCostTariffCode,
                UnitCostAmount = evaluation?.UnitCostAmount,
                ProfitPercentage = evaluation?.ProfitPercentage,
                MinimumTariff = evaluation?.MinimumTariff,
                ProposedPrice = evaluation?.ProposedPrice
            };

        // ---------------------------------------------------------------- baca (basis data)

        /// <summary>
        /// Nilai satu tarif tindakan terhadap Unit Cost saat ini. Dengan <paramref name="lockMapping"/> baris Tarif UC dikunci
        /// <c>FOR SHARE</c> sampai transaksi pemanggil selesai; panggil hanya di dalam transaksi penyimpanan.
        /// </summary>
        public async Task<TariffPricingResponse> EvaluateAsync(
            Guid procedureId,
            decimal? profitPercentage,
            decimal? proposedPrice,
            bool lockMapping,
            CancellationToken cancellationToken = default)
        {
            var mapping = await GetMappingAsync(procedureId, lockMapping, cancellationToken);
            return BuildEvaluation(procedureId, mapping, profitPercentage, proposedPrice);
        }

        /// <summary>
        /// Pemeriksaan lengkap sebelum menyimpan: bentuk persentase, lalu (bila <paramref name="enforceMinimum"/>) harga minimum.
        /// <paramref name="enforceMinimum"/> <c>false</c> dipakai untuk tarif yang akan berstatus nonaktif: harganya tidak sedang
        /// dipakai, jadi hanya bentuk persentase yang diperiksa.
        /// </summary>
        public async Task<(TariffPricingResponse? Evaluation, TariffPricingViolation? Violation)> CheckAsync(
            Guid? procedureId,
            decimal? profitPercentage,
            decimal proposedPrice,
            bool enforceMinimum,
            bool lockMapping,
            CancellationToken cancellationToken = default)
        {
            var inputViolation = ValidatePercentageInput(profitPercentage, procedureId.HasValue);

            if (!procedureId.HasValue)
                return (null, inputViolation);

            var evaluation = await EvaluateAsync(
                procedureId.Value, profitPercentage, proposedPrice, lockMapping, cancellationToken);

            if (inputViolation != null)
                return (evaluation, inputViolation);

            return (evaluation, enforceMinimum ? ValidatePrice(evaluation) : null);
        }

        /// <summary>Pratinjau baca-saja untuk form: hasil penilaian beserta alasan penolakan bila usulan tidak boleh disimpan.</summary>
        public async Task<TariffPricingResponse> PreviewAsync(
            Guid procedureId,
            decimal? profitPercentage,
            decimal? proposedPrice,
            CancellationToken cancellationToken = default)
        {
            var result = await EvaluateAsync(
                procedureId, profitPercentage, proposedPrice, lockMapping: false, cancellationToken);

            // Tanpa harga usulan, ValidatePrice hanya dapat melaporkan persentase yang wajib diisi (mapping aktif, persentase kosong).
            var violation = ValidatePercentageInput(profitPercentage, hasProcedure: true) ?? ValidatePrice(result);

            result.ViolationCode = violation?.Code;
            result.ViolationMessage = violation?.Message;
            return result;
        }

        /// <summary>Penilaian tarif tersimpan terhadap Unit Cost saat ini (detail tarif); <c>null</c> bila bukan tarif tindakan.</summary>
        public async Task<TariffPricingResponse?> DescribeAsync(MstTariff tariff, CancellationToken cancellationToken = default)
        {
            if (!tariff.ProcedureId.HasValue)
                return null;

            if (tariff.PricingMode == MstTariffPricingModes.ComponentBased)
            {
                // Aturan markup tidak berlaku: harga berasal dari komponen. Hanya status review terhadap Unit Cost terkini.
                var componentMapping = await GetMappingAsync(tariff.ProcedureId.Value, false, cancellationToken);
                var component = BuildEvaluation(tariff.ProcedureId.Value, componentMapping, null, tariff.NormalPrice);
                component.PricingSource = TariffPricingSources.ComponentBased;
                component.ProfitPercentage = null;
                component.ProfitAmount = null;
                component.MinimumTariff = null;
                component.IsBelowMinimum = false;
                component.ViolationCode = null;
                component.ViolationMessage = null;
                component.ReviewStatus = ReviewComponentBased(componentMapping, tariff.UnitCostSnapshotAmount);
                return component;
            }

            var result = await EvaluateAsync(
                tariff.ProcedureId.Value, tariff.ProfitPercentage, tariff.NormalPrice, lockMapping: false, cancellationToken);

            var violation = ValidatePrice(result);
            result.ViolationCode = violation?.Code;
            result.ViolationMessage = violation?.Message;
            return result;
        }

        /// <summary>
        /// Isi penanda ringan pada baris daftar dengan SATU kueri untuk seluruh halaman (bukan per baris). Hanya menyentuh
        /// baris yang punya tindakan; baris lain tidak diubah.
        /// </summary>
        public async Task ApplyListIndicatorsAsync(
            IReadOnlyCollection<TariffResponse> items,
            CancellationToken cancellationToken = default)
        {
            var procedureIds = items
                .Where(x => x.ProcedureId.HasValue)
                .Select(x => x.ProcedureId!.Value)
                .Distinct()
                .ToList();

            if (procedureIds.Count == 0)
                return;

            var mappings = await GetMappingsAsync(procedureIds, cancellationToken);

            foreach (var item in items.Where(x => x.ProcedureId.HasValue))
            {
                var procedureId = item.ProcedureId!.Value;
                var mapping = mappings.TryGetValue(procedureId, out var found) ? found : NotMapped(false);

                if (item.PricingMode == MstTariffPricingModes.ComponentBased)
                {
                    item.UnitCostMappingStatus = mapping.Status;
                    item.UnitCostAmount = mapping.Status == TariffPricingMappingStatuses.MappedActive ? mapping.UnitCostAmount : null;
                    item.MinimumTariff = null;
                    item.PricingReviewStatus = ReviewComponentBased(mapping, item.UnitCostSnapshotAmount);
                    continue;
                }

                var evaluation = BuildEvaluation(procedureId, mapping, item.ProfitPercentage, item.NormalPrice);

                item.UnitCostMappingStatus = evaluation.MappingStatus;
                item.UnitCostAmount = evaluation.UnitCostAmount;
                item.MinimumTariff = evaluation.MinimumTariff;
                item.PricingReviewStatus = evaluation.ReviewStatus;
            }

            foreach (var item in items.Where(x => !x.ProcedureId.HasValue))
                item.PricingReviewStatus = TariffPricingReviewStatuses.NotApplicable;
        }

        // ---------------------------------------------------------------- mapping Unit Cost

        private sealed record MappingRow(Guid Id, string Code, decimal Amount, bool IsActive);

        /// <summary>
        /// Potret mapping Unit Cost satu tindakan, dengan klasifikasi status yang sama dengan penilaian markup. Dengan
        /// <paramref name="lockMapping"/> baris dikunci <c>FOR SHARE</c> (hanya di dalam transaksi pemanggil).
        /// </summary>
        public Task<UnitCostMappingSnapshot> GetUnitCostMappingAsync(
            Guid procedureId, bool lockMapping, CancellationToken cancellationToken = default)
            => GetMappingAsync(procedureId, lockMapping, cancellationToken);

        private async Task<UnitCostMappingSnapshot> GetMappingAsync(
            Guid procedureId,
            bool lockMapping,
            CancellationToken cancellationToken)
        {
            List<MappingRow> rows;

            if (lockMapping)
            {
                // Kunci baris berbagi: UPDATE Tarif UC oleh pengguna lain menunggu transaksi tarif ini selesai.
                rows = await _dbContext.Set<MstUnitCostTariff>()
                    .FromSqlInterpolated(
                        $"SELECT * FROM public.\"MstUnitCostTariff\" WHERE \"ProcedureId\" = {procedureId} AND \"IsDelete\" = false AND \"IsCancel\" = false FOR SHARE")
                    .AsNoTracking()
                    .Select(x => new MappingRow(x.Id, x.UnitCostTariffCode, x.UnitCostAmount, x.IsActive))
                    .ToListAsync(cancellationToken);
            }
            else
            {
                rows = await _dbContext.Set<MstUnitCostTariff>()
                    .AsNoTracking()
                    .Where(x => x.ProcedureId == procedureId && !x.IsDelete && !x.IsCancel)
                    .Select(x => new MappingRow(x.Id, x.UnitCostTariffCode, x.UnitCostAmount, x.IsActive))
                    .ToListAsync(cancellationToken);
            }

            if (rows.Count == 0)
            {
                var hadDeletedMapping = await _dbContext.Set<MstUnitCostTariff>()
                    .AsNoTracking()
                    .AnyAsync(x => x.ProcedureId == procedureId && (x.IsDelete || x.IsCancel), cancellationToken);

                return NotMapped(hadDeletedMapping);
            }

            return Classify(rows);
        }

        private async Task<IReadOnlyDictionary<Guid, UnitCostMappingSnapshot>> GetMappingsAsync(
            IReadOnlyCollection<Guid> procedureIds,
            CancellationToken cancellationToken)
        {
            var rows = await _dbContext.Set<MstUnitCostTariff>()
                .AsNoTracking()
                .Where(x => procedureIds.Contains(x.ProcedureId) && !x.IsDelete && !x.IsCancel)
                .Select(x => new { x.ProcedureId, x.Id, x.UnitCostTariffCode, x.UnitCostAmount, x.IsActive })
                .ToListAsync(cancellationToken);

            return rows
                .GroupBy(x => x.ProcedureId)
                .ToDictionary(
                    g => g.Key,
                    g => Classify(g
                        .Select(x => new MappingRow(x.Id, x.UnitCostTariffCode, x.UnitCostAmount, x.IsActive))
                        .ToList()));
        }

        private static UnitCostMappingSnapshot Classify(IReadOnlyList<MappingRow> rows)
        {
            if (rows.Count > 1)
            {
                return new UnitCostMappingSnapshot(
                    TariffPricingMappingStatuses.MappingInvalid, DuplicateMappingMessage, null, null);
            }

            var row = rows[0];

            if (!row.IsActive)
            {
                return new UnitCostMappingSnapshot(
                    TariffPricingMappingStatuses.MappedInactive, InactiveMappingMessage, row.Code, null);
            }

            if (row.Amount <= 0m)
            {
                return new UnitCostMappingSnapshot(
                    TariffPricingMappingStatuses.MappingInvalid, InvalidAmountMessage, row.Code, null);
            }

            return new UnitCostMappingSnapshot(
                TariffPricingMappingStatuses.MappedActive, MappedMessage, row.Code, row.Amount);
        }

        private static UnitCostMappingSnapshot NotMapped(bool hadDeletedMapping)
            => new(
                TariffPricingMappingStatuses.NotMapped,
                hadDeletedMapping ? DeletedMappingMessage : NotMappedMessage,
                null,
                null);

        // ---------------------------------------------------------------- format pesan

        /// <summary>"Rp 125.000" / "Rp 125.000,50": titik ribuan dan koma desimal gaya Indonesia, tanpa bergantung pada budaya server.</summary>
        private static string FormatRupiah(decimal value)
        {
            var hasFraction = decimal.Truncate(value) != value;
            var text = value.ToString(hasFraction ? "N2" : "N0", CultureInfo.InvariantCulture);
            return "Rp " + SwapSeparators(text);
        }

        private static string FormatPercentage(decimal value)
            => SwapSeparators(value.ToString("0.##", CultureInfo.InvariantCulture));

        private static string SwapSeparators(string text)
        {
            var chars = text.ToCharArray();
            for (var i = 0; i < chars.Length; i++)
            {
                chars[i] = chars[i] switch
                {
                    ',' => '.',
                    '.' => ',',
                    var other => other
                };
            }

            return new string(chars);
        }
    }
}
