using System.Text;
using System.Text.Encodings.Web;
using System.Text.Unicode;
using System.Threading.RateLimiting;
using Microsoft.Extensions.WebEncoders;
using Donations.Web.Data;
using Donations.Web.Demo;
using Donations.Web.Domain;
using Donations.Web.Security;
using Donations.Web.Services;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

var databasePath = Path.GetFullPath(
    Path.Combine(builder.Environment.ContentRootPath, builder.Configuration["Database:Path"] ?? "data/donations.db"));

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton(new Database(databasePath));
var adminCredentials = AdminCredentials.FromConfiguration(builder.Configuration);
builder.Services.AddSingleton(adminCredentials);
builder.Services.Configure<IrpfOptions>(builder.Configuration.GetSection(IrpfOptions.SectionName));
builder.Services.AddSingleton<DemoMode>();
builder.Services.AddSingleton<LoginLockout>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<AuditService>();
builder.Services.AddScoped<EntityProfileService>();
builder.Services.AddScoped<DonorService>();
builder.Services.AddScoped<DonationService>();
builder.Services.AddScoped<CertificateService>();
builder.Services.AddScoped<DemoSeeder>();

builder.Services.AddRazorPages(options => options.Conventions.AuthorizeFolder("/Admin"));

// Mantiene las tildes legibles en el HTML; los caracteres peligrosos se siguen codificando (Req 6.16).
builder.Services.Configure<WebEncoderOptions>(options => options.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All));

builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/cuenta/acceder";
        options.AccessDeniedPath = "/cuenta/acceder";
        options.Cookie.Name = "donaciones.sesion";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Strict;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
        options.SlidingExpiration = true;
    });

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.OnRejected = LoginRateLimit.WriteRejectionAsync;

    // Solo cuentan los envíos del formulario; ver la página de acceso no consume intentos.
    options.AddPolicy(LoginRateLimit.PolicyName, context => HttpMethods.IsPost(context.Request.Method)
        ? RateLimitPartition.GetFixedWindowLimiter(
            context.Connection.RemoteIpAddress?.ToString() ?? "desconocida",
            _ => new FixedWindowRateLimiterOptions { PermitLimit = LoginRateLimit.PermitsPerMinute, Window = LoginRateLimit.Window })
        : RateLimitPartition.GetNoLimiter(string.Empty));
});

var app = builder.Build();

app.Services.GetRequiredService<Database>().Initialize();
Console.OutputEncoding = Encoding.UTF8;
adminCredentials.PrintGeneratedCredentials(Console.Out);
if (app.Services.GetRequiredService<DemoMode>().IsEnabled)
{
    using var scope = app.Services.CreateScope();
    scope.ServiceProvider.GetRequiredService<DemoSeeder>().SeedIfEmpty();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}

app.UseMiddleware<SecurityHeadersMiddleware>();
app.UseStaticFiles();
app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();

app.Run();
