using HelpDeskWebIA.Datos;
using HelpDeskWebIA.Datos.Context;
using HelpDeskWebIA.Entidades;
using HelpDeskWebIA.Negocio;
using HelpDeskWebIA.Negocio.Interfaces.Services;
using HelpDeskWebIA.Web;
using HelpDeskWebIA.Web.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddNegocio();
builder.Services.AddDatos(builder.Configuration);
builder.Services.AddIdentityCore<Usuario>(opciones => opciones.User.RequireUniqueEmail = true)
    .AddRoles<Rol>()
    .AddEntityFrameworkStores<HelpDeskWebIADbContext>()
    .AddSignInManager();
builder.Services.AddAuthentication(IdentityConstants.ApplicationScheme)
    .AddIdentityCookies();
string rutaLogin = builder.Configuration["HelpDeskWebIA:Autenticacion:RutaLogin"]
    ?? throw new InvalidOperationException("Configure la ruta de inicio de sesión.");
string rutaAccesoDenegado = builder.Configuration["HelpDeskWebIA:Autenticacion:RutaAccesoDenegado"]
    ?? throw new InvalidOperationException("Configure la ruta de acceso denegado.");
builder.Services.ConfigureApplicationCookie(opciones =>
{
    opciones.LoginPath = rutaLogin;
    opciones.AccessDeniedPath = rutaAccesoDenegado;
    opciones.Cookie.HttpOnly = true;
    opciones.Cookie.SameSite = SameSiteMode.Lax;
    opciones.Cookie.SecurePolicy = CookieSecurePolicy.Always;
});
builder.Services.AddWeb();
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<IdentityInitializer>();
builder.Services.AddSingleton<IAuthorizationPolicyProvider, PermisoPolicyProvider>();
builder.Services.AddScoped<IAuthorizationHandler, PermisoHandler>();
builder.Services.AddAuthorization(opciones =>
{
    opciones.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});
int minutosValidacionSecurityStamp = builder.Configuration
    .GetValue<int>("HelpDeskWebIA:SecurityStampValidationIntervalMinutes");
if (minutosValidacionSecurityStamp <= 0)
{
    throw new InvalidOperationException(
        "Configure HelpDeskWebIA:SecurityStampValidationIntervalMinutes con un valor positivo.");
}

builder.Services.Configure<SecurityStampValidatorOptions>(opciones =>
{
    opciones.ValidationInterval = TimeSpan.FromMinutes(minutosValidacionSecurityStamp);
});
builder.Services.AddDataProtection()
    .PersistKeysToDbContext<HelpDeskWebIADbContext>()
    .SetApplicationName("HelpDeskWebIA");
builder.Services.AddControllersWithViews();

var app = builder.Build();
IActionDescriptorCollectionProvider proveedorAcciones =
    app.Services.GetRequiredService<IActionDescriptorCollectionProvider>();
IReadOnlyList<string> accionesInvalidas = VerificadorEndpoints.GetAccionesInvalidas(
    proveedorAcciones.ActionDescriptors.Items.OfType<ControllerActionDescriptor>());
if (accionesInvalidas.Count > 0)
{
    throw new InvalidOperationException(
        $"Las siguientes acciones MVC no tienen autorización explícita válida: {string.Join(", ", accionesInvalidas)}.");
}

using (IServiceScope alcance = app.Services.CreateScope())
{
    IdentityInitializer inicializador = alcance.ServiceProvider.GetRequiredService<IdentityInitializer>();
    await inicializador.InitializeAsync();
    IPermisoInitializer inicializadorPermisos = alcance.ServiceProvider.GetRequiredService<IPermisoInitializer>();
    await inicializadorPermisos.InitializeAsync();
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
