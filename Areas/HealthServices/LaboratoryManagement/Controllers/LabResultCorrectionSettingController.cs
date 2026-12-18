using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Enums;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Services;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Constants;
using QuilvianSystemBackend.Responses;

namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Controllers
{
    // BE-LAB-124 — LAB-API-v1 r55 bagian 50.5, LAB-PERM-v1 rev 23 bagian 25. Aktivasi koreksi ganti
    // nilai per disiplin (S6-1). Izin tersendiri, tidak ikut LabPatientDeliverySetting (seeder
    // BE-LAB-122 menyalinnya dari pemegang izin itu). 409 = keadaan tidak berubah (VAL-219, membawa
    // code); 422 = isian (VAL-219).
    [ApiController]
    [Authorize]
    [Route("api/v1/health-services/laboratory-management/lab-result-correction-settings")]
    [AccessController(
        moduleCode: "HEALTH_SERVICE_LABORATORY_MANAGEMENT",
        moduleName: "Health Service Laboratory Management",
        displayName: "Lab Result Correction Setting",
        AreaName = "HealthServices",
        ControllerName = "LabResultCorrectionSetting",
        Description = "Aktivasi koreksi hasil sesudah rilis per disiplin",
        SortOrder = 32
    )]
    [Tags("Health Services / Laboratory Management / Lab Result Correction Setting")]
    public class LabResultCorrectionSettingController : ControllerBase
    {
        private readonly LabResultCorrectionSettingService _service;

        public LabResultCorrectionSettingController(LabResultCorrectionSettingService service)
        {
            _service = service;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<LabResultCorrectionSettingResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
        [AccessAction("Read", "Read Lab Result Correction Setting", Description = "Melihat aktivasi koreksi hasil per disiplin", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("LabResultCorrectionSetting", "Read")]
        public async Task<IActionResult> Get(CancellationToken cancellationToken = default)
        {
            var result = await _service.GetAsync(cancellationToken);

            return Ok(ApiResponse<LabResultCorrectionSettingResponse>.Ok(
                result, "Setelan koreksi hasil berhasil diambil."));
        }

        [HttpPut("{discipline}/activation")]
        [ProducesResponseType(typeof(ApiResponse<LabResultCorrectionSettingResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
        [AccessAction("Update", "Change Lab Result Correction Activation", Description = "Mengaktifkan atau menonaktifkan koreksi hasil per disiplin", AccessType = AccessTypes.Update, SortOrder = 2)]
        [AccessPermission("LabResultCorrectionSetting", "Update")]
        public Task<IActionResult> ChangeActivation(
            LabDiscipline discipline,
            [FromBody] ChangeLabResultCorrectionActivationRequest request,
            CancellationToken cancellationToken = default) =>
            ExecuteAsync(
                discipline,
                async () => Ok(ApiResponse<LabResultCorrectionSettingResponse>.Ok(
                    await _service.ChangeAsync(discipline, request, cancellationToken),
                    "Aktivasi koreksi hasil berhasil diubah.")));

        [HttpGet("{discipline}/activation-history")]
        [ProducesResponseType(typeof(ApiResponse<List<LabResultCorrectionActivationHistoryItem>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
        [AccessAction("Read", "Read Lab Result Correction Activation History", Description = "Melihat riwayat aktivasi koreksi hasil satu disiplin", AccessType = AccessTypes.Read, SortOrder = 3)]
        [AccessPermission("LabResultCorrectionSetting", "Read")]
        public Task<IActionResult> GetActivationHistory(
            LabDiscipline discipline,
            CancellationToken cancellationToken = default) =>
            ExecuteAsync(
                discipline,
                async () => Ok(ApiResponse<List<LabResultCorrectionActivationHistoryItem>>.Ok(
                    await _service.GetActivationHistoryAsync(discipline, cancellationToken),
                    "Riwayat aktivasi koreksi berhasil diambil.")));

        private async Task<IActionResult> ExecuteAsync(LabDiscipline discipline, Func<Task<IActionResult>> action)
        {
            if (!Enum.IsDefined(discipline))
            {
                return BadRequest(ApiResponse<object>.Fail(
                    StatusCodes.Status400BadRequest, "Disiplin itu tidak dikenal."));
            }

            try
            {
                return await action();
            }
            catch (LabResultCorrectionConflictException ex)
            {
                return Conflict(ApiResponse<object>.Fail(
                    StatusCodes.Status409Conflict, ex.Message, new { code = ex.Code }));
            }
            catch (LabResultCorrectionValidationException ex)
            {
                return UnprocessableEntity(ApiResponse<object>.Fail(
                    StatusCodes.Status422UnprocessableEntity, ex.Message));
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(ApiResponse<object>.Fail(StatusCodes.Status401Unauthorized, ex.Message));
            }
        }
    }
}
