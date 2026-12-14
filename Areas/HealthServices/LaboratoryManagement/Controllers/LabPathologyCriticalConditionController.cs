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
    /// Daftar kondisi kritis Patologi Anatomi (<c>LAB-API-v1</c> <c>r53</c> 48.5, <c>LAB-DEC-335</c>,
    /// <c>DR-LAB-003</c>).
    ///
    /// Isinya diajukan Sp.PA penanggung jawab dan baru dapat dipilih pada laporan PA sesudah disetujui
    /// pemegang <c>LabCriticalBound : Approve</c> yang bukan pengusulnya — penyetuju yang sama dengan
    /// batas kritis PK, tanpa aksi penyetuju baru.
    /// </summary>
    [ApiController]
    [Authorize]
    [Route("api/v1/health-services/laboratory-management/lab-pathology-critical-conditions")]
    [AccessController(
        moduleCode: "HEALTH_SERVICE_LABORATORY_MANAGEMENT",
        moduleName: "Health Service Laboratory Management",
        displayName: "Lab Pathology Critical Condition",
        AreaName = "HealthServices",
        ControllerName = "LabPathologyCriticalCondition",
        Description = "Daftar kondisi kritis Patologi Anatomi berpengajuan",
        SortOrder = 30
    )]
    [Tags("Health Services / Laboratory Management / Lab Pathology Critical Condition")]
    public class LabPathologyCriticalConditionController : ControllerBase
    {
        private readonly LabPathologyCriticalConditionService _service;

        public LabPathologyCriticalConditionController(LabPathologyCriticalConditionService service)
        {
            _service = service;
        }

        // Bentuk layar: status pengajuan, jenis perubahan, batas panjang isian. Tidak menyentuh database.
        [HttpGet("filters/metadata")]
        [ProducesResponseType(typeof(ApiResponse<LabPathologyCriticalConditionFilterMetadataResponse>), StatusCodes.Status200OK)]
        [AccessAction("Read", "Read Lab Pathology Critical Condition", Description = "Melihat pilihan penyaring kondisi kritis PA", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("LabPathologyCriticalCondition", "Read")]
        public IActionResult GetFilterMetadata()
        {
            var result = LabPathologyCriticalConditionService.GetFilterMetadata();

            return Ok(ApiResponse<LabPathologyCriticalConditionFilterMetadataResponse>.Ok(
                result, "Metadata penyaring kondisi kritis PA berhasil diambil."));
        }

        // Jumlah kondisi berlaku, terjadwal, dan pengajuan terbuka.
        [HttpGet("summary")]
        [ProducesResponseType(typeof(ApiResponse<LabPathologyCriticalConditionSummaryResponse>), StatusCodes.Status200OK)]
        [AccessAction("Read", "Read Lab Pathology Critical Condition", Description = "Melihat rekap kondisi kritis PA", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("LabPathologyCriticalCondition", "Read")]
        public async Task<IActionResult> GetSummary(CancellationToken cancellationToken = default)
        {
            var result = await _service.GetSummaryAsync(cancellationToken);

            return Ok(ApiResponse<LabPathologyCriticalConditionSummaryResponse>.Ok(
                result, "Rekap kondisi kritis PA berhasil diambil."));
        }

        // Kondisi yang berlaku sekarang, untuk formulir laporan PA. Dijaga hak baca pemeriksaan supaya
        // penulis laporan tidak perlu hak mengelola daftar kondisi.
        [HttpGet("options")]
        [ProducesResponseType(typeof(ApiResponse<List<LabPathologyCriticalConditionOptionResponse>>), StatusCodes.Status200OK)]
        [AccessAction("Read", "Read Lab Examination", Description = "Melihat kondisi kritis PA yang dapat dipilih pada laporan", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("LabExamination", "Read")]
        public async Task<IActionResult> GetOptions(CancellationToken cancellationToken = default)
        {
            var result = await _service.GetOptionsAsync(cancellationToken);

            return Ok(ApiResponse<List<LabPathologyCriticalConditionOptionResponse>>.Ok(
                result, "Pilihan kondisi kritis PA berhasil diambil."));
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<LabPathologyCriticalConditionResponse>>), StatusCodes.Status200OK)]
        [AccessAction("Read", "Read Lab Pathology Critical Condition", Description = "Melihat daftar kondisi kritis PA", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("LabPathologyCriticalCondition", "Read")]
        public async Task<IActionResult> GetList(
            [FromQuery] LabPathologyCriticalConditionPagedQuery query,
            CancellationToken cancellationToken = default)
        {
            var result = await _service.GetListAsync(query, cancellationToken);

            return Ok(ApiResponse<PagedResult<LabPathologyCriticalConditionResponse>>.Ok(
                result, "Daftar kondisi kritis PA berhasil diambil."));
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<LabPathologyCriticalConditionResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [AccessAction("Read", "Read Lab Pathology Critical Condition", Description = "Melihat satu kondisi kritis PA", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("LabPathologyCriticalCondition", "Read")]
        public Task<IActionResult> GetById(
            Guid id,
            CancellationToken cancellationToken = default) =>
            ExecuteAsync(
                () => _service.GetByIdAsync(id, cancellationToken),
                "Kondisi kritis PA berhasil diambil.");

        // Mengajukan kondisi baru (Add). Belum dapat dipilih sampai disetujui dan berlaku.
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<LabPathologyCriticalConditionResponse>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
        [AccessAction("Create", "Create Lab Pathology Critical Condition", Description = "Mengajukan kondisi kritis PA baru", AccessType = AccessTypes.Create, SortOrder = 2)]
        [AccessPermission("LabPathologyCriticalCondition", "Create")]
        public Task<IActionResult> Create(
            [FromBody] ProposeLabPathologyCriticalConditionRequest request,
            CancellationToken cancellationToken = default) =>
            ExecuteAsync(
                () => _service.CreateAsync(request, cancellationToken),
                "Pengajuan kondisi kritis PA berhasil dibuat.",
                StatusCodes.Status201Created);

        // Mengajukan penggantian kondisi berlaku (Replace). Kondisi lama tetap dapat dipilih sampai
        // penggantinya disetujui dan berlaku.
        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<LabPathologyCriticalConditionResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
        [AccessAction("Update", "Update Lab Pathology Critical Condition", Description = "Mengajukan penggantian kondisi kritis PA", AccessType = AccessTypes.Update, SortOrder = 3)]
        [AccessPermission("LabPathologyCriticalCondition", "Update")]
        public Task<IActionResult> Update(
            Guid id,
            [FromBody] ProposeLabPathologyCriticalConditionRequest request,
            CancellationToken cancellationToken = default) =>
            ExecuteAsync(
                () => _service.UpdateAsync(id, request, cancellationToken),
                "Pengajuan penggantian kondisi kritis PA berhasil dibuat.");

        // Mengajukan pensiun (Retire). Tidak menghapus apa pun.
        [HttpDelete("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<LabPathologyCriticalConditionResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
        [AccessAction("Delete", "Retire Lab Pathology Critical Condition", Description = "Mengajukan pensiun kondisi kritis PA", AccessType = AccessTypes.Delete, SortOrder = 4)]
        [AccessPermission("LabPathologyCriticalCondition", "Delete")]
        public Task<IActionResult> Retire(
            Guid id,
            [FromBody] RetireLabSafetyProposalRequest? request,
            CancellationToken cancellationToken = default) =>
            ExecuteAsync(
                () => _service.RetireAsync(id, request, cancellationToken),
                "Pengajuan pensiun kondisi kritis PA berhasil dibuat.");

        // Ditolak 403 bila yang memutuskan adalah pengusulnya sendiri (VAL-33).
        [HttpPost("{id:guid}/approve")]
        [ProducesResponseType(typeof(ApiResponse<LabPathologyCriticalConditionResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
        [AccessAction("Approve", "Decide Lab Pathology Critical Condition", Description = "Menyetujui pengajuan kondisi kritis PA", AccessType = AccessTypes.Update, SortOrder = 5)]
        [AccessPermission("LabCriticalBound", "Approve")]
        public Task<IActionResult> Approve(
            Guid id,
            [FromBody] DecideLabSafetyProposalRequest? request,
            CancellationToken cancellationToken = default) =>
            ExecuteAsync(
                () => _service.ApproveAsync(id, request, cancellationToken),
                "Pengajuan kondisi kritis PA disetujui.");

        [HttpPost("{id:guid}/reject")]
        [ProducesResponseType(typeof(ApiResponse<LabPathologyCriticalConditionResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
        [AccessAction("Approve", "Decide Lab Pathology Critical Condition", Description = "Menolak pengajuan kondisi kritis PA", AccessType = AccessTypes.Update, SortOrder = 5)]
        [AccessPermission("LabCriticalBound", "Approve")]
        public Task<IActionResult> Reject(
            Guid id,
            [FromBody] DecideLabSafetyProposalRequest? request,
            CancellationToken cancellationToken = default) =>
            ExecuteAsync(
                () => _service.RejectAsync(id, request, cancellationToken),
                "Pengajuan kondisi kritis PA ditolak.");

        // Hanya pengusul yang boleh menarik (VAL-35).
        [HttpPost("{id:guid}/withdraw")]
        [ProducesResponseType(typeof(ApiResponse<LabPathologyCriticalConditionResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [AccessAction("Create", "Create Lab Pathology Critical Condition", Description = "Menarik pengajuan kondisi kritis PA", AccessType = AccessTypes.Create, SortOrder = 2)]
        [AccessPermission("LabPathologyCriticalCondition", "Create")]
        public Task<IActionResult> Withdraw(
            Guid id,
            CancellationToken cancellationToken = default) =>
            ExecuteAsync(
                () => _service.WithdrawAsync(id, cancellationToken),
                "Pengajuan kondisi kritis PA ditarik.");

        private async Task<IActionResult> ExecuteAsync(
            Func<Task<LabPathologyCriticalConditionResponse>> action,
            string successMessage,
            int successStatus = StatusCodes.Status200OK)
        {
            try
            {
                var result = await action();
                var body = ApiResponse<LabPathologyCriticalConditionResponse>.Ok(result, successMessage);

                return successStatus == StatusCodes.Status200OK ? Ok(body) : StatusCode(successStatus, body);
            }
            catch (KeyNotFoundException exception)
            {
                return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, exception.Message));
            }
            catch (LabCriticalBoundForbiddenException exception)
            {
                return StatusCode(
                    StatusCodes.Status403Forbidden,
                    ApiResponse<object>.Fail(StatusCodes.Status403Forbidden, exception.Message));
            }
            catch (LabCriticalBoundConflictException exception)
            {
                return Conflict(ApiResponse<object>.Fail(StatusCodes.Status409Conflict, exception.Message));
            }
            catch (LabCriticalBoundValidationException exception)
            {
                return UnprocessableEntity(ApiResponse<object>.Fail(
                    StatusCodes.Status422UnprocessableEntity, exception.Message));
            }
        }
    }
}
