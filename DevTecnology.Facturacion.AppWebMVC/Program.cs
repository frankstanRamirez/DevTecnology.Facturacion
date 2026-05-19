using DevTecnology.Facturacion.AppWebMVC.Hubs;
using DevTecnology.Facturacion.AppWebMVC.Models;
using DevTecnology.Facturacion.AppWebMVC.Models.Configuracion;
using DevTecnology.Facturacion.AppWebMVC.Models.FacturacionElectronica;
using DevTecnology.Facturacion.AppWebMVC.Models.FacturacionElectronica.Anulacion;
using DevTecnology.Facturacion.AppWebMVC.Models.FacturacionElectronica.Contigencias;
using DevTecnology.Facturacion.AppWebMVC.Models.FacturacionElectronica.FEFSE;
using DevTecnology.Facturacion.AppWebMVC.Models.FacturacionElectronica.NC;
using DevTecnology.Facturacion.AppWebMVC.Models.FacturaElectronica;
using DevTecnology.Facturacion.AppWebMVC.Utils;
using DevTecnology.Facturacion.BL.Interfaces;
using DevTecnology.Facturacion.DAL;
using DevTecnology.Facturacion.DAL.Seed;
using DevTecnology.Facturacion.IoC;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Servicios
builder.Services.AddServerSideBlazor()
    .AddCircuitOptions(options =>
    {
        options.DetailedErrors = builder.Configuration.GetValue<bool>("DetailedErrors");
    });


builder.Services.AddControllersWithViews();
builder.Services.AddIoCDependecies(builder.Configuration);
builder.Services.AddScoped<Credencial>();
builder.Services.AddProgressiveWebApp();
builder.Services.AddMemoryCache();
builder.Services.AddScoped<CacheService>();
builder.Services.AddScoped<FEService>();
builder.Services.AddScoped<FEFSEService>();
builder.Services.AddScoped<ContigenciaService>();
builder.Services.AddScoped<AnulacionFacturaService>();
builder.Services.AddScoped<NCService>();

builder.Services.AddScoped<UtilFacturaElectronica>();
builder.Services.AddScoped<ICodigoQrService, CodigoQrService>();
builder.Services.AddHttpContextAccessor();

builder.Services.AddDbContext<ASCOBRADbContext>((serviceProvider, options) =>
{
    var connectionString = builder.Configuration.GetConnectionString("Conn");
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
    options.EnableSensitiveDataLogging();
    options.EnableDetailedErrors();
});

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(o =>
{
    o.LoginPath = new PathString("/Usuario/login");
    o.AccessDeniedPath = new PathString("/Usuario/login");
    o.ExpireTimeSpan = TimeSpan.FromHours(8);
    o.SlidingExpiration = true;
    o.Cookie.HttpOnly = true;
});
builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
builder.Services.Configure<FEConfig>(builder.Configuration.GetSection("FE"));
builder.Services.AddSingleton<IUserIdProvider, NombreUsuarioIdProvider>();
builder.Services.Configure<ConfiguracionSistema>(
    builder.Configuration.GetSection("ConfiguracionSistema"));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ASCOBRADbContext>();
    InicializarDatosSeed.Inicializar(dbContext);
}


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseSession();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapHub<MesaHub>("/mesasHub");
app.MapHub<CocinaHub>("/cocinahub");
app.MapHub<CocinaHub>("/cajerohub");
app.MapHub<NotificacionesHub>("/notificacionesHub");


app.MapBlazorHub();
app.MapFallbackToFile("index.html");

IWebHostEnvironment env = app.Environment;
Rotativa.AspNetCore.RotativaConfiguration.Setup(env.WebRootPath, "../wwwroot/Rotativa");

app.Run();
