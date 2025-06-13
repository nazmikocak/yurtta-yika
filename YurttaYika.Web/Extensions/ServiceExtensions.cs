using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Unicode;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.WebEncoders;
using YurttaYika.Entity.Exceptions;
using YurttaYika.Infrastructure.Caching;
using YurttaYika.Infrastructure.Security;
using YurttaYika.Repository.Abstract;
using YurttaYika.Repository.Concrete;
using YurttaYika.Service.Abstract;
using YurttaYika.Service.Concrete;
using YurttaYika.Web.Handlers;
using YurttaYika.Web.Validation;

namespace YurttaYika.Web.Extensions;

public static class ServiceExtensions
{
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
                options.LoginPath = "/Auth/SignIn";
                options.ExpireTimeSpan = TimeSpan.FromDays(7);
                options.SlidingExpiration = true;

                // A redirect would give JavaScript the HTML of the sign-in page instead of an error.
                options.Events.OnRedirectToLogin = context =>
                {
                    if (context.Request.ExpectsJson())
                    {
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        return Task.CompletedTask;
                    }

                    context.Response.Redirect(context.RedirectUri);
                    return Task.CompletedTask;
                };
                options.Events.OnRedirectToAccessDenied = context =>
                {
                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    return Task.CompletedTask;
                };
            });

        services.AddAuthorization();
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
            options.Filters.Add<ValidationFilter>();
        });

        // Razor writes Turkish letters as HTML entities by default.
        services.Configure<WebEncoderOptions>(options => options.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All));
    }


    /// <summary>
    /// Turns the built-in messages into Turkish. Must run after <see cref="ConfigureControllers"/>.
    /// </summary>
    public static void ConfigureValidation(this IServiceCollection services)
    {
        services.Configure<MvcOptions>(options =>
        {
            options.ModelMetadataDetailsProviders.Add(new DefaultMessageProvider());

            var messages = options.ModelBindingMessageProvider;
            messages.SetAttemptedValueIsInvalidAccessor((_, _) => "Geçerli bir değer girin.");
            messages.SetNonPropertyAttemptedValueIsInvalidAccessor(_ => "Geçerli bir değer girin.");
            messages.SetUnknownValueIsInvalidAccessor(_ => "Geçerli bir değer girin.");
            messages.SetNonPropertyUnknownValueIsInvalidAccessor(() => "Geçerli bir değer girin.");
            messages.SetValueIsInvalidAccessor(_ => "Geçerli bir değer girin.");
            messages.SetValueMustBeANumberAccessor(_ => "Bu alana sayı girin.");
            messages.SetNonPropertyValueMustBeANumberAccessor(() => "Bu alana sayı girin.");
            messages.SetValueMustNotBeNullAccessor(_ => "Bu alan zorunludur.");
            messages.SetMissingBindRequiredValueAccessor(_ => "Bu alan zorunludur.");
            messages.SetMissingKeyOrValueAccessor(() => "Bu alan zorunludur.");
            messages.SetMissingRequestBodyRequiredValueAccessor(() => "İstek boş gönderilemez.");
        });
    }


    public static void ConfigureExceptionHandling(this IServiceCollection services)
    {
        services.AddProblemDetails();
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.Configure<ExceptionHandlerOptions>(options =>
        {
            // Handled exceptions are not recorded by default; unexpected ones must still reach the server log.
            options.SuppressDiagnosticsCallback = context => context.HttpContext.Response.StatusCode < StatusCodes.Status500InternalServerError;
        });
    }


    public static void ConfigureRepositoryManager(this IServiceCollection services)
    {
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IRepositoryManager, RepositoryManager>();
    }


    public static void RegisterInfrastructures(this IServiceCollection services)
    {
        services.AddSingleton<IPasswordHasher, PasswordHasher>();
    }


    public static void ConfigureServiceManager(this IServiceCollection services)
    {
        services.AddScoped<IServiceManager, ServiceManager>();
    }


    public static void RegisterRepositories(this IServiceCollection services)
    {
        services.AddScoped<IAppointmentRepository, AppointmentRepository>();
        services.AddScoped<IDormitoryRepository, DormitoryRepository>();
        services.AddScoped<ILaundryRepository, LaundryRepository>();
        services.AddScoped<IMachineRepository, MachineRepository>();
        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
    }


    public static void RegisterServices(this IServiceCollection services)
    {
        services.AddScoped<IAppointmentService, AppointmentService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IDormitoryService, DormitoryService>();
        services.AddScoped<ILaundryService, LaundryService>();
        services.AddScoped<IMachineService, MachineService>();
        services.AddScoped<IRoleService, RoleService>();
        services.AddScoped<IUserService, UserService>();
    }
}
