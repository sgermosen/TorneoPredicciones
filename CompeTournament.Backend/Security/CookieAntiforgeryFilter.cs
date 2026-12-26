namespace CompeTournament.Backend.Security
{
    using Microsoft.AspNetCore.Antiforgery;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Filters;
    using System.Linq;
    using System.Threading.Tasks;

    public class CookieAntiforgeryFilter : IAsyncAuthorizationFilter
    {
        private readonly IAntiforgery _antiforgery;

        public CookieAntiforgeryFilter(IAntiforgery antiforgery)
        {
            _antiforgery = antiforgery;
        }

        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            var signedInWithCookie = context.HttpContext.User.Identities
                .Any(i => i.IsAuthenticated && i.AuthenticationType == IdentityConstants.ApplicationScheme);
            if (signedInWithCookie && !await _antiforgery.IsRequestValidAsync(context.HttpContext))
            {
                context.Result = new BadRequestObjectResult(new { message = "La página venció. Recárgala e intenta otra vez." });
            }
        }
    }
}
