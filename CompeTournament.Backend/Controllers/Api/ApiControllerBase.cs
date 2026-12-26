namespace CompeTournament.Backend.Controllers.Api
{
    using CompeTournament.Backend.Helpers;
    using Microsoft.AspNetCore.Authentication.JwtBearer;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using System.Security.Claims;

    [ApiController]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public abstract class ApiControllerBase : ControllerBase
    {
        protected string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

        protected bool CanManageOwnedBy(string ownerUserId) =>
            User.IsInRole("Admin") ||
            (!string.IsNullOrEmpty(ownerUserId) && ownerUserId == CurrentUserId);

        protected ActionResult<T> FromResult<T>(ServiceResult<T> result) =>
            result.Succeeded ? Ok(result.Value) : Failure(result);

        protected IActionResult FromResult(ServiceResult result) =>
            result.Succeeded ? NoContent() : Failure(result);

        protected ObjectResult Failure(ServiceResult result)
        {
            var body = new { message = result.Message };

            return result.Error switch
            {
                ServiceError.NotFound => NotFound(body),
                ServiceError.Forbidden => StatusCode(403, body),
                ServiceError.Conflict => Conflict(body),
                _ => BadRequest(body)
            };
        }
    }
}
