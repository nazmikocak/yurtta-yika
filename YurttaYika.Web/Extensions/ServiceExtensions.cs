using System.Globalization;
using System.Security.Claims;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Serilog;
using Serilog.Events;
using Serilog.Extensions.Logging;
using YurttaYika.Entity.Enums;
using YurttaYika.Infrastructure.Caching;
using YurttaYika.Infrastructure.Clients;
using YurttaYika.Infrastructure.Generators;
using YurttaYika.Infrastructure.Providers;
using YurttaYika.Infrastructure.Security;
using YurttaYika.Infrastructure.Settings;
using YurttaYika.Repository.Abstract;
using YurttaYika.Repository.Concrete;
using YurttaYika.Service.Abstract;
using YurttaYika.Service.Concrete;
using YurttaYika.Service.Exceptions;
using YurttaYika.Service.Mappings;
using YurttaYika.Web.Handlers;
using YurttaYika.Web.Utilities;

namespace YurttaYika.Web.Extensions
{
    public static class ServiceExtensions
    {
        public static void ConfigureSettings(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<AppSettings>(configuration.GetSection(AppSettings.SectionName));
            services.Configure<MailSettings>(configuration.GetSection(MailSettings.SectionName));
            services.Configure<NationalIdSettings>(configuration.GetSection(NationalIdSettings.SectionName));
            services.Configure<GoogleOAuthSettings>(configuration.GetSection(GoogleOAuthSettings.SectionName));
            services.Configure<MicrosoftOAuthSettings>(configuration.GetSection(MicrosoftOAuthSettings.SectionName));
        }


        public static void ConfigureDatabase(this IServiceCollection services)
        {
            services.AddSingleton<ISqlConnectionFactory, SqlConnectionFactory>();
        }


        public static void ConfigureCaching(this IServiceCollection services)
        {
            services.AddMemoryCache();
            services.AddSingleton<ICacheProvider, CacheProvider>();
        }


        public static void ConfigureAuthentication(this IServiceCollection services)
        {
            services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.Cookie.Name = "YurttaYika.Auth";
                    options.Cookie.HttpOnly = true;
                    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
                    options.Cookie.SameSite = SameSiteMode.Lax;
                    options.LoginPath = "/giris";
                    options.LogoutPath = "/cikis";
                    options.ExpireTimeSpan = TimeSpan.FromDays(7);
                    options.SlidingExpiration = true;

                    // A redirect would give JavaScript the HTML of the sign-in page instead of an error.
                    options.Events.OnRedirectToLogin = context =>
                    {
                        if (context.Request.Headers.Accept.ToString().Contains("application/json", StringComparison.OrdinalIgnoreCase))
                        {
                            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                            return Task.CompletedTask;
                        }

                        context.Response.Redirect(context.RedirectUri);
                        return Task.CompletedTask;
                    };
                    options.Events.OnValidatePrincipal = async context =>
                    {
                        // Files are asked for with the same cookie; only the pages need the check.
                        if (context.HttpContext.GetEndpoint()?.Metadata.GetMetadata<ControllerActionDescriptor>() is null)
                        {
                            return;
                        }

                        var service = context.HttpContext.RequestServices.GetRequiredService<IServiceManager>();
                        var userId = Guid.Parse(context.Principal!.FindFirstValue(ClaimTypes.NameIdentifier)!);
                        var session = await service.Auth.GetSessionAsync(userId, context.HttpContext.RequestAborted);
                        if (session is null || !context.Principal!.IsInRole(session.Role.ToString()))
                        {
                            context.RejectPrincipal();
                            await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                            return;
                        }

                        // The printed lists carry the name; the cookie would keep an old one.
                        context.HttpContext.Items["DormitoryName"] = session.DormitoryName;
                    };
                    options.Events.OnRedirectToAccessDenied = context =>
                    {
                        context.Response.StatusCode = StatusCodes.Status403Forbidden;
                        return Task.CompletedTask;
                    };
                });

            services.AddAuthorization();
        }


        public static void ConfigureDataProtection(this IServiceCollection services, IWebHostEnvironment environment)
        {
            // Without lasting keys every restart signs all users out.
            services.AddDataProtection()
                .SetApplicationName("YurttaYika")
                .PersistKeysToFileSystem(new DirectoryInfo(Path.Combine(environment.ContentRootPath, "App_Data", "keys")));
        }


        public static void ConfigureLogging(this IServiceCollection services, IWebHostEnvironment environment)
        {
            // The levels are filtered by the "Logging" section, so the file takes everything that gets through.
            var logger = new LoggerConfiguration()
                .MinimumLevel.Is(LogEventLevel.Verbose)
                .WriteTo.File(
                    Path.Combine(environment.ContentRootPath, "App_Data", "logs", "log-.txt"),
                    outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {SourceContext} {EventId} {TraceId} {Message:lj}{NewLine}{Exception}",
                    formatProvider: CultureInfo.InvariantCulture,
                    rollingInterval: RollingInterval.Day,
                    retainedFileCountLimit: 14,
                    retainedFileTimeLimit: TimeSpan.FromDays(14))
                .CreateLogger();

            // AddSerilog would let every level through; a plain provider keeps the "Logging" section in charge.
            services.AddLogging(logging => logging.AddProvider(new SerilogLoggerProvider(logger, dispose: true)));
        }


        public static void ConfigureRateLimiting(this IServiceCollection services)
        {
            services.AddRateLimiter(options =>
            {
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

                // A whole dormitory may share one address, so the limit is not for a single person.
                options.AddPolicy("auth", context => RateLimitPartition.GetFixedWindowLimiter(
                    context.Connection.RemoteIpAddress?.ToString() ?? string.Empty,
                    _ => new FixedWindowRateLimiterOptions { PermitLimit = 30, Window = TimeSpan.FromMinutes(1) }));

                // Fast enough for a queue at the door, too slow for guessing ticket codes.
                options.AddPolicy("ticket", context => RateLimitPartition.GetFixedWindowLimiter(
                    context.Connection.RemoteIpAddress?.ToString() ?? string.Empty,
                    _ => new FixedWindowRateLimiterOptions { PermitLimit = 60, Window = TimeSpan.FromMinutes(1) }));

                // Anyone can send the contact form, so its limit is much lower.
                options.AddPolicy("contact", context => RateLimitPartition.GetFixedWindowLimiter(
                    context.Connection.RemoteIpAddress?.ToString() ?? string.Empty,
                    _ => new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(10) }));
            });
        }


        public static void ConfigureCulture(this IServiceCollection services)
        {
            var culture = new CultureInfo("tr-TR");

            services.Configure<RequestLocalizationOptions>(options =>
            {
                options.DefaultRequestCulture = new RequestCulture(culture);
                options.SupportedCultures = [culture];
                options.SupportedUICultures = [culture];
            });
        }


        public static void ConfigureControllers(this IServiceCollection services)
        {
            services.AddControllersWithViews(options =>
            {
                options.Filters.Add<AutoValidateAntiforgeryTokenAttribute>();
            })
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
            });
        }


        public static void ConfigureValidation(this IServiceCollection services)
        {
            services.Configure<ApiBehaviorOptions>(options =>
            {
                options.SuppressMapClientErrors = true;
                options.InvalidModelStateResponseFactory = context => context.ToValidationResponse(ErrorCodes.BadRequest);
            });
        }


        public static void ConfigureExceptionHandling(this IServiceCollection services)
        {
            services.AddProblemDetails();
            services.AddExceptionHandler<GlobalExceptionHandler>();
        }


        public static void ConfigureRepositoryManager(this IServiceCollection services)
        {
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IRepositoryManager, RepositoryManager>();
        }


        public static void RegisterInfrastructures(this IServiceCollection services)
        {
            services.AddSingleton<IPasswordHasher, PasswordHasher>();
            services.AddSingleton<INationalIdHasher, NationalIdHasher>();
            services.AddSingleton<IQrCodeGenerator, QrCodeGenerator>();
            services.AddTransient<IMailClient, MailClient>();
            services.AddHttpClient<GoogleOAuthProvider>();
            services.AddHttpClient<MicrosoftOAuthProvider>();
            services.AddTransient<Func<ExternalProvider, IOAuthProvider>>(provider => key => key switch
            {
                ExternalProvider.Google => provider.GetRequiredService<GoogleOAuthProvider>(),
                ExternalProvider.Microsoft => provider.GetRequiredService<MicrosoftOAuthProvider>(),
                _ => throw new ArgumentOutOfRangeException(nameof(key))
            });
        }


        public static void ConfigureMapping(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddAutoMapper(options =>
            {
                options.LicenseKey = configuration["AutoMapperSettings:LicenseKey"];
                options.AddMaps(typeof(MappingProfile).Assembly);
            });
        }


        public static void ConfigureServiceManager(this IServiceCollection services)
        {
            services.AddScoped<IServiceManager, ServiceManager>();
        }


        public static void RegisterRepositories(this IServiceCollection services)
        {
            services.AddScoped<IAnnouncementRepository, AnnouncementRepository>();
            services.AddScoped<IAnnouncementReadRepository, AnnouncementReadRepository>();
            services.AddScoped<IAppointmentRepository, AppointmentRepository>();
            services.AddScoped<ICityRepository, CityRepository>();
            services.AddScoped<IContactMessageRepository, ContactMessageRepository>();
            services.AddScoped<IDistrictRepository, DistrictRepository>();
            services.AddScoped<IDormitoryRepository, DormitoryRepository>();
            services.AddScoped<IDormitoryMembershipRepository, DormitoryMembershipRepository>();
            services.AddScoped<IExternalLoginRepository, ExternalLoginRepository>();
            services.AddScoped<ILaundryRoomRepository, LaundryRoomRepository>();
            services.AddScoped<ILaundryRoomClosureRepository, LaundryRoomClosureRepository>();
            services.AddScoped<ILaundryRoomHourRepository, LaundryRoomHourRepository>();
            services.AddScoped<ILayoutItemRepository, LayoutItemRepository>();
            services.AddScoped<IMachineRepository, MachineRepository>();
            services.AddScoped<IMachineFaultRepository, MachineFaultRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IVerificationTokenRepository, VerificationTokenRepository>();
        }


        public static void RegisterServices(this IServiceCollection services)
        {
            services.AddScoped<IAnnouncementService, AnnouncementService>();
            services.AddScoped<IAppointmentService, AppointmentService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<ICityService, CityService>();
            services.AddScoped<IContactMessageService, ContactMessageService>();
            services.AddScoped<IDashboardService, DashboardService>();
            services.AddScoped<IDistrictService, DistrictService>();
            services.AddScoped<IDormitoryService, DormitoryService>();
            services.AddScoped<IDormitoryMembershipService, DormitoryMembershipService>();
            services.AddScoped<ILaundryRoomService, LaundryRoomService>();
            services.AddScoped<ILaundryRoomClosureService, LaundryRoomClosureService>();
            services.AddScoped<IMachineService, MachineService>();
            services.AddScoped<IMachineFaultService, MachineFaultService>();
            services.AddScoped<IUserService, UserService>();
        }
    }
}
