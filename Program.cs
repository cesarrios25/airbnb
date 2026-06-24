using CesarAirbnbBackend.Data;
using CesarAirbnbBackend.Models;
using CesarAirbnbBackend.Services;

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "server=mysql;port=3306;database=cesarairbnb;user=cesar;password=123456789;";
var appUrl = Environment.GetEnvironmentVariable("ASPNETCORE_URLS")
    ?? builder.Configuration["AppUrl"]
    ?? "http://127.0.0.1:5099";

builder.WebHost.UseUrls(appUrl);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, new MySqlServerVersion(new Version(8, 4, 0))));

builder.Services
    .AddIdentity<Usuario, IdentityRole>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;
        options.Password.RequireDigit = false;
        options.Password.RequireUppercase = false;
        options.Password.RequireLowercase = false;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequiredLength = 6;
    })
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Cuenta/IniciarSesion";
    options.AccessDeniedPath = "/Cuenta/AccesoDenegado";
});

builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped<IExcelReportService, ExcelReportService>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var db = services.GetRequiredService<AppDbContext>();
    var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger("Startup");
    var databaseReady = false;

    const int maxRetries = 12;
    for (var attempt = 1; attempt <= maxRetries; attempt++)
    {
        try
        {
            await db.Database.EnsureCreatedAsync();
            await DbInitializer.SeedAsync(services);
            databaseReady = true;
            break;
        }
        catch (MySqlException ex) when (attempt < maxRetries)
        {
            logger.LogWarning(ex, "MySQL todavia no esta listo. Reintento {Attempt}/{MaxRetries}.", attempt, maxRetries);
            await Task.Delay(TimeSpan.FromSeconds(5));
        }
    }

    if (!databaseReady)
    {
        throw new InvalidOperationException("No fue posible conectar con MySQL despues de varios intentos.");
    }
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

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Propiedades}/{action=Index}/{id?}");

app.Run();
