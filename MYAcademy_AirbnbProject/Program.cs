using MYAcademy_AirbnbProject.Data;
using MYAcademy_AirbnbProject.Services.Abstract;
using MYAcademy_AirbnbProject.Services.Concrete;
using MYAcademy_AirbnbProject.Settings;
using System.Globalization;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Localization;
using MYAcademy_AirbnbProject;
using MongoDB.Driver;

var builder = WebApplication.CreateBuilder(args);
builder.Configuration.AddUserSecrets<Program>(optional: true);

// MongoDB Settings
builder.Services.Configure<MongoDbSettings>(
    builder.Configuration.GetSection("MongoDbSettings"));

// AutoMapper
builder.Services.AddAutoMapper(typeof(Program).Assembly);

// Dependency Injection
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IReviewService, ReviewServices>();
builder.Services.AddScoped<IAppUserService, AppUserService>();
builder.Services.AddScoped<IHouseService, HouseService>();
builder.Services.AddScoped<DataSeeder>();
builder.Services.AddSingleton<IMongoClient>(sp =>new MongoClient(builder.Configuration.GetValue < string>("MongoDbSettings:ConnectionString")));
builder.Services.AddSingleton<IMongoDatabase>(sp =>sp.GetRequiredService<IMongoClient>().GetDatabase(builder.Configuration.GetValue<string>("MongoDbSettings:DatabaseName")));
builder.Services.AddScoped<IDistrictService, DistrictService>();
builder.Services.AddScoped<IAmenityService, AmenityService>();
builder.Services.AddScoped<IReservationService, ReservationService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<IAdminAuthService, AdminAuthService>();
builder.Services.AddScoped<IPublicService, PublicService>();
builder.Services.Configure<GeminiSettings>(builder.Configuration.GetSection("Gemini"));
builder.Services.AddHttpClient<IAiService, GeminiAiService>();
builder.Services.AddScoped<IReviewInsightService, ReviewInsightService>();
builder.Services.AddScoped<IStayAssistantService, StayAssistantService>();
builder.Services.AddScoped<IReservationReportService, ReservationReportService>();
builder.Services.AddHostedService<ReservationStatusWorker>();
builder.Services.AddMemoryCache();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Auth/Login";
        options.LogoutPath = "/Auth/Logout";
        options.AccessDeniedPath = "/Auth/Login";
        options.Cookie.Name = ".Stayora.Admin";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });
builder.Services.AddAuthorization();

// Add services to the container.
builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");
builder.Services.AddControllersWithViews()
    .AddViewLocalization()
    .AddDataAnnotationsLocalization(options =>
        options.DataAnnotationLocalizerProvider = (type, factory) => factory.Create(typeof(SharedResource)));

var supportedCultures = new[] { new CultureInfo("tr-TR"), new CultureInfo("en-US"), new CultureInfo("it-IT") };
builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    options.DefaultRequestCulture = new RequestCulture("tr-TR");
    options.SupportedCultures = supportedCultures;
    options.SupportedUICultures = supportedCultures;
    options.RequestCultureProviders = new List<IRequestCultureProvider>
    {
        new QueryStringRequestCultureProvider(),
        new CookieRequestCultureProvider()
    };
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/hata/500");
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/hata/{0}");

using (var scope = app.Services.CreateScope())
{
    try
    {
        var seeder = scope.ServiceProvider.GetRequiredService<DataSeeder>();
        await seeder.SeedAsync();
        await seeder.MigrateReviewStatusesAsync();   
        await seeder.MigrateImagesAsync();
        await seeder.MigrateTranslationsAsync();
        await seeder.CreateIndexesAsync();
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "Seed data eklenemedi.");
    }
}


app.UseHttpsRedirection();
app.UseRequestLocalization();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
