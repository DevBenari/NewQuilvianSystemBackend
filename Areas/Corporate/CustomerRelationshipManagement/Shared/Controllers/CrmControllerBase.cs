using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Services;
using QuilvianSystemBackend.Responses;

namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Controllers;

/// <summary>
/// Dasar controller CRM: membungkus hasil service ke <see cref="ApiResponse{T}"/> dan memetakan
/// pengecualian CRM ke kode status kontrak API <c>v4</c> (400, 404, 409). Galat lain diteruskan ke
/// penanganan galat global (500).
/// </summary>
public abstract class CrmControllerBase : ControllerBase
{
    protected Task<IActionResult> ExecuteAsync<T>(Func<Task<T>> action, string successMessage) =>
        ExecuteAsync(action, successMessage, StatusCodes.Status200OK);

    /// <summary>Perintah pembuatan: sukses dijawab 201 (kontrak <c>v4</c>, mis. <c>POST /service-complaints</c>).</summary>
    protected Task<IActionResult> ExecuteCreatedAsync<T>(Func<Task<T>> action, string successMessage) =>
        ExecuteAsync(action, successMessage, StatusCodes.Status201Created);

    private async Task<IActionResult> ExecuteAsync<T>(Func<Task<T>> action, string successMessage, int successStatusCode)
    {
        try
        {
            var response = ApiResponse<T>.Ok(await action(), successMessage);
            if (successStatusCode == StatusCodes.Status200OK)
            {
                return Ok(response);
            }

            response.StatusCode = successStatusCode;
            return StatusCode(successStatusCode, response);
        }
        catch (CrmValidationException exception)
        {
            return Failure(StatusCodes.Status400BadRequest, exception.Message, new { code = exception.Code, errors = exception.Errors });
        }
        catch (CrmNotFoundException exception)
        {
            return Failure(StatusCodes.Status404NotFound, exception.Message, null);
        }
        catch (CrmConflictException exception)
        {
            return Failure(StatusCodes.Status409Conflict, exception.Message, null);
        }
    }

    protected Guid CurrentUserId()
    {
        var value = User.FindFirstValue("user_id") ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(value, out var userId) ? userId : Guid.Empty;
    }

    private ObjectResult Failure(int statusCode, string message, object? errors) =>
        StatusCode(statusCode, ApiResponse<object>.Fail(statusCode, message, errors));
}
