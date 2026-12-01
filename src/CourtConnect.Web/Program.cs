using CourtConnect.Web.Data;
using CourtConnect.Web.Models;
using CourtConnect.Web.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews(o =>
    o.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(o =>
    {
        o.LoginPath = "/Account/Login";
        o.AccessDeniedPath = "/Account/AccessDenied";
        o.Cookie.Name = "CourtConnect.Auth";
        o.Cookie.HttpOnly = true;
        o.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        o.Cookie.SameSite = SameSiteMode.Lax;
        o.ExpireTimeSpan = TimeSpan.FromMinutes(30);
        o.SlidingExpiration = true;
    });
builder.Services.AddAuthorization();
builder.Services.Configure<BookingRules>(builder.Configuration.GetSection("BookingRules"));
var dbPath = Path.Combine(builder.Environment.ContentRootPath, "App_Data", "CourtConnect.mdf");
Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);
var connection = builder.Configuration.GetConnectionString("CourtConnect")
    ?? $@"Server=(LocalDB)\MSSQLLocalDB;Database=CourtConnect;AttachDbFilename={dbPath};Integrated Security=true;TrustServerCertificate=true";
builder.Services.AddDbContext<ApplicationDbContext>(o => o.UseSqlServer(connection));
builder.Services.AddScoped<FacilityCatalogue>();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<BookingPolicy>();
builder.Services.AddScoped<BookingService>();
builder.Services.AddScoped<IBookingService>(s => s.GetRequiredService<BookingService>());
builder.Services.AddScoped<IPaymentConfirmationService>(s => s.GetRequiredService<BookingService>());
builder.Services.AddScoped<BookingAccessFilter>();
builder.Services.AddScoped<BookingMailService>();
builder.Services.AddScoped<PaymentService>();
builder.Services.AddHostedService<BookingWorker>();

var app = builder.Build();
// Explicit development command, never run during normal site startup.
if (args.Contains("--seed-development"))
{
    if (!app.Environment.IsDevelopment())
        throw new InvalidOperationException("Sample data is only allowed in Development.");
    using var scope = app.Services.CreateScope();
    await DevelopmentData.SeedAsync(scope.ServiceProvider.GetRequiredService<ApplicationDbContext>());
    return;
}
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");
app.Run();
