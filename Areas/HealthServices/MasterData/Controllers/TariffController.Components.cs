using Microsoft.AspNetCore.Mvc;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Enums;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Services;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Constants;
using QuilvianSystemBackend.Responses;

namespace QuilvianSystemBackend.Areas.HealthServices.MasterData.Controllers
{
    /// <summary>
    /// Harga tarif berbasis komponen (FIN-01 BACKEND, TAR-BE-01..09). Bagian <c>partial</c> agar mewarisi atribut akses
    /// "Tariff" dan rute induk; seluruh aturan ada di <see cref="TariffComponentPricingService"/> (controller tipis).
    /// Layanan diambil lewat <c>[FromServices]</c> sehingga konstruktor controller tidak berubah.
    /// </summary>
    public partial class TariffController
    {
        /// <summary>Pratinjau baca-saja: Unit Cost tindakan + komponen usulan → rincian dan harga hasil hitung backend. Tidak menyimpan apa pun.</summary>
        [HttpPost("component-pricing/preview")]
        [ProducesResponseType(typeof(ApiResponse<TariffComponentBreakdownResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [AccessAction("Read", "Read Tariff Component Pricing", Description = "Melihat pratinjau dan komponen harga tarif", AccessType = AccessTypes.Read, SortOrder = 30)]
        [AccessPermission("Tariff", "Read")]
        public async Task<IActionResult> PreviewTariffComponents(
            [FromBody] TariffComponentPreviewRequest request,
            [FromServices] TariffComponentPricingService componentService,
            CancellationToken cancellationToken)
        {
            if (!request.ProcedureId.HasValue || request.ProcedureId.Value == Guid.Empty)
            {
                return BadRequest(ApiResponse<object>.Fail(
                    StatusCodes.Status400BadRequest, "Tindakan wajib dipilih."));
            }

            var result = await componentService.PreviewAsync(request.ProcedureId.Value, request.Components, cancellationToken);
            return Ok(ApiResponse<TariffComponentBreakdownResponse>.Ok(result, "Pratinjau harga komponen berhasil dihitung."));
        }

        /// <summary>Komponen tersimpan satu tarif beserta status review terhadap Unit Cost terkini dan token versi.</summary>
        [HttpGet("{id:guid}/components")]
        [ProducesResponseType(typeof(ApiResponse<TariffComponentDetailResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [AccessAction("Read", "Read Tariff Component Pricing", Description = "Melihat pratinjau dan komponen harga tarif", AccessType = AccessTypes.Read, SortOrder = 30)]
        [AccessPermission("Tariff", "Read")]
        public async Task<IActionResult> GetTariffComponents(
            Guid id,
            [FromServices] TariffComponentPricingService componentService,
            CancellationToken cancellationToken)
        {
            var result = await componentService.GetAsync(id, cancellationToken);
            if (result == null)
                return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, "Tariff tidak ditemukan."));

            return Ok(ApiResponse<TariffComponentDetailResponse>.Ok(result, "Komponen harga tarif berhasil diambil."));
        }

        /// <summary>Simpan seluruh komponen tarif dan jadikan tarif <c>COMPONENT_BASED</c>; harga normal ditetapkan backend.</summary>
        [HttpPut("{id:guid}/components")]
        [ProducesResponseType(typeof(ApiResponse<TariffComponentDetailResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [AccessAction("Update", "Update Tariff Component Pricing", Description = "Mengubah komponen harga tarif", AccessType = AccessTypes.Update, SortOrder = 31)]
        [AccessPermission("Tariff", "Update")]
        public Task<IActionResult> SaveTariffComponents(
            Guid id,
            [FromBody] SaveTariffComponentsRequest request,
            [FromServices] TariffComponentPricingService componentService,
            CancellationToken cancellationToken)
            => RunComponentAsync(
                "Tariff.SaveTariffComponents",
                id,
                async () => await componentService.SaveAsync(id, request, GetCurrentUserId(), cancellationToken),
                "Komponen harga tarif berhasil disimpan.");

        /// <summary>Kembalikan tarif ke <c>LEGACY_PRICE</c>: komponen dihapus-lunak, harga normal tersimpan dipertahankan.</summary>
        [HttpDelete("{id:guid}/components")]
        [ProducesResponseType(typeof(ApiResponse<TariffComponentDetailResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [AccessAction("Update", "Update Tariff Component Pricing", Description = "Mengubah komponen harga tarif", AccessType = AccessTypes.Update, SortOrder = 31)]
        [AccessPermission("Tariff", "Update")]
        public Task<IActionResult> RevertTariffComponents(
            Guid id,
            [FromQuery] string? expectedRowVersion,
            [FromServices] TariffComponentPricingService componentService,
            CancellationToken cancellationToken)
            => RunComponentAsync(
                "Tariff.RevertTariffComponents",
                id,
                async () => await componentService.RevertToLegacyAsync(id, expectedRowVersion, GetCurrentUserId(), cancellationToken),
                "Tarif dikembalikan ke harga manual (legacy); harga normal tersimpan tidak berubah.");

        /// <summary>
        /// Buat tarif pengganti dari tarif berbasis komponen: tarif lama ditutup di tanggal mulai tarif baru (akhir eksklusif),
        /// komponen disalin, harga dihitung ulang backend dari Unit Cost terkini. Satu transaksi.
        /// </summary>
        [HttpPost("{id:guid}/components/successor")]
        [ProducesResponseType(typeof(ApiResponse<TariffSuccessorResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [AccessAction("Update", "Update Tariff Component Pricing", Description = "Mengubah komponen harga tarif", AccessType = AccessTypes.Update, SortOrder = 31)]
        [AccessPermission("Tariff", "Update")]
        public async Task<IActionResult> CreateTariffSuccessor(
            Guid id,
            [FromBody] CreateTariffSuccessorRequest request,
            [FromServices] TariffComponentPricingService componentService,
            CancellationToken cancellationToken)
        {
            const string action = "Tariff.CreateTariffSuccessor";

            try
            {
                var result = await componentService.CreateSuccessorAsync(
                    id, request, GetCurrentUserId(), GenerateTariffCodeAsync, cancellationToken);

                await _loggerService.InfoAsync(
                    LogCategory,
                    action,
                    "Tarif pengganti berbasis komponen berhasil dibuat.",
                    new
                    {
                        EntityId = id,
                        result.NewTariffId,
                        result.NewTariffCode,
                        result.PreviousEffectiveEndDate,
                        result.NewTariff.NormalPrice,
                        result.NewTariff.UnitCostSnapshotAmount
                    });

                return Ok(ApiResponse<TariffSuccessorResponse>.Ok(result, "Tarif pengganti berhasil dibuat."));
            }
            catch (TariffComponentException exception)
            {
                return await ComponentRejectedAsync(action, id, exception);
            }
        }

        private async Task<IActionResult> RunComponentAsync(
            string action, Guid tariffId, Func<Task<TariffComponentDetailResponse>> run, string successMessage)
        {
            try
            {
                var result = await run();

                await _loggerService.InfoAsync(
                    LogCategory,
                    action,
                    successMessage,
                    new
                    {
                        EntityId = tariffId,
                        result.PricingMode,
                        result.NormalPrice,
                        result.UnitCostSnapshotAmount,
                        ComponentCount = result.Components.Count
                    });

                return Ok(ApiResponse<TariffComponentDetailResponse>.Ok(result, successMessage));
            }
            catch (TariffComponentException exception)
            {
                return await ComponentRejectedAsync(action, tariffId, exception);
            }
        }

        private async Task<IActionResult> ComponentRejectedAsync(string action, Guid tariffId, TariffComponentException exception)
        {
            var error = new { ErrorCode = exception.Code, Field = exception.Field, exception.Message };

            await _loggerService.WarningAsync(
                LogCategory, action, "Perubahan komponen harga tarif ditolak.", new { EntityId = tariffId, error });

            return StatusCode(
                exception.StatusCode,
                ApiResponse<object>.Fail(exception.StatusCode, exception.Message, error));
        }

        /// <summary>
        /// Tarif <c>COMPONENT_BASED</c> diubah lewat PUT tarif biasa: harga, tindakan, dan persentase terkunci (harga hanya dari
        /// komponen), dan tarif tidak boleh menjadi paket/operasi/kamar/obat. Mengembalikan <c>null</c> bila lolos.
        /// </summary>
        private static TariffComponentException? ValidateComponentBasedEdit(
            MstTariff entity, UpdateTariffRequest request, Guid? requestedProcedureId, Guid? requestedDrugId)
        {
            if (request.NormalPrice != entity.NormalPrice)
            {
                return new TariffComponentException(
                    TariffComponentErrorCodes.PriceLocked,
                    "Harga tarif berbasis komponen ditetapkan backend dari Unit Cost dan komponen. Ubah komponen lewat pengaturan komponen harga.",
                    400, "normalPrice");
            }

            if (requestedProcedureId != entity.ProcedureId)
            {
                return new TariffComponentException(
                    TariffComponentErrorCodes.PriceLocked,
                    "Tindakan tarif berbasis komponen tidak dapat diganti. Buat tarif baru untuk tindakan lain.",
                    400, "procedureId");
            }

            if (request.ProfitPercentage.HasValue)
            {
                return new TariffComponentException(
                    TariffComponentErrorCodes.Invalid,
                    "Persentase keuntungan tidak berlaku pada tarif berbasis komponen.",
                    400, "profitPercentage");
            }

            if (requestedDrugId.HasValue
                || request.IsPackageTariff
                || request.IsSurgeryRelated
                || request.IsRoomCharge
                || (request.SurgeryComponentType.HasValue
                    && request.SurgeryComponentType.Value != MstSurgeryComponentType.None))
            {
                return new TariffComponentException(
                    TariffComponentErrorCodes.NotEligible,
                    "Tarif berbasis komponen tidak dapat menjadi tarif obat, paket, operasi, atau kamar.",
                    400);
            }

            return null;
        }
    }
}
