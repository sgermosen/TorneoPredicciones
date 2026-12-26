namespace CompeTournament.Backend.Security
{
    using Microsoft.AspNetCore.Authentication;
    using Microsoft.AspNetCore.Authentication.JwtBearer;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.Extensions.DependencyInjection;

    public static class ApiAuthentication
    {
        public const string Scheme = "Api";

        public static AuthenticationBuilder AddApiScheme(this AuthenticationBuilder builder) =>
            builder.AddPolicyScheme(Scheme, null, options =>
            {
                options.ForwardDefaultSelector = context => HasToken(context.Request)
                    ? JwtBearerDefaults.AuthenticationScheme
                    : IdentityConstants.ApplicationScheme;
                options.ForwardChallenge = JwtBearerDefaults.AuthenticationScheme;
                options.ForwardForbid = JwtBearerDefaults.AuthenticationScheme;
            });

        private static bool HasToken(HttpRequest request) =>
            request.Headers.ContainsKey("Authorization")
            || (request.Path.StartsWithSegments("/hubs") && request.Query.ContainsKey("access_token"));
    }
}
