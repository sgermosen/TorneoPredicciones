using CompeTournament.Backend.Audit;
using CompeTournament.Backend.Betting;
using CompeTournament.Backend.Betting.Catalog;
using CompeTournament.Backend.Data;
using CompeTournament.Backend.Extensions;
using CompeTournament.Backend.Groups;
using CompeTournament.Backend.Helpers;
using CompeTournament.Backend.Home;
using CompeTournament.Backend.Jobs;
using CompeTournament.Backend.Persistence.Contracts;
using CompeTournament.Backend.Persistence.Implementations;
using CompeTournament.Backend.Plays;
using CompeTournament.Backend.Realtime;
using CompeTournament.Backend.Security;
using CompeTournament.Backend.Wallets;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using System;
using System.Globalization;
using System.Text;
using System.Threading.RateLimiting;
using System.Threading.Tasks;

namespace CompeTournament.Backend
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            var signingKey = ResolveSigningKey(builder);

            builder.Services.AddHttpContextAccessor();
            builder.Services.AddScoped<ICurrentUserFactory, CurrentUserFactory>();

            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(cfg =>
            {
                cfg.Tokens.AuthenticatorTokenProvider = TokenOptions.DefaultAuthenticatorProvider;
                cfg.SignIn.RequireConfirmedEmail = false;
                cfg.User.RequireUniqueEmail = true;
                cfg.Password.RequireDigit = true;
                cfg.Password.RequiredUniqueChars = 1;
                cfg.Password.RequireLowercase = true;
                cfg.Password.RequireNonAlphanumeric = false;
                cfg.Password.RequireUppercase = true;
                cfg.Password.RequiredLength = 8;
                cfg.Lockout.MaxFailedAccessAttempts = 5;
                cfg.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
                cfg.Lockout.AllowedForNewUsers = true;
            })
                .AddDefaultTokenProviders()
                .AddErrorDescriber<SpanishIdentityErrorDescriber>()
                .AddEntityFrameworkStores<ApplicationDbContext>();

            builder.Services.AddAuthentication()
                .AddApiScheme()
                .AddJwtBearer(cfg =>
                {
                    cfg.RequireHttpsMetadata = !builder.Environment.IsDevelopment();
                    cfg.SaveToken = true;
                    cfg.MapInboundClaims = false;
                    cfg.Events = new JwtBearerEvents
                    {
                        OnMessageReceived = context =>
                        {
                            var accessToken = context.Request.Query["access_token"];
                            if (!string.IsNullOrEmpty(accessToken) && context.HttpContext.Request.Path.StartsWithSegments("/hubs"))
                            {
                                context.Token = accessToken;
                            }

                            return Task.CompletedTask;
                        }
                    };
                    cfg.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ClockSkew = TimeSpan.FromMinutes(1),
                        ValidIssuer = builder.Configuration["Tokens:Issuer"],
                        ValidAudience = builder.Configuration["Tokens:Audience"],
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey))
                    };
                });

            builder.Services.AddAuthorization(options =>
            {
                options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
            });

            var corsOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("MauiClient", policy =>
                {
                    if (corsOrigins.Length > 0)
                    {
                        policy.WithOrigins(corsOrigins)
                            .AllowAnyHeader()
                            .AllowAnyMethod();
                    }
                });
            });

            builder.Services.AddRateLimiter(options =>
            {
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
                options.AddPolicy("auth", context => PerMinute(context, 10));
                options.AddPolicy("tickets", context => PerMinute(context, 30));
            });

            var provider = builder.Configuration["Database:Provider"] ?? "Sqlite";
            if (provider.Equals("SqlServer", StringComparison.OrdinalIgnoreCase))
            {
                builder.Services.AddDbContext<ApplicationDbContext, SqlServerDbContext>(options =>
                    options.UseSqlServer(builder.Configuration.GetConnectionString("SqlServerCnn")));
            }
            else
            {
                builder.Services.AddDbContext<ApplicationDbContext, SqliteDbContext>(options =>
                    options.UseSqlite(builder.Configuration.GetConnectionString("SqliteCnn")));
            }

            var timeZoneId = builder.Configuration["Tournament:TimeZone"] ?? "America/Santo_Domingo";
            builder.Services.AddSingleton(TimeZoneInfo.FindSystemTimeZoneById(timeZoneId));

            builder.Services.AddSingleton(TimeProvider.System);
            builder.Services.AddTransient<DatabaseMigrator>();
            builder.Services.AddTransient<SeedDb>();
            builder.Services.AddScoped<IUserHelper, UserHelper>();
            builder.Services.AddScoped<IMailHelper, MailHelper>();
            builder.Services.AddScoped<ITokenService, TokenService>();
            builder.Services.AddScoped<ITransactionRunner, TransactionRunner>();
            builder.Services.Configure<WalletOptions>(builder.Configuration.GetSection("Wallet"));
            builder.Services.AddScoped<IWalletService, WalletService>();
            builder.Services.AddScoped<IGroupCreditsService, GroupCreditsService>();
            builder.Services.AddScoped<IGroupAccessService, GroupAccessService>();
            builder.Services.AddScoped<IGroupAdminService, GroupAdminService>();
            builder.Services.AddScoped<IGroupLog, GroupLog>();
            builder.Services.AddScoped<IPredictionService, PredictionService>();
            builder.Services.AddScoped<IMatchClosingService, MatchClosingService>();
            builder.Services.AddScoped<IMatchResultsProvider, ManualResultsProvider>();
            builder.Services.AddScoped<IJornadaRecapGenerator, TemplateRecapGenerator>();
            builder.Services.AddScoped<IMatchScheduler, MatchScheduler>();
            builder.Services.AddScoped<INotificationService, DbNotificationService>();
            builder.Services.AddHttpClient();
            builder.Services.AddSingleton<IPushSender, FcmPushSender>();
            builder.Services.AddSignalR();
            builder.Services.AddScoped<IAuditTrail, AuditTrail>();
            builder.Services.AddPlays();
            builder.Services.AddJobs(builder.Configuration);
            builder.Services.AddBetting(builder.Configuration);
            builder.Services.AddMemoryCache();
            builder.Services.AddScoped<IHomeService, HomeService>();
            builder.Services.AddScoped<ILandingService, LandingService>();
            builder.Services.AddScoped<ITicketService, TicketService>();

            builder.Services.AddScoped<IGroupRepository, GroupRepository>();
            builder.Services.AddScoped<ITournamentTypeRepository, TournamentTypeRepository>();
            builder.Services.AddScoped<ILeagueRepository, LeagueRepository>();
            builder.Services.AddScoped<ITeamRepository, TeamRepository>();
            builder.Services.AddScoped<IMatchRepository, MatchRepository>();

            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/Accounts/Login";
                options.AccessDeniedPath = "/Accounts/NotAuthorized";
                options.Cookie.HttpOnly = true;
                options.Cookie.SameSite = SameSiteMode.Lax;
                options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
                    ? CookieSecurePolicy.SameAsRequest
                    : CookieSecurePolicy.Always;
            });

            builder.Services.AddControllersWithViews();
            builder.Services.Configure<Microsoft.AspNetCore.Mvc.ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory = context =>
                {
                    var problemDetailsFactory = context.HttpContext.RequestServices
                        .GetRequiredService<Microsoft.AspNetCore.Mvc.Infrastructure.ProblemDetailsFactory>();
                    var problem = problemDetailsFactory.CreateValidationProblemDetails(
                        context.HttpContext,
                        context.ModelState,
                        title: "Hay uno o más errores de validación.");
                    return new Microsoft.AspNetCore.Mvc.BadRequestObjectResult(problem)
                    {
                        ContentTypes = { "application/problem+json" }
                    };
                };
            });
            builder.Services.AddOpenApi();
            builder.Services.AddResponseCompression(options =>
            {
                options.EnableForHttps = true;
                options.MimeTypes = StaticFileCache.CompressedTypes;
            });

            builder.Services.AddHealthChecks()
                .AddDbContextCheck<ApplicationDbContext>("database");

            var otlpEndpoint = builder.Configuration["Observability:OtlpEndpoint"];
            builder.Services.AddOpenTelemetry()
                .ConfigureResource(resource => resource.AddService("CompeTournament.Backend"))
                .WithTracing(tracing =>
                {
                    tracing.AddAspNetCoreInstrumentation().AddHttpClientInstrumentation();
                    if (!string.IsNullOrWhiteSpace(otlpEndpoint))
                    {
                        tracing.AddOtlpExporter(options => options.Endpoint = new Uri(otlpEndpoint));
                    }
                })
                .WithMetrics(metrics =>
                {
                    metrics.AddAspNetCoreInstrumentation().AddHttpClientInstrumentation();
                    if (!string.IsNullOrWhiteSpace(otlpEndpoint))
                    {
                        metrics.AddOtlpExporter(options => options.Endpoint = new Uri(otlpEndpoint));
                    }
                });

            var app = builder.Build();

            await SeedAsync(app);

            var forwardedHeaderOptions = new ForwardedHeadersOptions
            {
                ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
            };
            forwardedHeaderOptions.KnownIPNetworks.Clear();
            forwardedHeaderOptions.KnownProxies.Clear();
            app.UseForwardedHeaders(forwardedHeaderOptions);

            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.MapOpenApi();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseSecurityHeaders();

            app.UseWhen(
                context => !context.Request.Path.StartsWithSegments("/api")
                    && !context.Request.Path.StartsWithSegments("/hubs")
                    && !context.Request.Path.StartsWithSegments("/health"),
                branch => branch.UseStatusCodePagesWithReExecute("/Home/Error", "?code={0}"));

            var culture = new CultureInfo("es-DO");
            app.UseRequestLocalization(new RequestLocalizationOptions
            {
                DefaultRequestCulture = new RequestCulture(culture),
                SupportedCultures = new[] { culture },
                SupportedUICultures = new[] { culture }
            });

            app.UseHttpsRedirection();
            app.UseResponseCompression();
            app.UseStaticFiles(new StaticFileOptions { OnPrepareResponse = StaticFileCache.Apply });
            app.UseRouting();
            app.UseCors("MauiClient");
            app.UseRateLimiter();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapHealthChecks("/health");
            app.MapControllers();
            app.MapHub<TournamentHub>("/hubs/tournament");
            app.MapHub<SportsbookHub>("/hubs/sportsbook");
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }

        private static RateLimitPartition<string> PerMinute(HttpContext context, int requests)
        {
            return RateLimitPartition.GetFixedWindowLimiter(
                context.Connection.RemoteIpAddress?.ToString() ?? "sin-ip",
                _ => new FixedWindowRateLimiterOptions
                {
                    Window = TimeSpan.FromMinutes(1),
                    PermitLimit = requests,
                    QueueLimit = 0
                });
        }

        private static string ResolveSigningKey(WebApplicationBuilder builder)
        {
            var key = builder.Configuration["Tokens:Key"];

            if (string.IsNullOrWhiteSpace(key))
            {
                if (!builder.Environment.IsDevelopment())
                {
                    throw new InvalidOperationException(
                        "Tokens:Key no esta configurada. Defina una clave fuerte via variables de entorno o un gestor de secretos antes de ejecutar en produccion.");
                }

                key = "dev-only-insecure-signing-key-configure-Tokens-Key-via-user-secrets-0123456789";
                builder.Configuration["Tokens:Key"] = key;
            }
            else if (!builder.Environment.IsDevelopment() && Encoding.UTF8.GetByteCount(key) < 32)
            {
                throw new InvalidOperationException(
                    "Tokens:Key debe tener al menos 256 bits (32 bytes) en produccion.");
            }
            else if (!builder.Environment.IsDevelopment()
                && (key.Contains("change-me", StringComparison.OrdinalIgnoreCase) || key.Contains("dev-only", StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException(
                    "Tokens:Key es una clave de ejemplo. Genere una clave propia antes de ejecutar en produccion.");
            }

            return key;
        }

        private static async Task SeedAsync(WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var migrator = scope.ServiceProvider.GetRequiredService<DatabaseMigrator>();
            await migrator.MigrateAsync();
            await scope.ServiceProvider.GetRequiredService<CatalogSeeder>().SeedAsync();
            var seeder = scope.ServiceProvider.GetRequiredService<SeedDb>();
            await seeder.SeedAsync();
        }
    }
}
