namespace CompeTournament.Backend.Security
{
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.HttpOverrides;
    using Microsoft.Extensions.Configuration;

    public static class ProxyHeaders
    {
        public static IApplicationBuilder UseProxyHeaders(this IApplicationBuilder app, IConfiguration configuration)
        {
            if (!configuration.GetValue<bool>("Proxy:Enabled"))
            {
                return app;
            }

            var options = new ForwardedHeadersOptions
            {
                ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
            };
            options.KnownIPNetworks.Clear();
            options.KnownProxies.Clear();
            return app.UseForwardedHeaders(options);
        }
    }
}
