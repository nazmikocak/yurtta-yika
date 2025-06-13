using YurttaYika.Web.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureDatabase();
builder.Services.ConfigureCaching();
builder.Services.ConfigureAuthentication();
builder.Services.ConfigureCulture();
builder.Services.ConfigureControllers();
builder.Services.ConfigureValidation();
builder.Services.ConfigureExceptionHandling();
builder.Services.ConfigureRepositoryManager();
builder.Services.ConfigureServiceManager();
builder.Services.RegisterRepositories();
builder.Services.RegisterServices();
builder.Services.RegisterInfrastructures();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

// Runs outside the exception handler, so it also opens the error page for exceptions.
app.UseStatusCodePagesWithReExecute("/hata/{0}");
app.UseExceptionHandler();
app.UseHttpsRedirection();
app.UseRequestLocalization();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapControllers();
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");

app.Run();
