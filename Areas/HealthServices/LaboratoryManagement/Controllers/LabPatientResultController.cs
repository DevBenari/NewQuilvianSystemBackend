using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Services;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Constants;
using QuilvianSystemBackend.Responses;

namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Controllers
{
    /// <summary>
    /// Dokumen hasil Laboratorium untuk pasien — <c>LAB-API-v1</c> <c>r51</c> bagian 46.2,
    /// <c>LAB-PERM-v1</c> revision 19 bagian 21.3.
    ///
    /// <para>
    /// <b>BE-LAB-105:</b> <i>Preview</i>. <b>BE-LAB-106:</b> ringkasan dan berkas versi (cetak/unduh).
    /// <b>BE-LAB-41:</b> persiapan WhatsApp, salinan bersandi, catat kirim (<c>LabPatientResult : Send</c>).
    /// <b>BE-LAB-107:</b> persetujuan kedua penyerahan hasil sensitif (<c>LabPatientResult : Approve</c>).
    /// </para>
    ///
    /// <para>
    /// Ringkasan dan <i>Preview</i> memakai hak baca hasil (<c>LabExamination : Read</c>,
    /// <c>LAB-DEC-286</c>, <c>287</c>). Berkas versi memakai <c>LabPatientResult : Print</c> — satu aksi
    /// untuk cetak dan unduh (34.10 no. 5). Izin ditegakkan lebih dulu (<c>403</c>); gerbang sesudahnya
    /// (<c>409</c>) dan tidak pernah menggantikan izin.
    /// </para>
    /// </summary>
    [ApiController]
    [Authorize]
    [Route("api/v1/health-services/laboratory-management/lab-patient-results")]
    [AccessController(
        moduleCode: "HEALTH_SERVICE_LABORATORY_MANAGEMENT",
        moduleName: "Health Service Laboratory Management",
        displayName: "Lab Patient Result",
        AreaName = "HealthServices",
        ControllerName = "LabPatientResult",
        Description = "Dokumen hasil laboratorium untuk pasien: preview, cetak, kirim, dan persetujuan",
        SortOrder = 28
    )]
    [Tags("Health Services / Laboratory Management / Lab Patient Result")]
    public class LabPatientResultController : ControllerBase
    {
        private readonly LabPatientResultDocumentService _service;

        public LabPatientResultController(LabPatientResultDocumentService service)
        {
            _service = service;
        }

        [HttpGet("by-order/{labOrderId:guid}")]
        [ProducesResponseType(typeof(ApiResponse<LabPatientResultSummaryResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [AccessAction("Read", "Read Lab Patient Result Summary", Description = "Melihat versi dokumen hasil pasien, gerbang penyerahan, dan riwayat kirim", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("LabExamination", "Read")]
        public Task<IActionResult> GetSummary(Guid labOrderId, CancellationToken cancellationToken = default) =>
            ExecuteAsync(async () => Ok(ApiResponse<LabPatientResultSummaryResponse>.Ok(
                await _service.GetSummaryAsync(labOrderId, cancellationToken),
                "Ringkasan dokumen hasil berhasil diambil.")));

        [HttpGet("by-order/{labOrderId:guid}/preview")]
        [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK, "application/pdf")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [AccessAction("Read", "Preview Lab Patient Result", Description = "Membuka preview PDF hasil untuk pasien bertanda air belum final", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("LabExamination", "Read")]
        public Task<IActionResult> GetPreview(Guid labOrderId, CancellationToken cancellationToken = default) =>
            ExecuteAsync(async () => Pdf(await _service.GetPreviewAsync(labOrderId, cancellationToken)));

        [HttpGet("by-order/{labOrderId:guid}/versions/{versionNumber:int}/file")]
        [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK, "application/pdf")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
        [AccessAction("Print", "Print Lab Patient Result", Description = "Mencetak atau mengunduh PDF hasil laboratorium untuk pasien", AccessType = AccessTypes.Read, SortOrder = 2)]
        [AccessPermission("LabPatientResult", "Print")]
        public Task<IActionResult> GetVersionFile(
            Guid labOrderId,
            int versionNumber,
            [FromQuery] string? purpose,
            CancellationToken cancellationToken = default) =>
            ExecuteAsync(async () => Pdf(await _service.GetVersionFileAsync(labOrderId, versionNumber, purpose, cancellationToken)));

        [HttpGet("by-order/{labOrderId:guid}/whatsapp-preparation")]
        [ProducesResponseType(typeof(ApiResponse<LabPatientResultWhatsAppPreparationResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [AccessAction("Send", "Send Lab Result to Patient", Description = "Mengirim hasil laboratorium ke pasien lewat WhatsApp manual dan mencatat hasilnya", AccessType = AccessTypes.Create, SortOrder = 3)]
        [AccessPermission("LabPatientResult", "Send")]
        public Task<IActionResult> GetWhatsAppPreparation(Guid labOrderId, CancellationToken cancellationToken = default) =>
            ExecuteAsync(async () => Ok(ApiResponse<LabPatientResultWhatsAppPreparationResponse>.Ok(
                await _service.GetWhatsAppPreparationAsync(labOrderId, cancellationToken),
                "Persiapan kirim WhatsApp berhasil diambil.")));

        [HttpGet("by-order/{labOrderId:guid}/versions/{versionNumber:int}/whatsapp-file")]
        [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK, "application/pdf")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [AccessAction("Send", "Send Lab Result to Patient", Description = "Mengirim hasil laboratorium ke pasien lewat WhatsApp manual dan mencatat hasilnya", AccessType = AccessTypes.Create, SortOrder = 3)]
        [AccessPermission("LabPatientResult", "Send")]
        public Task<IActionResult> GetWhatsAppFile(
            Guid labOrderId,
            int versionNumber,
            CancellationToken cancellationToken = default) =>
            ExecuteAsync(async () => Pdf(await _service.GetWhatsAppFileAsync(labOrderId, versionNumber, cancellationToken)));

        [HttpPost("by-order/{labOrderId:guid}/deliveries")]
        [ProducesResponseType(typeof(ApiResponse<LabPatientResultDeliveryResponse>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<LabPatientResultDeliveryResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
        [AccessAction("Send", "Send Lab Result to Patient", Description = "Mengirim hasil laboratorium ke pasien lewat WhatsApp manual dan mencatat hasilnya", AccessType = AccessTypes.Create, SortOrder = 3)]
        [AccessPermission("LabPatientResult", "Send")]
        public Task<IActionResult> RecordDelivery(
            Guid labOrderId,
            [FromBody] RecordLabPatientResultDeliveryRequest request,
            CancellationToken cancellationToken = default) =>
            ExecuteAsync(async () =>
            {
                var result = await _service.RecordDeliveryAsync(labOrderId, request, cancellationToken);

                // VAL-172 — kiriman ulang dengan id dan isi sama: 200 berisi catatan lama.
                return result.Created
                    ? StatusCode(StatusCodes.Status201Created, ApiResponse<LabPatientResultDeliveryResponse>.Ok(
                        result.Delivery, "Pengiriman hasil berhasil dicatat."))
                    : Ok(ApiResponse<LabPatientResultDeliveryResponse>.Ok(
                        result.Delivery, "Pengiriman hasil ini sudah tercatat."));
            });

        [HttpPost("by-order/{labOrderId:guid}/versions/{versionNumber:int}/approvals")]
        [ProducesResponseType(typeof(ApiResponse<LabPatientResultApprovalResponse>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
        [AccessAction("Approve", "Approve Lab Result Delivery", Description = "Menyetujui penyerahan hasil pemeriksaan sensitif kepada pasien", AccessType = AccessTypes.Update, SortOrder = 4)]
        [AccessPermission("LabPatientResult", "Approve")]
        public Task<IActionResult> DecideApproval(
            Guid labOrderId,
            int versionNumber,
            [FromBody] DecideLabPatientResultApprovalRequest request,
            CancellationToken cancellationToken = default) =>
            ExecuteAsync(async () => StatusCode(StatusCodes.Status201Created, ApiResponse<LabPatientResultApprovalResponse>.Ok(
                await _service.DecideApprovalAsync(labOrderId, versionNumber, request, cancellationToken),
                "Keputusan persetujuan berhasil dicatat.")));

        private IActionResult Pdf(LabPatientResultFile file)
        {
            // Isi hasil pasien — tidak boleh tersimpan di cache peramban maupun perantara (34.11).
            Response.Headers["Cache-Control"] = "no-store";
            Response.Headers["X-Content-Type-Options"] = "nosniff";
            Response.Headers["Content-Disposition"] =
                new System.Net.Mime.ContentDisposition { Inline = file.Inline, FileName = file.FileName }.ToString();

            return File(file.Content, "application/pdf");
        }

        private async Task<IActionResult> ExecuteAsync(Func<Task<IActionResult>> action)
        {
            try
            {
                return await action();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, ex.Message));
            }
            catch (LabPatientResultConflictException ex)
            {
                return Conflict(ApiResponse<object>.Fail(
                    StatusCodes.Status409Conflict, ex.Message, new { code = ex.Code }));
            }
            catch (LabPatientResultValidationException ex)
            {
                return UnprocessableEntity(ApiResponse<object>.Fail(
                    StatusCodes.Status422UnprocessableEntity, ex.Message));
            }
        }
    }
}
