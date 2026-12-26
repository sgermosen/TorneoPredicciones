namespace CompeTournament.Backend.Controllers.Api
{
    using CompeTournament.Backend.Helpers;
    using CompeTournament.Backend.Security;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using System.Security.Claims;

    [ApiController]
    [Authorize(AuthenticationSchemes = ApiAuthentication.Scheme)]
    [TypeFilter(typeof(CookieAntiforgeryFilter))]
    public abstract class ApiControllerBase : ControllerBase
    {
        protected string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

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
