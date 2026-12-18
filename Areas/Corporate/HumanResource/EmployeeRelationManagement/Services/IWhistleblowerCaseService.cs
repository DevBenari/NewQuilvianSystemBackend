using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.DTOs;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Services
{
    public interface IWhistleblowerCaseService
    {
        Task<WhistleblowerTicketReceiptDto> SubmitWhistleblowerCaseAsync(SubmitWhistleblowerRequestDto request, GrievanceComplainantIdentity complainant, CancellationToken cancellationToken = default);

        /// <summary>Buka isi laporan rahasia. Setiap pembukaan dicatat bersama akun pembukanya.</summary>
        Task<WhistleblowerCaseContentDto> OpenCaseAsync(Guid grievanceId, Guid reviewerUserId, CancellationToken cancellationToken = default);
        Task<WhistleblowerCaseContentDto> RecordFollowUpAsync(Guid grievanceId, RecordWhistleblowerFollowUpRequestDto request, Guid reviewerUserId, CancellationToken cancellationToken = default);
        Task<PagedResult<WhistleblowerCaseDto>> GetComplianceInboxAsync(string? category, string? severityLevel, string? status, int page, int pageSize, CancellationToken cancellationToken = default);
    }
}
