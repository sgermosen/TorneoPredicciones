namespace CompeTournament.Backend.Helpers
{
    using Microsoft.AspNetCore.StaticFiles;

    public static class StaticFileCache
    {
        public static readonly string[] CompressedTypes = { "text/css", "text/javascript", "image/svg+xml" };

        private static readonly string[] Stable = { "/fonts", "/lib" };

        public static void Apply(StaticFileResponseContext context)
        {
            var path = context.Context.Request.Path;
            var isStable = false;
            foreach (var folder in Stable)
            {
                isStable |= path.StartsWithSegments(folder);
            }

            context.Context.Response.Headers.CacheControl = isStable ? "public, max-age=2592000" : "no-cache";
        }
    }
}
